using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
namespace Tide {
partial class App {
 // The tool window never activates. Observe mouse-down only while it is visible;
 // never capture, suppress, forward or replay an outside click.
 [StructLayout(LayoutKind.Sequential)]
 struct MouseDevice {
  public ushort Page, Usage;
  public uint Flags;
  public IntPtr Target;
 }
 [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(
   ref MouseDevice device, uint count, uint size);
 [DllImport("user32.dll")] static extern uint GetRawInputData(
   IntPtr input, uint command, IntPtr dest, ref uint length, uint headerSize);
 [DllImport("user32.dll")] static extern uint GetMessagePos();

 bool observingMouse;
 readonly Timer fallback = new Timer { Interval=15 };
 MouseButtons previousButtons;
 void InitDismiss(){
  menu.RawMouse=OnMenuMouse;
  menu.MouseWheel+=delegate(object o,MouseEventArgs e){
   if(!observingMouse&&menu.Actual.Contains(Cursor.Position))JournalWheel(e.Delta);
  };
  fallback.Tick+=delegate{
   MouseButtons held=Control.MouseButtons;
   MouseButtons pressed=held & ~previousButtons;
   previousButtons=held;
   if(pressed!=MouseButtons.None) DismissAt(Cursor.Position);
  };
 }
 void ObserveOutside(){
  if(observingMouse||fallback.Enabled)return;
  var d=new MouseDevice {Page=1,Usage=2,Flags=0x100,Target=menu.Handle};
  observingMouse=RegisterRawInputDevices(ref d,1,(uint)Marshal.SizeOf(d));
  if(!observingMouse){previousButtons=Control.MouseButtons;fallback.Start();}
 }
 void StopOutside(){
  fallback.Stop();
  if(!observingMouse)return;
  var d=new MouseDevice {Page=1,Usage=2,Flags=1,Target=IntPtr.Zero};
  RegisterRawInputDevices(ref d,1,(uint)Marshal.SizeOf(d));
  observingMouse=false;
 }
 void OnMenuMouse(IntPtr data){
  if((!open&&!actions50.Visible&&!shelf50.Visible)||hidden||closed||!observingMouse)return;
  uint header=(uint)(8+2*IntPtr.Size), size=header+24;
  IntPtr buffer=Marshal.AllocHGlobal((int)size);
  try {
   if(GetRawInputData(data,0x10000003,buffer,ref size,header)!=header+24)return;
   if(Marshal.ReadInt32(buffer)!=0)return;
   int flags=Marshal.ReadInt16(buffer,(int)header+4);
   if((flags&0x555)==0)return;
   uint at=GetMessagePos();
   var pt=new Point(unchecked((short)at),unchecked((short)(at>>16)));
   // The passive journal only observes wheel input while it is open and hovered.
   if((flags&0x400)!=0&&!open&&!shelfDrag&&!actions50.Visible&&shelf50.Visible&&shelf50.Actual.Contains(pt)&&WindowFromPoint(pt)==shelf50.Handle)
    WheelShelf(Marshal.ReadInt16(buffer,(int)header+6));
   if((flags&0x400)!=0&&menu.Visible&&menu.Actual.Contains(pt)&&WindowFromPoint(pt)==menu.Handle)
    JournalWheel(Marshal.ReadInt16(buffer,(int)header+6));
   if((flags&0x155)!=0)DismissAt(pt);
  } finally {Marshal.FreeHGlobal(buffer);}
 }
 void DismissAt(Point screen){
  if(actions50.Visible&&!actions50.Actual.Contains(screen))DismissActions();
  if(!open||closed||hidden||!menu.Visible)return;
  if(edit!=null&&edit.Bounds.Contains(screen))return;
  IntPtr hit=WindowFromPoint(screen);
  if(hit==menu.Handle||hit==rig.Handle||held!=null||OnFish(hit))return;
  // The rig already handles cat clicks and drag. Avoid closing twice on mouse-up.
  if(down)return;
  CloseMenu();
 }
}
}
