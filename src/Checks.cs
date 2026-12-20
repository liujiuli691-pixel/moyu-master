using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Collections.Generic;
namespace Tide {
partial class App{
 List<string> logs=new List<string>();
 void Assert(bool ok,string label){logs.Add((ok?"PASS ":"FAIL ")+label);if(!ok)throw new Exception(label);}
 void CheckRooms(){
 using(Room master=new Room())using(Room guest=new Room())using(Room visitor=new Room()){
 var lines=new System.Collections.Concurrent.ConcurrentQueue<string>();var recv=new System.Collections.Concurrent.ConcurrentQueue<string>();var extra=new System.Collections.Concurrent.ConcurrentQueue<string>();
 master.Receive=lines.Enqueue;guest.Receive=recv.Enqueue;visitor.Receive=extra.Enqueue;
 master.Failed=lines.Enqueue;guest.Failed=recv.Enqueue;visitor.Failed=extra.Enqueue;
 master.SetName("小海");guest.SetName("阿橘");visitor.SetName("阿橘");
 master.Create(System.Net.IPAddress.Loopback);guest.Join(master.Invite);
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("JOIN|1"),4000),"loopback invite and handshake");
 visitor.Join(master.Invite);Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("JOIN|2")&&extra.Contains("JOIN|1"),4000),"3 local peers joined");
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("NAMES|小海|阿橘|阿橘|")&&extra.Contains("NAMES|小海|阿橘|阿橘|")&&lines.Contains("NAMES|小海|阿橘|阿橘|"),4000),"three-way names snapshot with duplicates and late join");
 guest.SetName("钓手D_7");
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("NAMES|小海|钓手D_7|阿橘|")&&extra.Contains("NAMES|小海|钓手D_7|阿橘|")&&lines.Contains("NAMES|小海|钓手D_7|阿橘|"),4000),"guest rename across peers");
 master.SetName("潮汐");
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("NAMES|潮汐|钓手D_7|阿橘|")&&extra.Contains("NAMES|潮汐|钓手D_7|阿橘|"),4000),"host rename propagated");
 master.Send("AREA|2");guest.Send("BITE");guest.Send("GET|4|327");visitor.Send("CHAT|一起钓鱼");
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("MSG|0|AREA|2")&&extra.Contains("MSG|1|BITE")&&extra.Contains("MSG|1|GET|4|327")&&lines.Contains("MSG|2|CHAT|一起钓鱼")&&recv.Contains("MSG|2|CHAT|一起钓鱼"),4000),"room water, bite, catch and Chinese chat");
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("SCORE|0|327|0|0")&&extra.Contains("SCORE|0|327|0|0"),4000),"host tally of session weights");Assert(!Room.Valid("AREA|1")&&!Room.Valid("GET|2400|20"),"reject guest area switch and invalid fish");
 var ledger=new RoundBook();ledger.Record(1,4,327,0);
 Assert(System.Threading.SpinWait.SpinUntil(()=>extra.Contains(ledger.Snapshot()),4000),"host synchronizes count, weight and appraisal");
 Assert(!Room.Valid("GET|4|327|7")&&!Room.Valid("ROUND|1")&&!ledger.Restore("ROUND|1,3,2|3|1|2".Split('|')),"invalid form and fabricated session refused");
 visitor.Send("GET|11|14000|2");ledger.Record(2,11,14000,2);
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("MSG|2|GET|11|14000|2")&&recv.Contains(ledger.Snapshot()),4000),"special fish form and price relayed");
 using(var late=new Room()){
  var after=new System.Collections.Concurrent.ConcurrentQueue<string>();late.Receive=after.Enqueue;late.Failed=after.Enqueue;late.Join(master.Invite);
  Assert(System.Threading.SpinWait.SpinUntil(()=>after.Contains(ledger.Snapshot()),4000),"late visitor receives complete session without inventory");
 }
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("EXIT|3"),4000),"late visitor released");
 guest.Send("CARD|AA11111111|3100|TIDE-300");visitor.Send("RACK|1,123,0;5,227,1");
 master.Send("OFFER|AA11111111|1234567890|1,187,0|1");
 Assert(System.Threading.SpinWait.SpinUntil(()=>lines.Contains("MSG|1|CARD|AA11111111|3100|TIDE-300")&&recv.Contains("MSG|2|RACK|1,123,0;5,227,1")&&recv.Contains("MSG|0|OFFER|AA11111111|1234567890|1,187,0|1"),4000),"3 local players exchange cards, fish shelves and offers");
 string weekFrame="WEEK|"+Player.WeekKey()+"|1400|4200";
 guest.Send(weekFrame);guest.Send("GET|35|12770|4");master.Send("AREA|8");ledger.Record(1,35,12770,4);
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("TIDE50")&&extra.Contains("MSG|1|"+weekFrame)&&extra.Contains(ledger.Snapshot())&&recv.Contains("MSG|0|AREA|8"),4000),"v50 local room week, ninth area, moon form and ledger");
 int beforeLeave=recv.Count;visitor.Dispose();Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("EXIT|2"),4000),"guest leaves");
 ledger.Clear(2);Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Skip(beforeLeave).Contains(ledger.Snapshot()),4000),"departed seat no longer contributes");
 Assert(System.Threading.SpinWait.SpinUntil(()=>recv.Contains("NAMES|潮汐|钓手D_7||"),4000),"seat cleared after guest leaves");}
 }
 void Shot31(string root,string name){using(Bitmap bmp=PaintMenu())bmp.Save(Path.Combine(root,name+".png"));}
 void CheckChanges(string root){
  var kept=p;var keptSaves=saves;saves=null;
  p=new Player{Nickname="蓝调",Coins=12000,Tag="BLUE000001"};
  Go(7);DrawMenu();Shot31(root,"friends-empty");
  Press(new Point(194,370));Assert(room==null&&!practice&&tab==7,"lobby has no practice card");
  Assert(AddCard("海风#BLUE000001")!=""&&AddCard("xxx")!=""&&p.Buddies.Count==0,"self and malformed friend card rejected");
  Assert(AddCard("海风＃ocean00001")==""&&AddCard("海风#OCEAN00001")!=""&&p.Buddies.Count==1,"fullwidth hash and duplicate handling");
  p.Buddies[0].Outfit="TIDE-321";p.Buddies[0].Weight=45812;
  Assert(AddCard("橘子#X788888888")==""&&p.Buddies.Count==2,"separate friend cards");
  DrawMenu();Shot31(root,"friends-full");
  Press(new Point(250,356));Assert(inviteName=="橘子"&&status.Contains("橘子")&&tab==7,"invite opens instructions for selected buddy");
  Press(new Point(295,210));Assert(inviteName==null&&room==null,"cancel invite keeps room disconnected");
  Press(new Point(357,298));Assert(tab==11,"ranking from buddy card");
  OpenMenu(4);PickChest(0);DrawMenu();Shot31(root,"simple");
  Assert(chestPanel==0&&hits.Count(h=>h.Box.Top>=203&&h.Box.Top<=400&&h.Box.Height>40)==1&&hits.Count(h=>h.Box.Top==367)==3,"simple chest primary actions");
  Press(new Point(375,340));Assert(confirm=="pay"&&p.Coins==12000,"paid chest first click pending");
  Press(new Point(392,129));Assert(chestPanel==1&&confirm==""&&p.Coins==12000,"odds cancels payment without charging");Shot31(root,"odds");
  Press(new Point(487,129));Assert(chestPanel==0,"back from odds");
  p.Total=1;p.Count[0]=1;DrawMenu();
  Press(new Point(376,339));Assert(p.Trial&&p.Items.Count==1&&p.Coins==12000&&p.Badges[0]==0,"free sample once only, no coins or stamps");
  Press(new Point(376,339));Press(new Point(376,339));Assert(p.Items.Count==2&&p.Coins==11700&&p.Badges[0]==1,"paid chest unchanged after free sample");
  Press(new Point(388,174));Press(new Point(334,286));Assert(chestPanel==3,"opens target picker");
  Press(new Point(283,271));Assert(part==2&&chestPanel==0,"select line for targeted chest");Shot31(root,"targeted");
  Press(new Point(376,339));Press(new Point(376,339));Assert(p.Items.Last().Part==2&&p.Coins==7200&&p.Badges[2]==3,"targeted price, part and shared stamps");
  Press(new Point(487,129));Assert(chestPanel==2,"stamp redemption only on demand");Shot31(root,"stamps");
  p.Badges[2]=12;Press(new Point(360,320));Assert(p.Badges[2]==12,"redeem first click pending");
  Press(new Point(360,320));Assert(p.Badges[2]==0&&p.Items.Last().Part==2&&p.Items.Last().Rank==5,"redeem selected item unchanged");
  foreach(int i in Enumerable.Range(0,5)){PickChest(i);for(int j=0;j<=2;j++){ChestStep(j);using(var b=PaintMenu()){} }}
  PickChest(0);p=kept;saves=keptSaves;Go(7);DrawMenu();
 }

 void CheckNew(string root){
   p=new Player{Size=2};Reposition();int edge=origin.X+RW,foot=origin.Y+RH;
   OpenMenu(6);Assert(Percent==140,"old size 2 migrates to 140 percent");
   Point origMenu=menu.Actual.Location;
   BeginSize();Slide(37);
   Assert(Percent==20&&rig.Actual.Width==45&&menu.Actual.Location==origMenu,"live slider at 20 percent, fixed menu");
   Slide(269);EndSize();Assert(Percent==150&&rig.Actual.Width==333&&origin.X+RW==edge&&origin.Y+RH==foot,"150 percent and stable anchored corner");
   Press(new Point(231,306));Assert(Percent==100,"click number resets");
   Assert(Player.Looks("TIDE-6333")&&!Player.Looks("TIDE-6334")&&Player.Looks("TIDE-633")&&!Player.Looks("TIDE-734")&&!Player.Looks("TIDE-700")&&!Player.Looks("TIDE-100X"),"skin codes strict whitelist");
   OpenMenu(10);outfit.Dress("TIDE-220");DrawMenu();
   Assert(p.Code=="TIDE-000","outfit preview isolated from save");
   Press(new Point(489,387));Assert(p.Code=="TIDE-220","wardrobe commit");
   Assert(Art.Suits.All(x=>x.Width==512&&x.GetPixel(2,2).A==0)&&Art.Lands.Length==30&&Art.Lands.All(x=>x!=null),"transparent cats and all water panels");
   Press(new Point(314,343));Press(new Point(489,387));Assert(p.Code=="TIDE-2202","star pin and skin code work together");using(Bitmap b=PaintMenu())b.Save(Path.Combine(root,"wardrobe.png"));
   for(int i=0;i<=6;i++){p.Cat=i;using(Bitmap b=Sprite(false))if(b.Width<200)throw new Exception("outfit");}
   p.Food=20;p.Help=true;var fixedRng=new Random(1234);
   for(int i=0;i<20;i++)p.HelpReel(fixedRng);
   Assert(p.Assisted>0&&p.Assisted<11&&!p.Help&&p.Food==0&&p.Grams==0&&p.Total==0&&p.XP==0,"20 cat attempts, food spent, no rank or XP");
   Assert(p.Bag.All(c=>c.Value==Sea.Sell(c.Id,c.Grams,c.Form)/2&&Sea.Fish[c.Id].Rank<=2&&Sea.Fish[c.Id].Area==p.Area),"assistant only common fish with half value");
   var testSave=new Saves(Path.Combine(root,"newsave"));saves=testSave;
   p.Buddies.Add(new Buddy{Tag="1234567890",Name="朋友",Weight=1829});Save();
   var reloaded=testSave.Read();
   Assert(reloaded.Code==p.Code&&reloaded.Tag==p.Tag&&reloaded.Buddies.Count==1&&reloaded.Zoom==100,"identity, buddy, outfit and continuous zoom survive reload");
   Assert(!Room.Valid("CARD|x|123|TIDE-000")&&!Room.Valid("RACK|1,00,0")&&!Room.Valid("RACK|2400,200,0")&&Room.Valid("RACK|1,200,0;9,120,2")&&Room.Valid("OFFER|123456789A|123456789B|2,740,0|1"),"card, deal and display packet validation");
   var real=p;string snapshot=File.ReadAllText(testSave.FileName);
   CheckChanges(root);Practice();DrawMenu();Assert(practice&&p.Coins==30000&&p.Bag.Count==12&&saves==null&&contacts[1]!=null,"practice is an independent session");
   using(Bitmap b=PaintMenu())b.Save(Path.Combine(root,"practice.png"));
   Go(11);DrawMenu();using(Bitmap b=PaintMenu())b.Save(Path.Combine(root,"people.png"));
   CloseMenu();SocialTick(null,null);
   Assert(rack.Visible&&friends.Visible&&fishHits.Count==0&&rack.Actual.Height==SummaryHeight&&session.Count[1]==0,"compact session excludes the six sample fish");
   ToggleShelf(1);Assert(rack.Visible&&friends.Visible&&fishHits.Count==6,"desk partner with two lines of inspectable fish");
   ToggleShelf(1);Assert(expanded==-1&&fishHits.Count==0&&rack.Actual.Height==SummaryHeight,"tap again collapses the display");
   OpenMenu(2);
   var gift=p.Bag[11];gift.Locked=true;var at=menu.PointToScreen(new Point(57,190));StartDrag(gift,menu,at,false);PreviewDrag(new Point(at.X-60,at.Y));
   Assert(friends.Visible,"partner rod appears during drag");
   Drop(new Point(friends.Actual.Left+52,friends.Actual.Top+37));Assert(tab==12&&offering==gift&&dest==1,"drag to partner opens confirmation");
   using(Bitmap b=PaintMenu())b.Save(Path.Combine(root,"offer.png"));
   Press(new Point(395,388));Assert(deal==null&&p.Bag.Contains(gift),"record fish needs explicit double confirmation");
   Press(new Point(395,388));Assert(agreed&&deal!=null,"practice partner accepts offer");
   Press(new Point(395,388));Assert(p.Bag.Contains(gift),"protected fish kept until final confirmation");Press(new Point(395,388));
   Assert(!p.Bag.Contains(gift)&&p.Total==12&&p.Bag.Count==11,"gift removes specimen and keeps record");
   var trade=p.Bag[0];Offer(trade,1);DrawMenu();Press(new Point(181,382));Press(new Point(416,383));Press(new Point(416,383));
   Assert(!p.Bag.Contains(trade)&&p.Bag.Last().Value==0&&p.Bag.Last().Locked&&p.Bag.Last().Id==7,"swap for a non-resellable trophy");
   var display=p.Bag[3];Go(2);DrawMenu();StartDrag(display,menu,at,false);Drop(new Point(Work.Left+75,Work.Top+65));Assert(display.Displayed&&p.Decorated,"drag to desktop");Recall(null);Assert(!p.Bag.Any(c=>c.Displayed),"recall all fish");
   p.Coins=122;LeaveRoom();Assert(!practice&&p==real&&p.Coins==0&&File.ReadAllText(testSave.FileName)==snapshot,"practice exit preserves actual save byte for byte");
   saves=null;CloseMenu();timer.Stop();
 }
 void CheckAll(){
 string root=Path.Combine(folder,"check-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));Directory.CreateDirectory(root);
 try{
 using(var iconStream=File.Create(Path.Combine(root,"Tide.ico")))Art.Logo.Save(iconStream);
 Assert(Sea.Sell(1,350,0)==30&&Sea.Sell(2,10000,2)==88,"fixed fish pricing");
 p.Coins=761100;for(int i=0;i<11;i++)for(int k=0;k<5;k++)if(!p.Upgrade(k))throw new Exception("upgrade");
 Assert(p.Coins==0&&p.Power==12&&!p.Upgrade(0),"all 55 upgrades, exact cost 761100");
 for(int s=0;s<5;s++){
 int[] freq=new int[6];for(int n=0;n<1000;n++)freq[Sea.Roll(s,n)-2]++;
 for(int j=0;j<6;j++)if(freq[j]!=Sea.Odds[s,j])throw new Exception("odds");
 }Assert(true,"5000 chest outcome boundaries");
 p=new Player();rng=new Random(125);string note;
 Assert(!p.Upgrade(0)&&p.Box(0,0,rng,false)==null&&p.Box(0,0,rng,true)==null,"guard overspend and premature gift");
 Catch a=p.Reel(rng,out note);Assert(a!=null&&!a.Locked,"first catch is ready to sell");a.Locked=true;Assert(p.Sale()==0,"manual lock prevents sale");
 a.Locked=false;Assert(p.Sale()==a.Value&&p.Sale()==0&&p.Total==1&&p.Found==1&&p.Grams==a.Grams,"sell once; records persist");
 Assert(p.Box(0,0,rng,true)!=null&&p.Box(0,0,rng,true)==null,"trial once");
 p.Coins=180000;for(int i=0;i<40;i++)if(p.Box(3,1,rng,false).Part!=1)throw new Exception("target wheel");
 Assert(p.Coins==0&&p.Badges[2]==120&&p.Redeem(2,7,1,1)&&p.Badges[2]==0,"shared tokens and redemption");
 p.Gear=new[]{12,12,12,12,12};
 for(int n=0;n<Sea.Fish.Length;n++){p.Area=Sea.Fish[n].Area;p.Target=n;p.Study[n]=p.TrackGoal(n)-1;for(int j=0;j<40&&p.Count[n]==0;j++)p.Reel(rng,out note);}
 Assert(p.Found==2400,"all targets reachable");Assert(p.Bag.All(c=>!c.Locked),"records and special catches not auto-locked");
 p.Area=1;p.Coins=7845;p.Bait=2;
 Saves ss=new Saves(root);ss.Write(p);p.Coins++;ss.Write(p);p=ss.Read();Assert(p.Coins==7846&&p.Found==2400,"XML round trip");
 File.WriteAllText(ss.FileName,"broken");p=ss.Read();Assert(ss.Recovery&&p.Coins==7845,"restore last good save");ss.Write(p);
 Assert(Alias.Valid(p.Nickname)&&Alias.Valid("夜航小猫最爱钓鱼")&&Alias.Valid("Fish_7")&&!Alias.Valid("___")&&!Alias.Valid("一二三四五六七八九")&&!Room.Valid("NAME|猫|2")&&!Room.Valid("NAME|\r\n")&&!Alias.Valid(""),"nickname input and network frame validation");
 string legacy=Path.Combine(root,"legacy");
 Saves old=new Saves(legacy);old.Write(p);
 var raw=File.ReadAllText(old.FileName);
 File.WriteAllText(old.FileName,System.Text.RegularExpressions.Regex.Replace(raw,"<Nickname>.*?</Nickname>",""));
 var legacyPlayer=old.Read();Assert(Alias.Valid(legacyPlayer.Nickname)&&legacyPlayer.Coins==p.Coins&&legacyPlayer.Total==p.Total,"upgrade old XML and preserve progress");
 saves=old;string initial=p.Nickname;
 Assert(!Rename("a|b")&&p.Nickname==initial,"bad name cannot overwrite existing name");
 Assert(Rename("夜航小猫最爱钓鱼")&&old.Read().Nickname==p.Nickname&&old.Read().Coins==p.Coins,"name survives save and reload");
 saves=null;
 room=new Room();room.Me=1;seats.Add(0);seats.Add(1);seats.Add(2);seats.Add(3);
 Packet("NAMES|小海|夜航小猫最爱钓鱼|小海|大鱼42");
 Assert(Nick(0)!=Nick(2)&&RodLabel(0)!=RodLabel(2)&&Nick(2).Contains("小海"),"duplicate labels distinguished on rod and scoreboard");
 chatOff=true;Packet("MSG|2|CHAT|嗨");Packet("MSG|2|GET|4|327");
 Assert(history.Count==2&&history.All(h=>h.Contains("小海")&&h.Contains("2号位")),"chat and catch logs use nickname and seat");
 Packet("SCORE|4000|3000|2400|2000");muted.Add(2);Packet("NAMES|小海|夜航小猫最爱钓鱼|新名|大鱼42");
 Assert(Nick(2).Contains("新名")&&muted.Contains(2)&&totals[2]==2400,"rename keeps weight and mute");
 Go(7);using(Bitmap b=PaintMenu())b.Save(Path.Combine(root,"names.png"),ImageFormat.Png);
 rankView=true;using(Bitmap b=PaintMenu())b.Save(Path.Combine(root,"ranking.png"),ImageFormat.Png);
 LeaveRoom();chatOff=false;Assert(labels.All(x=>x==null)&&history.Count==0,"room name cleanup");
 for(int i=0;i<10;i++){Go(i);using(Bitmap b=PaintMenu())b.Save(Path.Combine(root,"page"+i+".png"),ImageFormat.Png);}
 bite=true;elapsed=1.33;
 using(Bitmap b=Sprite(false))using(Bitmap f=Sprite(true)){using(Graphics g=Graphics.FromImage(b))g.DrawImageUnscaled(f,0,0);b.Save(Path.Combine(root,"sprite.png"),ImageFormat.Png);}
 Assert(true,"10 menu renders and rig preview");
 Layer back=new Layer(false);Rectangle r=Screen.PrimaryScreen.WorkingArea;
 origin=new Point(r.Right-295,r.Bottom-222);
 IntPtr before=GetForegroundWindow();
 using(Bitmap b=new Bitmap(256,190)){using(Graphics g=Graphics.FromImage(b))g.Clear(Color.FromArgb(248,248,248));back.Put(b,origin);}
 Render();Application.DoEvents();
 Assert(rig.Visible&&fx.Visible,"live layered windows");Assert(before==GetForegroundWindow(),"opening did not change foreground");
 Assert(SendMessage(rig.Handle,0x21,IntPtr.Zero,IntPtr.Zero).ToInt32()==3,"mouse activation response MA_NOACTIVATE");
 Assert(WindowFromPoint(new Point(origin.X+180,origin.Y+120))==rig.Handle,"cat is interactive");
 Assert(WindowFromPoint(new Point(origin.X+39,origin.Y+101))==rig.Handle,"biting line accepts hook");
 Assert(WindowFromPoint(new Point(origin.X+78,origin.Y+110))==rig.Handle,"bite curved sector hit-test");
 Assert(WindowFromPoint(new Point(origin.X+22,origin.Y+112))==back.Handle,"outside bite sector still passes through");
 p.Left=true;Render();Assert(WindowFromPoint(new Point(origin.X+144,origin.Y+110))==rig.Handle,"mirrored sector follows rod");
 p.Left=false;bite=false;Render();Assert(WindowFromPoint(new Point(origin.X+39,origin.Y+101))==back.Handle&&WindowFromPoint(new Point(origin.X+78,origin.Y+110))==back.Handle,"idle line and sector pass through");
 bite=true;Render();
 Assert(WindowFromPoint(new Point(origin.X+15,origin.Y+12))==back.Handle,"blank space passes through");
 Assert(WindowFromPoint(new Point(origin.X+133,origin.Y+140))==rig.Handle,"rod is interactive");
 
 p=new Player();p.Area=0;bite=true;SendMessage(rig.Handle,0x201,(IntPtr)1,(IntPtr)((110<<16)|78));SendMessage(rig.Handle,0x202,IntPtr.Zero,(IntPtr)((110<<16)|78));
 Assert(p.Total==1&&p.Bag.Count==1&&!bite,"WM click inside sector resolves catch");
 Assert(GetForegroundWindow()==before,"foreground retained after rod click");
 SendMessage(rig.Handle,0x201,(IntPtr)1,(IntPtr)((119<<16)|180));SendMessage(rig.Handle,0x202,IntPtr.Zero,(IntPtr)((119<<16)|180));
 Assert(!open&&p.Pats==1,"left cat tap pets without opening a menu");
 SendMessage(rig.Handle,0x204,(IntPtr)2,(IntPtr)((119<<16)|180));SendMessage(rig.Handle,0x205,IntPtr.Zero,(IntPtr)((119<<16)|180));
 Assert(open&&menu.Visible,"right click cat opens journal");
  Assert(observingMouse||fallback.Enabled,"outside observer on menu open");
 Point inner=menu.PointToScreen(new Point(89,93));
 DismissAt(inner);Assert(open&&menu.Visible,"inside click keeps menu");
 DismissAt(new Point(origin.X+180,origin.Y+120));Assert(open,"cat remains under rig click handling");
 edit=new Form();edit.StartPosition=FormStartPosition.Manual;edit.Bounds=new Rectangle(r.Left+100,r.Top+100,300,45);
 DismissAt(new Point(r.Left+130,r.Top+120));Assert(open,"invite editor exempt");
 edit.Dispose();edit=null;
 confirm="sell";var outside=new Point(origin.X+15,origin.Y+58);
 int received=0;back.MouseDown+=delegate{received++;};
 IntPtr target=WindowFromPoint(outside);
 Assert(target==back.Handle,"outside test hits backing surface");
 DismissAt(outside);
 Assert(!open&&!menu.Visible&&confirm.Length==0&&timer.Enabled,"outside closes, cancels action and resumes fishing");
 Assert(!observingMouse&&!fallback.Enabled,"observer released on close");
 Assert(WindowFromPoint(outside)==target,"underlying click target unchanged");
 SendMessage(target,0x201,(IntPtr)1,(IntPtr)((58<<16)|15));SendMessage(target,0x202,IntPtr.Zero,(IntPtr)((58<<16)|15));
 Assert(received==1&&GetForegroundWindow()==before,"backing layer handles one simulated click without game focus");
 OpenMenu(0);Toggle();Assert(!observingMouse&&!fallback.Enabled&&!menu.Visible,"hide unhooks menu");
 Toggle();OpenMenu(0);
 Press(new Point(177,437));Assert(tab==2,"fish basket navigation");Assert(!p.Bag[0].Locked,"new catch ready to sell in basket");Press(new Point(150,226));Assert(p.Bag[0].Locked,"manual protection");Press(new Point(220,226));Assert(!p.Bag[0].Locked,"unlock fish via basket");
 Press(new Point(378,389));Assert(p.Coins==0,"first click only confirms");Press(new Point(378,389));Assert(p.Coins>0&&p.Bag.Count==0,"second click sells");
 Press(new Point(468,437));Assert(tab==7,"room tab");
 Press(new Point(541,437));Assert(tab==6,"settings tab");
 CloseMenu();timer.Stop();
 bool registered=BindKey(Keys.Control|Keys.Alt|Keys.Shift|Keys.F22)||BindKey(Keys.Control|Keys.Alt|Keys.Shift|Keys.F21);Assert(registered,"hotkey registered");Layer.UnregisterHotKey(rig.Handle,keyId);keyId=0;
 SendMessage(rig.Handle,0x312,(IntPtr)300,IntPtr.Zero);Assert(!fx.Visible&&!rig.Visible&&!toast.Visible&&!menu.Visible,"hide all");SendMessage(rig.Handle,0x312,(IntPtr)300,IntPtr.Zero);timer.Stop();Assert(rig.Visible&&fx.Visible,"restore");
 int n1=GetGuiResources(Process.GetCurrentProcess().Handle,0);for(int i=0;i<70;i++){elapsed+=.1;Render();}int n2=GetGuiResources(Process.GetCurrentProcess().Handle,0);
 Assert(n2-n1<8,"70 frames GDI growth "+(n2-n1));back.Dispose();
 CheckRooms();CheckNew(root);CheckInterface(root);CheckCollection(root);CheckCatGestures(root);CheckUpgrade(root);TestChatFlow(root);CheckOffice(root);CheckHideKey(root);Check50(root);CheckWorld(root);
 }finally{updateTimer.Dispose();updateTip.Dispose();tapTimer.Dispose();DisposeTips();StopOutside();fallback.Dispose();rig.Dispose();fx.Dispose();toast.Dispose();menu.Dispose();timer.Dispose();File.WriteAllLines(Path.Combine(root,"results.txt"),logs.ToArray());}
 }
}
}
