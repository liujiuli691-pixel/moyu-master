using System;
using System.Linq;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
namespace Tide {
partial class App {
 void CheckOffice(string root){
  if(open)CloseMenu();timer.Stop();StopOutside();hidden=closed=open=down=bite=false;
  notice=lift=emoteUntil=0;RestEyes();ClearPetMotion();ClearTips();ignored=0;chatOff=false;toast.Hide();
  var test=new Saves(Path.Combine(root,"office"));saves=test;p=test.Read();p.Zoom=100;
  var screen=Screen.PrimaryScreen.WorkingArea;Place(new Point(screen.Right-440,screen.Bottom-245),screen);
  Assert(!p.Precise&&!p.EdgeChat&&!p.IntroShown,"new profile uses familiar sector with bottom hotspot off");
  p.Coins=177;p.Bait=1;p.Target=3;p.Study[3]=4;ResetWait(5);
  Assert(remain==5&&p.HookSeconds==35,"first bite at 5s with 35s window");
  BeginBite();Assert(p.IntroShown&&toast.Visible&&pendingWrite,"single initial hint queued");
  FlushPending();Assert(test.Read().IntroShown,"first hint survives restart");
  toast.Hide();notice=0;TimeoutReel();
  Assert(!bite&&remain>=60&&remain<180&&p.Coins==177&&p.Study[3]==4,"first miss returns to normal pace without charge");
  BeginBite();Assert(!toast.Visible&&notice==0,"no repeat hint");TimeoutReel();BeginBite();
  Assert(Subtle&&Pose()!=2&&notice==0&&p.Coins==177&&p.Study[3]==4,"two misses leave light ripple only");
  Reel();timer.Stop();Assert(p.Total==1&&p.Count[0]==1&&ignored==0&&p.Coins==174,"manual reel restores normal alerts and retains first fish guarantee");
  lift=notice=emoteUntil=0;toast.Hide();ClearPetMotion();
  var legacy=new Saves(Path.Combine(root,"legacy37"));legacy.Write(p);
  string body=File.ReadAllText(legacy.FileName);
  foreach(var field in new[]{"Precise","EdgeChat","IntroShown"})body=System.Text.RegularExpressions.Regex.Replace(body,"<"+field+">.*?</"+field+">","");
  File.WriteAllText(legacy.FileName,body);var old=legacy.Read();
  Assert(!old.Precise&&!old.EdgeChat&&old.Total==1&&old.Coins==174,"legacy profile keeps broad hook and original progress");
  p.Bag.Clear();p.Count[0]=10;p.Total=10;p.Area=2;p.Target=10;p.Study[10]=Sea.Pity[6];p.Bait=0;p.Coins=165;
  Assert(!p.Tracking()&&!p.CanLand(10)&&p.Limit==2,"bluefin out of starter limit");
  var rand=new Random(382);string note;bool allowed=true;
  for(int i=0;i<2000;i++)if(p.Pick(rand)==10)allowed=false;
  p.Reel(rand,out note);Assert(allowed&&p.Target==10&&p.Study[10]==Sea.Pity[6],"blocked target excluded and pity preserved");
  var parts=p.NextParts();
  Assert(parts.SequenceEqual(new[]{0,2})&&parts.Sum(n=>p.Cost(n))==165&&p.Preview(0).Limit==2&&p.Preview(parts).Limit==5,"preview exact cheapest 2 to 5 kg");
  Assert(p.Gear[0]==1&&p.Gear[2]==1&&p.Coins==165,"preview has no side effects");
  p.Coins=164;Assert(!p.UpgradeSet(parts)&&p.Coins==164&&p.Limit==2&&p.Gear[0]==1,"insufficient funds never partially upgrade");p.Coins=165;
  OpenMenu(1);Shot31(root,"blocked");Press(new Point(452,382));
  Assert(tab==3&&p.Target==10,"book opens gear plan without losing target");
  Shot31(root,"starter");Press(new Point(370,382));
  Assert(p.Coins==165&&p.Limit==2&&confirm.Length>0,"first tap only quotes price");
  Press(new Point(370,382));
  Assert(p.Limit==5&&p.Coins==0&&p.Tracking()&&p.Pick(rand)==10,"second tap upgrades and resumes target");
  Assert(test.Read().Limit==5&&test.Read().Coins==0&&!p.UpgradeSet(parts),"transaction on disk and stale offer refused");
  Assert(p.NextParts().SequenceEqual(new[]{0,2})&&p.Preview(1).Penalty<p.Penalty,"reel reduces mismatched gear penalty");
  bool combos=true;
  for(int a=1;a<=12;a++)for(int b=1;b<=12;b++)for(int c=1;c<=12;c++){
   var sample=new Player{Gear=new[]{a,b,c,1,1},Coins=1000000};int prior=sample.Power;
   int[] best=sample.NextParts();
   if(prior==12){if(best.Length!=0)combos=false;continue;}
   int gold=best.Sum(n=>sample.Cost(n));
   int cheapest=int.MaxValue;
   for(int m=1;m<=7;m++){
    int[] choice=Enumerable.Range(0,3).Where(n=>(m&(1<<n))!=0).ToArray();
    if(sample.Preview(choice).Power==prior+1)cheapest=Math.Min(cheapest,choice.Sum(n=>sample.Cost(n)));
   }
   if(cheapest!=gold||!sample.UpgradeSet(best)||sample.Power!=prior+1||sample.Coins!=1000000-gold)combos=false;
  }
  Assert(combos,"all 1728 rod reel line levels choose cheapest next capacity with exact charge");
  p.Area=0;Assert(!p.Tracking()&&p.Target==10,"other area suspends targeting");
  p.Area=2;Go(6);DrawMenu();Press(new Point(507,174));
  Assert(tab==17&&ActiveSection()==6,"office accessible under preferences");Shot31(root,"wide");
  Press(new Point(235,227));Shot31(root,"precise");
  Press(new Point(85,283));Press(new Point(85,283));
  Assert(p.Precise&&!p.EdgeChat&&pendingWrite,"office settings coalesce");
  CloseMenu();FinishWrite();timer.Stop();
  Assert(test.Read().Precise&&!test.Read().EdgeChat&&!pendingWrite,"close journal flushes final settings");
  saves=null;
  using(var baseLayer=new Layer(false))using(var board=new Bitmap(378,270)){
   using(Graphics g=Graphics.FromImage(board))g.Clear(Color.Silver);
   rig.Hide();fx.Hide();baseLayer.Put(board,origin);
   bool clear=true,markers=true;int samples=0;IntPtr focus=GetForegroundWindow();
   foreach(int scale in new[]{20,78,100,145,150})foreach(bool mirror in new[]{true,false})foreach(bool hooked in new[]{false,true}){
    p.Zoom=scale;p.Left=mirror;bite=hooked;Render();
    for(int j=0;j<10;j++){
     int px=58+j*3,py=109+j%2*6;
     if(WindowFromPoint(new Point(origin.X+(int)((mirror?222-px:px)*Scale),origin.Y+(int)(py*Scale)))!=baseLayer.Handle)clear=false;
     samples++;
    }
    if(WindowFromPoint(new Point(origin.X+(int)((mirror?183:39)*Scale),origin.Y+(int)(142*Scale)))!=rig.Handle)markers=false;
   }
   Assert(clear&&samples==200,"200 real layered-window office background hit tests");
   Assert(markers,"float interactive at 20 through 150 percent, both directions, both phases");
   p.Left=false;p.Zoom=100;bite=true;Render();Point handle=new Point(origin.X+133,origin.Y+140);
   Assert(WindowFromPoint(handle)==rig.Handle&&GetForegroundWindow()==focus,"rod stays interactive without activation");
   p.Precise=false;bite=false;Render();
   Point center=new Point(origin.X+78,origin.Y+110);
   Assert(WindowFromPoint(center)==baseLayer.Handle,"default sector leaves work window accessible while waiting");
   BeginBite();Render();Assert(WindowFromPoint(center)==rig.Handle,"default sector expands at bite");
   TimeoutReel();Render();Assert(WindowFromPoint(center)==baseLayer.Handle,"default sector returns to background on timeout");
  }
  Practice(true);open=false;menu.Hide();timer.Stop();networkClock.Stop();
  p.Help=true;p.Bag[0].Displayed=true;p.Bag[0].DeskX=origin.X-220;p.Bag[0].DeskY=origin.Y;SyncDisplays();
  bite=true;remain=7.25;int food=p.Food;SocialTick(null,null);
  Assert(friends.Visible&&rack.Visible&&displays.Values.Any(w=>w.Visible),"room and desktop display setup");
  using(var strip=new ContextMenuStrip()){
   strip.Items.Add("隐藏 / 恢复");AddOfficeTray(strip);
   Assert(strip.Items.Count==3&&strip.Items[1].Text=="会议暂停"&&((ToolStripMenuItem)strip.Items[1]).DropDownItems.Count==3,"tray adds meeting choices only");
  }
  Packet("MSG|1|CHAT|开会了");StartMeeting(30);
  Assert(hidden&&meeting&&!timer.Enabled&&!rig.Visible&&!fx.Visible&&!toast.Visible&&!chatHint.Visible&&!menu.Visible&&
   !friends.Visible&&!rack.Visible&&!updateTip.Visible&&!bubble.Visible&&displays.Values.All(w=>!w.Visible),"meeting hides all layers");
  int lines=history.Count;Packet("MSG|1|CHAT|会后再见");Tick(null,null);SocialTick(null,null);
  OfficeTick(returnAt.AddSeconds(-1));
  Assert(hidden&&remain==7.25&&p.Food==food&&history.Count==lines+1,"pause saves time, food and chat history");
  OfficeTick(returnAt);timer.Stop();SocialTick(null,null);
  Assert(!hidden&&!meeting&&rig.Visible&&remain==7.25&&p.Food==food&&(speech[1]==null||!speech[1].Window.Visible),"deadline resumes bite, no replay");
  StartMeeting(60);Assert(returnAt>DateTime.UtcNow.AddMinutes(59),"hour meeting scheduled");Toggle();timer.Stop();
  StartMeeting(0);OfficeTick(DateTime.UtcNow.AddDays(3));Assert(meeting&&hidden,"manual meeting stays paused");Toggle();timer.Stop();
  LeaveRoom();timer.Stop();ReleaseDisplays();
  CheckWrites(root);
 }
 void CheckWrites(string root){
  saves=new Saves(Path.Combine(root,"large"));p=new Player{Coins=1200,Precise=true};
  for(int j=0;j<10000;j++)p.Bag.Add(new Catch{Id=j%12,Value=17,Grams=88});
  p.Items.Add(new Item{Rank=3});p.Daily().Biggest=p.Bag[0].Copy();p.Buddies.Add(new Buddy{Tag="0000000001",Name="甲"});
  var detached=p.Snapshot();p.Bag[0].Locked=true;p.Gear[0]=3;p.Items[0].Protected=true;p.Buddies[0].Name="乙";p.Day.Biggest.Grams=90;
  Assert(!detached.Bag[0].Locked&&!detached.Items[0].Protected&&detached.Gear[0]==1&&detached.Buddies[0].Name=="甲"&&detached.Day.Biggest.Grams==88,"snapshot isolates mutable game data");
  Save();long before=startedWrite;var stamp=File.GetLastWriteTimeUtc(saves.FileName);
  var t=Stopwatch.StartNew();
  for(int i=0;i<100;i++){Act(delegate{Go(2);});Act(delegate{bpage++;});Act(delegate{Go(1);});}
  t.Stop();
  Assert(!pendingWrite&&startedWrite==before&&File.GetLastWriteTimeUtc(saves.FileName)==stamp,"300 journal actions 10k inventory zero writes in "+t.ElapsedMilliseconds+" ms excluding drawing");
  OpenMenu(2);
  long[] latency=new long[24];
  for(int i=0;i<latency.Length;i++){
   t.Restart();
   if(i%2==0)Press(new Point(151,390));else JournalWheel(-120);
   t.Stop();latency[i]=t.ElapsedMilliseconds;
  }
  Array.Sort(latency);
  Assert(bpage==24&&startedWrite==before&&!pendingWrite,"24 rendered button and wheel turns, zero writes, 10k fish p95 "+latency[22]+" ms");
  CloseMenu();timer.Stop();
  for(int i=0;i<20;i++)Act(delegate{p.EdgeChat=!p.EdgeChat;});
  Act(delegate{p.Mode=2;});Assert(startedWrite==before&&pendingWrite,"21 preference actions deferred");
  RequestWrite(true);Act(delegate{p.Sale(p.Bag[1]);});FlushPending();
  var saved=saves.Read();
  Assert(!saveError&&startedWrite==before+2&&finishedWrite==startedWrite&&saved.Mode==2&&saved.Bag.Count==9999&&saved.Coins==1217,"ordered writes prevent stale preference snapshot overwriting sale");
  saves=null;
 }
}
}
