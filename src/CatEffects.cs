using System;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace Tide {
enum CatGesture { None, Peek, Rub, Tap }
static partial class Art {
 // Gesture art is on the passive effects layer, so it never takes a desktop click.
 static void CueLine(Graphics g,PointF a,PointF b,Color ink,int alpha){
  using(var rim=new Pen(Color.FromArgb(alpha,90,58,31),4f){StartCap=LineCap.Round,EndCap=LineCap.Round})
  using(var p=new Pen(Color.FromArgb(alpha,ink),2.5f){StartCap=LineCap.Round,EndCap=LineCap.Round}){
   g.DrawLine(rim,a,b);g.DrawLine(p,a,b);
  }
 }
 static void NoteMark(Graphics g,float x,float y,float z,int col,int alpha){
  var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(z,z);
  using(var edge=new Pen(Color.FromArgb(alpha,30,58,69),4f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
  using(var pen=new Pen(Color.FromArgb(alpha,C(col)),2.3f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
  using(var head=new SolidBrush(pen.Color))
  using(var outline=new SolidBrush(edge.Color)){
   var stem=new[]{new PointF(1,4),new PointF(1,-6),new PointF(6,-4)};
   g.DrawLines(edge,stem);g.FillEllipse(outline,-6,1,9,7);
   g.DrawLines(pen,stem);g.FillEllipse(head,-5,2,7,5);
  }
  g.Restore(state);
 }
 static void CatSignals(Graphics g,CatGesture cue,double t){
  if(cue==CatGesture.None)return;
  float u=(float)Math.Min(1,t/(cue==CatGesture.Peek?.83:cue==CatGesture.Rub?1.45:1.24));
  int alpha=(int)(255*Math.Min(1,(1-u)*4.5));
  if(cue==CatGesture.Peek){
   float d=2*(float)Math.Sin(u*Math.PI);
   CueLine(g,new PointF(144,76),new PointF(139-d,71-d),C(0xffdb79),alpha);
   CueLine(g,new PointF(152,72),new PointF(151,66-d),C(0xffdb79),alpha);
   CueLine(g,new PointF(137,84),new PointF(133-d,83),C(0xffdb79),alpha);return;
  }
  if(cue==CatGesture.Rub){
   float sway=2.4f*(float)Math.Sin(2*Math.PI*u);
   NoteMark(g,149+sway,80-16*u,.87f,0x74e5d6,alpha);
   if(u>.12f)NoteMark(g,169-sway,73-13*u,.72f,0xffd582,alpha);
   return;
  }
  float rise=(float)(1-Math.Pow(1-u,2));
  float size=.8f+.24f*(float)Math.Sin(Math.Min(1,u*3)*Math.PI)+.1f*rise;
  var st=g.Save();g.TranslateTransform(175+2*(float)Math.Sin(6*u),66-20*rise);g.ScaleTransform(size,size);
  using(var heart=new GraphicsPath()){
   heart.AddBezier(0,8,-19,-4,-6,-14,0,-6);
   heart.AddBezier(0,-6,6,-14,19,-4,0,8);heart.CloseFigure();
   using(var color=new SolidBrush(Color.FromArgb(alpha,244,82,111)))
   using(var edge=new Pen(Color.FromArgb(alpha,255,238,210),1.4f))
   using(var gleam=new SolidBrush(Color.FromArgb(alpha,255,212,209))){
    g.FillPath(color,heart);g.DrawPath(edge,heart);g.FillEllipse(gleam,-6,-6,3.2f,2.5f);
   }
  }
  g.Restore(st);
 }
}
}
