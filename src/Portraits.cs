using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
namespace Tide {
static partial class Art {
 static Queue<int> portraitOrder=new Queue<int>(),formOrder=new Queue<int>();
 internal static Bitmap Portrait(int id){
  if(Fish[id]!=null)return Fish[id];
  if(portraitOrder.Count>=112){int old=portraitOrder.Dequeue();Fish[old].Dispose();Fish[old]=null;}
  Fish[id]=DrawSpecies(id);portraitOrder.Enqueue(id);return Fish[id];
 }
 static int Mix(int x,int y,double t){
  int result=0;
  for(int i=0;i<24;i+=8)result|=(int)(((x>>i)&255)*(1-t)+((y>>i)&255)*t)<<i;
  return result;
 }
 static void Fin(Graphics g,int col,params int[] pts){
  var a=new Point[pts.Length/2];for(int i=0;i<a.Length;i++)a[i]=new Point(pts[2*i],pts[2*i+1]);
  using(var b=new SolidBrush(C(col)))g.FillPolygon(b,a);
  using(var pen=new Pen(C(Mix(col,0x142b44,.64)),2){LineJoin=LineJoin.Round})g.DrawPolygon(pen,a);
 }
 static Bitmap DrawSpecies(int id){
  int[] hues={0x4473a0,0xe7723b,0x57933f,0xa84a64,0x4b978c,0xd19b43,0x547194,0x755087,0x33637b,0x599cb0,0x5e8370,0xbd5b43};
  var f=Sea.Fish[id];int a=f.Area,s=Sea.Kind(id),parent=Sea.Root(id),type=Sea.SkinType(f.Name);
  var rnd=new Random(parent*703+239);int tone=Mix(hues[rnd.Next(hues.Length)],Sea.Tint[a],.35);
  int fin=new[]{0xf5ad54,0xee8061,0x82dec1,0xdc5253,0x94beee,0xf1bd44}[rnd.Next(6)];
  if(s!=0){tone=Mix(tone,new[]{0,0x69bca5,0xf9913e,0xa85c54,0x334684}[s],.38);fin=Mix(fin,0xffe5b0,s==1?.5:.16);}
  int ink=0x1a3144,light=0xffedc9,shade=Mix(tone,ink,.55);
  var b=new Bitmap(264,144,PixelFormat.Format32bppPArgb);
  using(var g=Graphics.FromImage(b)){
   Quality(g);g.TranslateTransform(8,4);
   int h=new[]{rnd.Next(23,38),15,25,26,29,20,40,46,39,27,35,22}[type]+new[]{0,-4,1,4,7}[s];
   int x=type==5?40:type==3?47:12;
   int e=type==3?125:type==7||type==6?160:type==1?123:182;
   int lift=rnd.Next(1,10)+3*s;
   if(type==1||type==3){
    using(var path=new GraphicsPath()){
     path.AddBezier(e-36,67,155,94,177,22,214,48);
     path.AddBezier(214,48,253,83,200,126,182,97);
     using(var pen=new Pen(C(ink),h+4){EndCap=LineCap.Round})g.DrawPath(pen,path);
     using(var pen=new Pen(C(tone),h){EndCap=LineCap.Round})g.DrawPath(pen,path);
     using(var pen=new Pen(C(fin),3+s))g.DrawPath(pen,path);
    }
    if(type==3){Fin(g,fin,16,58,68,52,64,72,16,66);Fin(g,fin,70,66,83,115,107,130,97,76);}
   }else if(type==2){
    Fin(g,tone,16,66,71,13,115,7,160,50,219,66,144,89,89,130,50,98);
    Line(g,shade,4,150,66,239,66+lift);Line(g,fin,3,56,49,96,15);
   }else{
    int tail=Math.Min(58,h+9+lift/2),fork=203+(parent%4)*5-s*3;
    if(type==6){Fin(g,fin,128,66,184,18,231,8,214,43,192,64,227,85,236,128,182,116);
     Fin(g,Mix(fin,light,.44),135,68,225,27,197,72,212,104);}
    else Fin(g,fin,e-22,67,232,68-tail,fork,66,228,68+tail,e-22,70);
    for(int i=-2;i<=2;i++)Line(g,shade,1.2f,e-9,68,202,68+i*tail/4);
   }
   if(type==4)Fin(g,tone,76,50,112,5,119,59,145,69,119,94,94,114);
   else if(type==10||s==3){for(int i=0;i<7;i++)Fin(g,fin,49+i*15,64,60+i*14,Math.Max(4,50-h-lift+i*3),84+i*14,64);}
   else if(type!=1&&type!=2)Fin(g,fin,49,61,87,Math.Max(3,58-h-lift),type==5?151:123,Math.Max(10,72-h-lift),e-9,64);
   if(type==8){using(var p=new Pen(C(shade),4))g.DrawBezier(p,82,49,78,4,24,0,27,23);Oval50(g,0xf8c554,17,13,20,20);Oval50(g,light,20,15,11,11);}
   if(type==5)Fin(g,tone,0,62,70,55,72,77);
   if(type==11)Fin(g,fin,80,60,204,4,176,41,103,83,211,127,153,79);
   using(var path=new GraphicsPath()){
    float head=x+10+(parent%4)*7,shoulder=e*.69f;
    path.AddBezier(x,68,head,68-h*1.57f,shoulder,68-h*1.11f,e,60);
    path.AddBezier(e,60,e+6,62,e+6,70,e,76);
    path.AddBezier(e,76,shoulder,68+h*1.12f,head,68+h*1.42f,x,68);
    using(var br=new LinearGradientBrush(new Point(0,65-h),new Point(0,70+h),C(shade),C(light))){
     br.InterpolationColors=new ColorBlend{Positions=new float[]{0,.45f,.82f,1},Colors=new[]{C(shade),C(tone),C(Mix(tone,light,.6)),C(light)}};
     g.FillPath(br,path);
    }
    var saved=g.Save();g.SetClip(path);
    int pattern=(parent+s)%6;
    for(int i=0;i<8;i++){
     int u=x+41+i*18;
     if(pattern==0)Shape(g,shade,u,20,u+15,21,u+6,83,u-1,64);
     if(pattern==1)for(int j=0;j<3;j++)Oval50(g,j==0?shade:light,u-6+j*4,51+13*j+rnd.Next(-6,6),6+j,6+j);
     if(pattern==2)Shape(g,fin,u,54,u+9,66,u,74,u-7,66);
     if(pattern==3){Oval50(g,shade,u,49+i%2*13,15,15);Oval50(g,fin,u+3,52+i%2*13,9,9);}
     if(pattern==4)Line(g,light,3,40,43+i*9,189,60+i*3);
     if(pattern==5)Line(g,shade,6,u,32,u+25,97);
    }
    if(f.Rank>=5||s==2)Line(g,0xffdd7b,3,x+42,73,e,65);
    using(var p=new Pen(Color.FromArgb(123,255,252,220),3))g.DrawBezier(p,x+10,61,head+25,62-h,shoulder,65-h*.8f,e,63);
    using(var p=new Pen(Color.FromArgb(115,C(ink)),2))g.DrawArc(p,x+8,68-h*.76f,36,h*1.39f,-53,112);
    g.Restore(saved);using(var p=new Pen(C(ink),2.8f))g.DrawPath(p,path);
   }
   if(type==9||s==1){for(int j=0;j<2;j++)using(var p=new Pen(C(ink),1.7f))g.DrawBezier(p,x+10,76,0,87+j*7,21,104,46+j*9,97+j*10);}
   if(type!=2)Fin(g,fin,x+47,71,x+79+2*s,73,x+65+3*s,74+h/2+s*2);
   if(s==4)for(int i=0;i<4;i++)Oval50(g,0xa6feff,x+50+i*18,57,6,6);
   int eye=x+23;Oval50(g,light,eye-9,53,19,20);Oval50(g,ink,eye-8,55,15,16);Oval50(g,0xffffff,eye-6,57,6,6);
   Line(g,ink,2,x+1,70,x+11,72);
  }return b;
 }
}
}