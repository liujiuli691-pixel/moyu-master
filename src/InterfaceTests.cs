using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
namespace Tide {
partial class App {
 void SendChatEnter(){
  Message m=Message.Create(input.Handle,0x100,(IntPtr)Keys.Return,(IntPtr)1);
  input.PreProcessMessage(ref m);
 }
 void CheckInterface(string root){
  foreach(int px in new[]{16,24,32,64})using(var mark=Art.HookMark(px)){
   mark.Save(Path.Combine(root,"hook"+px+".png"));
   Assert(mark.GetPixel(0,0).A<15&&mark.GetPixel(px*23/32,px*17/32).A>120,"golden hook alpha "+px);
  }
  using(var hook=Art.TrayHook())Assert(hook.Width>=16,"tray icon native handle");
  for(int n=0;n<Purr.Count;n++){
   byte[] wav=Purr.Clip(n);
   int peak=0;
   for(int a=44;a<wav.Length;a+=2)peak=Math.Max(peak,Math.Abs((int)BitConverter.ToInt16(wav,a)));
   Assert(BitConverter.ToInt32(wav,24)==16000&&wav.Length>=11000&&wav.Length<20000&&wav.Length-44==BitConverter.ToInt32(wav,40)&&peak>1800&&peak<6500,"soft cat PCM "+n+" peak "+peak);
   File.WriteAllBytes(Path.Combine(root,"voice"+n+".wav"),wav);
  }
  p=new Player{Zoom=100,Nickname="蓝调",X=Work.Left+72,Y=Work.Top+114};saves=null;Reposition();
  bite=true;
  foreach(int pct in new[]{20,100,145,150})foreach(bool left in new[]{true,false}){
   p.Zoom=pct;p.Left=left;Reposition();Render();
   var inside=new Point(origin.X+(int)((left?144:78)*Scale),origin.Y+(int)(110*Scale));
   Assert(WindowFromPoint(inside)==rig.Handle,"hook zone "+pct+" mirror "+left);
  }
  bite=false;p.Zoom=100;Reposition();Render();
  OpenMenu(6);Press(new Point(348,161));Assert(p.MuteMeow,"mute separately from animation");
  CloseMenu();elapsed+=2;CatTap(new Point(171,130));Assert(p.Pats==1&&!open,"silent pet tap still animates");
  p.QuietCat=true;elapsed+=2;CatTap(new Point(171,130));Assert(p.Pats==1,"quiet cat ignores pet");
  p.QuietCat=false;p.MuteMeow=false;
  OpenMenu(7);Practice();DrawMenu();
  Press(new Point(447,389));Assert(edit!=null&&journalRect.Contains(edit.Bounds)&&open&&tab==7,"send in place in room");
  input.Text="这是房间里发送的文字";int originalCount=history.Count;SendChatEnter();
  Assert(edit==null&&history.Skip(originalCount).Any(h=>h.Contains("这是房间里发送的文字")),"room inline Enter records Chinese");
  Press(new Point(447,389));input.Text="连发第二条";edit.AcceptButton.PerformClick();
  Assert(edit==null&&history.Count==originalCount+2&&history.Last().Contains("连发第二条")&&ChatLabel()=="已发到练习港","rapid second send via button logged exactly once, no bot");
  Shot31(root,"chat-confirm");
  Press(new Point(447,389));input.Text="   ";SendChatEnter();
  Assert(edit!=null&&history.Count==originalCount+2,"blank input keeps editor open");
  input.Text="草稿|继续";EndEdit(true);Press(new Point(447,389));
  Assert(input.Text=="草稿|继续","draft restored on focus loss");
  ((ChatInput)input).Composing=true;SendChatEnter();
  Assert(edit!=null&&history.Count==originalCount+2,"IME candidate Enter does not submit");
  ((ChatInput)input).Composing=false;SendChatEnter();
  Assert(edit==null&&history.Count==originalCount+3&&history.Last().Contains("草稿｜继续"),"final Enter sends normalized chat");
  CloseMenu();SocialTick(null,null);
  int pats=p.Pats;
  for(int i=0;i<2;i++){
   SendMessage(rig.Handle,0x201,(IntPtr)1,(IntPtr)((110<<16)|180));
   SendMessage(rig.Handle,0x202,IntPtr.Zero,(IntPtr)((110<<16)|180));
  }
  Assert(edit!=null&&!tapTimer.Enabled&&p.Pats==pats&&Work.Contains(edit.Bounds),"double tap opens chat at cat without meow");
  Assert(edit.AcceptButton!=null&&edit.AcceptButton==edit.Controls[1]&&input.CanFocus,"Enter routes to local room send");
  input.Text="今天钓到什么了？";
  SendChatEnter();
  Assert(edit==null&&speech[0]!=null&&speech[0].Window.Visible&&(speech[1]==null||!speech[1].Window.Visible)&&history.Count==originalCount+4&&history.Last().Contains("今天钓到什么了？"),"cat Enter only creates own bubble without auto reply");
  Packet("MSG|1|CHAT|这边在下雨");
  Assert(speech[1]!=null&&speech[1].Window.Visible&&speech[1].Text=="这边在下雨","only incoming messages trigger friend speech");
  Assert(!speech[0].Window.Actual.IntersectsWith(speech[1].Window.Actual),"speaking bubbles do not overlap");
  using(var b=TalkBitmap(speech[0],true))b.Save(Path.Combine(root,"speech.png"));
  var w=Work;DateTime now=DateTime.UtcNow;
  p.EdgeChat=false;
  UpdateChatHint(w,w,new Point(w.Left+w.Width/2,w.Bottom-1),MouseButtons.None,now);
  UpdateChatHint(w,w,new Point(w.Left+w.Width/2,w.Bottom-1),MouseButtons.None,now.AddSeconds(1));
  Assert(!chatHint.Visible&&edit==null,"edge hint is opt in");
  p.EdgeChat=true;
  UpdateChatHint(w,w,new Point(w.Left+w.Width/2,w.Bottom-1),MouseButtons.None,now);
  UpdateChatHint(w,w,new Point(w.Left+w.Width/2,w.Bottom-1),MouseButtons.None,now.AddSeconds(1));
  Assert(chatHint.Visible&&edit==null,"hover shows hint without focus");
  chatHint.Hide();
  Assert(ChatEdge(new Rectangle(-1920,0,1920,1040),new Rectangle(-1920,0,1920,1080)).Contains(-961,1079),"taskbar and negative coordinates");
  Packet("MSG|1|GET|6|9000");SocialTick(null,null);
  Layer tag=catchHints[1];
  Assert(tag.Visible&&tag.Actual.Bottom<=friends.Actual.Top&&!bubble.Visible,"catch next to friend, not screen edge");
  int dx=tag.Actual.X-friends.Actual.X,dy=tag.Actual.Y-friends.Actual.Y;
  Point prior=tag.Actual.Location;
  Place(new Point(w.Left+1,w.Bottom-RH-5),w);Render();
  Assert(tag.Actual.X-friends.Actual.X==dx&&tag.Actual.Y-friends.Actual.Y==dy&&tag.Actual.Location!=prior&&rack.Actual.X==friends.Actual.X,"synchronous drag across both sides");
  Assert(w.Contains(speech[0].Window.Actual)&&w.Contains(speech[1].Window.Actual)&&!speech[1].Window.Actual.IntersectsWith(tag.Actual),"visible cat chat follows and clears catch");
  Place(new Point(w.Left,w.Top),w);Render();
  Assert(w.Contains(tag.Actual)&&tag.Actual.Top>=rack.Actual.Bottom,"flip below fish near top edge");
  using(var b=CatchTag("#1 阿橘",6,9000))b.Save(Path.Combine(root,"tag.png"));
  seats.Add(2);labels[2]="海风";Packet("MSG|2|GET|3|450");
  for(int i=0;i<16;i++)racks[1].Insert(0,new Catch{Id=i%12,Grams=200+i});
  racks[2].AddRange(racks[1].Take(13));SocialTick(null,null);
  Assert(PageCount(1)==3&&CurrentPage(1)==1&&PageFish(1).Length==10&&PageFish(1)[0].Id==11,"page starts at highest rarity");
  Catch[] ranked=racks[1].OrderByDescending(q=>Sea.Fish[q.Id].Rank).ThenByDescending(q=>q.Form).ThenByDescending(q=>q.Grams).ToArray();
  Assert(PageFish(1).SequenceEqual(ranked.Take(10)),"best ten chosen across all shared catches");
  FlipShelf(1,1);Assert(PageFish(1).SequenceEqual(ranked.Skip(10).Take(10)),"second page continues global order");
  FlipShelf(1,1);Assert(PageLength(1)==2&&PageFish(1).SequenceEqual(ranked.Skip(20)),"last partial page without duplicates");
  Assert(tag.Actual.X+124==catchHints[2].Actual.X,"separate catch per friend");
  FlipShelf(1,-1);FlipShelf(2,1);
  Packet("MSG|1|GET|4|655");
  Assert(CurrentPage(1)==2&&CurrentPage(2)==2,"arrival does not reset the page");
  string shared=string.Join(";",racks[1].Select(SocialData.Line));
  Packet("MSG|1|RACK|11,46100,2;"+shared);
  Assert(CurrentPage(1)==2&&CurrentPage(2)==2,"rack refresh preserves active page");
  Assert(session.Count[1]==2&&session.Weight[1]==9655&&session.Count[2]==1,"separate session tallies ignore display contents");
  using(var b=ShelfBitmap(Others(),ShelfHeight(Others())))b.Save(Path.Combine(root,"compact.png"));
  ToggleShelf(1);Assert(CurrentPage(1)==1&&fishHits.Count==10&&PageFish(1)[0].Form==2&&fishHits.Values.All(h=>h.Item1==1),"only selected friend expands");
  using(var b=ShelfBitmap(Others(),ShelfHeight(Others())))b.Save(Path.Combine(root,"shelves.png"));
  FlipShelf(1,1);ToggleShelf(1);ToggleShelf(1);
  Assert(CurrentPage(1)==1&&PageFish(1)[0].Grams==46100&&pageHits.Count==1,"reopen at highest quality with next button");
  ToggleShelf(2);Assert(CurrentPage(2)==1&&fishHits.Count==10&&fishHits.Values.All(h=>h.Item1==2),"tap another seat replaces expanded shelf");
  FlipShelf(2,1);Packet("MSG|2|RACK|1,420,0");SocialTick(null,null);
  Assert(CurrentPage(2)==1&&fishHits.Count==1&&pageHits.Count==0,"page falls back only when last page disappears");
  Packet("EXIT|2");Assert(!catchHints[2].Visible&&expanded==-1&&session.Count[2]==0,"departed seat removed");
  hintUntil[1]=now.AddSeconds(-1);SocialTick(null,null);Assert(!tag.Visible,"expired tip removed");
  OpenMenu(2);Assert(!speech[0].Window.Visible&&!speech[1].Window.Visible&&!rack.Visible,"menu clears floating labels");
  Assert(p.Bag.All(f=>!f.Locked),"practice samples have same unlocked default");
  Shot31(root,"basket33");
  Go(7);DrawMenu();Shot31(root,"room33");Go(2);DrawMenu();
  Assert(SortedFish().First().Id==11&&SortedFish().Skip(1).First().Id==10,"rarest first");
  JournalWheel(-120);Assert(bpage==1,"wheel to page 2");JournalWheel(-360);Assert(bpage==2,"wheel stops at last page");JournalWheel(240);Assert(bpage==0,"wheel back to start");
  Press(new Point(206,129));Assert(orderMode==1&&SortedFish().First()==p.Bag.Last(),"sort by recency");
  Press(new Point(206,129));Assert(orderMode==2&&SortedFish().First().Grams==p.Bag.Max(c=>c.Grams),"sort by weight");
  Press(new Point(206,129));Assert(orderMode==3&&SortedFish().First().Value==p.Bag.Max(c=>c.Value),"sort by value");
  Press(new Point(206,129));Assert(orderMode==0,"cycle to rarity");
  p.Bag[2].Locked=p.Bag[5].Locked=true;DrawMenu();Press(new Point(221,385));Assert(p.Bag.Any(c=>c.Locked),"batch unlock first click no mutation");
  Press(new Point(221,385));Assert(p.Bag.All(c=>!c.Locked),"batch unlock keeps fish");
  Catch top=SortedFish().First();int coins=p.Coins;
  Press(new Point(240,225));Assert(p.Bag.Contains(top)&&confirm=="one","individual sale needs confirmation");
  JournalWheel(-120);Assert(confirm==""&&bpage==1,"wheel cancels pending sale");JournalWheel(120);
  Press(new Point(240,225));Press(new Point(240,225));
  Assert(p.Coins==coins+top.Value&&!p.Bag.Contains(top)&&p.Total==12,"individual sale preserves records");
  p.Bag[0].Locked=true;p.Bag[1].Displayed=true;p.Bag.Add(new Catch{Value=0,From="赠送"});
  p.Sale();Assert(p.Bag.Count==3,"protected, displayed and gifts excluded");
  LeaveRoom();CloseMenu();timer.Stop();
 }
}
}
