using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
namespace Tide {
public class Buddy {public string Name,Tag;public long Weight;public string Outfit,Week,SyncTime;public int Best,Five;
 internal Buddy Copy(){return (Buddy)MemberwiseClone();}}
public partial class Player {
 public string Tag=SocialData.NewId();
 public List<Buddy> Buddies=new List<Buddy>();
 public List<string> Received=new List<string>();
}
static class SocialData {
 public static string NewId(){return Guid.NewGuid().ToString("N").Substring(0,10).ToUpperInvariant();}
 public static bool Id(string v){return v!=null&&v.Length==10&&v.All(ch=>(ch>='A'&&ch<='Z')||(ch>='0'&&ch<='9'));}
 public static string Line(Catch c){return c.Id+","+c.Grams+","+c.Form;}
 public static Catch Parse(string s){
  int i,g,f;var a=s.Split(',');
  if(a.Length!=3||!int.TryParse(a[0],out i)||!int.TryParse(a[1],out g)||!int.TryParse(a[2],out f)||i<0||i>=Sea.Fish.Length||g<1||g>Sea.MaxGrams||f<0||f>=Sea.Forms.Length)return null;
  return new Catch{Id=i,Grams=g,Form=f,Locked=true};}
 public static bool Extra(string m){
  if(m==null||m.Length>1300)return false;
  string[] a=m.Split('|');long grams;
  switch(a[0]){
   case "WEEK":{
    int best,five;DateTime monday;
    return a.Length==4&&DateTime.TryParseExact(a[1],"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out monday)&&monday.DayOfWeek==DayOfWeek.Monday&&
      int.TryParse(a[2],out best)&&best>=0&&best<=Sea.MaxGrams&&int.TryParse(a[3],out five)&&five>=best&&five<=5*Sea.MaxGrams;
   }
   case "CARD":return a.Length==4&&Id(a[1])&&long.TryParse(a[2],out grams)&&grams>=0&&grams<=1000000000000L&&Player.Looks(a[3]);
   case "RACK":return a.Length==2&&(a[1]==""||(a[1].Split(';').Length<=75&&a[1].Split(';').All(x=>Parse(x)!=null)));
   case "OFFER":return a.Length==5&&Id(a[1])&&Id(a[2])&&Parse(a[3])!=null&&(a[4]=="0"||a[4]=="1");
   case "TAKE":return a.Length==4&&Id(a[1])&&Id(a[2])&&(a[3]=="-"||Parse(a[3])!=null);
   case "DONE":case "PASS":return a.Length==3&&Id(a[1])&&Id(a[2]);
   default:return false;
  }}
}
partial class App {
 readonly Buddy[] contacts=new Buddy[4];
 readonly List<Catch>[] racks={new List<Catch>(),new List<Catch>(),new List<Catch>(),new List<Catch>()};
 readonly Layer rack=new Layer(false);
 int friendPage;bool practice;Player original;Saves savedGame;
 double nextBot;bool botPull;int botCount;
 Buddy Self(){return new Buddy{Tag=p.Tag,Name=p.Nickname,Weight=p.Grams,Outfit=p.Code};}
 void ShareProfile(){if(room!=null&&room.Me>=0){Net("CARD|"+p.Tag+"|"+p.Grams+"|"+p.Code);if(room.Host||modernRoom)Net(p.WeekLine());}}
 void ShareRack(){if(room==null||room.Me<0)return;
  if(p.PrivateRack){Net("RACK|");return;}
  // Keep the latest catch, then fill the shared limit with displayed and rare fish.
  // Keep newest-first wire order for the gold marker and stable tie breaking.
  var latest=p.Bag.LastOrDefault(f=>!f.Odd&&(f.Displayed||string.IsNullOrEmpty(f.From)));
  var selected=new HashSet<Catch>(p.Bag.Where(f=>!f.Odd&&(f.Displayed||string.IsNullOrEmpty(f.From))).Reverse()
   .OrderByDescending(f=>f==latest).ThenByDescending(f=>f.Displayed).ThenByDescending(f=>Sea.Fish[f.Id].Rank)
   .ThenByDescending(f=>f.Form).Take(70));
  var shown=p.Bag.Where(selected.Contains).Where(c=>room.Host||modernRoom||c.Id<12&&c.Form<4).Reverse();
  Net("RACK|"+string.Join(";",shown.Select(SocialData.Line).ToArray()));
 }
 int SeatOf(string tag){return Array.FindIndex(contacts,b=>b!=null&&b.Tag==tag);}
 void UpdateNames(){
  for(int i=0;i<4;i++){var b=contacts[i];if(b==null)continue;
   if(Alias.Valid(labels[i]))b.Name=labels[i];
   int n=p.Buddies.FindIndex(x=>x.Tag==b.Tag);
   if(n>=0)p.Buddies[n]=b;
  }}
 void SocialPacket(int i,string[] a){
  if(!seats.Contains(i))return;
  if(a[2]=="CARD"){
   if(i!=room.Me&&p.Tag==a[3])return;
   if(contacts[i]!=null&&contacts[i].Tag!=a[3])return;
   Buddy current=contacts[i]??new Buddy{Tag=a[3]};current.Name=DisplayName(i);current.Weight=long.Parse(a[4]);current.Outfit=a[5];
   contacts[i]=current;UpdateNames();if(p.Buddies.Contains(current))SaveSoon();
  }else if(a[2]=="WEEK"){
   Buddy b=contacts[i];if(b==null||i==room.Me||a[3]!=Player.WeekKey())return;
   b.Week=a[3];b.Best=int.Parse(a[4]);b.Five=int.Parse(a[5]);b.SyncTime=DateTime.Now.ToString("MM-dd HH:mm");
   if(p.Buddies.Contains(b))SaveSoon();
  }else if(a[2]=="RACK"){
   var next=a[3].Length==0?new Catch[0]:a[3].Split(';').Select(SocialData.Parse).ToArray();
   racks[i].Clear();racks[i].AddRange(next);
   rackPage[i]=Clamp(rackPage[i],0,Math.Max(0,PageCount(i)-1));
   if(expanded==i&&next.Length==0)expanded=-1;
  }else if(a.Length>=5&&a[3]==p.Tag&&i!=room.Me&&contacts[i]!=null)DealMessage(i,a);
 }
 void FriendsPage(Graphics g){
  Art.T(g,"钓友  ·  累计公斤榜",20,114,265,30,18,Ink,true);
  Button(g,"复制我的识别码",308,115,130,31,delegate{CopyCode(p.Nickname+"#"+p.Tag);},Mint,Teal);
  Button(g,"＋ 添加钓友",445,115,122,31,AddBuddy,Teal,Paper);
  List<Buddy> list=p.Buddies.Concat(new[]{Self()}).Concat(contacts.Where(b=>b!=null&&b.Tag!=p.Tag&&!p.Buddies.Any(z=>z.Tag==b.Tag))).OrderByDescending(b=>b.Weight).ToList();
  int max=(list.Count-1)/4;friendPage=Clamp(friendPage,0,max);
  for(int j=0;j<4;j++){int pos=friendPage*4+j;if(pos>=list.Count)break;var b=list[pos];int y=153+53*j;bool me=b.Tag==p.Tag, added=p.Buddies.Contains(b);int seat=SeatOf(b.Tag);
   Card(g,18,y,552,49,me?Mint:Light);
   Art.T(g,"#"+(pos+1),25,y,42,49,14,Teal,true,1);
   Art.T(g,b.Name+(me?"  · 我":seat<0?"  · 未同房":practice?"  · 模拟":"  · 同房在线"),70,y+3,196,22,13,Ink,true);
   Art.T(g,"#"+b.Tag,70,y+24,164,21,11,Muted);
   Art.T(g,Sea.Kg(b.Weight),247,y,117,49,14,Ink,true,2);
   if(!me)Button(g,added?"移除":"添加",375,y+8,77,33,delegate{
     if(added){if(Check(b.Tag,"再点一次移除钓友。"))p.Buddies.Remove(b);}
     else{p.Buddies.Add(b);Note("已加入本机钓友列表。");}
   },added?Paper:Teal,added?Muted:Paper);
   Button(g,me?"改名":seat>=0?"看同款":"邀请",460,y+8,100,33,delegate{
    if(me)EditName();else if(seat>=0){Go(10);outfit.Dress(b.Outfit);Note("正在试穿 "+b.Name+" 的搭配。");}
    else if(room!=null&&room.Host&&!practice&&!joining)CopyCode(room.Invite);
    else InviteBuddy(b);},Paper,Teal);
  }
  Pages(g,friendPage,list.Count,4,delegate{friendPage--;},delegate{friendPage++;});
  Button(g,"本周挑战   ·   同钓纪念   ›",177,370,245,37,delegate{Go(21);},Teal,Paper);
  Button(g,"返回同钓",430,370,137,37,delegate{Go(7);},Ink,Paper);
 }
 void Practice(bool atStartup=false){
  if(room!=null||practice)return;
  if(!atStartup)Save();if(saveError){Note("存档失败，请先检查目录。");return;}
  original=p;savedGame=saves;saves=null;practice=true;
  p=new Player{ManualUpdates=original.ManualUpdates,Precise=original.Precise,EdgeChat=original.EdgeChat,IntroShown=true,Nickname=original.Nickname,Coins=30000,Mode=2,Key=original.Key,KeyChosen=original.KeyChosen,HideKey=original.HideKey,Zoom=Percent,DoNotDisturb=original.DoNotDisturb,AutoBest=original.AutoBest,QuietCat=original.QuietCat,MuteMeow=original.MuteMeow,Left=original.Left,XP=1200,Food=12,Area=1,X=origin.X,Y=origin.Y};
  p.Dress(original.Code);p.Gear=new[]{5,5,5,3,3};for(int i=0;i<12;i++){int g=(int)(Sea.Fish[i].Ref*1000);
   p.Count[i]=1;p.Total++;p.Grams+=g;p.Record[i]=g;p.Morph[i]=1;p.Bag.Add(new Catch{Id=i,Grams=g,Value=Sea.Sell(i,g,0),Locked=false});}
  // Sample gear belongs only to this temporary player.
  int[] ranks={2,5,3,4,7,6,4,3};
  for(int k=0;k<ranks.Length;k++)p.Items.Add(new Item{
   Series=k==6?4:ranks[k]>=6?2:0,Rank=ranks[k],Style=k%4,Part=k==6?2:k%5,Protected=k==5
  });
  p.Equip(4);
  homeArea=p.Area;room=new Room{Host=true,Me=0};room.Receive=Packet;room.Failed=delegate{};
  seats.Add(0);seats.Add(1);labels[0]=p.Nickname;labels[1]="阿橘";
  Packet("MSG|1|CARD|ORANGE0001|45318|TIDE-112");
  Packet("MSG|1|RACK|7,728,2;5,913,0;4,422,0;1,589,0;3,1253,0;0,150,0");
  Packet("MSG|1|WEEK|"+Player.WeekKey()+"|0|0");botCount=0;nextBot=elapsed+3;botPull=false;networkClock.Start();ResetWait(3);ReleaseDisplays();Go(7);Render();Note("练习存档 · 3 万金、12 尾鱼、8 件藏品，退出后恢复进度。");
 }
 void Bot(){
  if(!practice||open||hidden||elapsed<nextBot)return;
  if(!botPull){Packet("MSG|1|BITE");nextBot=elapsed+2.7;}
  else{int k=Sea.Pool[p.Area][botCount++%16];int weight=(int)(1000*Sea.Fish[k].Ref);
   Packet("MSG|1|GET|"+k+"|"+weight);contacts[1].Five+=weight;if(k==Player.ChallengeFish())contacts[1].Best=Math.Max(contacts[1].Best,weight);totals[1]+=weight;contacts[1].Weight+=weight;
   racks[1].Insert(0,new Catch{Id=k,Grams=weight});if(racks[1].Count>75)racks[1].RemoveAt(75);
   nextBot=elapsed+11;}
  botPull=!botPull;
 }
 void RestoreReal(){
  if(!practice)return;
  practice=false;p=original;original=null;saves=savedGame;savedGame=null;
  if(tray!=null&&!closed)RestoreHideKey();
  ReleaseDisplays();Reposition();ResetWait(5);Render();
 }
 void LocalNet(string s){
  if(s.StartsWith("GET|"))totals[0]+=int.Parse(s.Split('|')[2]);
  if(s.StartsWith("NAME|")){labels[0]=p.Nickname;return;}
  if(s.StartsWith("CHAT|"))Packet("MSG|0|"+s);
 }
 void CleanDock(){modernRoom=false;foreach(var set in landedHere)set.Clear();
  Array.Clear(contacts,0,4);Array.Clear(rackPage,0,4);foreach(var v in racks)v.Clear();rack.Hide();ClearDeal();RestoreReal();
 }
 int[] Others(){return seats.Where(i=>room!=null&&i!=room.Me).OrderBy(i=>i).ToArray();}
 readonly Dictionary<Rectangle,Tuple<int,Catch>> fishHits=new Dictionary<Rectangle,Tuple<int,Catch>>();
 // Pages are zero-based internally. Opening a shelf always starts at the best catches.
 const int ShelfPageSize=10;
 readonly int[] rackPage=new int[4];
 readonly Dictionary<Rectangle,Tuple<int,int>> pageHits=new Dictionary<Rectangle,Tuple<int,int>>();
 int PageCount(int id){return (racks[id].Count+ShelfPageSize-1)/ShelfPageSize;}
 int CurrentPage(int id){return Math.Min(PageCount(id),rackPage[id]+1);}
 int PageLength(int id){return Clamp(racks[id].Count-rackPage[id]*ShelfPageSize,0,ShelfPageSize);}
 void FlipShelf(int id,int step){
  rackPage[id]=Clamp(rackPage[id]+step,0,Math.Max(0,PageCount(id)-1));
 }
 Catch[] PageFish(int id){
  return racks[id].OrderByDescending(c=>Sea.Fish[c.Id].Rank)
   .ThenByDescending(c=>c.Form).ThenByDescending(c=>c.Grams)
   .Skip(rackPage[id]*ShelfPageSize).Take(ShelfPageSize).ToArray();
 }
 void HookRack(){
  rack.Cursor=Cursors.Hand;rack.MouseDown+=delegate(object sender,MouseEventArgs e){
   if(room==null||hidden||open)return;
   if(e.Button==MouseButtons.Right){
    if(expanded>=0){expanded=-1;SocialTick(null,null);}else{p.HideRack=true;rack.Hide();Save();}return;
   }
   if(e.Button!=MouseButtons.Left)return;
   if(e.Y<SummaryHeight){int[] seatsNow=Others();int col=e.X/SeatWidth;
    if(col>=0&&col<seatsNow.Length)ToggleShelf(seatsNow[col]);return;}
   foreach(var hit in pageHits)if(hit.Key.Contains(e.Location)){
    FlipShelf(hit.Value.Item1,hit.Value.Item2);
    SocialTick(null,null);return;
   }
   foreach(var pair in fishHits)if(pair.Key.Contains(e.Location)){var info=pair.Value;
    Catch f=info.Item2;ShowMsg(DisplayName(info.Item1)+"  ·  "+Sea.Areas[Sea.Fish[f.Id].Area],new Catch{Id=f.Id,Form=f.Form,Grams=f.Grams,Value=Sea.Sell(f.Id,f.Grams,f.Form)},4);return;}
  };}
 Bitmap ShelfBitmap(int[] ids,int h){
  fishHits.Clear();pageHits.Clear();
  var b=new Bitmap(ids.Length*SeatWidth,h,PixelFormat.Format32bppPArgb);
  using(var g=Graphics.FromImage(b)){Art.Quality(g);
   for(int n=0;n<ids.Length;n++){int k=ids[n],x=n*SeatWidth+2,pages=PageCount(k),page=CurrentPage(k);
    DrawSummary(g,k,x);
    if(expanded!=k||pages==0)continue;
    var list=PageFish(k);
    for(int f=0;f<list.Length;f++){
     int u=x+f%5*24,v=SummaryHeight+f/5*23;var q=list[f];
     Art.R(g,Paper,u,v,22,21,6);Art.Fit(g,Art.ImageOf(q),u+1,v,20,19);
     Art.Line(g,colors[Sea.Fish[q.Id].Rank],2,u+6,v+19,u+16,v+19);
     if(q==racks[k][0]){Art.R(g,Ink,u+14,v,8,8,4);Art.R(g,0xffbc43,u+15,v+1,6,6,3);}
     fishHits[new Rectangle(u,v,22,21)]=Tuple.Create(k,q);
    }
    if(pages==1)continue;
    int y=SummaryHeight+(list.Length>5?47:24);
    Art.R(g,Ink,x,y,120,19,8);
    Art.T(g,"品质 ↓   "+page+" / "+pages,x+20,y,80,19,10,Gold,true,1);
    if(page>1){Art.T(g,"‹",x,y-1,24,19,15,Paper,true,1);pageHits[new Rectangle(x,y,37,19)]=Tuple.Create(k,-1);}
    if(page<pages){Art.T(g,"›",x+96,y-1,24,19,15,Paper,true,1);pageHits[new Rectangle(x+83,y,37,19)]=Tuple.Create(k,1);}
   }
  }
  return b;
 }
 void PutRack(int[] ids,int x,int y,Rectangle w){
  int h=ShelfHeight(ids);
  if(open||hidden||h==0){rack.Hide();return;}
  using(var b=ShelfBitmap(ids,h))rack.Put(b,new Point(x,Clamp(y,w.Top,w.Bottom-h)));
 }
 int[] targets=new int[0];
 void ShowRecipients(){
  if(room==null||joining||hidden||held==null||!started)return;
  int[] ids=targets=Others().Where(k=>contacts[k]!=null).ToArray();if(ids.Length==0)return;
  Rectangle w=Work;int h=113;
  int y=journalRect.Bottom+h<=w.Bottom?journalRect.Bottom+2:journalRect.Top-h-2;
  int x=journalRect.Left;if(y<w.Top){y=journalRect.Top;x=journalRect.Left>=w.Left+124*ids.Length?journalRect.Left-124*ids.Length:journalRect.Right;}
  using(var b=new Bitmap(124*ids.Length,h)){using(var g=Graphics.FromImage(b)){Art.Quality(g);
   for(int n=0;n<ids.Length;n++){int i=ids[n];Art.R(g,Mint,n*124,0,122,h,12);
    var a=g.Save();g.TranslateTransform(n*124,0);g.ScaleTransform(.52f,.52f);var q=remoteStyle[i];q.NoCat=false;q.Dress(contacts[i].Outfit);
    Art.Rig(g,q,false,elapsed,0,false);Art.Rig(g,q,false,elapsed,0,true);g.Restore(a);
    Art.T(g,"送给 "+DisplayName(i),n*124,85,122,23,12,Teal,true,1);}}
   friends.Put(b,new Point(Clamp(x,w.Left,w.Right-b.Width),Clamp(y,w.Top,w.Bottom-h)));}}
 int GiftAt(Point point){if(room==null||!started||!friends.Visible||!friends.Actual.Contains(point))return -1;int n=(point.X-friends.Actual.Left)/124;return n<targets.Length?targets[n]:-1;}
}
}
