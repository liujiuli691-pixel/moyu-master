using System;
using System.Drawing;
using System.Windows.Forms;
namespace Tide {
partial class App {
 int ignored;
 bool meeting;
 DateTime returnAt;
 bool Subtle {get{return bite&&ignored>=2;}}
 void BeginBite(){
  bite=true;Net("BITE");remain=p.HookSeconds;
  if(p.Total!=0||p.IntroShown||p.DoNotDisturb||Subtle)return;
  p.IntroShown=true;SaveSoon();
  ShowMsg(p.Precise?"咬钩啦！点鱼竿或浮漂提竿":"咬钩啦！点竿和线之间即可提竿",null,5);
 }
 void OfficeTick(DateTime utc){
  if(closed)return;
  if(meeting&&hidden&&utc>=returnAt)Toggle();
  if(receipt50!=null&&!CanUndo50()){
   receipt50=null;
   if(open&&tab==2&&held==null)DrawMenu();else if(!open&&!hidden)DrawShelf();
  }
  RequestWrite(false);
 }
 void TrayState(){
  if(tray==null)return;
  tray.Text=meeting?"摸鱼大师 · 会议暂停 · 双击恢复":hidden?"摸鱼大师 · 已隐藏 · 双击恢复":
    "摸鱼大师 · 双击隐藏或恢复";
 }
 void StartMeeting(int minutes){
  if(closed)return;
  if(!hidden)Toggle();
  meeting=true;returnAt=minutes==0?DateTime.MaxValue:DateTime.UtcNow.AddMinutes(minutes);TrayState();
 }
 void AddOfficeTray(ContextMenuStrip strip){
  var pause=new ToolStripMenuItem("会议暂停");
  pause.DropDownItems.Add("暂停 30 分钟",null,delegate{StartMeeting(30);});
  pause.DropDownItems.Add("暂停 60 分钟",null,delegate{StartMeeting(60);});
  pause.DropDownItems.Add("直到手动恢复",null,delegate{StartMeeting(0);});
  strip.Items.Add(pause);strip.Items.Add(new ToolStripSeparator());
  strip.Opening+=delegate{
   strip.Items[0].Text=meeting?"结束会议暂停":hidden?"恢复垂钓":"隐藏游戏";
   pause.Text=!meeting?"会议暂停":returnAt==DateTime.MaxValue?"暂停中 · 手动恢复":"暂停至 "+returnAt.ToLocalTime().ToString("HH:mm");
  };
 }
 void Office(Graphics g){
  Art.T(g,"办公设置",22,110,210,35,18,Ink,true);
  Button(g,"返回偏好",461,113,107,29,delegate{Go(6);},Fog,Ink,12);
  Card(g,18,149,553,108,Light);
  Art.T(g,"提竿范围",32,155,132,26,14,Ink,true);
  Art.T(g,p.Precise?"只点鱼竿或浮漂，鱼线不接收点击":"咬钩时，点击右图青色区域就能提竿",32,181,336,24,12,Muted);
  Button(g,"仅竿和浮漂",168,211,130,34,delegate{p.Precise=true;Note("只点鱼竿或浮漂就能收鱼。");},p.Precise?Teal:Paper,p.Precise?Paper:Ink);
  Button(g,"竿线扇区",31,211,130,34,delegate{p.Precise=false;Note("仅在咬钩时扩大范围。等待时仍可点击背后的窗口。");},!p.Precise?Teal:Paper,!p.Precise?Paper:Ink);
  Art.R(g,0xdfece6,355,156,207,94,11);
  var state=g.Save();g.TranslateTransform(373,125);g.ScaleTransform(.75f,.75f);
  Art.Rig(g,p,true,.2,0,false,2,!p.Precise,fixedRod:p.Precise,outline:true);
  g.Restore(state);state=g.Save();g.TranslateTransform(373,125);g.ScaleTransform(.75f,.75f);
  Art.Rig(g,p,true,.2,0,true,2,fixedRod:p.Precise,subtle:false);
  g.Restore(state);
  Button(g,p.EdgeChat?"底边聊天   开":"底边聊天   关",18,265,272,38,delegate{
   p.EdgeChat=!p.EdgeChat;Note(p.EdgeChat?"同钓时，鼠标停在屏幕底边中央即可显示入口。":"双击自己的小猫或点同钓页的发消息。");
  },p.EdgeChat?Mint:Fog,p.EdgeChat?Teal:Muted);
  Button(g,p.QuietCat?"猫咪动作   关":"猫咪动作   开",299,265,272,38,delegate{
   p.QuietCat=!p.QuietCat;emoteUntil=0;RestEyes();Note(p.QuietCat?"已暂停猫咪动作和猫叫，保留咬钩提醒。":"已恢复眼神跟随和摸猫动作。");
  },p.QuietCat?Fog:Mint,p.QuietCat?Muted:Teal);
  Card(g,18,312,553,95,Light);
  Art.T(g,"会议暂停",32,317,156,29,15,Ink,true);
  Art.T(g,"隐藏全部画面，暂停计时，不消耗猫粮",175,318,379,27,12,Muted,false,2);
  Button(g,"30 分钟",30,354,167,40,delegate{StartMeeting(30);},Teal,Paper);
  Button(g,"60 分钟",208,354,167,40,delegate{StartMeeting(60);},Mint,Teal);
  Button(g,"直到手动恢复",386,354,171,40,delegate{StartMeeting(0);},Mint,Teal);
 }
}
}
