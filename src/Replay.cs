using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.IO;
namespace Tide{
partial class App{
 readonly System.Windows.Forms.Timer showTimer=new System.Windows.Forms.Timer();
 readonly Stopwatch showing=new Stopwatch();
 Layer duo;
 void StopDuo(){showTimer.Stop();showing.Reset();if(duo!=null){duo.Dispose();duo=null;}}
 void Demo(){
 if(hidden||closed||room!=null)return;
 if(open)CloseMenu();
 StopDuo();rig.Hide();fx.Hide();toast.Hide();friends.Hide();timer.Stop();notice=0;
 duo=new Layer(true);showTimer.Interval=40;showTimer.Tick-=Advance;showTimer.Tick+=Advance;
 showing.Start();showTimer.Start();Advance(null,null);}
 void Advance(object sender,EventArgs e){
 double d=showing.Elapsed.TotalSeconds;
 if(d>19||closed||hidden){StopDuo();if(!hidden&&!closed){last=clock.Elapsed.TotalSeconds;Render();timer.Start();}return;}
 Rectangle r=Work;using(Bitmap b=DuoFrame(d,false))duo.Put(b,new Point(r.Right-860,r.Bottom-422));}
}
}