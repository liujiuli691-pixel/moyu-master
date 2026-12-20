using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Diagnostics;
namespace Tide {
partial class App:ApplicationContext{
 Player p;Saves saves;Random rng=new Random();
 Layer rig=new Layer(false),fx=new Layer(true),menu=new Layer(false),toast=new Layer(true);
 NotifyIcon tray; Icon hookIcon;System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 Stopwatch clock=Stopwatch.StartNew();
 double last,remain,elapsed,notice,lift,quiet;
 string msg="";Catch catchView;bool bite,open,hidden,closed,down,moved;volatile bool saveError;
 Point mouseStart,start,origin;int keyId;Keys activeHideKey;
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern IntPtr WindowFromPoint(Point p);
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,IntPtr l);
 [DllImport("user32.dll")]static extern int GetGuiResources(IntPtr process,uint type);
 static string folder=AppDomain.CurrentDomain.BaseDirectory;
 [STAThread] public static int Main(string[] args){
 if(args.Length>0&&args[0]=="--install")return GameInstaller.Install(args);
 bool updated=args.Length>=2&&args[0]=="--updated";
 bool test=args.Length>0&&args[0]=="--check";
 try{
 SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 bool own;using(Mutex m=new Mutex(true,test?"Local\\TideCheck01":"Local\\TideGame01",out own)){
 if(!own){if(!test&&!updated)MessageBox.Show("已在运行。双击托盘金色鱼钩显示或隐藏游戏。","摸鱼大师");return 2;}
 Art.Init();if(test){new App(true).CheckAll();return 0;}
 using(App a=new App(false)){
  if(args.Length==3&&args[0]=="--practice"||updated&&args.Length==4){
   int x,y;if(int.TryParse(args[args.Length-2],out x)&&int.TryParse(args[args.Length-1],out y)){
    a.OpenMenu(7);a.Practice(true);
    if(a.practice){
     var point=new Point(x,y);a.Place(point,Screen.FromPoint(new Point(x+a.RW/2,y+a.RH/2)).WorkingArea);
     a.CloseMenu();a.ShowMsg("练习港 · 双击小猫发消息 · 右键手册",null,3);
    }
   }
  }
  if(args.Length==1&&args[0]=="--preview50"){a.OpenMenu(7);a.Practice(true);a.TrialShelf();}
  if(args.Length==1&&args[0]=="--waters")a.OpenMenu(18);
  if(args.Length==1&&args[0]=="--tour"){a.OpenMenu(7);a.Practice(true);a.FullTour();}
  if(args.Length==1&&args[0]=="--room")a.OpenMenu(7);
  if(args.Length==1&&args[0]=="--office")a.OpenMenu(17);
  if(args.Length==1&&args[0]=="--settings")a.OpenMenu(6);
  if(updated)a.rig.BeginInvoke(new Action(delegate{GameInstaller.ReadySignal(args[1]);a.ShowMsg("已更新到 v"+localVersion.ToString(3),null,4);}));
  else if(args.Length>0&&args[0]=="--recovered")a.ShowMsg("更新未完成，已恢复原版本",null,5);
  Application.Run(a);}return 0;}
 }catch(Exception e){try{File.WriteAllText(Path.Combine(folder,"error.log"),e.ToString());}catch{}
 if(!test&&!updated)MessageBox.Show("无法继续运行。"+e.Message+"\n请查看游戏目录下的 error.log。","摸鱼大师");return 1;}}
 App(bool test){
 InitDismiss();SetupShelf();SetupPetTap();SetupDesk();HookSlider();SetupRoom();rig.MouseDown+=Down;rig.MouseMove+=Move;rig.MouseUp+=Up;rig.Toggle=OnHideHotkey;if(test){p=new Player();return;}
 saves=new Saves(Path.Combine(folder,"Save"));p=saves.Read();if(!SocialData.Id(p.Tag))p.Tag=SocialData.NewId();if(!Alias.Valid(p.Nickname))p.Nickname=Alias.Default();Reposition();
 RestoreHideKey();
 
 rig.MouseCaptureChanged+=delegate{if(!rig.Capture)down=false;};
 menu.MouseMove+=delegate(object sender,MouseEventArgs e){if(held!=null||sizing)return;int old=hits.FindIndex(h=>h.Box.Contains(pointer));pointer=e.Location;int n=hits.FindIndex(h=>h.Box.Contains(pointer));menu.Cursor=tab==2&&CardAt(pointer)!=null?Cursors.SizeAll:n>=0?Cursors.Hand:Cursors.Default;if(n!=old)DrawMenu();};
 menu.MouseLeave+=delegate{if(sizing)return;pointer=new Point(-1,-1);if(open)DrawMenu();};
 
 rig.Cursor=Cursors.Hand;
 tray=new NotifyIcon();hookIcon=Art.TrayHook();tray.Icon=hookIcon;tray.Text="摸鱼大师 · 双击隐藏或恢复";tray.DoubleClick+=delegate{Toggle();};
 ContextMenuStrip strip=new ContextMenuStrip();strip.Items.Add("隐藏 / 恢复",null,delegate{Toggle();});strip.Items.Add("打开钓鱼手册",null,delegate{if(hidden)Toggle();OpenMenu(0);});
 AddOfficeTray(strip);
 strip.Items.Add("免费换装 · 皮肤广场",null,delegate{Website(true);});
 strip.Items.Add("摸鱼大师官网 · 本地",null,delegate{Website(false);});
 strip.Items.Add("请小猫吃条鱼 · 自愿赞赏",null,delegate{Website(false,true);});
 strip.Items.Add("打开衣橱",null,delegate{if(hidden)Toggle();OpenMenu(10);});
 strip.Items.Add("一键收回桌面渔获",null,delegate{Recall(null);});
 strip.Items.Add("重置渔获位置",null,delegate{ResetShelf();});
 strip.Items.Add("移回主屏",null,delegate{if(hidden)Toggle();p.X=int.MinValue;Reposition();Save();Render();if(open)DrawMenu();});
 ToolStripMenuItem extras=new ToolStripMenuItem("试玩工具");
 extras.DropDownItems.Add("远水篇 · 全水域体验",null,delegate{if(hidden)Toggle();OpenMenu(7);if(room==null){Practice();FullTour();}else{Note("请先离开当前房间。");DrawMenu();}});
 extras.DropDownItems.Add("体验桌面渔获",null,delegate{if(hidden)Toggle();OpenMenu(7);if(room==null){Practice();TrialShelf();}else{Note("请先离开当前房间。");DrawMenu();}});
 extras.DropDownItems.Add("进入练习港 · 基础",null,delegate{if(hidden)Toggle();OpenMenu(7);if(room==null){Practice();DrawMenu();}else{Note(practice?"已经在练习港。":"请先离开当前房间。");DrawMenu();}});
 extras.DropDownItems.Add("双人演示  ·  19 秒",null,delegate{if(hidden)Toggle();if(room==null)Demo();else{OpenMenu(7);Note("请先离开当前房间。");DrawMenu();}});
 strip.Items.Add(extras);
 InitUpdates(strip);strip.Items.Add("保存并退出",null,delegate{Quit();});tray.ContextMenuStrip=strip;tray.Visible=true;
 ResetWait(5);Render();SyncDisplays();if(saves.Recovery||p.Total==0&&!p.IntroShown)ShowMsg(saves.Recovery?"已恢复备份存档":"左键摸猫 · 右键手册 · "+KeyText(),null,4.6);
 timer.Interval=120;timer.Tick+=Tick;last=clock.Elapsed.TotalSeconds;timer.Start();
 }

