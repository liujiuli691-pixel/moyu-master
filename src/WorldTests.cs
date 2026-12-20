using System;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;
namespace Tide {
partial class App {
 void CheckWorld(string root){
  var p60=new Player{Nickname="海盐",Coins=20000,Notes=288,Gear=new[]{12,12,12,12,12}};
  p=p60;open=false;hidden=false;closed=false;practice=false;receipt50=null;saveError=false;
  for(int a=1;a<=12;a++)for(int b=1;b<=12;b++)for(int t=1;t<=12;t++){
   var candidate=new Player{Gear=new[]{a,b,t,1,1}};
   if(candidate.Power!=Math.Min(a,new[]{a,b,t}.OrderBy(v=>v).Skip(1).First()))throw new Exception("power regression");
  }
  Assert(true,"all 1728 rod, reel and line combinations retain capacity");
  Assert(Sea.Pool.SelectMany(group=>group).Distinct().Count()==2400&&Sea.Fish.Select(f=>f.Name).Distinct().Count()==2400,"world IDs and names unique");
  Assert(Sea.Fish.All(f=>f.High>f.Ref&&f.Ref>f.Low&&f.High<=50000&&f.Rate>0),"usable body weights");
  var r=new Random(762);
  for(int a=0;a<30;a++){
   int[] ids=Sea.Pool[a];
   Assert(ids.Length==80&&ids.All(id=>Sea.Fish[id].Area==a&&Sea.Fish[Sea.Root(id)].Area==a&&Sea.Favorite(id)<4)
    &&ids.Count(id=>Sea.Kind(id)==0)==16&&ids.Any(id=>new Player().CanLand(id)),"pool "+a+" has 16 roots, 64 ecotypes and a starter catch");
   p.Area=a;
   for(int pass=0;pass<120;pass++){int id=p.Pick(r);if(!ids.Contains(id))throw new Exception("wrong zone "+id);}
  }
  Assert(Sea.SeasonOn(new DateTime(2026,1,5))==Sea.SeasonOn(new DateTime(2026,2,2))&&Sea.SeasonOn(new DateTime(2026,1,5))!=Sea.SeasonOn(new DateTime(2026,1,12)),"weekly season rotation and return");
  p.Area=0;string msg;var c=p.Reel(r,out msg);
  int funds=p.Coins,notes=p.Notes;
  Assert(c.Id==0&&p.DateCaught[0]>0&&p.Notes==291&&!p.Research(1,4),"first research notes, record and discovery required");
  Assert(p.Research(0,4)&&p.Notes==51&&!p.Research(0,1),"reserve exactly one form");
  p.CancelResearch();p.CancelResearch();
  Assert(p.Notes==notes&&p.FormTarget<0,"research refund once");
  p.Research(0,4);p.Study[0]=10;
  var sv=new Saves(Path.Combine(root,"research"));sv.Write(p);p=sv.Read();c=p.Bag[0];
  var moon=p.Reel(r,out msg);
  Assert(moon!=null&&moon.Id==0&&moon.Form==4&&p.FormTarget<0&&!p.Research(0,4)&&p.Morph[0]>=16,"special form survives relaunch and unlocks once");
  p.Target=-1;p.Coins=funds;p.Notes=412;
  p.Bag.Add(new Catch{Id=0,Value=4,Grams=123,Locked=true});
  Assert(p.Candidate(0)==c,"order skips protected and special fish");
  OpenMenu(24);StopOutside();timer.Stop();Shot31(root,"market");
  Press(new Point(491,182));Assert(p.Coins==funds&&p.Orders==0,"order preview does not charge");
  Press(new Point(491,182));Assert(p.Done(0)&&p.Orders==1&&p.Coins==funds+c.Value+35&&!p.Bag.Contains(c),"market payout");
  SellSet(new[]{c},false,0);Assert(p.Orders==1,"no repeat order");
  UndoFish();Assert(!p.Done(0)&&p.Orders==0&&p.Coins==funds&&p.Bag.Contains(c),"order undo restores quota and specimen");
  Go(25);DrawMenu();Shot31(root,"bait");
  Press(new Point(183,228));Press(new Point(183,228));
  Assert(p.BaitSkill[0]==1&&p.Coins==funds-220&&p.Taste(0)>2,"permanent bait tuning from actual buttons");
  Go(0);DrawMenu();Press(new Point(495,287));Assert(tab==22,"home opens field journal");
  Shot31(root,"harbor");Press(new Point(135,175));Assert(tab==18,"harbor to waters");
  Press(new Point(548,388));Assert(waterPage==9,"map shortcut to last page");Shot31(root,"lastmap");
  Press(new Point(511,225));Assert(tab==28&&detailWater==29,"scene opens detailed seasons");Shot31(root,"scene");
  Press(new Point(467,330));Assert(tab==1&&book==29&&layer60==4,"detail opens correct ecology");
  JournalWheel(-360);Assert(Sea.Local[selected]==76,"wheel pages in biome");Shot31(root,"wild");
  Press(new Point(497,220));Press(new Point(447,312));Assert(p.Target==2399&&p.Area==0,"track last entry from locked waters");
  Press(new Point(432,387));Assert(p.Area==0,"blocked travel leaves location intact");
  FocusOn(0);DrawMenu();Press(new Point(462,350));Assert(tab==23&&subject60==0,"atlas opens research");
  Shot31(root,"study");
  p.Stamp(33,"云");p.Stamp(65,"竹");p.Stamp(2399,"北风");p.Stamp(2399,"北风");
  Assert(p.StampCount()==3&&p.Keepsakes.Count==3&&p.Snapshot().Keepsakes[1]!=p.Keepsakes[1],"no bit collisions, distinct memories and snapshot");
  Go(26);DrawMenu();Shot31(root,"postcard");
  using(var card=JointCard(p.Keepsakes.Last()))card.Save(Path.Combine(root,"pair.png"));
  sv.Write(p);p=sv.Read();Assert(p.Keepsakes.Count==3&&p.StampCount()==3&&p.BaitSkill[0]==1&&p.Target==2399,"stamps, bait and target persisted");
  for(int i=0;i<80;i++){int id=Sea.Pool[29][i];p.Count[id]=1;p.Total++;p.Morph[id]=1;p.Record[id]=(int)(Sea.Fish[id].Ref*1000);}
  Assert(p.Valid()&&p.CoreCount==17&&p.FishIn(29)==80&&p.Pay60(0)&&p.Pay60(6)&&!p.Pay60(0),"separate base and ecotype milestones");
  for(int k=0;k<6;k++)Assert(p.ClaimArea(29),"water reward "+k);
  Assert(!p.ClaimArea(29)&&p.PaidAt(29)==6,"maximum milestone cannot be paid twice");
  var q=p.Snapshot();q.Coins=200000;
  Assert(!q.Landscape(29),"locked room guest discoveries cannot buy a locked scene");q.Count[0]+=8000;q.Total+=8000;
  Assert(q.Landscape(29)&&!q.Landscape(29)&&q.Coins==200000-Player.LandscapeCost(29)&&q.PondBackground==29,"permanent decoration pays once");
  Go(27);DrawMenu();Shot31(root,"milestones");FocusOn(2399);DrawMenu();Shot31(root,"rare");
  Go(1);atlasSearch="2399";layer60=-1;DrawMenu();Assert(Choices().Length==1&&selected==2398&&NameMatch(2399,"归墟"),"cross-water lookup by number, name and zone");
  int n=0;for(int i=0;i<2400;i++)if(Art.Fish[i]!=null)n++;
  Assert(n<=148,"bounded image cache");
  Assert(Room.Valid("GET|2399|49000000|3")&&!Room.Valid("GET|2400|1")&&!Room.Valid("GET|0|50000001")&&Room.Valid("RACK|2399,49000000,4"),"giant catch protocol boundary");
  p=new Player();Go(7);Practice();FullTour();DrawMenu();Shot31(root,"tour");
  Press(new Point(78,389));DrawMenu();Shot31(root,"pond");
  Assert(tab==29&&p.Pond.Count==4&&p.PondBonus==4,"pond bonus from three origins and a rare fish");
  PreviewGarden(11);DrawMenu();Shot31(root,"garden");Press(new Point(463,389));Press(new Point(463,389));
  Assert(tab==29&&p.GardenOwned(11)&&p.PondBackground==11,"garden preview and confirm");Shot31(root,"garden-live");
  var specimen=p.Pond[0];int len=p.Bag.Count;specimen.Locked=true;
  PondTransfer(specimen,false);Assert(p.Bag.Count==len+1&&specimen.Locked&&!p.Pond.Contains(specimen),"return keeps protection");
  Go(30);DrawMenu();Shot31(root,"pond-pick");
  PondTransfer(specimen,true);PondTransfer(specimen,true);
  Assert(p.Bag.Count==len&&p.Pond.Count==4&&p.Snapshot().Pond[0]!=p.Pond[0],"no duplicate transfer and detached pond");
  var exhibit=new Saves(Path.Combine(root,"pond-save"));exhibit.Write(p);
  Assert(exhibit.Read().Pond.Count==4,"pond survives save");Go(22);
  Assert(practice&&p.Limit==50000&&p.Notes>240&&tab==22,"all-water isolated tour");
  LeaveRoom();CloseMenu();timer.Stop();Assert(p.Total==0&&p.Notes==0,"tour returns untouched personal account");
 }
}
}