using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Concurrent;
using System.Drawing;
using System.Net;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace Tide {
partial class App {
 [DllImport("user32.dll",EntryPoint="PostMessageW")]
 static extern bool SendTestKey(IntPtr handle,int code,IntPtr key,IntPtr flags);
 static bool WaitForUI(Func<bool> done){
  var clock=Stopwatch.StartNew();
  while(clock.ElapsedMilliseconds<5000){
   Application.DoEvents();if(done())return true;System.Threading.Thread.Sleep(10);
  }
  return false;
 }
 void TestChatFlow(string root){
  if(open)CloseMenu();
  timer.Stop();saves=null;chatOff=false;StopOutside();p=new Player{Nickname="蓝湾",Zoom=100};Reposition();Render();
  using(var master=new Room())using(var witness=new Room()){
   var host=new ConcurrentQueue<string>();var observer=new ConcurrentQueue<string>();
   master.Receive=host.Enqueue;master.Failed=host.Enqueue;witness.Receive=observer.Enqueue;witness.Failed=observer.Enqueue;
   master.SetName("船长");master.Create(IPAddress.Loopback);OpenMenu(7);StopOutside();StartRoom(master.Invite);
   try{
    Assert(WaitForUI(()=>ChatReady()&&room.Me==1&&seats.Contains(1)),"real editor ready as network guest");
    witness.SetName("水手");witness.Join(master.Invite);
    Assert(WaitForUI(()=>seats.Contains(2)&&observer.Contains("JOIN|2")),"second guest sees the same room");
    Assert(open&&tab==7&&ChatReady(),"room page ready open="+open+" tab="+tab+" active="+ChatReady());
    Press(new Point(442,387));Assert(edit!=null&&input.CanFocus,"room composer focused on chat editor="+(edit!=null)+" active="+ChatReady()+" status="+status);
    input.Text="你好，今天钓什么？";
    Assert(SendTestKey(input.Handle,0x100,(IntPtr)Keys.Return,(IntPtr)1),"queue native Enter in the game editor");
    string code="MSG|1|CHAT|你好，今天钓什么？";
    Assert(WaitForUI(()=>edit==null&&host.Contains(code)&&observer.Contains(code)&&history.Any(h=>h.EndsWith("今天钓什么？"))),"native Enter reaches host, sender and third user");
    Assert(ChatLabel()=="已发到房间"&&history.Count==1&&host.Count(h=>h==code)==1&&observer.Count(h=>h==code)==1,"one room echo and one copy per peer");
    Shot31(root,"room-confirm");
    Press(new Point(442,387));input.Text="第二条🐟";edit.AcceptButton.PerformClick();
    Assert(WaitForUI(()=>history.Count==2&&observer.Contains("MSG|1|CHAT|第二条🐟")&&sentLines.Count==0),"fast followup reaches peer, including emoji");
    CloseMenu();timer.Stop();SocialTick(null,null);
    Editor(false,true);input.Text="桌面小猫";SendChatEnter();
    Assert(WaitForUI(()=>observer.Contains("MSG|1|CHAT|桌面小猫")&&speech[1]!=null&&speech[1].Window.Visible&&speech[1].Text=="桌面小猫"),"desktop own bubble follows real room echo");
    master.Send("CHAT|小心浮漂");
    Assert(WaitForUI(()=>speech[0]!=null&&speech[0].Window.Visible&&speech[0].Text=="小心浮漂"&&history.Count==4),"independent host chat appears on the right cat");
    p.DoNotDisturb=true;ClearTips();witness.Send("CHAT|雾散了");
    Assert(WaitForUI(()=>history.Count==5&&history.Last().EndsWith("雾散了"))&&(speech[2]==null||!speech[2].Window.Visible),"quiet room logs actual peer without bubble");
    p.DoNotDisturb=false;
    sentLines.Add(new PendingLine{Text="还没收到确认",Until=0});PollChat(clock.Elapsed.TotalSeconds);
    Assert(draft=="还没收到确认"&&ChatLabel().Contains("未确认")&&history.Count==5,"timeout retains draft and never fakes delivery");
    Editor(false,true);Assert(input.Text==draft,"retry draft returns to the cat editor");EndEdit(false);
    sentLines.Add(new PendingLine{Text="甲",Until=0});sentLines.Add(new PendingLine{Text="乙",Until=0});
    PollChat(clock.Elapsed.TotalSeconds);Assert(draft=="甲"&&retryLines.Count==1,"multiple timeouts queued, no autosend");
    Editor(false,true);EndEdit(false);Editor(false,true);Assert(input.Text=="乙","next draft available after previous line");EndEdit(false);
   }finally{LeaveRoom();timer.Stop();}
   Assert(sentLines.Count==0&&chatResult==""&&draft=="","no pending chat leaks to another room");
  }
 }
}
}
