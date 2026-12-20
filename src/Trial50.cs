using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
namespace Tide {
partial class App {
 // A reversible preview of the new mechanics. Practice does not use the real saves.
 void TrialShelf(){
  if(!practice)return;
  foreach(var f in p.Bag)f.Fresh=true;
  p.Bag[2].Locked=true;
  int[] codes={0,2400,3560,4770,6170,6800,6990,7470};
  foreach(int code in codes)p.Salvage(code);
  p.Bag[10].Form=4; p.Morph[10]|=16;p.Bag[10].Value=Sea.Sell(10,p.Bag[10].Grams,4);
  foreach(var c in p.Bag.Where(c=>!c.Odd))p.RecordWeek(c);
  deskPage=1;ResetWait(5);CloseMenu();
  ShowMsg("练习港 · 左上角右键管理渔获",null,3);
 }
 static void ExportWeb(string root){
  using(var all=new Bitmap(1920,1584)){
   using(var g=Graphics.FromImage(all))for(int i=0;i<24;i++)g.DrawImageUnscaled(Art.Fish[i+12],i%4*480,i/4*264);
   all.Save(Path.Combine(root,"fish50.png"),System.Drawing.Imaging.ImageFormat.Png);
  }
  using(var all=new Bitmap(500,1440)){
   using(var g=Graphics.FromImage(all))for(int i=0;i<6;i++)g.DrawImageUnscaled(Art.Lands[i+3],0,i*240);
   all.Save(Path.Combine(root,"water50.png"),System.Drawing.Imaging.ImageFormat.Png);
  }
  using(var all=new Bitmap(640,432)){
   using(var g=Graphics.FromImage(all))for(int i=0;i<11;i++)g.DrawImageUnscaled(Art.OddPic[i+1],i%4*160,i/4*144);
   all.Save(Path.Combine(root,"relic50.png"),System.Drawing.Imaging.ImageFormat.Png);
  }
 }
 void Check50(string root){
  ExportWeb(root);
  if(open)CloseMenu();timer.Stop();StopOutside();hidden=open=closed=false;receipt50=null;
  var save50=new Saves(Path.Combine(root,"v50"));saves=save50;saveError=false;
  var old=new Player{Total=3,Coins=123,Area=1,Tag="TIDE000001"};
  old.Count[4]=3;old.Study[3]=3;old.Morph[4]=5;old.Record[4]=880;
  Array.Resize(ref old.Count,12);Array.Resize(ref old.Study,12);Array.Resize(ref old.Record,12);Array.Resize(ref old.Morph,12);
  using(var f=File.Create(save50.FileName))new System.Xml.Serialization.XmlSerializer(typeof(Player)).Serialize(f,old);
  p=save50.Read();
  Assert(p.Count.Length==2400&&p.Count[4]==3&&p.Record[4]==880&&p.Study[3]==3&&p.Morph[4]==5&&p.Coins==123&&!p.Bag.Any(),"12 to 2400 migration retains catches, records, morph, wallet and tracker");
  Assert(Sea.Areas.Length==30&&Art.Fish.Length==2400&&Art.Fish.Take(36).All(b=>b!=null)&&Art.OddPic.Skip(1).All(b=>b!=null),"complete species and curio artwork");
  var freq=Enumerable.Range(0,10000).GroupBy(Finds.Roll).ToDictionary(g=>g.Key,g=>g.Count());
  Assert(freq[0]==2500&&freq.Count==12&&freq.Skip(0).All(k=>k.Key==0||k.Value==Finds.All[k.Key].Odds),"10k salvage distribution, stamp 25 percent, crown 1 in 10k");
  for(int i=0;i<Sea.Fish.Length;i++){
   p.Area=Sea.Fish[i].Area;p.Gear=new[]{12,12,12,12,12};p.Target=i;p.Bait=Sea.Favorite(i);p.Study[i]=p.TrackGoal(i)-1;
   Assert(p.Pick(new Random(i))==i&&p.Tracking()&&Art.ImageOf(new Catch{Id=i,Form=4}).Width>100,"tracking and form "+i);
  }
  p=new Player{Nickname="小池",Coins=360,Zoom=100};
  string report;var first=p.Reel(new Random(1),out report);
  int coins=p.Coins;long grams=p.Grams;
  for(int i=1;i<Finds.All.Length;i++)p.Salvage(Finds.All.Skip(1).Take(i-1).Sum(z=>z.Odds));
  Assert(p.Bag.Count==12&&p.PairFound&&p.FindCount.Sum()==11&&p.Grams==grams&&p.Total==1&&p.Coins==coins&&p.Day.Landed==1,"physical finds do not count as fish, coins, XP or kilograms");
  Assert(p.Salvage(9999)==null&&p.Badges[0]==1&&p.Bag.Count==12,"drift stamp not resold");
  var receiptProbe=p.Snapshot();receiptProbe.FindCount[1]=30;receiptProbe.WeekTop[0]=77;Assert(p.FindCount[1]==1&&p.WeekTop[0]!=77,"new settings detached for background save");
  Assert(!Room.Valid("GET|2400|5")&&!Room.Valid("GET|35|1240|5")&&!Room.Valid("RACK|2400,123,0")&&Room.Valid("RACK|35,10000,4"),"network atlas bounds");
  var keep=p.Bag[1];keep.Locked=true;
  p.Bag.Add(new Catch{Id=5,Value=25,Grams=700,Displayed=true,DeskX=Work.Right-110,DeskY=Work.Top+105});
  p.Bag.Add(new Catch{Id=1,Grams=100,From="纪念",Locked=true});
  p.Bag.Add(new Catch{Id=3,Value=128,Grams=462});
  Save();Assert(!saveError&&save50.Read().Bag.Count(c=>c.Fresh)==12,"12 on desk after reload, free display separate");
  IntPtr focus=GetForegroundWindow();RefreshShelf(true);
  Assert(shelf50.Visible&&deskPage==1&&fresh[0]==first&&AtShelf(new Point(2,29))==fresh[10],"newest page with acquisition order");
  WheelShelf(60);Assert(deskPage==1,"wheel fractional accumulation");WheelShelf(60);Assert(deskPage==0&&fresh.Length==12&&AtShelf(new Point(179,68))==fresh[9],"five across, two rows and page turn");
  using(var b=ShelfImage()){b.Save(Path.Combine(root,"shelf50.png"));Assert(b.GetPixel(41,39).A==0&&b.GetPixel(45,45).A>0,"alpha gaps");}
  var point=shelf50.Actual.Location;
  Assert(WindowFromPoint(new Point(point.X+16,point.Y+45))==shelf50.Handle&&WindowFromPoint(new Point(point.X+41,point.Y+45))!=shelf50.Handle,"native icon hits pass through between tiles");
  var watch=fresh[6];TipAt(watch);using(var b=TipImage(watch))b.Save(Path.Combine(root,"tip50.png"));
  Assert(tip50.Visible&&focus==GetForegroundWindow(),"hover and shelf leave focus unchanged");
  SendMessage(shelf50.Handle,0x204,(IntPtr)2,(IntPtr)((82<<16)|59));
  Assert(actions50.Visible&&!tip50.Visible&&rows.Count==6&&GetForegroundWindow()==focus,"real right click opens nonactivating menu");
  using(var b=ActionsImage())b.Save(Path.Combine(root,"right50.png"));
  DismissAt(new Point(Work.Right-3,Work.Bottom-3));Assert(!actions50.Visible&&!observingMouse,"click elsewhere dismisses menu and removes observer");
  OpenActions(first,point);var sell=rows[3].Value;DismissActions();sell();
  Assert(rows.Count==3&&actions50.Visible&&p.Coins==coins,"rare and special catches stop instant sale");
  var plain=rows[0].Value;DismissActions();plain();
  Assert(p.Bag.Count==7&&fresh.Length==4&&p.Bag.Contains(keep)&&p.Bag.Any(c=>c.Displayed)&&p.Bag.Any(c=>c.From=="纪念")&&p.Bag.Any(c=>c.Id==3)&&CanUndo50(),"one click sale across pages spares locked, displayed, stored, rare and gift");
  Assert(save50.Read().Day.Sold==8&&p.Day.Revenue==p.Coins-coins&&p.FindCount.Sum()==11,"receipt saved, discoveries survive");
  UndoFish();UndoFish();Assert(p.Coins==coins&&p.Bag.Count==15&&save50.Read().Day.Revenue==0&&p.Day.Sold==0,"undo persists, no double credit");
  SellSet(new[]{first},true);p.Coins--;Assert(!CanUndo50(),"spending ends undo");ExpireUndo();
  Stow(fresh);Save();Assert(!shelf50.Visible&&p.Bag.Count==14&&p.Bag.Count(f=>f.Displayed)==1&&!save50.Read().Bag.Any(f=>f.Fresh),"stow all hides without selling or removing hand display");
  p.StowNew=true;var scrap=p.Salvage(250);Assert(!scrap.Fresh,"basket only option");
  p.StowNew=false;scrap.Fresh=true;RefreshShelf();OpenActions(scrap,point);Toggle();
  Assert(hidden&&!actions50.Visible&&!shelf50.Visible&&!tip50.Visible,"F8 also hides shelf, actions and card");Toggle();timer.Stop();
  Assert(shelf50.Visible,"F8 restores shelf");
  p.DeskFolded=true;DrawShelf();Assert(AtShelf(new Point(1,41))==null,"folded shelf has no active icons");
  SendMessage(shelf50.Handle,0x201,(IntPtr)1,(IntPtr)((11<<16)|54));SendMessage(shelf50.Handle,0x202,IntPtr.Zero,(IntPtr)((11<<16)|54));Assert(!p.DeskFolded,"header actually toggles fold");
  var body=shelf50.Actual;
  Assert(FitShelf(new Point(body.Left,body.Top))==body.Location,"screen-clamped position");
  var pos50=new Point(body.Left+60,body.Top+85);
  SendMessage(shelf50.Handle,0x201,(IntPtr)1,(IntPtr)((10<<16)|10));shelf50.SlideTo(pos50);
  SendMessage(shelf50.Handle,0x202,IntPtr.Zero,(IntPtr)((10<<16)|10));
  Save();Assert(p.DeskLeft==pos50.X&&save50.Read().DeskTop==pos50.Y,"shelf handle saves moved coordinates");
  ResetShelf();
  p.DoNotDisturb=true;TipAt(scrap);Assert(!tip50.Visible,"DND no hover popup");p.DoNotDisturb=false;
  p.Count[0]=1;p.Count[1]=p.Count[2]=p.Count[3]=1;p.Total=4;
  Assert(p.ClaimArea(0)&&!p.ClaimArea(0)&&p.Badges[0]==3,"area completion paid once");
  var today=DateTime.Today;p.Day=null;for(int i=8;i>=0;i--){var sample=p.Daily(today.AddDays(-i));sample.Landed=9-i;sample.Grams=120*(9-i)*(9-i);sample.Assists=i%3;sample.NewSpecies=i%2;sample.Revenue=40*(9-i);}
  Assert(p.History.Count==6&&p.Snapshot().History[0]!=p.History[0],"real seven calendar days and deep copy");
  p.Week=null;foreach(int g in new[]{1,10,8,11,5,49,7})p.RecordWeek(new Catch{Id=Player.ChallengeFish(),Grams=g});
  p.RecordWeek(new Catch{Id=1,From="猫咪托管",Grams=2000});p.RecordWeek(scrap);
  Assert(p.BestWeek==49&&p.FiveWeek==85&&!Room.Valid("WEEK|not-a-date|3|3")&&!Room.Valid("WEEK|"+Player.WeekKey()+"|5|4")&&Room.Valid(p.WeekLine()),"week top five and target ignore helper and salvage, validate frames");
  p.Week="2000-01-03";Assert(p.BestWeek==0&&p.FiveWeek==0,"weekly rollover");
  p.RecordWeek(new Catch{Id=Player.ChallengeFish(),Grams=700});Assert(p.FiveWeek==700,"first catch clears stale week");
  p.Area=4;p.Count[16]=1;p.Total++;OpenMenu(0);Shot31(root,"home50");
  Press(new Point(463,129));Assert(tab==18&&waterPage==1,"open current region in gallery");Shot31(root,"map50");
  JournalWheel(-120);Shot31(root,"map51");Assert(waterPage==2,"scroll waters");
  Press(new Point(421,330));Assert(tab==18&&p.Area==4,"locked water cannot be entered");
  p.Total+=150;p.Count[0]+=150;Press(new Point(421,330));Assert(tab==0&&p.Area==8,"unlock and travel to abyss");
  for(int i=12;i<36;i++){if(p.Count[i]==0){p.Count[i]++;p.Total++;}p.Record[i]=123;p.Morph[i]=17;}
  Go(1);DrawMenu();Shot31(root,"atlas50");Press(new Point(264,130));Assert(atlasFilter==1&&p.Count[selected]==0,"discoveries filter selects a missing fish");
  Press(new Point(501,130));Assert(tab==19,"access curio guide");Shot31(root,"curios50");JournalWheel(-120);Shot31(root,"curios51");
  Press(new Point(467,389));Assert(tab==2&&bagGroup==2&&Filtered().All(c=>c.Odd),"direct access to curios in basket");Shot31(root,"bag50");
  Press(new Point(59,128));Assert(bagGroup==3&&Filtered().Count()==1,"duplicate filter leaves one per variant");Go(20);DrawMenu();Shot31(root,"week50");
  Go(7);Practice();DrawMenu();Assert(practice,"practice available");Travel(8);Assert(p.Area==8,"all waters in practice");
  MatchPeer(0,35);MatchPeer(1,35);Assert(p.StampCount()==1&&p.LastShared==35,"co-catch stamp");
  Packet("MSG|1|WEEK|"+Player.WeekKey()+"|350|23000");
  Assert(contacts[1].Five==23000,"same-room week data");Go(21);DrawMenu();Shot31(root,"rivals50");
  Press(new Point(301,124));Assert(p.PrivateRack,"personal rack sharing toggle");
  TrialShelf();timer.Stop();Assert(fresh.Length==20&&deskPage==1&&p.PairFound,"playable 20-item practice desk");
  LeaveRoom();timer.Stop();CloseMenu();HideDisplays();ReleaseDisplays();FlushPending();
  Assert(save50.Read().Area==8&&save50.Read().Found==28&&!p.PrivateRack&&p.StampCount()==0&&!saveError,"practice isolated from persistent save");
  saves=null;
  ExerciseSeason();
 }
 void ExerciseSeason(){
  var r=new Random(5234);var sim=new Player{Coins=30000,Gear=new[]{8,8,8,6,6}};
  long book=sim.Coins;int sales=0;string label;
  for(int i=0;i<24000;i++){
   sim.Area=i%Sea.Areas.Length;sim.Bait=r.Next(4);if(sim.Coins<Sea.BaitCost[sim.Bait])sim.Bait=0;
   book-=Sea.BaitCost[sim.Bait];
   if(i%14==0)sim.Salvage(r.Next(10000));else sim.Reel(r,out label);
   if(i%20==19){book+=sim.Bag.Sum(c=>(long)c.Value);sales+=sim.Bag.Count;sim.Sale();}
  }
  Assert(sim.Valid()&&sim.Found>1000&&Sea.Pool.All(ids=>ids.Any(id=>sim.Count[id]>0))&&sim.Coins==book&&sim.Sales==sales&&sim.Bag.Count==0&&sim.Salvaged+sim.Total+sim.Lost==24000,"24,000 accelerated pulls reconcile inventory, loss, all regions, bait, sales and coins");
  var testSale=new Player{Coins=60,Area=1};
  var t=testSale.Salvage(0);t.Fresh=true;p=testSale;
  SellSet(new[]{t},true);var later=p.Salvage(4777);UndoFish();
  Assert(p.Bag.Count==2&&p.Bag[0]==t&&p.Bag[1]==later&&p.Coins==60,"undo merges later unsold catches in acquisition order");
  var fake=new Catch{Id=0,Value=4,Grams=22,Fresh=true};p.Bag.Add(fake);SellSet(new[]{t},true);p.Bag.Remove(fake);
  UndoFish();Assert(!p.Bag.Contains(fake)&&!p.Bag.Contains(t)&&p.Coins==65,"undo cannot revive a transferred item");
  HideShelf();toast.Hide();
 }
}
}
