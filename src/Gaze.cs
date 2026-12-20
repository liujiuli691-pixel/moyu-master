using System;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace Tide {
partial class App {
 float gazeX,gazeY,interest;
 bool following,movingEyes;
 void RestEyes(){gazeX=gazeY=interest=0;following=movingEyes=false;}
 void FollowPointer(Point cursor,double dt){
  if(closed||hidden||open||p.QuietCat||p.NoCat||down||lift>0||edit!=null||
    CurrentGesture==CatGesture.Rub||CurrentGesture==CatGesture.Tap||elapsed<emoteUntil){
   RestEyes();return;
  }
  float x=(cursor.X-origin.X)/Scale;
  float dx=(p.Left?222-x:x)-155,dy=(cursor.Y-origin.Y)/Scale-105;
  double radius=Math.Sqrt(dx*dx+dy*dy);
  following=radius<(following?105:92);
  float k=following?(float)(1/Math.Sqrt(dx*dx+dy*dy+13*13)):0;
  float amount=(float)(1-Math.Exp(-Math.Min(.07,dt)*(following?15:8)));
  gazeX+=(dx*k-gazeX)*amount;gazeY+=(dy*k-gazeY)*amount;
  interest+=((following?1:0)-interest)*amount;
  if(!following&&interest<.03f){RestEyes();return;}
  movingEyes=Math.Abs(dx*k-gazeX)+Math.Abs(dy*k-gazeY)>.035||Math.Abs((following?1:0)-interest)>.035;
 }
}
static partial class Art {
 // Centers measured in each sprite's own frame, before mirroring and DPI scaling.
 static readonly float[,] eyeCenters={
  {93,182,177,181},{139,154,219,168},{126,151,206,168},
  {116,163,195,179},{124,145,198,166},{119,149,196,168},{111,143,192,162}
 };
 static void PetEyes(Graphics g,Player p,int pose,float height,float yTop,float lookX,float lookY,float focus){
  if(focus<.02f||(pose!=0&&pose!=6))return;
  bool suit=p.Cat!=0,paw=!suit&&pose==6;
  float w=suit?512:paw?480:538,h=suit?512:paw?476:592;
  float sc=Math.Min((suit?82:85)/w,height/h);
  float x0=128+((suit?82:85)-w*sc)*.5f,y0=yTop+(height-h*sc)*.5f;
  int alpha=(int)(255*Math.Min(1,focus));
  for(int i=0;i<2;i++){
   float x=x0+sc*(paw?(i==0?118:172):eyeCenters[p.Cat,2*i]);
   float y=y0+sc*(paw?(i==0?244:228):eyeCenters[p.Cat,2*i+1]);
   float rx=suit?(i==0?2.1f:2.65f):i==0?1.58f:2.15f,ry=suit?2.85f:2.35f;
   int iris=!suit?0xf6b348:p.Cat==2||p.Cat==6?0x86bcf2:p.Cat==3?0xffbd63:0xc2c966;
   using(var rim=new SolidBrush(Color.FromArgb(alpha,36,28,39)))
   using(var ring=new SolidBrush(Color.FromArgb(alpha,C(iris))))
   using(var shine=new SolidBrush(Color.FromArgb(alpha,255,255,245))){
    g.FillEllipse(rim,x-rx-.4f,y-ry-.4f,2*rx+.8f,2*ry+.8f);
    g.FillEllipse(ring,x-rx,y-ry,2*rx,2*ry);
    float px=x+lookX*rx*.5f,py=y+lookY*ry*.38f;
    g.FillEllipse(rim,px-rx*.53f,py-ry*.68f,rx*1.06f,ry*1.36f);
    g.FillEllipse(shine,px-.95f,py-1.32f,1.18f,1.18f);
   }
  }
 }
}
}
