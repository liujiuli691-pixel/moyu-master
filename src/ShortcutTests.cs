using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Tide {
partial class App {
 void CheckHideKey(string root){
  ClearKey();p=new Player{Nickname="钓友小满",Zoom=100,Key=2,Coins=131};
  saves=new Saves(Path.Combine(root,"hotkeys"));saves.Write(p);Reposition();
  Assert(DesiredKey(new Player())==Keys.F8&&DesiredKey(p)==Keys.F8&&DesiredKey(new Player{Key=0,KeyChosen=true})==Keys.F8,"F8 replaces legacy defaults");
  Assert(!UsableKey(Keys.A)&&!UsableKey(Keys.Shift|Keys.B)&&!UsableKey(Keys.Space)&&!UsableKey(Keys.Enter)&&!UsableKey(Keys.F12)&&!UsableKey(Keys.Alt|Keys.F4),"plain typing and reserved shortcuts rejected");
  Assert(UsableKey(Keys.F9)&&UsableKey(Keys.Control|Keys.Shift|Keys.D5)&&KeyName(Keys.Control|Keys.Shift|Keys.D5)=="Ctrl+Shift+5"&&NativeMods(Keys.Control|Keys.Shift|Keys.D5)==0x4006,"chord display and Windows modifiers");
  RestoreHideKey();bool f8=keyId!=0;
  OpenMenu(6);Shot31(root,"hotkeys");
  Assert(hits.Count(h=>h.Box.Y==321&&h.Box.X>=300)==2,"quick hide has only F8 and custom");
  if(f8){
   Press(new Point(371,335));Assert(activeHideKey==Keys.F8&&p.HideKey==0&&p.Key==3,"F8 preset selection");
  }else Assert(KeyText()=="托盘双击","busy F8 leaves tray usable without hijacking another preset");
  string original=File.ReadAllText(saves.FileName);draft="保留草稿";
  Press(new Point(487,338));var box=edit as ShortcutEditor;
  Assert(box!=null&&box.Visible,"custom shortcut dialog opens");
  using(var bmp=new Bitmap(box.Width,box.Height)){box.DrawToBitmap(bmp,box.ClientRectangle);bmp.Save(Path.Combine(root,"shortcut.png"));}
  box.Record(Keys.Y);Assert(box.pending==Keys.None&&box.error!="","invalid key shows help");
  box.Record(Keys.Control|Keys.Alt|Keys.M);
  Assert(box.pending==(Keys.Control|Keys.Alt|Keys.M)&&File.ReadAllText(saves.FileName)==original,"preview does not change saved key");
  using(var bmp=new Bitmap(box.Width,box.Height)){box.DrawToBitmap(bmp,box.ClientRectangle);bmp.Save(Path.Combine(root,"candidate.png"));}
  box.Record(Keys.Escape);
  Assert(edit==null&&open&&draft=="保留草稿"&&File.ReadAllText(saves.FileName)==original,"cancel restores original and preserves chat");
  Keys sample=Keys.Control|Keys.Alt|Keys.Shift|Keys.F23;
  Press(new Point(492,338));box=(ShortcutEditor)edit;box.Record(sample);box.Record(Keys.Enter);
  Assert(edit==null&&keyId!=0&&activeHideKey==sample&&DesiredKey(saves.Read())==sample&&saves.Read().Coins==131,"custom commit stores actual shortcut without changing coins");
  int first=keyId;
  Press(new Point(492,338));box=(ShortcutEditor)edit;
  SendMessage(rig.Handle,0x312,(IntPtr)keyId,IntPtr.Zero);
  Assert(box.pending==sample&&open&&!hidden,"old chord in editor previews instead of hiding");
  {
   var busy=Keys.Control|Keys.Shift|Keys.Alt|Keys.F24;
   Assert(Layer.RegisterHotKey(fx.Handle,329,NativeMods(busy),(uint)Keys.F24),"reserve test chord temporarily");
   try{
    box.Record(busy);box.Record(Keys.Enter);
    Assert(edit==box&&box.error.Contains("占用")&&keyId==first&&activeHideKey==sample&&DesiredKey(saves.Read())==sample,"registration conflict retains old hotkey and save");
   }finally{Layer.UnregisterHotKey(fx.Handle,329);}
  }
  Assert(SendTestKey(box.Handle,0x100,(IntPtr)Keys.F20,(IntPtr)1)&&WaitForUI(()=>box.pending==Keys.F20),"focused custom editor captures native key event");
  box.Record(Keys.Enter);Assert(edit==null&&activeHideKey==Keys.F20&&keyId!=first,"replacement succeeds after conflict");
  ClearKey();p=saves.Read();RestoreHideKey();Assert(keyId!=0&&activeHideKey==Keys.F20,"restore selected shortcut after reload");
  SendMessage(rig.Handle,0x312,(IntPtr)keyId,IntPtr.Zero);Assert(hidden&&!rig.Visible&&!menu.Visible,"custom hotkey hides menu and rig");
  SendMessage(rig.Handle,0x312,(IntPtr)keyId,IntPtr.Zero);timer.Stop();Assert(!hidden&&rig.Visible,"custom hotkey restores game");
  OpenMenu(6);Shot31(root,"hotkeys-custom");Press(new Point(350,335));
  if(f8)Assert(activeHideKey==Keys.F8&&DesiredKey(saves.Read())==Keys.F8,"restore default F8 after customization");
  else Assert(activeHideKey==Keys.F20&&status.Contains("占用"),"F8 conflict keeps custom binding");
  CloseMenu();timer.Stop();ClearKey();saves=null;draft="";
 }
}
}
