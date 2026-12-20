using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.IO;
using System.Text;
using System.Windows.Forms;
namespace Tide {
partial class App {
 void CheckUpgrade(string root){
  timer.Stop();elapsed=200;remain=12;down=hidden=bite=closed=open=false;lift=notice=emoteUntil=0;ClearPetMotion();
  p=new Player{Coins=50000};saves=null;Reposition();open=true;Go(0);DrawMenu();
  Press(new Point(512,34));Assert(tab==6,"settings shortcut in header");
  Press(new Point(58,151));Assert(p.DoNotDisturb&&!p.CatAudible&&!p.MuteMeow,"DND overrides sound");
  using(var page=PaintMenu())page.Save(Path.Combine(root,"dnd.png"),ImageFormat.Png);
  open=false;menu.Hide();ShowMsg("silent",null,1);Assert(notice==0&&!toast.Visible&&!MayNotify(),"no toast or update tip while quiet");
  chatOff=false;Practice(true);open=false;int count=history.Count;
  Packet("MSG|1|CHAT|下一尾加油");Packet("MSG|1|GET|2|450");
  Assert(history.Count==count+2&&history[count].Contains("下一尾加油")&&!CanNotify(1)&&
    (speech[1]==null||!speech[1].Window.Visible)&&(catchHints[1]==null||!catchHints[1].Visible),"DND keeps room log, disables both bubbles");
  LeaveRoom();timer.Stop();ToggleDnd();Assert(!p.DoNotDisturb&&p.CatAudible,"restore sound on exit");
  SoundSetting();ToggleDnd();ToggleDnd();Assert(!p.CatAudible&&p.MuteMeow,"maintain manual mute across DND");
  p.Key=3;p.KeyChosen=true;p.DoNotDisturb=true;p.AutoBest=false;
  var local=new Saves(Path.Combine(root,"opt"));local.Write(p);Player saved=local.Read();
  Assert(saved.DoNotDisturb&&saved.MuteMeow&&saved.KeyChosen&&saved.Key==3&&!saved.AutoBest,"comfort and gear switches round trip");
  p=new Player{Coins=50000};int idx=0;
  for(int i=0;i<5;i++){p.Items.Add(new Item{Part=i,Rank=2});p.Equip(idx++);p.Items.Add(new Item{Part=i,Rank=5});idx++;}
  p.Items.Add(new Item{Part=1,Series=4,Rank=7});p.Equip(10);
  var loot=p.Box(3,0,new Random(17),false);
  Assert(loot!=null&&p.AutoBest&&Enumerable.Range(0,5).All(i=>p.Items[p.Equipped[i]].Rank>=5)&&p.Equipped[6]==10,"open chest equips all five parts independently of appearance");
  int old=p.Equipped[1];p.Items.Add(new Item{Part=1,Rank=5});
  Assert(p.EquipBest()==0&&p.Equipped[1]==old,"preserve worn item on tie");
  p.AutoBest=false;p.Badges[2]=300;
  Assert(p.Redeem(2,7,1,2)&&old==p.Equipped[1],"manual mode keeps existing equipment");
  Assert(p.EquipBest()==1&&p.Items[p.Equipped[1]].Rank==7,"manual best equips one improved slot");
  p.AutoBest=true;Assert(p.Redeem(2,7,3,1)&&p.Items[p.Equipped[3]].Rank==7,"redeemed upgrade auto equipped");
  using(var sheet=new Bitmap(540,390))using(Graphics g=Graphics.FromImage(sheet)){
   g.Clear(Art.C(0x314762));
   for(int row=0;row<2;row++)for(int col=0;col<3;col++){
    p=new Player{Zoom=150,Cat=row};elapsed=196;remain=12;emoteUntil=0;lift=0;ClearPetMotion();RestEyes();
    var pos=new Point(origin.X+(int)((110+48*col)*Scale),origin.Y+(int)((col==1?62:118)*Scale));
    for(int k=0;k<6;k++)FollowPointer(pos,.05);
    Assert(following&&interest>.94&&(col==0?gazeX<-.75:col==1?gazeY<-.75:gazeX>.75),"nearby gaze "+row+" "+col);
    using(var art=Sprite(false))using(var layer=Sprite(true)){
     var save=g.Save();g.SetClip(new Rectangle(180*col,195*row,180,195));
     g.DrawImageUnscaled(art,180*col-159,195*row-56);g.DrawImageUnscaled(layer,180*col-159,195*row-56);g.Restore(save);
    }
   }
   sheet.Save(Path.Combine(root,"gaze.png"),ImageFormat.Png);
  }
  for(int i=0;i<16;i++)FollowPointer(new Point(origin.X+1000,origin.Y),.07);
  Assert(!following&&interest==0&&!movingEyes,"far cursor stops fast rendering");
  p.Left=true;FollowPointer(new Point(origin.X+30,origin.Y+150),.07);Assert(gazeX>0,"left facing gaze mirrors cursor");
  bite=true;FollowPointer(new Point(origin.X+30,origin.Y+150),.07);Assert(gazeX>0&&Pose()==2,"bite keeps alert with a subtle lean");bite=false;
  down=true;FollowPointer(origin,.03);down=false;Assert(interest==0,"no tracking while dragging");
  var release=new Release{Version=new Version(0,6,2,0),Description="新增水域和钓具",Size=5,Hash=Release.Digest(new byte[]{6,2,3,4,9})};
  byte[] delta={1,0,0,0,3,0,0,0,1,0,0,0,6,9},before={1,2,3,4,5};
  Assert(release.Merge(before,delta)[4]==9,"binary patch reconstructs expected bytes");
  bool failed=false;delta[12]=8;try{release.Merge(before,delta);}catch(InvalidDataException){failed=true;}
  Assert(failed,"wrong patch discarded");
  failed=false;try{Release.Read(Encoding.ASCII.GetBytes("AQ==.Ag=="),ReleaseTrust.PublicKey);}catch{failed=true;}
  Assert(failed,"reject unsigned manifest");
  var opt=Path.Combine(root,"opt");File.WriteAllText(Path.Combine(opt,"更新源.txt"),"http://example.invalid/updates/");
  failed=false;try{new UpdateFeed(opt);}catch(InvalidDataException){failed=true;}Assert(failed,"reject insecure feed");
  Assert(UpdateFeed.AllowedRedirect(new Uri("https://release-assets.githubusercontent.com/a?b=1"))&&
    UpdateFeed.AllowedRedirect(new Uri("https://github.com/liujiuli691-pixel/moyu-master/releases/download/v0.6.1/stable.txt")),"GitHub release redirects");
  foreach(var target in new[]{"http://github.com/a","https://github.com.example.net/","https://a@github.com/","https://github.com:444/","https://example.com/"})
   Assert(!UpdateFeed.AllowedRedirect(new Uri(target)),"reject unexpected redirect "+target);
  open=true;Go(15);DrawMenu();
  using(var page=PaintMenu())page.Save(Path.Combine(root,"updater.png"),ImageFormat.Png);
  Press(new Point(112,300));Assert(p.ManualUpdates,"disable automatic checks");
  checkAt=DateTime.UtcNow.AddSeconds(-1);UpdateTick();Assert(!checking,"manual setting prevents network check");
  local.Write(p);Assert(local.Read().ManualUpdates,"manual preference persists");
  Press(new Point(112,300));Assert(!p.ManualUpdates,"re-enable automatic checks");
  checkAt=DateTime.UtcNow.AddHours(6);
  available=release;
  using(var card=UpdateCard())card.Save(Path.Combine(root,"tip.png"),ImageFormat.Png);
  Go(15);using(var page=PaintMenu())page.Save(Path.Combine(root,"panel.png"),ImageFormat.Png);
  Assert(ActiveSection()==6&&hits.Any(h=>h.Box.Contains(new Point(321,382))),"update panel in preferences");
  available=null;
  p=new Player();open=true;Go(0);DrawMenu();Press(new Point(366,32));
  Assert(tab==16&&p.Daily().Landed==0&&p.Daily().Revenue==0,"header opens unseeded daily report");
  using(var page=PaintMenu())page.Save(Path.Combine(root,"day-empty.png"),ImageFormat.Png);
  string summary;var fish=p.Reel(new Random(551),out summary);var day=p.Daily();
  Assert(day.Landed==1&&day.Grams==fish.Grams&&day.NewSpecies==1&&day.PersonalBests==0&&day.Xp==p.XP,"day attributes manual catches and XP");
  int paid=p.Sale(fish);
  Assert(day.Sold==1&&day.Revenue==paid&&p.Sale()==0&&day.Biggest.Grams==fish.Grams,"sale logged once without erasing trophies");
  p.Help=true;p.Food=70;Random helper=new Random(42);
  for(int i=0;i<70&&p.Assisted<1;i++)p.HelpReel(helper);
  Assert(day.Assists==1&&day.Landed==1&&day.Grams==fish.Grams,"assisted catches separated");
  p.Bag.Add(new Catch{From="好友",Grams=250000,Id=10,Locked=true});
  day.Record(new Catch{Id=10,Grams=78120},64,true,true);
  day.Record(new Catch{Id=11,Grams=13200,Form=2},50,false,true);
  Assert(day.Landed==3&&day.Biggest.Id==10&&day.Rarest.Id==11&&day.PersonalBests==1&&day.NewSpecies==2,"separate weight and rarity cards, gift excluded");
  local.Write(p);Player resume=local.Read();
  Assert(resume.Daily().Rarest.Form==2&&resume.Daily().Grams==day.Grams&&resume.Daily().Revenue==paid,"today survives restart");
  var tomorrow=resume.Daily(DateTime.Now.AddDays(1));
  Assert(tomorrow.Landed==0&&tomorrow.Revenue==0&&tomorrow.Rarest==null&&resume.Total==1,"midnight clears day only");
  using(var page=PaintMenu())page.Save(Path.Combine(root,"day.png"),ImageFormat.Png);
  Press(new Point(498,128));Assert(tab==8,"journey rewards still reachable");
  Practice(true);Assert(p.Daily().Landed==0,"sample fish excluded from practice day");LeaveRoom();timer.Stop();
  Assert(p.Daily().Landed==3,"practice doesn't replace personal day");
 }
}
}
