using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Net;
namespace Tide {
partial class App {
 Room room;
 Layer friends=new Layer(true),bubble=new Layer(true),chatHint=new Layer(false);
 System.Windows.Forms.Timer networkClock=new System.Windows.Forms.Timer();
 HashSet<int> seats=new HashSet<int>(),biting=new HashSet<int>(),muted=new HashSet<int>();
 Dictionary<int,DateTime> pulling=new Dictionary<int,DateTime>();
 List<string> history=new List<string>();
 long[] totals=new long[4];bool rankView;int[] flights=new int[4];DateTime bubbleEnd,hovered;
 readonly int[] flightForm=new int[4];
 readonly Player[] remoteStyle={new Player(),new Player(),new Player(),new Player()};
 string draft="";int homeArea,activeIp,historyPage;bool joining,chatOff;
 IPAddress[] addresses;bool localOptions;
 TextBox input;Form edit;bool typingJoin;
 void SetupRoom(){HookRack();
 networkClock.Interval=160;networkClock.Tick+=SocialTick;
 chatHint.MouseUp+=delegate(object sender,MouseEventArgs e){
  if(e.Button==MouseButtons.Left&&chatHint.ClientRectangle.Contains(e.Location)&&!open&&!hidden&&ChatReady())Editor(false);
 };chatHint.Cursor=Cursors.IBeam;}
 void Net(string s){if(practice){LocalNet(s);return;}if(room!=null&&room.Me>=0)room.Send(s);}
 
