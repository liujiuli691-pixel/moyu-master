using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Net.WebSockets;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;
using System.Security.Cryptography;
namespace Tide {
sealed partial class Room {
 public bool Online;
 internal const string Endpoint="wss://moyu-rooms-337252-13-1499494753.sh.run.tcloudbase.com/rooms/v1";
 const string Alphabet="0123456789ABCDEFGHJKMNPQRSTVWXYZ";
 internal static string ShortCode(string input){
  if(input==null||input.Length>90)return null;
  string s=new string(input.Where(c=>c!='-'&&c!='–'&&!char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant().Replace('O','0').Replace('I','1').Replace('L','1');
  return s.Length==16&&s.All(c=>Alphabet.Contains(c))?s:null;
 }
 public static bool IsOnlineCode(string x){return ShortCode(x)!=null;}
 internal bool Interrupted{get{return Online&&wire!=null&&wire.Interrupted;}}
 public void Internet(string code){OpenCloud(code,Endpoint);}
 internal void OpenCloud(string code,string address){
  if(address==Endpoint)System.Net.ServicePointManager.SecurityProtocol=(System.Net.SecurityProtocolType)3072;
  var uri=new Uri(address);
  if(address!=Endpoint&&!(uri.Scheme=="ws"&&uri.Host=="127.0.0.1"&&uri.AbsolutePath=="/rooms/v1"))throw new InvalidOperationException();
  string key=code==null?new string(RandomBytes(16).Select(x=>Alphabet[x&31]).ToArray()):ShortCode(code);
  if(key==null)throw new FormatException();
  Online=true;Host=code==null;Me=Host?0:-1;
  secret=Encoding.ASCII.GetBytes(key);
  if(Host){Invite=string.Join("-",Enumerable.Range(0,4).Select(i=>key.Substring(4*i,4)));names[0]=mine;}
  wire=new Relay(this,secret,uri);wire.Begin();
 }
 internal void InterruptForTest(){wire.BreakLink();}
 Relay wire;
 static string Url(byte[] b){return Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');}
 sealed class Relay {
  readonly Uri uri;
  readonly Room room;readonly string id,topic,token;
  readonly byte[] enc,auth;
  readonly object writer=new object();
  readonly string[] sessions=new string[4];
  readonly long[] seqs=new long[4],active=new long[4];
  readonly Stopwatch clock=Stopwatch.StartNew();
  readonly Queue<string> queue=new Queue<string>();
  volatile ClientWebSocket socket;
  long counter;volatile bool shutting;bool sending;int ended;
  internal volatile bool Interrupted;
  long Now{get{return clock.ElapsedMilliseconds;}}
  public Relay(Room owner,byte[] seed,Uri endpoint){
   room=owner;uri=endpoint;id=Url(RandomBytes(12));token=Url(RandomBytes(24));
   topic=BitConverter.ToString(Hash(seed,new byte[]{91,60}),0,20).Replace("-","").ToLowerInvariant();
   enc=Hash(seed,new byte[]{92});auth=Hash(seed,new byte[]{93});
   if(owner.Host)sessions[0]=id;
  }
  byte[] Box(string data){
   using(Aes a=Aes.Create()){a.Key=enc;a.GenerateIV();byte[] raw=Encoding.UTF8.GetBytes(data);
   using(var op=a.CreateEncryptor()){
    var cipher=a.IV.Concat(op.TransformFinalBlock(raw,0,raw.Length)).ToArray();return cipher.Concat(Hash(auth,cipher)).ToArray();}}
  }
  string Unbox(byte[] data){
   if(data.Length<64||data.Length%16!=0)return null;
   byte[] b=data.Take(data.Length-32).ToArray();
   if(!Equal(Hash(auth,b),data.Skip(b.Length).ToArray()))return null;
   using(Aes a=Aes.Create()){a.Key=enc;a.IV=b.Take(16).ToArray();using(var op=a.CreateDecryptor())return Encoding.UTF8.GetString(op.TransformFinalBlock(b,16,b.Length-16));}
  }

  void Write(ClientWebSocket ws,byte[] payload,WebSocketMessageType kind){
   if(ws==null||ws.State!=WebSocketState.Open)throw new IOException();
   using(var deadline=new CancellationTokenSource(6500))
    ws.SendAsync(new ArraySegment<byte>(payload),kind,true,deadline.Token).GetAwaiter().GetResult();
  }
  void Control(ClientWebSocket ws,string line){lock(writer)Write(ws,Encoding.ASCII.GetBytes(line),WebSocketMessageType.Text);}
  void Emit(ClientWebSocket ws,string s){
   lock(writer){
    string m=id+"|"+(++counter)+"|"+DateTime.UtcNow.Ticks+"|"+s;
    Write(ws,Box(m),WebSocketMessageType.Binary);
   }
  }
  public void Push(string s){
   lock(queue){
    if(shutting||Interrupted||socket==null||queue.Count>=256)return;
    queue.Enqueue(s);if(sending)return;sending=true;
   }
   ThreadPool.QueueUserWorkItem(delegate{
    while(true){string text;ClientWebSocket link;
     lock(queue){if(queue.Count==0||shutting||Interrupted||socket==null){sending=false;return;}text=queue.Dequeue();link=socket;}
     try{Emit(link,text);}catch{try{link.Abort();}catch{}}
    }
   });
  }
  internal void BreakLink(){ClientWebSocket link=socket;if(link!=null)link.Abort();}
  static string Error(string code){
   switch(code){
    case "FULL":return "房间已满，最多 4 人。";
    case "GONE":return "房间已解散或邀请码已失效。";
    case "TAKEN":return "邀请码暂时不可用，请重新建房。";
    case "BUSY":return "同钓服务繁忙，请稍后再试。";
    case "LIMIT":return "操作过于频繁，请稍后再试。";
    case "WAIT":return "房主正在重连，请稍后再加入。";
    default:return "房间连接中断，请再试一次。";
   }
  }
  public void Begin(){ThreadPool.QueueUserWorkItem(delegate{Run();});}
  static readonly object warmGate=new object();
  static DateTime lastReady;
  void WarmRoom(){
   if(uri.AbsoluteUri!=Endpoint)return;
   lock(warmGate){
    if(shutting||DateTime.UtcNow-lastReady<TimeSpan.FromMinutes(2))return;
    // Cold serverless instances may not accept a WebSocket upgrade on their first request.
    var health=new UriBuilder(uri){Scheme="https",Port=443,Path="/healthz"};
    try{
     var req=(System.Net.HttpWebRequest)System.Net.WebRequest.Create(health.Uri);
     req.AllowAutoRedirect=false;req.Timeout=11000;req.ReadWriteTimeout=2500;
     req.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
     using(var res=(System.Net.HttpWebResponse)req.GetResponse())
      if(res.StatusCode==System.Net.HttpStatusCode.OK)lastReady=DateTime.UtcNow;
    }catch(System.Net.WebException ex){if(ex.Response!=null)ex.Response.Dispose();}
    catch(IOException){}
   }
  }
  void Run(){
   WarmRoom();
   int retries=0,firstRetries=0;bool admitted=false;
   while(!shutting){
    bool requested=false;ClientWebSocket client=new ClientWebSocket();
    try{
     client.Options.KeepAliveInterval=TimeSpan.FromSeconds(9);
     using(var timeout=new CancellationTokenSource(admitted?5500:firstRetries==0?14000:11000))client.ConnectAsync(uri,timeout.Token).GetAwaiter().GetResult();
     if(shutting)return;
     requested=true;Control(client,(admitted?"RESUME":room.Host?"OPEN":"JOIN")+" "+topic+" "+id+" "+token);
     bool ready=false;byte[] buffer=new byte[4200];
     while(!shutting){
      int n=0;WebSocketReceiveResult result;
      using(var timeout=new CancellationTokenSource(ready?25000:10500)){
       do{
        if(n>=buffer.Length)throw new InvalidDataException();
        result=client.ReceiveAsync(new ArraySegment<byte>(buffer,n,buffer.Length-n),timeout.Token).GetAwaiter().GetResult();
        if(result.MessageType==WebSocketMessageType.Close){
         if((int)result.CloseStatus.GetValueOrDefault()==4000){Fail(Error(result.CloseStatusDescription));return;}
         throw new IOException();
        }
        n+=result.Count;
       }while(!result.EndOfMessage);
      }
      if(result.MessageType==WebSocketMessageType.Text){
       string signal=Encoding.ASCII.GetString(buffer,0,n);
       if(!ready){
        if(!signal.StartsWith("READY ")||signal.Length!=22)throw new IOException();
        bool again=admitted;admitted=ready=true;
        lock(room.gate){
         sessions[0]=signal.Substring(6);
         if(room.Host&&sessions[0]!=id)throw new IOException();
         active[0]=Now;for(int i=1;i<4;i++)if(sessions[i]!=null)active[i]=Now;
         socket=client;Interrupted=false;retries=0;
         if(room.Host){
          if(!again){room.Receive("JOIN|0");room.Receive(room.ListNames());}
          else{room.Broadcast(room.ListNames());room.Score();room.Receive("BACK");}
         }else{Push("HELLO");if(again)room.Receive("BACK");}
         if(!again)ThreadPool.QueueUserWorkItem(delegate{Heart();});
        }
       }else if(signal.StartsWith("LEFT ")&&room.Host){
        lock(room.gate){int k=Array.IndexOf(sessions,signal.Substring(5));if(k>0)Drop(k);}
       }else if(signal=="HOSTBACK"&&!room.Host)Push("HELLO");
       continue;
      }
      if(!ready||n<80||n>4112)continue;
      string sender=Encoding.ASCII.GetString(buffer,0,16);
      if(!room.Host&&sender!=sessions[0])continue;
      string s=Unbox(buffer.Skip(16).Take(n-16).ToArray());
      if(s!=null&&s.StartsWith(sender+"|",StringComparison.Ordinal))lock(room.gate)OnPacket(s);
     }
    }catch{
     if(shutting)return;
     if(!admitted&&!requested&&firstRetries++==0){
      room.Receive("WARMUP");Thread.Sleep(850);continue;
     }
     if(!admitted||++retries>3){Fail(admitted?"重连超时，请重新加入。":"暂时连不上房间服务，请检查网络后重试。");return;}
     Interrupted=true;room.Receive("RETRY");
    }finally{lock(queue){if(socket==client)socket=null;queue.Clear();}client.Dispose();}
    if(!shutting)Thread.Sleep(500*retries);
   }
  }
  void Heart(){int i=0;while(!shutting){
   Thread.Sleep(1000);if(shutting)return;if(Interrupted)continue;i++;
   lock(room.gate){
    if(room.Host){
     for(int k=1;k<4;k++)if(sessions[k]!=null&&Now-active[k]>55000)Drop(k);
    }else if(room.Me<0){
     if(i>22){Fail("未找到房主，请重新获取邀请码。");return;}
     if(i%4==0)Push("HELLO");
    }else if(Now-active[0]>55000){Fail("房主连接超时。");return;}
    if(i%8==0){Push("PING");var live=socket;try{if(live!=null)Control(live,"PING");}catch{}}
   }
  }}
  void Drop(int k){sessions[k]=null;seqs[k]=0;room.names[k]=null;room.scores[k]=0;
   room.Broadcast("EXIT|"+k);room.Broadcast(room.ListNames());room.Score();}
  readonly long[] window=new long[4];readonly int[] count=new int[4];
  void OnPacket(string s){
   string[] v=s.Split(new[]{'|'},4);long seq,time;
   if(v.Length!=4||v[0]==id||v[0].Length!=16||!long.TryParse(v[1],out seq)||!long.TryParse(v[2],out time))return;
   long utc=DateTime.UtcNow.Ticks;if(time<utc-2*TimeSpan.TicksPerMinute||time>utc+2*TimeSpan.TicksPerMinute)return;
   string msg=v[3],sender=v[0];
   if(room.Host){
    int k=Array.IndexOf(sessions,sender);
    if(msg=="HELLO"&&k<0){k=Array.IndexOf(sessions,null);
     if(k<1){Push("FULL|"+sender);return;}sessions[k]=sender;count[k]=0;seqs[k]=0;}
    if(k<1||seq<=seqs[k])return;
    if(Now-window[k]>10000){window[k]=Now;count[k]=0;}if(++count[k]>96)return;
    seqs[k]=seq;active[k]=Now;
    if(msg=="HELLO"){
     string occupied=string.Join(",",Enumerable.Range(0,4).Where(j=>sessions[j]!=null).Select(j=>j.ToString()).ToArray());
     Push("WELCOME|"+sender+"|"+k+"|"+occupied);room.Broadcast("TIDE50");room.Broadcast("JOIN|"+k);
     room.Broadcast(room.ListNames());room.Score();return;}
    if(msg=="BYE"){Drop(k);return;}
    if(msg.StartsWith("IN|",StringComparison.Ordinal)&&Valid(msg.Substring(3)))room.Publish(k,msg.Substring(3));
    return;
   }
   if(room.Me<0){
    if(msg=="FULL|"+id){Fail("房间已满。");return;}
    string[] t=msg.Split('|');int seat;
    if(t.Length!=4||t[0]!="WELCOME"||t[1]!=id||!int.TryParse(t[2],out seat)||seat<1||seat>3)return;
    sessions[0]=sender;room.Me=seat;active[0]=Now;seqs[0]=seq;
    foreach(string number in t[3].Split(',')){int n;if(int.TryParse(number,out n)&&n>=0&&n<4&&n!=seat)room.Receive("JOIN|"+n);}
    room.AnnounceToHost();return;
   }
   if(sender!=sessions[0]||seq<=seqs[0])return;
   seqs[0]=seq;active[0]=Now;
   if(msg=="CLOSE"){Fail("房主已解散房间。");return;}
   if(msg.StartsWith("OUT|",StringComparison.Ordinal)&&msg.Length<=1800)room.Receive(msg.Substring(4));
  }

  void Fail(string message){
   if(Interlocked.Exchange(ref ended,1)!=0)return;shutting=true;
   if(!room.Stopped)room.Failed(message);
  }
  public void Close(){if(Interlocked.Exchange(ref ended,1)!=0)return;shutting=true;
   var live=socket;
   if(live!=null)ThreadPool.QueueUserWorkItem(delegate{try{Control(live,"LEAVE");}catch{}finally{try{live.Abort();}catch{}}});
  }
 }
}
}