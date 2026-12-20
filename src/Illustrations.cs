using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
namespace Tide {
static partial class Art {
 internal static Bitmap[] OddPic=new Bitmap[Finds.All.Length];
 static Dictionary<int,Bitmap> variants50=new Dictionary<int,Bitmap>();
 internal static Bitmap ImageOf(Catch c){
  if(c.Odd)return OddPic[c.Curio];
  if(c.Form==0)return Portrait(c.Id);
  int key=c.Id*8+c.Form;Bitmap bmp;
  if(!variants50.TryGetValue(key,out bmp)){
   var source=Portrait(c.Id);bmp=new Bitmap(234,139);
   int tint=new[]{0,0xcde5ff,0xffb237,0xbca3ff,0x7387ff}[c.Form];Color col=C(tint);
   using(var g=Graphics.FromImage(bmp))using(var adjust=new ImageAttributes()){
    Quality(g);var mix=new ColorMatrix();mix.Matrix00=mix.Matrix11=mix.Matrix22=.62f;
    mix.Matrix40=col.R/665f;mix.Matrix41=col.G/665f;mix.Matrix42=col.B/665f;
    adjust.SetColorMatrix(mix);
    float z=Math.Min(214f/source.Width,121f/source.Height);int w=(int)(source.Width*z),h=(int)(source.Height*z);
    g.DrawImage(source,new Rectangle((234-w)/2,(139-h)/2,w,h),0,0,source.Width,source.Height,GraphicsUnit.Pixel,adjust);
    for(int i=0;i<3;i++){int x=50+57*i,y=i==1?12:26;Line(g,tint,5,x-6,y,x+6,y);Line(g,tint,5,x,y-8,x,y+8);}
   }
   if(variants50.Count>=64){int old=formOrder.Dequeue();variants50[old].Dispose();variants50.Remove(old);}
   formOrder.Enqueue(key);variants50[key]=bmp;
  }
  return bmp;
 }
 static void InitAtlas(){
  for(int i=12;i<36;i++)Fish[i]=PaintSpecies(i-12);
  for(int i=3;i<Lands.Length;i++)Lands[i]=i<9?Vista(i-3):TravelArt(i);
  for(int i=1;i<OddPic.Length;i++)OddPic[i]=Trinket(i);
 }
 static void Shape(Graphics g,int c,params int[] xy){
  var pts=new Point[xy.Length/2];for(int i=0;i<pts.Length;i++)pts[i]=new Point(xy[2*i],xy[2*i+1]);
  using(var b=new SolidBrush(C(c)))g.FillPolygon(b,pts);
 }
 static void Oval50(Graphics g,int c,float x,float y,float w,float h){
  using(var b=new SolidBrush(C(c)))g.FillEllipse(b,x,y,w,h);
 }
 static Bitmap PaintSpecies(int n){
  int[] tones={0x54837a,0x3ab3c5,0xa64c6c,0x447957,0x3a7186,0xce7b40,0x698444,0xeb462d,0x4a748a,0x807055,0x207d85,0x3152a1,0x478da9,0x2d5d67,0x475c82,0x6d6cc0,0xbe5140,0x996546,0x4d657d,0xa23e2e,0x216184,0x41345f,0x6599c1,0x746fc4};
  int[] fins={0xe69a51,0xffc154,0xe55c36,0xc7a246,0xe16540,0xe59130,0x806650,0xff8530,0x87a7cd,0xe19547,0xf1c650,0x3289b6,0x798cb8,0xf4512e,0x627eb3,0x45c2bc,0xe98452,0xeea348,0x6bc6c6,0xe26230,0x79f0df,0xb276cb,0x456395,0xeb587b};
  int d=tones[n],a=fins[n],ink=0x243550;
  int h=new[]{22,17,36,29,24,36,18,31,43,28,13,22,26,25,20,22,34,35,14,28,21,41,48,13}[n],x=n==11?44:12,end=n==22?171:183;
  var b=new Bitmap(480,264);using(var g=Graphics.FromImage(b)){
   Quality(g);g.ScaleTransform(2,2);
   if(n==23){
    using(var track=new GraphicsPath()){
     track.AddBezier(49,62,143,83,166,12,222,52);track.AddBezier(222,52,237,66,220,111,186,112);
     using(var pen=new Pen(C(ink),19){EndCap=LineCap.Round})g.DrawPath(pen,track);
     using(var pen=new Pen(C(0xc4d2ee),15){EndCap=LineCap.Round})g.DrawPath(pen,track);
     using(var pen=new Pen(C(a),4))g.DrawPath(pen,track);
    }
    end=110;
   }
   else if(n==15){Shape(g,a,16,66,86,4,139,41,219,65,141,89,86,127);Line(g,d,4,151,66,235,68);}
   else if(n==22){Shape(g,a,69,54,139,3,156,20,121,58,155,110,134,130,66,83);}
   else{
    int t=Math.Min(53,h+13);
    Shape(g,a,end-21,67,227,66-t,217,66,231,66+t,end-18,70);
    for(int j=-2;j<=2;j++)Line(g,d,2,181,66,214,66+j*t/3);
    Shape(g,a,83,71-h,116,64-h-(n==11?36:15),159,66-h/2,142,66,116,64+h,154,77+h,88,61+h);
   }
   if(n==7){Shape(g,0xe85927,133,68,199,6,233,10,203,57,223,92,216,125,155,83);Shape(g,0xffb330,149,72,212,18,190,70,211,111);}
   if(n==3||n==19||n==16||n==23)for(int j=0;j<(n==23?5:10);j++)Shape(g,a,47+11*j,68-h/2,49+11*j,12+j*3,68+11*j,65);
   if(n==21){using(var p=new Pen(C(d),5))g.DrawBezier(p,74,45,77,8,34,-1,29,24);Oval50(g,0x5de4df,19,13,21,21);Oval50(g,0xffffcc,23,16,12,12);}
   if(n==10){x=34;Shape(g,d,2,62,51,54,45,73);}
   if(n==10||n==11)Shape(g,d,1,61,71,53,67,73);
   using(var path=new GraphicsPath()){
    path.AddBezier(x,67,x+20,66-h*1.65f,119,66-h, end,59);
    path.AddBezier(end,59,end+4,64,end,71,end-1,73);
    path.AddBezier(end-1,73,108,66+h*.94f,x+20,66+h*1.65f,x,67);
    using(var brush=new LinearGradientBrush(new Point(0,65-h),new Point(0,68+h),C(d),C(n==13?0xff9868:0xffedbe)))g.FillPath(brush,path);
    var st=g.Save();g.SetClip(path);
    using(var shine=new Pen(Color.FromArgb(58,255,255,242),1.4f)){
     for(int row=0;row<6;row++)for(int j=0;j<12;j++)g.DrawArc(shine,x+42+j*10+row%2*5,44+row*8,10,12,-67,134);
    }
    if(n%3==0||n==19)for(int k=0;k<6;k++){int u=65+k*20;Shape(g,n==19?0xffdbad:d,u,18,u+13,20,u+31,94);}
    if(n%3==1||n==17||n==20)for(int j=0;j<13;j++)Oval50(g,n==17?0x68323c:n==13?0xff793a:0xb7f2dc,63+j*8,55+(j*31%21),6,6);
    if(n%3==2)Line(g,a,4,53,68,178,67);
    using(var pen=new Pen(Color.FromArgb(115,255,255,230),2.2f)){
     g.DrawBezier(pen,x+14,65-h*.43f,x+36,68-h*1.34f,125,71-h*.88f,end-8,61);
     g.DrawBezier(pen,x+18,65+h*.48f,x+55,72+h*.94f,138,65+h*.56f,end-12,71);
    }
    using(var pen=new Pen(Color.FromArgb(130,26,42,58),1.6f))g.DrawBezier(pen,x+39,70-h*.76f,x+51,63-h*.12f,x+49,73+h*.29f,x+38,68+h*.63f);
    g.Restore(st);using(var p=new Pen(C(ink),2.6f))g.DrawPath(p,path);
   }
   Shape(g,ink,x+46,68,x+90,74,x+78,76+h/2);
   Shape(g,a,x+48,69,x+87,75,x+78,74+h/2);
   Line(g,0xffd694,1.5f,x+55,72,x+76,76);
   if(n==19||n==2)for(int j=0;j<5;j++){int u=x+50+j*14;Line(g,a,4,u,78,u+20,121-j*7);}
   if(n==23||n==14)for(int j=0;j<3;j++)using(var pen=new Pen(C(a),2.8f))g.DrawBezier(pen,39,62,26+j*16,44,9+j*15,20,24+j*19,8);
   Oval50(g,n==4?0xff5938:0xffe7ae,x+14,53,22,22);Oval50(g,ink,x+17,56,16,16);Oval50(g,0xffffff,x+21,57,6,6);
   Line(g,ink,2,x+2,70,x+12,70);
  }return b;
 }
 static void Brushwork(Graphics g,int n,Random r){
  int shadow=new[]{0x264844,0x383e3f,0x17364c,0x182943,0x241f3f,0x20153e}[n];
  int hi=new[]{0x95b453,0xec7633,0x467864,0x557c98,0x675773,0x554782}[n];
  int pale=new[]{0xf8d468,0xffc452,0x97cbb4,0xbce8f3,0xb394af,0xb7a5ee}[n];
  // Layer small broken strokes behind the banks. The atlas caches each scene once.
  for(int j=0;j<96;j++){
   int x=r.Next(118,500),y=r.Next(128,141);
   if(x>304&&x<402||n==4&&x<350)continue;
   int h=r.Next(3,22);
   Shape(g,j%4==0?hi:shadow,x-5,y,x,y-h,x+4,y);
  }
  for(int i=0;i<145;i++){
   float x=r.Next(500),y=r.Next(155,240);
   int rgb=x>302&&x<394?0xffe3a4:0xc0e1da;
   using(var pen=new Pen(Color.FromArgb(r.Next(28,144),C(rgb)),r.Next(1,3)))g.DrawLine(pen,x,y,x+r.Next(3,20),y);
  }
  for(int j=0;j<16;j++){
   int x=r.Next(362,508),y=236-(x-360)/2+r.Next(15);
   int size=r.Next(8,28);Shape(g,j%2==0?shadow:hi,x-size,y+17,x-7,y-size/3,x+size,y-6,x+size+12,y+22);
   Line(g,j%3==0?pale:hi,2,x-6,y-size/3,x+size-4,y-6);
  }
  if(n==0){
   for(int k=0;k<36;k++){
    int x=r.Next(148),u=x+r.Next(6,42),y=r.Next(39,142);
    Line(g,shadow,3,x,174,u,y);Line(g,k%2==0?0xd4a051:0xffce80,7,u,y,u+6,y-17);
    Shape(g,k%3==0?hi:shadow,x,170,x+11,127,x-18,115,x+1,133);
   }
   for(int k=0;k<16;k++){
    int x=r.Next(213),y=r.Next(184,235);
    Oval50(g,shadow,x,y,36,9);Oval50(g,hi,x,y-1,32,7);
    if(k%4==0){Oval50(g,0xffb3ac,x+7,y-12,16,14);Oval50(g,0xfff3c2,x+10,y-14,10,11);}
   }
  }
  if(n==1){
   for(int k=0;k<180;k++){
    int x=r.Next(152),y=r.Next(28,129);
    if(x>110&&y<60)continue;
    Oval50(g,k%5==0?pale:k%3==0?0xd44726:hi,x,y,r.Next(6,20),r.Next(6,18));
   }
   Line(g,shadow,10,24,172,13,104);Line(g,shadow,5,20,138,69,85);Line(g,shadow,4,54,101,51,77);
   for(int i=0;i<36;i++){
    int x=r.Next(273),y=r.Next(146,236);
    Shape(g,i%2==0?hi:pale,x,y,x+8,y-5,x+17,y-4,x+12,y);
   }
  }
  if(n==2){
   for(int i=0;i<4;i++)R(g,shadow,79,52+i*21,8,13,4);
   for(int i=0;i<9;i++){int x=117+i*12;Line(g,0x613f35,5,x,161,x,193-i);}
   Line(g,shadow,9,101,165,226,165);Line(g,0xefaf63,3,106,162,225,162);
   Shape(g,0xf9f0de,268,179,294,139,294,179);Shape(g,0xffb05c,299,153,310,179,299,179);
   Shape(g,shadow,260,182,320,182,310,191,268,191);
  }
  if(n==3){
   for(int i=0;i<13;i++){int x=r.Next(360),y=r.Next(157,236);Shape(g,0x6baaca,x,y,x+42,y-4,x+32,y+6,x+9,y+8);Shape(g,0xe2fcff,x,y,x+13,y-8,x+42,y-4,x+21,y+2);}
  }
  if(n==4){
   Line(g,0x332536,3,197,141,236,83);Line(g,0x332536,3,249,74,304,154);
   for(int i=0;i<6;i++)Oval50(g,i%2==0?0xfeb874:0x151a3a,218+15*i,151+3*i,7,7);
   for(int i=0;i<7;i++){int x=20+14*i;Line(g,shadow,3,x,212,x-6,105+i*5);Line(g,shadow,3,x-5,136+i*4,x-17,123+i*4);}
  }
  if(n>=4){
   for(int k=0;k<9;k++){
    int x=r.Next(8,112),y=r.Next(130,205);
    Line(g,hi,5,x,225,x+8,y);Line(g,hi,4,x+6,y+28,x-5,y+9);
    Oval50(g,pale,x+4,y-4,8,8);Oval50(g,pale,x-9,y+5,8,8);
   }
  }
 }
 static Bitmap Vista(int n){
  int[] sky={0xffdb91,0xffc48c,0x85d0ed,0x243364,0x596b9a,0x20194e},sea={0x428d78,0x508684,0x217ca1,0x32769f,0x164265,0x292665};
  var b=new Bitmap(500,240);using(var g=Graphics.FromImage(b)){
   Quality(g);g.Clear(C(sea[n]));
   using(var water=new LinearGradientBrush(new Point(0,138),new Point(0,241),C(n<3?0x7fc3bf:n==3?0x77bbdd:0x76689c),C(sea[n])))g.FillRectangle(water,0,139,500,101);
   using(var br=new LinearGradientBrush(new Point(0,0),new Point(0,140),C(sky[n]),C(n<3?0xffefbf:0xaaa8df)))g.FillRectangle(br,0,0,500,140);
   Oval50(g,0xfff5cf,316,28,78,78);
   if(n==5)Oval50(g,0x58538e,303,16,71,71);
   if(n==3)for(int i=0;i<55;i++){int y=42+(int)(18*Math.Sin(i*.142));Line(g,0x80f1cf,4,i*5,y,i*5+36,y-34);}
   for(int i=0;i<6;i++){
    int u=i*96,v=39+((i*67+29*n+13)%85);
    Shape(g,n==3?0x99d7ec:n<3?0x88a591:0x555187,u-80,140,u,v,u+142,140);
    if(n==3)Shape(g,0xf0ffff,u-35,v+(140-v)*35/80,u,v,u+52,v+(140-v)*52/142,u+4,v+17);
   }
   var random=new Random(n+25);
   for(int i=0;i<45;i++){int u=random.Next(490),v=random.Next(142,238);using(var pen=new Pen(Color.FromArgb(90,i%4==0?C(0xfce0a7):C(0xbbeeee)),random.Next(1,4)))g.DrawLine(pen,u,v,u+random.Next(7,49),v);}
   for(int i=0;i<13;i++){int v=142+6*i,u=355+random.Next(-14,14);using(var pen=new Pen(Color.FromArgb(195-12*i,C(0xfff1b7)),4))g.DrawLine(pen,u-19-i,v,u+16+i,v);}
   for(int i=0;i<8;i++){int u=425+random.Next(75),v=random.Next(60,111);
    Shape(g,n<3?0x476764:0x323652,u-16,143,u,v,u+16,143);}
   if(n<3)for(int i=0;i<3;i++){int u=168+38*i,v=28+random.Next(35);Line(g,0x365167,3,u-12,v,u,v+5);Line(g,0x365167,3,u,v+5,u+10,v-2);}
   if(n==5){for(int i=0;i<12;i++){int u=random.Next(95),v=125+random.Next(96);Line(g,0x4c3e7c,6,u,226,u+14,v);Oval50(g,0x93e5f2,u+9,v-5,10,10);}
    for(int i=0;i<13;i++){int u=185+random.Next(170),v=random.Next(160,222);Oval50(g,0x91e8ef,u,v,6,6);}
   }
   Shape(g,n<2?0x28554e:0x223459,0,104,119,142,175,166,0,182);
   if(n<2)for(int i=0;i<12;i++){
    int u=i*11,v=54+i*19%67;
    Line(g,0x4e452f,6,u,151,u+18,v);
    if(n==0)Line(g,0xc08745,10,u+18,v,u+23,v-26);
    else Oval50(g,i%2==0?0xe76232:0xfe9c36,u-18,v-25,69,53);
   }
   if(n==2){Shape(g,0xfff9dc,58,140,73,46,98,46,113,149);R(g,0xbf4138,66,78,38,18,2);R(g,0x29385b,62,27,47,27,2);R(g,0xffd561,69,31,33,18,2);Shape(g,0xbf4138,54,27,84,7,117,27);}
   if(n==4){Shape(g,0x39283d,184,136,341,166,290,179,221,178);Line(g,0x39283d,6,228,149,263,42);Shape(g,0xf2b776,260,60,309,82,254,79);Line(g,0x39283d,5,216,87,285,106);}
   if(n>=4)for(int j=0;j<24;j++)Oval50(g,0xfff4cd,random.Next(500),random.Next(6,79),3,3);
   Shape(g,n<3?0x244f4d:0x172945,500,129,407,176,364,243,500,241);
   Brushwork(g,n,random);
  }return b;
 }
 static Bitmap Trinket(int i){
  var b=new Bitmap(160,144);using(var g=Graphics.FromImage(b)){
   Quality(g);g.ScaleTransform(2,2);
   int k=0x30344b,a=0xe79a31,l=0xffda70;
   if(i==1){
    Shape(g,k,8,23,27,18,31,27,67,19,73,51,13,62);
    Shape(g,0x988880,13,27,25,23,30,33,62,24,65,45,16,56);
    Line(g,0xc26136,7,26,43,41,37);Oval50(g,k,51,32,9,9);
   }else if(i==2||i==3||i==7){
    if(i==3){g.TranslateTransform(80,0);g.ScaleTransform(-1,1);}
    R(g,k,5,37,70,22,8);R(g,k,42,13,32,41,6);
    Shape(g,i==7?0x9f3b31:0xa2694c,8,49,13,41,30,40,47,18,70,19,69,51,45,52);
    for(int j=0;j<3;j++)Line(g,i==7?l:0xe9ba80,3,35+5*j,37-6*j,45+5*j,40-6*j);
    Line(g,0xfad19e,2,14,44,24,44);
   }else if(i==4){
    R(g,k,17,12,46,50,9);R(g,0x4a9898,21,17,38,40,7);
    Oval50(g,0xbddbde,18,10,44,14);Oval50(g,k,26,13,27,8);Line(g,0xdceade,4,46,18,66,5);
    Shape(g,0xffe5a8,26,41,39,33,50,41,39,47,27,41,24,35,24,47);
   }else if(i==8){
    Shape(g,0x99501d,4,33,23,17,65,17,76,47,58,59,4,56);Shape(g,a,7,34,54,33,56,55,7,52);
    Shape(g,l,7,32,25,19,64,20,52,32);Line(g,0xffef8d,3,17,40,33,41);
   }else if(i==11){
    Shape(g,a,6,16,27,31,41,5,56,31,75,15,67,58,14,58);
    R(g,l,11,47,58,14,5);Oval50(g,0xbb3964,31,29,18,18);Oval50(g,0xffbfcd,34,31,7,7);
   }else{
    if(i==6)R(g,0x744336,26,1,28,70,6);
    if(i==5){Oval50(g,0xd24239,8,7,25,21);Oval50(g,0xd24239,46,7,25,21);Line(g,k,5,24,54,17,64);Line(g,k,5,55,54,62,64);}
    if(i==9)Oval50(g,a,31,0,18,22);
    Oval50(g,i==10?0x99491d:k,13,11,54,54);Oval50(g,i==5?0xd55537:a,16,14,48,48);
    Oval50(g,i==10?l:0xfff1cf,21,19,38,38);
    if(i==10){Oval50(g,0x9c571a,28,26,24,19);Oval50(g,l,32,32,6,6);Oval50(g,l,42,32,6,6);R(g,0x9c571a,35,40,10,9,3);}
    else{Line(g,k,3,40,24,40,38);Line(g,k,3,40,38,50,44);}
   }
  }return b;
 }
}
}
