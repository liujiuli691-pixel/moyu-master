using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
namespace Tide {
static partial class Art {
 public static Bitmap HookMark(int size){
  var b=new Bitmap(size,size,PixelFormat.Format32bppArgb);
  using(Graphics g=Graphics.FromImage(b)){
   Quality(g);g.PixelOffsetMode=PixelOffsetMode.Default;g.ScaleTransform(size/32f,size/32f);
   using(var path=new GraphicsPath()){
    path.AddLine(23,11,23,19);
    path.AddBezier(23,19,23,32,5,32,5,19);
    path.AddLine(5,19,5,16);
    var barb=new[]{new PointF(3.3f,20),new PointF(4.9f,10),new PointF(12,17.6f),new PointF(7,17.3f),new PointF(6.4f,20)};
    using(var edge=new Pen(C(0x673817),7.4f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
    using(var gold=new Pen(C(0xffc135),4.9f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
    using(var fill=new SolidBrush(C(0xffd047))){
     g.DrawPath(edge,path);g.DrawEllipse(edge,18.8f,3.5f,8.4f,8.4f);
     edge.Width=2.5f;g.DrawPolygon(edge,barb);
     g.DrawPath(gold,path);g.FillPolygon(fill,barb);
     gold.Width=3.8f;gold.Color=C(0xffdb60);g.DrawEllipse(gold,18.8f,3.5f,8.4f,8.4f);
     Line(g,0xffe987,1.4f,21.9f,14,21.9f,20);
    }
   }
  }return b;
 }
 public static Icon TrayHook(){
  int size=Math.Max(16,SystemInformation.SmallIconSize.Width);
  using(Bitmap b=HookMark(size)){
   IntPtr h=b.GetHicon();
   try{using(Icon c=Icon.FromHandle(h))return (Icon)c.Clone();}
   finally{DestroyIcon(h);}
  }
 }
}
}
