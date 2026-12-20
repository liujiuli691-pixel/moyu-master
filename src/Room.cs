using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Security.Cryptography;
using System.Diagnostics;
namespace Tide {
// Invitation-only rooms. Bind to the selected local interface only. No discovery.
sealed partial class Room:IDisposable {
 public Action<string> Receive;
 public Action<string> Failed;
 public bool Host; public string Invite; public int Me;
 public volatile bool Stopped;
 readonly object gate=new object();readonly Dictionary<int,Peer> peers=new Dictionary<int,Peer>();
 long[] scores=new long[4];
 readonly RoundBook tally=new RoundBook();
 readonly string[] names=new string[4];
 string mine;bool nameSupport;
 public void SetName(string value){
  if(!Alias.Valid(value))return;
  lock(outgoing){
   mine=value;
   if(Host||nameSupport)Send("NAME|"+mine);
  }
 }
 string ListNames(){return "NAMES|"+string.Join("|",names);}
 // New hosts send a name snapshot. An older host never receives unknown commands.
 void AnnounceToHost(){
  lock(outgoing){
   if(nameSupport)return;
   nameSupport=true;
   if(Alias.Valid(mine))Send("NAME|"+mine);
  }
 }
 void Publish(int seat,string value){
  if(value.StartsWith("NAME|",StringComparison.Ordinal)){
   if(!Valid(value))return;
   names[seat]=value.Substring(5);
   Broadcast(ListNames());return;
  }
  if(value.StartsWith("GET|",StringComparison.Ordinal)){
   if(!Valid(value))return;
   string[] fields=value.Split('|');int grams=int.Parse(fields[2]);
   tally.Record(seat,int.Parse(fields[1]),grams,fields.Length==4?int.Parse(fields[3]):0);
   scores[seat]+=grams;
   // Preserve the form on the v60 wire, including before a rack has arrived.
   Broadcast("MSG|"+seat+"|"+value);Score();return;
  }
  Broadcast("MSG|"+seat+"|"+value);
 }
 TcpListener server;TcpClient pending;
 byte[] secret;
 static byte[] RandomBytes(int count){var bytes=new byte[count];using(var r=RandomNumberGenerator.Create())r.GetBytes(bytes);return bytes;}
 static byte[] Hash(byte[] k,byte[] data){using(var h=new HMACSHA256(k))return h.ComputeHash(data);}
 static bool Equal(byte[] a,byte[] b){if(a.Length!=b.Length)return false;int d=0;for(int i=0;i<a.Length;i++)d|=a[i]^b[i];return d==0;}
 static byte[] Read(Stream s,int len){var b=new byte[len];int off=0;while(off<len){int n=s.Read(b,off,len-off);if(n==0)throw new EndOfStreamException();off+=n;}return b;}
 sealed class Peer:IDisposable{
 public TcpClient c;NetworkStream s;byte[] key,mac;long sent,received;object output=new object();
 public Peer(TcpClient client,byte[] seed,bool host){
 c=client;c.NoDelay=true;c.SendTimeout=3000;c.ReceiveTimeout=5000;s=c.GetStream();
 byte[] salt=RandomBytes(24);s.Write(salt,0,24);byte[] b=Read(s,24);
 byte[] token=Hash(seed,host?salt.Concat(b).ToArray():b.Concat(salt).ToArray());
 key=Hash(token,new byte[]{1});mac=Hash(token,new byte[]{2});
 Send(host?"TIDE60":"JOIN60");if(Next()!=(host?"JOIN60":"TIDE60"))throw new IOException();
 c.ReceiveTimeout=0;}
 public void Send(string line){lock(output){
 byte[] raw=Encoding.UTF8.GetBytes((++sent).ToString()+"|"+line);
 using(Aes a=Aes.Create()){a.Key=key;a.GenerateIV();using(var enc=a.CreateEncryptor()){
 byte[] payload=a.IV.Concat(enc.TransformFinalBlock(raw,0,raw.Length)).ToArray();
 byte[] frame=BitConverter.GetBytes(payload.Length).Concat(payload).Concat(Hash(mac,payload)).ToArray();s.Write(frame,0,frame.Length);}}}}
 public string Next(){int n=BitConverter.ToInt32(Read(s,4),0);if(n<32||n>2048)throw new IOException();
 byte[] b=Read(s,n);if(!Equal(Hash(mac,b),Read(s,32)))throw new IOException();
 using(Aes a=Aes.Create()){a.Key=key;a.IV=b.Take(16).ToArray();using(var dec=a.CreateDecryptor()){
 string msg=Encoding.UTF8.GetString(dec.TransformFinalBlock(b,16,n-16));string prefix=(++received).ToString()+"|";
 if(!msg.StartsWith(prefix,StringComparison.Ordinal))throw new IOException();return msg.Substring(prefix.Length);}}}
 public void Dispose(){c.Close();}
 }
 public static bool Local(IPAddress a){byte[] b=a.GetAddressBytes();return b.Length==4&&(IPAddress.IsLoopback(a)||b[0]==10||b[0]==192&&b[1]==168||b[0]==172&&b[1]>=16&&b[1]<=31);}
 public static IPAddress[] Addresses(){return NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up).SelectMany(n=>n.GetIPProperties().UnicastAddresses).Select(x=>x.Address).Where(Local).Distinct().OrderBy(a=>IPAddress.IsLoopback(a)).ToArray();}
 public void Create(IPAddress ip){
 if(!Local(ip))throw new IOException();Host=true;Me=0;names[0]=mine;secret=RandomBytes(16);server=new TcpListener(ip,0);server.Start(4);
 Invite=ip.ToString()+":"+((IPEndPoint)server.LocalEndpoint).Port+"#"+Convert.ToBase64String(secret);
 ThreadPool.QueueUserWorkItem(delegate{
 while(!Stopped){TcpClient c=null;
 try{c=server.AcceptTcpClient();if(!Local(((IPEndPoint)c.Client.RemoteEndPoint).Address))throw new IOException();
 Peer peer=new Peer(c,secret,true);
 int id=1;lock(gate){if(Stopped)throw new IOException();while(peers.ContainsKey(id))id++;if(id>3)throw new IOException();
 peer.Send("ID|"+id);peer.Send("TIDE50");peer.Send("JOIN|0");
 foreach(int k in peers.Keys)peer.Send("JOIN|"+k);
 peers.Add(id,peer);Broadcast("JOIN|"+id);Broadcast(ListNames());Score();}
 Listen(peer,id);
 }catch{if(c!=null)c.Close();if(Stopped)return;Thread.Sleep(100);}
 }});}
 public void Join(string invite){
 string[] t=invite.Trim().Split(':','#');IPAddress ip;int port;
 if(t.Length!=3||!IPAddress.TryParse(t[0],out ip)||!Local(ip)||!int.TryParse(t[1],out port)||port<1024||port>65535)throw new FormatException();
 secret=Convert.FromBase64String(t[2]);if(secret.Length!=16)throw new FormatException();
 Me=-1;TcpClient c=pending=new TcpClient();ThreadPool.QueueUserWorkItem(delegate{
 try{var ar=c.BeginConnect(ip,port,null,null);if(!ar.AsyncWaitHandle.WaitOne(5000))throw new IOException();c.EndConnect(ar);
 Peer peer=new Peer(c,secret,false);
 string first=peer.Next();if(!first.StartsWith("ID|"))throw new IOException();
 int seat=int.Parse(first.Substring(3));if(seat<1||seat>3)throw new IOException();
 lock(gate){if(Stopped)throw new IOException();peers.Add(0,peer);Me=seat;}Listen(peer,0);}
 catch{c.Close();if(!Stopped)Failed("加入失败，请检查邀请码、网络或剩余席位。");}
 });}
 void Listen(Peer peer,int id){ThreadPool.QueueUserWorkItem(delegate{
 try{Stopwatch rate=Stopwatch.StartNew();int burst=0;
 while(!Stopped){string m=peer.Next();
 if(rate.ElapsedMilliseconds>10000){burst=0;rate.Restart();}if(++burst>(Host?30:180))throw new IOException();
 if(Host){if(!Valid(m))throw new IOException();lock(gate)Publish(id,m);}
 else{if(m.StartsWith("NAMES|",StringComparison.Ordinal))AnnounceToHost();Receive(m);}}
 }catch{}finally{lock(gate){peers.Remove(id);peer.Dispose();if(!Stopped){if(Host){scores[id]=0;names[id]=null;Broadcast("EXIT|"+id);Broadcast(ListNames());Score();}else Failed("房间已关闭，已回到个人渔场。");}}}
 });}
 public static bool Valid(string m){if(SocialData.Extra(m))return true;
 if(m.StartsWith("NAME|",StringComparison.Ordinal))return Alias.Valid(m.Substring(5));
 if(m=="BITE"||m=="WAIT"||m=="IDLE")return true;
 if(m.StartsWith("CHAT|",StringComparison.Ordinal))return m.Length>5&&m.Length<=125&&!m.Substring(5).Any(ch=>char.IsControl(ch)||ch=='|');
 if(m.StartsWith("GET|",StringComparison.Ordinal)){int i,g,f;string[] v=m.Split('|');return (v.Length==3||v.Length==4&&int.TryParse(v[3],out f)&&f>=0&&f<Sea.Forms.Length)&&int.TryParse(v[1],out i)&&i>=0&&i<Sea.Fish.Length&&int.TryParse(v[2],out g)&&g>0&&g<=Sea.MaxGrams;}
 return false;}
 void Score(){Broadcast("SCORE|"+string.Join("|",scores.Select(n=>n.ToString()).ToArray()));Broadcast(tally.Snapshot());}
 void Broadcast(string msg){if(msg.StartsWith("EXIT|",StringComparison.Ordinal))tally.Clear(int.Parse(msg.Substring(5)));if(wire!=null)wire.Push("OUT|"+msg);Receive(msg);foreach(Peer p in peers.Values){try{p.Send(msg);}catch{p.Dispose();}}
 }
 readonly Queue<string> outgoing=new Queue<string>();bool writing;
 public void Send(string msg){TrySend(msg);}
 public bool TrySend(string msg){lock(outgoing){if(Stopped||Interrupted||outgoing.Count>32)return false;outgoing.Enqueue(msg);if(writing)return true;writing=true;}
 ThreadPool.QueueUserWorkItem(delegate{while(!Stopped){string m;lock(outgoing){if(outgoing.Count==0){writing=false;return;}m=outgoing.Dequeue();}
 lock(gate){if(Stopped)return;if(Host)Publish(0,m);else if(wire!=null)wire.Push("IN|"+m);else if(peers.ContainsKey(0)){try{peers[0].Send(m);}catch{peers[0].Dispose();}}}}});return true;}
 public void Dispose(){Stopped=true;if(wire!=null)wire.Close();if(server!=null)server.Stop();if(pending!=null)pending.Close();lock(gate){foreach(Peer p in peers.Values)p.Dispose();peers.Clear();}}
}
}
