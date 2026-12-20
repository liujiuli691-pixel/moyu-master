using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
namespace Tide {
partial class App {
 readonly System.Windows.Forms.Timer updateTimer=new System.Windows.Forms.Timer{Interval=1000};
 readonly Layer updateTip=new Layer(false);
 DateTime checkAt=DateTime.UtcNow.AddSeconds(8),tipUntil,remindAt;
 Release available;
 bool checking,downloading,prepared;
 int percent;
 string updateStatus="",checkHint="点击下方按钮检查新版本。";
 static readonly Version localVersion=Release.VersionOf(Application.ExecutablePath);
 void InitUpdates(ContextMenuStrip strip){
  strip.Items.Add("检查更新  ·  "+localVersion.ToString(3),null,delegate{
   if(hidden)Toggle();OpenMenu(6);CheckFromMenu();
  });
  strip.Items.Add("切换勿扰模式",null,delegate{ToggleDnd();Save();if(open)DrawMenu();});
  updateTip.Cursor=Cursors.Hand;
  updateTip.MouseUp+=delegate(object sender,MouseEventArgs e){
   if(e.Button!=MouseButtons.Left||!updateTip.ClientRectangle.Contains(e.Location))return;
   if(e.Y<45){OpenMenu(15);return;}
   if(e.X<104){Later();return;}
   if(!downloading)StartUpdate();
  };
  updateTimer.Tick+=delegate{OfficeTick(DateTime.UtcNow);UpdateTick();};updateTimer.Start();
 }
 void HideUpdate(){if(!updateTip.IsDisposed&&updateTip.Visible)updateTip.Hide();}
 void Later(){
  remindAt=DateTime.UtcNow.AddHours(8);HideUpdate();if(open)Go(6);
 }
 void Dispatch(Action fn){
  if(closed||!rig.IsHandleCreated)return;
  try{rig.BeginInvoke(new Action(delegate{if(!closed)fn();}));}catch(InvalidOperationException){}
 }
 bool MayNotify(){
  return !closed&&!hidden&&!open&&!down&&!bite&&notice<=0&&!p.DoNotDisturb&&p.Mode!=3&&
   edit==null&&duo==null&&held==null&&(room==null||practice);
 }
 void UpdateTick(){
  DateTime now=DateTime.UtcNow;
  if(open&&tab==16&&p.Day!=null&&p.Day.Date!=Player.DayId(DateTime.Now))DrawMenu();
  if(!p.ManualUpdates&&!checking&&!downloading&&!prepared&&now>=checkAt)CheckUpdate(false);
  if(updateTip.Visible&&(!MayNotify()||now>=tipUntil))HideUpdate();
  if(available==null||p.ManualUpdates||!MayNotify()||remindAt>now||updateTip.Visible||downloading)return;
  tipUntil=now.AddSeconds(14);remindAt=now.AddDays(1);ShowUpdate();
 }
 Point UpdateSpot(){
  Rectangle r=Work;int y=origin.Y-81;
  if(y<r.Top)y=origin.Y+RH+3;
  return new Point(Clamp(CatCenter()-114,r.Left,r.Right-228),Clamp(y,r.Top,r.Bottom-79));
 }
 Bitmap UpdateCard(){
  var b=new Bitmap(228,79);
  using(Graphics g=Graphics.FromImage(b)){
   Art.Quality(g);Art.R(g,Ink,0,0,228,79,14);
   Art.T(g,downloading?"下载更新  "+percent+"%":prepared?"重启即可更新":"发现新版   v"+available.Version.ToString(3),12,3,207,22,13,Gold,true);
   Art.T(g,practice?"重启会重置本次练习":available.Description,12,23,205,20,11,Paper);
   Art.R(g,0x374863,9,46,86,26,8);Art.T(g,"稍后",9,46,86,26,12,Paper,true,1);
   Art.R(g,Mint,103,46,116,26,8);Art.T(g,downloading?"下载中":prepared?"重启更新":"更新并重启",103,46,116,26,12,Teal,true,1);
  }
  return b;
 }
 void ShowUpdate(){
  if(available==null||!MayNotify())return;
  using(var b=UpdateCard())updateTip.Put(b,UpdateSpot());
 }
 void CheckFromMenu(){
  Go(15);if(available==null)CheckUpdate(true);
  if(open)DrawMenu();
 }
 void OpenRelease(){
  try{Process.Start(new ProcessStartInfo(UpdateFeed.LatestPage){UseShellExecute=true});}
  catch{Note("浏览器未能打开，请从试玩说明中的发布页下载。");}
 }
 void CheckUpdate(bool manual){
  if(checking||downloading||prepared||(!manual&&p.ManualUpdates))return;
  checking=true;checkAt=DateTime.UtcNow.AddHours(6);
  Task.Run(delegate{
   Release info=null;string hint;
   try{
    var feed=new UpdateFeed(folder);info=feed.Latest();
    hint=info==null?"未找到本地更新清单。":info.Version<=localVersion?
     "目前已是最新版本。":"发现可用更新。";
   }catch(Exception){hint="无法获取可信的版本信息，可重试或手动下载。";}
   Dispatch(delegate{
    checking=false;checkHint=hint;
    if(!prepared&&!downloading){
     Release candidate=info!=null&&info.Version>localVersion?info:null;
     if(candidate!=null&&(available==null||candidate.Version!=available.Version)){remindAt=DateTime.MinValue;updateStatus="";}
     if(candidate==null||available==null||available.Version!=candidate.Version)HideUpdate();
     available=candidate;
    }
    if(open&&(tab==15||tab==6)&&edit==null&&!sizing&&held==null)DrawMenu();
   });
  });
 }
 void ToggleAutoCheck(){
  if(practice){Note("请退出练习后调整更新偏好。");return;}
  p.ManualUpdates=!p.ManualUpdates;
  if(p.ManualUpdates)HideUpdate();else checkAt=DateTime.UtcNow;
  Save();Note(p.ManualUpdates?"已关闭自动检查，随时可以手动检查。":"已开启自动检查，安装前会询问你。");
 }
 void UpdatePanel(Graphics g){
  Head(g,"版本更新","当前版本 v"+localVersion.ToString(3)+"   ·   Windows x64");
  Card(g,18,151,553,121,Mint);
  Art.T(g,checking?"正在检查更新…":available==null?"摸鱼大师  v"+localVersion.ToString(3):"可更新至  v"+available.Version.ToString(3),34,160,505,32,19,Teal,true);
  Art.T(g,checking?"稍等片刻，也可以继续垂钓。":available==null?checkHint:available.Description,34,196,512,27,13,Ink,true);
  string state=available==null?"手动升级前请保存退出，并备份整个 Save 文件夹。":
   downloading?"正在下载并校验  "+percent+"%":room!=null&&!practice?"同钓中，请先离开房间。":
   updateStatus!=""?updateStatus:practice?"重启会清空练习进度，个人存档不变。":"确认后下载，校验通过并保存进度后重启。";
  Art.T(g,state,34,229,509,30,12,Teal,true);
  Button(g,p.ManualUpdates?"自动检查   关":"自动检查   开",18,282,166,35,ToggleAutoCheck,p.ManualUpdates?Fog:Mint,p.ManualUpdates?Muted:Teal);
  Art.T(g,practice?"退出练习后可调整自动检查":p.ManualUpdates?"仅在你主动检查时连接发布页":"启动后及每 6 小时检查一次，确认后安装",194,282,370,35,12,Muted,false,2);
  Button(g,"手动下载完整包  ↗",18,325,269,34,OpenRelease,Blue,Ink);
  Button(g,checking?"检查中…":"再次检查",297,325,274,34,checking||downloading||prepared?null:(Action)delegate{CheckUpdate(true);},Fog,Muted);
  Button(g,available==null?"返回偏好":"稍后",18,368,159,37,Later);
  bool can=available!=null&&!checking&&!downloading&&(room==null||practice);
  Button(g,available==null?"暂无待安装更新":downloading?"正在下载…":prepared?"保存并重启":"下载并重启更新",188,368,383,37,can?(Action)StartUpdate:null,can?Teal:Fog,can?Paper:Muted);
 }
 void StartUpdate(){
  if(checking||downloading||available==null||closed||room!=null&&!practice)return;
  if(prepared){InstallNow();return;}
  downloading=true;percent=0;updateStatus="";
  if(updateTip.Visible)ShowUpdate();
  Release offer=available;string exe=Application.ExecutablePath;
  Task.Run(delegate{
   try{
    bool small;byte[] file=new UpdateFeed(folder).Download(offer,exe,delegate(int value){
     Dispatch(delegate{percent=value;if(updateTip.Visible)ShowUpdate();if(open&&tab==15)DrawMenu();});
    },out small);
    GameInstaller.Prepare(offer,folder,file);
    Dispatch(delegate{
     downloading=false;prepared=true;updateStatus="已校验 · 等待重启";
     if(!hidden&&(!open||tab==15)&&edit==null&&!down&&(!bite||open)&&(!p.DoNotDisturb||open)&&(room==null||practice))InstallNow();
     else{remindAt=DateTime.MinValue;if(open&&tab==15)DrawMenu();}
    });
   }catch(Exception){Dispatch(delegate{downloading=false;UpdateFailed();});}
  });
 }
 void UpdateFailed(){
  HideUpdate();updateStatus="未完成更新，已保留当前版本。可重试。";
  if(open&&tab==15)DrawMenu();else ShowMsg(updateStatus,null,4);
 }
 void InstallNow(){
  Save();if(saveError){UpdateFailed();return;}
  try{GameInstaller.HandOff(folder,practice?" "+origin.X+" "+origin.Y:"");}
  catch(Exception){UpdateFailed();return;}
  Quit(true);
 }
}
}