 void StartRoom(string code,bool online=false){if(room!=null)return;
 if(code!=null&&code.IndexOf('#')<0&&!Room.IsOnlineCode(code)){
  Note("请输入完整的 16 位房间码，支持直接粘贴。");return;
 }
 try{
 homeArea=p.Area;Room a=room=new Room();a.SetName(p.Nickname);
 a.Receive=delegate(string line){if(closed||a.Stopped)return;try{rig.BeginInvoke(new Action(delegate{if(room==a&&!closed)Packet(line);}));}catch(InvalidOperationException){}};
 a.Failed=delegate(string err){if(a.Stopped||closed)return;try{rig.BeginInvoke(new Action(delegate{if(room==a){LeaveRoom();Note(err);if(open)DrawMenu();else ShowMsg(err,null,5);}}));}catch(InvalidOperationException){}};
 if(online||code!=null&&Room.IsOnlineCode(code)){joining=true;a.Internet(code);Note(code==null?"正在创建房间…":"正在加入房间…");}else if(code==null){a.Create(addresses[activeIp]);seats.Add(0);Note(inviteName==null?"已创建。只把邀请码发给你信任的局域网好友。":"已建房，点「复制邀请码」后发给 "+inviteName+"。");}
 else{joining=true;a.Join(code);Note("正在加入…");}
 networkClock.Start();
 }catch{LeaveRoom();Note("无法建立房间，请检查网络地址或邀请码。");}
 if(open)DrawMenu();}
 void LeaveRoom(){if(room!=null&&!practice&&p!=null)Save();
 EndEdit(false);if(room!=null){bool guest=!room.Host;room.Dispose();room=null;if(guest){p.Area=homeArea;ResetWait(5);}}
 CleanDock();ResetRound();ResetChat();inviteName=null;localOptions=false;joining=false;draft="";historyPage=0;history.Clear();totals=new long[4];rankView=false;seats.Clear();Array.Clear(labels,0,labels.Length);muted.Clear();biting.Clear();pulling.Clear();
 networkClock.Stop();ClearTips();friends.Hide();bubble.Hide();chatHint.Hide();hovered=DateTime.MinValue;}
 void Packet(string line){
 if(room==null)return;
 string[] v=line.Split('|');int id;
 if(line=="WARMUP"){Note("首次连接较慢，正在重新连接同钓服务…");if(open)DrawMenu();return;}
 if(line=="RETRY"||line=="BACK"){
  bool restored=line=="BACK";Note(restored?"同钓已重新连接。":"连接不稳，正在自动重连…");
  if(restored){
   ShareProfile();ShareRack();if(room.Host)Net("AREA|"+p.Area);Net(hidden?"IDLE":bite?"BITE":"WAIT");
  }
  if(open)DrawMenu();else ShowMsg(status,null,2.5);return;
 }
 if(line=="TIDE50"){modernRoom=true;return;}
 if(v[0]=="ROUND"){if(session.Restore(v))roundReady=true;return;}
 if(v[0]=="NAMES"){ReceiveNames(v);return;}
 if(v.Length==5&&v[0]=="SCORE"){for(int i=0;i<4;i++){long n;if(long.TryParse(v[i+1],out n)&&n>=0)totals[i]=n;}if(open&&(tab==7||tab==21||tab==11||tab==12||tab==2||tab==14)&&held==null)DrawMenu();return;}
 if(v.Length<2||!int.TryParse(v[1],out id)||id<0||id>3)return;
 if(v[0]=="JOIN"){
 if(joining){joining=false;Note(room.Host?"房间已建好。点「复制邀请码」，发给钓友即可。":"已进入房间，水域跟随房主。");}seats.Add(id);
 ShareProfile();ShareRack();if(room.Host)Net("AREA|"+p.Area);
 if(bite&&!hidden)Net("BITE");}
 else if(v[0]=="EXIT"){landedHere[id].Clear();session.Clear(id);totals[id]=0;if(expanded==id)expanded=-1;StopSpeech(id);if(catchHints[id]!=null)catchHints[id].Hide();if(dest==id)ClearDeal();contacts[id]=null;rackPage[id]=0;racks[id].Clear();seats.Remove(id);labels[id]=null;biting.Remove(id);pulling.Remove(id);muted.Remove(id);if(seats.Count<2&&!editingNick)EndEdit(true);}
 else if(v[0]=="MSG"&&v.Length>=3){
 int n;
 if(id==0&&v[2]=="AREA"&&v.Length==4&&!room.Host&&int.TryParse(v[3],out n)&&n>=0&&n<Sea.Areas.Length){
 if(p.Area!=n){p.Area=n;ResetWait(5);ShowMsg("跟随房主前往"+Sea.Areas[n],null,3);Net("WAIT");}}
 else if(Room.Valid(line.Substring(6))){if(SocialData.Extra(line.Substring(6)))SocialPacket(id,v);
 if(v[2]=="BITE")biting.Add(id);
 if(v[2]=="WAIT"||v[2]=="IDLE")biting.Remove(id);
 if(v[2]=="GET"){MatchPeer(id,int.Parse(v[3]));if(!roundReady)session.Record(id,int.Parse(v[3]),int.Parse(v[4]),v.Length==6?int.Parse(v[5]):0);biting.Remove(id);flights[id]=int.Parse(v[3]);flightForm[id]=v.Length==6?int.Parse(v[5]):0;pulling[id]=DateTime.UtcNow;if(!muted.Contains(id))ReportCatch(id,flights[id],int.Parse(v[4]),flightForm[id]);}
 if(v[2]=="CHAT"&&!muted.Contains(id)){ChatReturned(id,v[3]);Speak(id,v[3]);}}}
 if(open&&(tab==7||tab==21||tab==11||tab==12||tab==2||tab==14)&&held==null)DrawMenu();}
 bool CanNotify(int id){return room!=null&&id!=room.Me&&!closed&&!open&&!hidden&&!chatOff&&!p.DoNotDisturb&&!muted.Contains(id)&&p.Mode!=3;}
 string LogRoom(int id,string message){
  string name=Nick(id)+(id==room.Me?"（我）":"");
  history.Add(name+"   "+message);if(history.Count>120)history.RemoveAt(0);
  return name;
 }
 void Post(int id,string message){
 string name=LogRoom(id,message);if(!CanNotify(id))return;
 using(Bitmap b=new Bitmap(249,86,PixelFormat.Format32bppPArgb)){using(Graphics g=Graphics.FromImage(b)){
 Art.Quality(g);Art.R(g,Ink,0,0,249,86,13);Art.T(g,name,13,5,223,23,13,Gold,true);
 using(Font f=new Font("Microsoft YaHei UI",13,GraphicsUnit.Pixel))using(StringFormat fmt=new StringFormat()){fmt.Trimming=StringTrimming.EllipsisCharacter;fmt.FormatFlags=StringFormatFlags.LineLimit;g.DrawString(message,f,Brushes.White,new RectangleF(12,29,225,54),fmt);}}
 Rectangle r=Work;bubble.Put(b,new Point(r.Right-260,r.Top+r.Height/3));bubbleEnd=DateTime.UtcNow.AddSeconds(4);}}
 void SocialTick(object o,EventArgs e){
 if(closed||room==null)return;
 networkClock.Interval=hidden?700:open?320:160;
 PollChat(clock.Elapsed.TotalSeconds);if(hidden)return;
 Bot();DateTime now=DateTime.UtcNow;
 if(bubble.Visible&&now>=bubbleEnd)bubble.Hide();
 int[] others=seats.Where(i=>i!=room.Me).OrderBy(i=>i).ToArray();Rectangle w=Work;
 if(others.Length==0||open||p.Mode==3||joining){if(held==null)friends.Hide();rack.Hide();ClearTips();}
 else{
 using(Bitmap b=new Bitmap(others.Length*124,111,PixelFormat.Format32bppPArgb)){
 using(Graphics g=Graphics.FromImage(b)){Art.Quality(g);for(int i=0;i<others.Length;i++){
 int id=others[i];DateTime t;double dt=pulling.TryGetValue(id,out t)?(now-t).TotalSeconds:3;
 var state=g.Save();g.TranslateTransform(124*i,0);g.ScaleTransform(.54f,.54f);var q=remoteStyle[id];q.NoCat=false;if(contacts[id]!=null)q.Dress(contacts[id].Outfit);else q.NoCat=true;q.Area=p.Area;
 Art.Rig(g,q,biting.Contains(id),elapsed,dt<.65?Math.Sin(Math.PI*dt/.65):0,false);
 Art.Rig(g,q,biting.Contains(id),elapsed,dt<.65?Math.Sin(Math.PI*dt/.65):0,true);
 if(dt<.65)Jump(g,new Catch{Id=flights[id],Form=flightForm[id]},dt/.65);
 g.Restore(state);Art.R(g,Ink,124*i+2,86,120,21,9);Art.T(g,RodLabel(id),124*i+3,86,118,21,DisplayName(id).Length>=7?10:11,Paper,true,1);}}
 Point group=PartnerOrigin(others,w);
 friends.Put(b,group);PutRack(others,group.X,group.Y+109,w);AlignCatches(others,group,w,now);AlignSpeech(others,group,w,now);}}
 Point pointerPos=Cursor.Position;
 Rectangle bounds=Screen.FromPoint(new Point(origin.X+RW/2,origin.Y+RH/2)).Bounds;
 UpdateChatHint(w,bounds,pointerPos,Control.MouseButtons,now);}
 bool ChatReady(){return room!=null&&!room.Stopped&&!room.Interrupted&&!joining&&room.Me>=0&&seats.Any(i=>i!=room.Me);}
 static Rectangle ChatEdge(Rectangle work,Rectangle bounds){
  int width=Math.Min(work.Width,Clamp(work.Width/3,360,960));
  return Rectangle.FromLTRB(work.Left+(work.Width-width)/2,work.Bottom-48,
   work.Left+(work.Width-width)/2+width,bounds.Bottom);
 }
 void UpdateChatHint(Rectangle w,Rectangle bounds,Point mouse,MouseButtons buttons,DateTime now){
  if(!p.EdgeChat||edit!=null||hidden||closed||open||chatOff||p.DoNotDisturb||p.Mode==3||!ChatReady()||down){
   chatHint.Hide();hovered=DateTime.MinValue;return;
  }
  if(chatHint.Capture)return;
  Rectangle edge=ChatEdge(w,bounds);
  if(!edge.Contains(mouse)||buttons!=MouseButtons.None){
   chatHint.Hide();hovered=DateTime.MinValue;return;
  }
  if(hovered==DateTime.MinValue)hovered=now;
  if((now-hovered).TotalSeconds<.35)return;
  Point pos=new Point(w.Left+w.Width/2-150,w.Bottom-40);
  if(chatHint.Visible){chatHint.SlideTo(pos);return;}
  using(Bitmap b=new Bitmap(300,34,PixelFormat.Format32bppPArgb)){using(Graphics g=Graphics.FromImage(b)){
   Art.Quality(g);Art.R(g,Ink,0,0,300,34,11);Art.T(g,"点击发消息    /    仅房间可见",12,0,276,34,13,Paper,false,1);}
   chatHint.Put(b,pos);}
 }
 void EndEdit(bool preserve){
 if(edit==null)return;Form old=edit;edit=null;if(input!=null&&!typingJoin&&!editingNick)draft=preserve?input.Text:"";hovered=DateTime.MinValue;editingNick=false;input=null;old.Close();old.Dispose();}
 void Editor(bool join,bool atCat=false){
 if(edit!=null||closed||hidden||(!join&&!ChatReady()))return;
 if(!join&&draft.Length==0&&retryLines.Count>0)draft=retryLines.Dequeue();
 chatHint.Hide();hovered=DateTime.MinValue;typingJoin=join;Rectangle r=Work;
 bool inline=!join&&open&&tab==7;
 int width=inline?550:atCat?284:378;
 Point at=inline?new Point(journalRect.Left+20,journalRect.Top+368):atCat?CatInput(r,width):new Point(r.Left+r.Width/2-width/2,join?r.Top+r.Height/2:r.Bottom-46);
 edit=new Form{Text=join?"加入同钓":"房间消息",FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,ShowInTaskbar=false,TopMost=true,AutoScaleMode=AutoScaleMode.None,BackColor=Art.C(Ink),Size=new Size(width,40),Location=at};
 input=new ChatInput{Location=new Point(7,7),Width=width-71,Font=new Font("Microsoft YaHei UI",14,GraphicsUnit.Pixel),MaxLength=join?90:120,Text=join?"":draft};
 Button send=new Button{Text=join?"加入":"发送",BackColor=Art.C(Gold),ForeColor=Art.C(Ink),FlatStyle=FlatStyle.Flat,Location=new Point(width-58,5),Size=new Size(53,30)};
 edit.Controls.Add(input);edit.Controls.Add(send);
 Form box=edit;
 if(!join)input.TextChanged+=delegate{if(edit==box){send.Text="发送";input.BackColor=System.Drawing.SystemColors.Window;}};
 send.Click+=delegate{
  if(edit!=box)return;
  if(!join){SubmitRoomChat(send);return;}
  string v=input.Text.Trim();if(v.Length==0)return;
  if(v.IndexOf('#')<0&&!Room.IsOnlineCode(v)){input.BackColor=Art.C(Peach);Note("房间码共 16 位，请检查后再加入。");DrawMenu();return;}
  EndEdit(false);

  StartRoom(v);
 };
 edit.AcceptButton=send;input.KeyDown+=delegate(object sender,KeyEventArgs e){if(e.KeyCode==Keys.Escape){e.SuppressKeyPress=true;EndEdit(false);}};
 box.Deactivate+=delegate{if(edit==box)EndEdit(true);};
 box.FormClosed+=delegate{if(edit==box){edit=null;input=null;}};
 if(inline)box.Show(menu);else box.Show();
 if(edit==box&&input!=null){box.Activate();input.Focus();input.SelectionStart=input.TextLength;}}
 string inviteName;
 void InviteBuddy(Buddy b){
  Go(7);
  if(room==null){inviteName=b.Name;Note("选择上方建房方式，复制邀请码发给 "+b.Name+"。");}
  else Note("请房主复制邀请码给 "+b.Name+"。");
 }
 void FriendCard(Graphics g){
  int count=p.Buddies.Count;
  Card(g,18,275,552,134,Mint);
  Art.T(g,"我的钓友"+(count==0?"":"   "+count),32,284,207,31,16,Ink,true);
  Button(g,"钓友榜   ›",317,284,101,32,delegate{Go(11);},Mint,Teal);
  Button(g,"＋ 添加钓友",425,284,132,32,AddBuddy,Teal,Paper);
  if(count==0){
   Art.Fit(g,Art.Suits[1],35,319,75,78);
   Art.T(g,"还没有钓友",123,327,384,28,15,Ink,true);
   Art.T(g,"和朋友交换名片，输入「昵称#识别码」就能添加。",123,356,428,29,13,Muted);
   return;
  }
  int i=0;
  foreach(Buddy friend in p.Buddies.AsEnumerable().Reverse().Take(2)){
   Buddy b=friend;int x=29+267*i++,w=count==1?529:262;
   Card(g,x,324,w,74,Paper);
   bool seen=Player.Looks(b.Outfit);int cat=seen?b.Outfit[5]-'0':0;
   Art.Fit(g,cat==0?Art.Cats[0]:Art.Suits[cat-1],x+7,331,54,58);
   Art.T(g,b.Name,x+68,333,w-144,25,14,Ink,true);
   Art.T(g,seen?Sea.Kg(b.Weight):"#"+b.Tag,x+68,359,w-144,21,11,Muted);
   Button(g,"邀请",x+w-72,343,61,34,delegate{InviteBuddy(b);},Mint,Teal);
  }
 }
 void Lobby(Graphics g){
 if(room==null){
  Art.T(g,"好友同钓",20,112,180,35,18,Ink,true);
  Art.T(g,p.Nickname+"  #"+p.Tag,193,113,261,34,12,Muted,true,2);
  Button(g,"复制名片",467,114,103,31,delegate{CopyCode(p.Nickname+"#"+p.Tag);},Fog,Ink);
 }else{
 Art.T(g,practice?"练习港 · 模拟钓友":room==null?"好友同钓":joining?"连接中…":room.Interrupted?"正在重连…":(room.Online?"公网":"局域网")+" · "+Sea.Areas[p.Area],20,112,220,35,17,Ink,true);
 Button(g,"钓友榜",425,115,140,31,delegate{Go(11);},Mint,Teal);
 if(room!=null)Button(g,p.HideRack?"显示战绩":"隐藏战绩",283,115,135,31,delegate{p.HideRack=!p.HideRack;expanded=-1;},Blue,Ink);
 }
 if(room==null){
 if(localOptions&&addresses==null){try{addresses=Room.Addresses();}catch{addresses=new[]{IPAddress.Loopback};}if(addresses.Length==0)addresses=new[]{IPAddress.Loopback};}
 Card(g,18,155,552,110,Blue);
 Art.T(g,inviteName==null?"邀请钓友   /   2～4 人":"邀请 "+inviteName+" 同钓",32,160,257,31,16,Ink,true);
 Art.T(g,"房主选水域  ·  不共享桌面",304,162,246,29,12,Muted,true,2);
 Button(g,"创建房间",30,197,170,40,delegate{StartRoom(null,true);},Teal,Paper,15);
 Button(g,localOptions?"局域网建房":"局域网   ›",372,197,185,40,delegate{if(!localOptions)localOptions=true;else StartRoom(null);},Paper,Muted);
 if(inviteName!=null)Button(g,"取消邀请",207,197,158,40,delegate{inviteName=null;confirm="";},Paper,Muted);else Button(g,"输入邀请码",207,197,158,40,delegate{Note("输入或粘贴房间码，按回车加入。");Editor(true);},Ink,Paper);
 Art.T(g,"加密同钓  ·  同房共享昵称、成绩、渔获和消息",31,240,310,21,11,Muted);
 if(!localOptions)Art.T(g,"双方请使用 0.6.x · 勿公开房间码",341,240,211,21,11,Muted,false,2);else Button(g,"网卡  "+addresses[activeIp]+"  ›",367,240,187,21,delegate{activeIp=(activeIp+1)%addresses.Length;},Blue,Muted,10);
 FriendCard(g);return;}
 if(practice)Button(g,"练习中",21,152,128,34,delegate{Note("虚拟搭档演示 · 物品与金币不会带出练习港。");},Peach,Ink);else if(room.Host&&!joining)Button(g,"复制邀请码",21,152,128,34,delegate{try{Clipboard.SetText(room.Invite);Note(inviteName==null?"邀请码已复制，房主解散后失效。":"已复制，请把邀请码发给 "+inviteName+"。");inviteName=null;}catch{Note("剪贴板正忙，请重试。");}},Teal,Paper);
 else Art.T(g,"跟随房主",22,150,127,36,13,Teal,true);
 Button(g,chatOff?"开启气泡":"收起气泡",155,152,120,34,delegate{chatOff=!chatOff;if(chatOff){bubble.Hide();ClearTips();}Note(chatOff?"已关闭桌面气泡和底部入口，仍可在房间发消息。":"已开启鱼获和聊天气泡。");});
 Button(g,rankView?"回到聊天":"本局公斤榜",281,152,122,34,delegate{rankView=!rankView;historyPage=0;});
 Button(g,practice?"退出练习":room.Host?"解散房间":joining?"取消连接":"离开房间",409,152,156,34,delegate{if(Check("leave","再点一次退出当前房间。")){LeaveRoom();Note("已回到个人渔场。");}},0xf3ded3,Red);
 int x=21;foreach(int seat in seats.OrderBy(i=>i)){
 int j=seat;bool self=j==room.Me;
 Button(g,"",x,194,132,39,delegate{if(j==room.Me){EditName();return;}if(!muted.Remove(j))muted.Add(j);},self?0xdceee5:Fog);
 Art.T(g,DisplayName(j),x+3,194,126,21,13,Ink,true,1);
 Art.T(g,(j==0?"房主":"#"+j)+(self?"  ·  我":muted.Contains(j)?"  ·  已屏蔽":"  ·  屏蔽"),x+2,213,128,18,10,muted.Contains(j)?Red:Teal,false,1);x+=138;
 }
 if(rankView){int pos=0;foreach(int j in seats.OrderByDescending(k=>totals[k]).ThenBy(k=>k)){
 int y=235+pos*31;Art.R(g,j==room.Me?0xdceee5:Fog,20,y,546,28,6);
 Art.T(g,"  #"+(pos+1)+"    "+Nick(j)+(j==room.Me?" · 我":""),28,y,285,28,13,Ink,true);
 Art.T(g,Sea.Kg(totals[j]),335,y,220,28,13,Teal,true,2);pos++;}
 Art.T(g,"仅本次入房期间的亲钓重量，离房重置。",24,376,370,30,12,Muted);}
 else{
 Card(g,20,241,548,121,Light);
 Art.T(g,room.Online&&room.Host&&!joining?"邀请码   "+room.Invite:"房间动态",32,244,290,23,12,Ink,true);
 string receipt=ChatLabel();
 Art.T(g,receipt!=""?receipt:historyPage==0?"最近消息":"历史消息",311,244,244,23,11,receipt==""?Muted:receipt.Contains("未确认")?Red:Teal,receipt!="",2);
 if(history.Count==0)Art.T(g,practice?"可以试发消息，练习钓友不会自动回复。":ChatReady()?"钓友已就位，双击自己的小猫打个招呼吧。":"有钓友加入后，就能边钓边聊。",28,269,535,67,14,Muted,true,1);
 int end=history.Count-historyPage*4,begin=Math.Max(0,end-4);
 for(int j=begin;j<end;j++){
  int y=267+(j-begin)*23;string entry=history[j];int split=entry.IndexOf("   ",StringComparison.Ordinal);
  string who=split<0?"":entry.Substring(0,split),message=split<0?entry:entry.Substring(split+3);
  bool mine=who.EndsWith("（我）",StringComparison.Ordinal);
  if(mine)Art.R(g,Mint,26,y,535,22,6);
  Art.T(g,mine?"我":who,32,y,157,22,12,mine?Teal:Ink,true);
  Art.T(g,message,192,y,359,22,12,message.StartsWith("钓到 ")?Muted:Ink);
 }
 Pages(g,historyPage,history.Count,4,delegate{historyPage--;},delegate{historyPage++;});}
 if(!rankView)Art.T(g,!ChatReady()?"等待钓友加入":chatOff||p.DoNotDisturb||p.Mode==3?"气泡已收起，仍可在此发送":"双击小猫也能发消息",174,370,224,37,11,Muted,false,1);
 Button(g,"发消息",405,371,160,35,delegate{
  if(!ChatReady()){Note("等待好友加入。");return;}
  rankView=false;historyPage=0;Editor(false);
 },ChatReady()?Teal:Fog,ChatReady()?Paper:Muted);}
 }
}
