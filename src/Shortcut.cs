using System;
using System.Drawing;
using System.Windows.Forms;
namespace Tide {
partial class App {
 // Legacy preset IDs remain readable. Only an explicitly saved new chord overrides F8.
 static Keys DesiredKey(Player player){
  Keys k=(Keys)player.HideKey;
  return UsableKey(k)?k:Keys.F8;
 }
 static bool UsableKey(Keys combo){
  if((combo&~(Keys.KeyCode|Keys.Control|Keys.Alt|Keys.Shift))!=0)return false;
  Keys key=combo&Keys.KeyCode,mods=combo&Keys.Modifiers;
  if(key==Keys.F12||key==Keys.F4&&(mods&Keys.Alt)!=0)return false;
  if(key>=Keys.F1&&key<=Keys.F24||key==Keys.Pause||key==Keys.Scroll)return true;
  if((mods&(Keys.Control|Keys.Alt))==0)return false;
  return key>=Keys.A&&key<=Keys.Z||key>=Keys.D0&&key<=Keys.D9||
    key>=Keys.NumPad0&&key<=Keys.NumPad9||key==Keys.Insert||key==Keys.Home||
    key==Keys.End||key>=Keys.Left&&key<=Keys.Down;
 }
 static string KeyName(Keys combo){
  Keys key=combo&Keys.KeyCode;
  string name=key>=Keys.D0&&key<=Keys.D9?((int)key-(int)Keys.D0).ToString():key==Keys.Scroll?"Scroll Lock":key.ToString();
  return ((combo&Keys.Control)!=0?"Ctrl+":"")+((combo&Keys.Alt)!=0?"Alt+":"")+
    ((combo&Keys.Shift)!=0?"Shift+":"")+name;
 }
 string KeyText(){return keyId==0?"托盘双击":KeyName(activeHideKey);}
 static uint NativeMods(Keys key){
  return (uint)(0x4000|((key&Keys.Alt)!=0?1:0)|((key&Keys.Control)!=0?2:0)|((key&Keys.Shift)!=0?4:0));
 }
 void ClearKey(){
  if(keyId!=0)Layer.UnregisterHotKey(rig.Handle,keyId);
  keyId=0;activeHideKey=Keys.None;
 }
 bool BindKey(Keys combo,bool commit=false){
  if(!UsableKey(combo))return false;
  bool same=keyId!=0&&activeHideKey==combo;
  int next=keyId==310?311:310;
  // Reserve the candidate first. Keep the previous registration until persistence succeeds.
  if(!same&&!Layer.RegisterHotKey(rig.Handle,next,NativeMods(combo),(uint)(combo&Keys.KeyCode)))return false;
  if(commit){
   int old=p.HideKey,legacy=p.Key;bool chosen=p.KeyChosen;
   p.HideKey=combo==Keys.F8?0:(int)combo;p.Key=3;p.KeyChosen=true;
   Save();
   if(saveError){
    p.HideKey=old;p.Key=legacy;p.KeyChosen=chosen;
    if(!same)Layer.UnregisterHotKey(rig.Handle,next);return false;
   }
  }
  if(!same){ClearKey();keyId=next;activeHideKey=combo;}
  return true;
 }
 void RestoreHideKey(){
  if(!BindKey(DesiredKey(p)))ClearKey();
 }
 string ApplyHideKey(Keys combo){
  if(!UsableKey(combo))return "请选择功能键，或用 Ctrl / Alt 搭配字母、数字。";
  if(!BindKey(combo,true))return saveError?"未能保存，原快捷键已保留。":KeyName(combo)+" 已被占用，请换一个键。";
  Note((practice?"本次练习使用 ":"已设置 ")+KeyName(combo)+"，按一次隐藏，再按一次恢复。");
  return null;
 }
 void OnHideHotkey(){
  var chooser=edit as ShortcutEditor;
  if(chooser!=null){if(keyId!=0)chooser.Record(activeHideKey);return;}
  Toggle();
 }
 void OpenKeyEditor(){
  if(edit!=null||!open||hidden||closed)return;
  confirm="";var box=new ShortcutEditor(this);edit=box;
  box.Location=new Point(journalRect.Left+(W-box.Width)/2,journalRect.Top+(H-box.Height)/2);
  box.Deactivate+=delegate{if(edit==box)EndEdit(false);};
  box.FormClosed+=delegate{if(edit==box)edit=null;};
  box.Show();if(edit==box)box.Activate();
 }
 sealed class ShortcutEditor:Form {
  readonly App app;
  readonly Rectangle cancel=new Rectangle(20,145,113,36),save=new Rectangle(141,145,239,36);
  internal Keys pending;internal string error="";
  public ShortcutEditor(App owner){
   app=owner;Text="快速隐藏 · 自定义";StartPosition=FormStartPosition.Manual;
   FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;AutoScaleMode=AutoScaleMode.None;
   DoubleBuffered=true;BackColor=Art.C(Ink);ClientSize=new Size(400,200);
   using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
    path.AddArc(0,0,30,30,180,90);path.AddArc(370,0,30,30,270,90);
    path.AddArc(370,170,30,30,0,90);path.AddArc(0,170,30,30,90,90);path.CloseFigure();
    Region=new Region(path);
   }
  }
  internal void Record(Keys combo){
   var key=combo&Keys.KeyCode;
   if(key==Keys.Escape){app.EndEdit(false);return;}
   if(key==Keys.Enter){Commit();return;}
   if(key==Keys.ControlKey||key==Keys.Menu||key==Keys.ShiftKey)return;
   if(UsableKey(combo)){pending=combo;error="";}
   else{pending=Keys.None;error=key==Keys.F12?"F12 为系统保留键，请换一个。":"请用功能键，或 Ctrl / Alt 加字母、数字。";}
   Invalidate();
  }
  void Commit(){
   if(pending==Keys.None)return;
   error=app.ApplyHideKey(pending)??"";
   if(error.Length>0){pending=Keys.None;Invalidate();return;}
   app.EndEdit(false);if(app.open)app.DrawMenu();
  }
  // Read the focused setup window only. No global keyboard hook is installed.
  protected override bool ProcessCmdKey(ref Message msg,Keys keyData){
   if(msg.Msg==0x100||msg.Msg==0x104){
    if((msg.LParam.ToInt64()&0x40000000L)==0)Record(keyData);return true;
   }
   return base.ProcessCmdKey(ref msg,keyData);
  }
  protected override void OnKeyDown(KeyEventArgs e){
   e.SuppressKeyPress=true;Record(e.KeyData);
  }
  protected override void OnMouseMove(MouseEventArgs e){
   Cursor=cancel.Contains(e.Location)||pending!=Keys.None&&save.Contains(e.Location)?Cursors.Hand:Cursors.Default;
  }
  protected override void OnMouseUp(MouseEventArgs e){
   if(e.Button!=MouseButtons.Left)return;
   if(cancel.Contains(e.Location))app.EndEdit(false);
   else if(save.Contains(e.Location))Commit();
  }
  protected override void OnPaint(PaintEventArgs e){
   Graphics g=e.Graphics;Art.Quality(g);
   Art.T(g,"快速隐藏",20,10,132,34,17,Paper,true);
   Art.T(g,"当前  "+app.KeyText(),144,11,235,32,12,Gold,true,2);
   Art.R(g,Paper,20,49,360,51,11);
   Art.T(g,pending==Keys.None?"请按下新的快捷键":KeyName(pending),25,49,350,51,pending==Keys.None?15:20,pending==Keys.None?Muted:Teal,true,1);
   Art.T(g,error.Length!=0?error:pending==Keys.None?"支持功能键，或 Ctrl / Alt 加字母、数字":"回车保存，Esc 取消。也可以重新按键。",12,103,376,36,12,error.Length!=0?Gold:Paper,false,1);
   Art.R(g,0x3b4c68,20,145,113,36,9);Art.T(g,"取消",20,145,113,36,13,Paper,true,1);
   Art.R(g,pending==Keys.None?0x354562:Gold,141,145,239,36,9);
   Art.T(g,"保存快捷键",141,145,239,36,13,pending==Keys.None?0xb2c0d4:Ink,true,1);
  }
 }
}
}