 void Quit(bool saved=false){if(closed)return;if(!saved)Save();if(saveError){Note("保存失败");ShowMsg("存档未写入，请检查磁盘。",null,6);if(MessageBox.Show("存档写入失败，仍要退出吗？","摸鱼大师",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;}
 closed=true;HideShelf();hoverTimer.Dispose();menuGuard.Dispose();updateTimer.Dispose();updateTip.Dispose();StopDuo();showTimer.Dispose();HideDisplays();StopOutside();fallback.Dispose();LeaveRoom();rack.Dispose();friends.Dispose();bubble.Dispose();chatHint.Dispose();networkClock.Dispose();timer.Stop();if(keyId!=0)Layer.UnregisterHotKey(rig.Handle,keyId);
 shelf50.Dispose();tip50.Dispose();actions50.Dispose();tray.Visible=false;tray.Dispose();hookIcon.Dispose();tapTimer.Dispose();DisposeTips();menu.Dispose();toast.Dispose();fx.Dispose();rig.Dispose();ExitThread();}
 void Toggle(){
 if(closed)return;meeting=false;CancelDrag();rig.Capture=false;HideUpdate();RestEyes();EndSize();if(!hidden)FlushPending();StopOutside();tapTimer.Stop();ClearPetMotion();recentSale=null;ClearTips();rack.Hide();hidden=!hidden;StopDuo();HideDisplays();EndEdit(true);friends.Hide();bubble.Hide();chatHint.Hide();Net(hidden?"IDLE":bite?"BITE":"WAIT");down=false;open=false;confirm="";notice=lift=0;last=clock.Elapsed.TotalSeconds;
 toast.Hide();menu.Hide();if(hidden){rig.Hide();fx.Hide();timer.Stop();}else{Reposition();Render();SyncDisplays();timer.Start();}TrayState();}
 float Scale{get{return Percent/100f;}}
 int RW{get{return (int)Math.Ceiling(222*Scale);}}int RH{get{return (int)Math.Ceiling(168*Scale);}}
 Rectangle Work{get{return Screen.FromPoint(new Point(origin.X+RW/2,origin.Y+RH/2)).WorkingArea;}}
 static int Clamp(int n,int min,int max){return Math.Max(min,Math.Min(max,n));}
 void Place(Point pos,Rectangle r){origin=new Point(Clamp(pos.X,r.Left,r.Right-RW),Clamp(pos.Y,r.Top,r.Bottom-RH));p.X=origin.X;p.Y=origin.Y;MoveParty(r);if(updateTip.Visible)updateTip.SlideTo(UpdateSpot());}
 void Reposition(){
 Rectangle r=Screen.PrimaryScreen.WorkingArea;
 if(p.X==int.MinValue)Place(new Point(r.Right-RW-24,r.Bottom-RH-10),r);
 else{Point pos=new Point(p.X,p.Y);Place(pos,Screen.FromPoint(new Point(pos.X+RW/2,pos.Y+RH/2)).WorkingArea);}}
 void Down(object sender,MouseEventArgs e){
 if(hidden)return;
 if(e.Button==MouseButtons.Right){tapTimer.Stop();if(open)CloseMenu();else OpenMenu(0);return;}
 if(e.Button!=MouseButtons.Left)return;ClearPetMotion();down=true;moved=false;start=origin;mouseStart=Cursor.Position;rig.Capture=true;}
 void Move(object sender,MouseEventArgs e){if(hidden)return;if(!down){if(tray!=null&&!open&&!hidden){FollowPointer(Cursor.Position,.025);if(movingEyes&&timer.Enabled)timer.Interval=32;}float sx=e.X/Scale;Stroke(p.Left?222-sx:sx,e.Y/Scale);return;}Point m=Cursor.Position;
 int dx=m.X-mouseStart.X,dy=m.Y-mouseStart.Y;if(!moved&&Math.Abs(dx)+Math.Abs(dy)<5)return;
 moved=true;tapTimer.Stop();notice=0;toast.Hide();if(open)CloseMenu();Place(new Point(start.X+dx,start.Y+dy),Screen.FromPoint(m).WorkingArea);Render();}
 void Up(object sender,MouseEventArgs e){
 if(!down||e.Button!=MouseButtons.Left)return;down=false;rig.Capture=false;
 if(moved){Save();return;}float x=e.X/Scale;if(p.Left)x=222-x;
 if(!p.NoCat&&(x>142||x>132&&e.Y/Scale<120)){if(open)CloseMenu();else CatTap(e.Location);return;}
 if(open){CloseMenu();return;}ignored=0;if(bite)Reel();else if(lift<=0)ShowMsg(p.Precise?"见涟漪后，点鱼竿或浮漂提竿":"见涟漪后，点竿线之间即可提竿",null,2.4);}
 void ResetWait(double seconds){
 bite=false;remain=seconds>0?seconds:new[]{60,30,6,180}[p.Mode]+rng.NextDouble()*new[]{120,30,6,300}[p.Mode];}
 void Reel(){
 ignored=0;
 if(p.Total>=3&&rng.Next(100)<7){
 bool pair=p.PairFound;var found=p.Salvage(rng.Next(10000));
 Save();Net("WAIT");lift=.42;ResetWait(0);RefreshShelf(true);
 string desc=found==null?"漂流箱 · 随身印记 +1":!pair&&p.PairFound?"成就 · 好事成双":p.FindCount[found.Curio]==1?"新奇物 · 已记入图鉴":"奇物已入篓";
 React(found!=null&&found.Rank>=4?2:3,2.3);ShowMsg(desc,found,3);timer.Interval=32;Render();return;}
 string report;Catch c=p.Reel(rng,out report);SendLanding(c);lift=.42;ResetWait(p.Total<=2?9:0);
 if(c!=null){ShareProfile();ShareRack();RefreshShelf(true);}Save();if(saveError)report="存档未写入，请检查磁盘";
 React(c==null?8:c.Form>0||Sea.Fish[c.Id].Rank>=4?2:3,2.3);ShowMsg(report,c,p.Mode==3?2:4);timer.Interval=32;Render();}
 void Tick(object sender,EventArgs e){
 double now=clock.Elapsed.TotalSeconds;double dt=Math.Min(1,now-last);last=now;
 if(hidden||open||closed)return;elapsed+=dt;ExpireUndo();
 if(notice>0){notice-=dt;if(notice<=0)toast.Hide();}
 if(tray!=null)FollowPointer(Cursor.Position,dt);
 if(down)return;
 if(lift>0)lift=Math.Max(0,lift-dt);
 remain-=dt;if(remain<=0){
 if(!bite)BeginBite();
 else{TimeoutReel();}}
 quiet+=dt;if(quiet>=6){quiet=0;Reposition();if(displays.Count!=0||shelf50.Visible&&!shelfDrag&&FitShelf(shelf50.Actual.Location)!=shelf50.Actual.Location)SyncDisplays();}
 timer.Interval=lift>0||movingEyes?32:CurrentGesture!=CatGesture.None?40:bite&&!Subtle?80:elapsed<emoteUntil?100:following?120:Subtle?240:p.Mode==0||p.Mode==3?360:240;Render();}
 Bitmap Sprite(bool passive){
 Bitmap b=new Bitmap(RW,RH,PixelFormat.Format32bppPArgb);using(Graphics g=Graphics.FromImage(b)){
 Art.Quality(g);g.ScaleTransform(Scale,Scale);Art.Rig(g,open&&tab==10?outfit:p,bite,elapsed,lift<=0?0:Math.Sin(Math.PI*lift/.42),passive,Pose(),!passive&&!open&&!p.Precise,CurrentGesture,GestureTime,gazeX,gazeY,interest,Subtle,p.Precise);if(passive&&lift>0&&catchView!=null&&p.Mode!=3)Jump(g,catchView,1-lift/.42);}return b;}
 void Jump(Graphics g,Catch c,double u){
 var st=g.Save();float x=(float)(38+74*u),y=(float)(139-72*u-65*4*u*(1-u));
 g.TranslateTransform(x,y);g.RotateTransform((float)(60-87*u));
 if(c.Form!=0){using(Pen q=new Pen(Art.C(c.Form==1?0xbcd8ef:c.Form==2?0xf3b746:0xa699e1),2)){g.DrawEllipse(q,-27,-17,54,34);}}
 Art.Fit(g,Art.ImageOf(c),-25,-16,50,32);g.Restore(st);}
 void Render(){if(hidden||closed)return;
 using(Bitmap b=Sprite(false))rig.Put(b,origin);using(Bitmap b=Sprite(true))fx.Put(b,origin);}
 void ShowMsg(string text,Catch c,double sec){
 if(hidden||open||closed)return;catchView=c;if(p.DoNotDisturb)return;msg=text;notice=sec;HideUpdate();
 int w=302,h=catchView==null?39:76;
 using(Bitmap b=new Bitmap(w,h,PixelFormat.Format32bppPArgb)){
 using(Graphics g=Graphics.FromImage(b)){Art.Quality(g);Art.R(g,Ink,0,0,w,h,15);
 if(c==null)Art.T(g,msg,5,0,w-10,h,13,Paper,true,1);
 else{Art.Fit(g,Art.ImageOf(c),6,5,91,63);Art.T(g,c.Title+"   "+Sea.Ranks[c.Rank],102,4,191,27,15,Gold,true);
 Art.T(g,c.Weight+"  ·  估价 "+c.Value+" 金",102,29,192,20,12,Paper);Art.T(g,msg,102,48,194,22,12,0xa8dfd1,true);}}
 Rectangle r=Work;int y=origin.Y-h+24;if(y<r.Top)y=origin.Y+RH;
 toast.Put(b,new Point(Clamp(origin.X+(RW-w)/2,r.Left,r.Right-w),Clamp(y,r.Top,r.Bottom-h)));}}
 void OpenMenu(int n){if(closed||hidden)return;ignored=0;HideShelf();HideUpdate();RestEyes();tapTimer.Stop();ClearPetMotion();ClearTips();StopDuo();lift=0;EndEdit(true);friends.Hide();rack.Hide();bubble.Hide();chatHint.Hide();open=true;timer.Stop();toast.Hide();notice=0;Go(n);Render();DrawMenu();ObserveOutside();}
 void CloseMenu(){if(!open)return;recentSale=null;EndSize();RequestWrite(true);open=false;StopOutside();CancelDrag();if(edit!=null)EndEdit(!editingNick);menu.Hide();SyncDisplays();confirm="";last=clock.Elapsed.TotalSeconds;Render();timer.Start();}
 void DrawMenu(){
 if(hidden||closed)return;Rectangle r=Work;int x=origin.X+RW/2-W/2,y=origin.Y-H+18;
 if(y<r.Top){y=origin.Y+RH;if(y+H>r.Bottom){x=origin.X+RW+W<r.Right?origin.X+RW:origin.X-W;y=origin.Y-H/2;}}
 journalRect=new Rectangle(Clamp(x,r.Left,r.Right-W),Clamp(y,r.Top,r.Bottom-H),W,H);
 if(tab==10)Render();SyncDisplays();using(Bitmap b=PaintMenu())menu.Put(b,journalRect.Location);}
}
}
