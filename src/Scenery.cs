using System;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace Tide {
static partial class Art {
 static void Grove(Graphics g,int x,int y,int size,int col,bool palm){
  Line(g,0x4a4042,Math.Max(3,size/12),x,y,x+size/6,y-size);
  int a=x+size/6,b=y-size;
  if(palm)for(int i=-3;i<=3;i++){
    int d=i*size/4;Shape(g,col,a,b,a+d*2/3,b-46+Math.Abs(i)*9,a+d,b+Math.Abs(i)*15-18,a+d/2,b-8);
  }else for(int j=-2;j<=2;j++){
    int radius=size/2;int u=a+radius*j/2,v=b+Math.Abs(j)*radius/3;
    Oval50(g,col,u-radius/2,v-radius/2,radius,radius);
    Oval50(g,Mix(col,0xffde89,.28),u-radius/2,v-radius/2,radius*.84f,radius*.65f);
  }
 }
 static void Mill(Graphics g,int x,int y,int shade,bool blades){
  Shape(g,0xffe5ae,x-19,y,x-8,y-68,x+8,y-68,x+20,y);
  Shape(g,shade,x-18,y-59,x,y-83,x+18,y-59);
  R(g,shade,x-5,y-23,10,23,4);
  var state=g.Save();g.TranslateTransform(x,y-53);g.RotateTransform(24);
  for(int k=0;k<4;k++){Shape(g,shade,0,0,4,-46,14,-46,9,-13);g.RotateTransform(90);}
  Oval50(g,0xffbe55,-5,-5,10,10);g.Restore(state);
 }
 static Bitmap TravelArt(int a){
  int tint=Sea.Tint[a],deep=Mix(tint,0x102441,.68),near=Mix(tint,0x1d2d46,.42);
  var random=new Random(a*111);
  bool night=a==15||a==17||a==25||a==29,sea=a==11||a==14||a==22||a==26||a==29;
  bool cave=a==18||a==23||a==28,ice=a==13||a==19;
  int sky=night||cave?deep:Mix(tint,0x8bcced,.53),sun=night?0xffefba:0xffd884;
  int horizon=cave?Mix(tint,0x43ece5,.45):night?Mix(tint,0xffb45c,.36):0xffecc5;
  var bmp=new Bitmap(500,240);using(var g=Graphics.FromImage(bmp)){
   Quality(g);
   using(var b=new LinearGradientBrush(new Point(0,0),new Point(0,151),C(sky),C(horizon)))g.FillRectangle(b,0,0,500,153);
   int sx=a%2==0?165:338,sy=35+a*7%33;
   if(!cave){
    Oval50(g,sun,sx-26,sy-26,52,52);
    if(night)Oval50(g,sky,sx-12,sy-31,48,48);
    else for(int i=0;i<8;i++)R(g,Mix(sky,0xffffff,.7),random.Next(455),random.Next(12,84),random.Next(22,99),random.Next(3,8),3);
   }
   if(night||cave)for(int i=0;i<62;i++)Oval50(g,0xfff6cb,random.Next(498),random.Next(120),2,2);
   for(int row=0;row<3;row++){
    for(int i=-1;i<7;i++){
     int x=i*91+random.Next(60),y=sea?random.Next(105,139):random.Next(32+row*31,89+row*23);
     int t=Mix(horizon,near,.26+row*.27);
     if(a==16||a==23)Shape(g,t,x-56,151,x-36,y,x+30,y+3,x+47,151);
     else Shape(g,t,x-104,152,x,y,x+108,152);
     if(ice)Shape(g,0xe9ffff,x-31,y+(152-y)/3,x,y,x+34,y+(152-y)/3,x+10,y+13,x-4,y+21);
    }
   }
   if(a==22){Shape(g,near,4,142,119,45,164,45,300,153);Shape(g,0xfd8537,77,89,119,45,164,45,215,99,156,64,144,110,133,60);
    for(int i=0;i<5;i++)Oval50(g,0xdcc6b6,130+17*i,32-i*12,24+i*6,14+i*5);}
   using(var b=new LinearGradientBrush(new Point(0,140),new Point(0,242),C(Mix(tint,cave?0x22fbd5:0xfde5ae,.39)),C(near)))g.FillRectangle(b,0,140,500,101);
   for(int i=0;i<96;i++){
    int x=random.Next(495),y=random.Next(141,239);
    Line(g,Mix(tint,i%3==0?0xeffff5:0xabccef,.53),i%3+1,x,y,x+random.Next(4,44),y);
    if(i%4==0&&!cave)Line(g,sun,3,sx-random.Next(31),y,sx+random.Next(37),y);
   }
   Shape(g,near,0,117,72,136,155,154,137,165,0,180);
   Shape(g,near,500,97,446,117,381,159,500,186);
   if(a==9||a==21){
    for(int k=0;k<6;k++){int x=46+12*k;Shape(g,k%2==0?0xb5e9dc:0xe3fbef,x,72,x+10,72,x+16,151,x-8,151);}
    Oval50(g,0xdceee1,12,145,140,12);
   }
   if(a==10||a==20)Mill(g,86,148,deep,true);
   if(a==12||a==27||a==16){
    using(var p=new Pen(C(deep),12))g.DrawArc(p,55,88,258,132,180,180);
    using(var p=new Pen(C(0xf0ac63),3))g.DrawArc(p,55,80,258,132,180,180);
    for(int i=0;i<5;i++){int x=328+38*i,y=142-i*5;R(g,0xfbe7bf,x,y-32,35,34,3);R(g,near,x+10,y-22,9,22,2);Shape(g,deep,x-12,y-28,x+18,y-53,x+47,y-28);}
   }
   if(a==14){using(var p=new Pen(C(near),5))g.DrawArc(p,223,118,105,33,180,177);
    Shape(g,deep,256,137,231,99,203,80,245,87,263,103,274,82,313,66,298,97,272,126,268,137);}
   if(a==17||a==25||a==29){
    for(int i=0;i<3;i++){
     int x=80+i*141,y=146+i*9,h=i==1?73:47;
     Shape(g,deep,x-42,y,x+41,y,x+27,y+11,x-20,y+11);Line(g,deep,3,x,y,x,y-h);
     Shape(g,i==1?0xffc56c:0xf7efd4,x-3,y-h,x-3,y-5,x-39,y-5);Shape(g,0xff8360,x+3,y-h+7,x+3,y-9,x+30,y-9);
    }
   }
   if(a==17){R(g,deep,392,45,42,108,3);Shape(g,deep,380,48,413,9,448,48);Oval50(g,sun,401,58,25,25);Line(g,deep,3,414,71,414,61);Line(g,deep,2,414,71,423,71);}
   if(ice)for(int i=0;i<9;i++){int x=random.Next(450),y=random.Next(152,222);Shape(g,0xd5f8ff,x-42,y,x-11,y-6,x+44,y,x+18,y+7,x-15,y+8);}
   if(cave){
    Shape(g,deep,0,0,175,0,70,42,100,80,23,158,0,160);
    Shape(g,deep,500,0,318,0,411,31,457,123,500,174);
    for(int k=0;k<4;k++)using(var brush=new SolidBrush(Color.FromArgb(26,C(0xdbffff))))g.FillPolygon(brush,new[]{new Point(174+24*k,0),new Point(194+24*k,0),new Point(338+62*k,224),new Point(244+60*k,224)});
    for(int j=0;j<17;j++){
     int x=j%2==0?random.Next(122):random.Next(385,499),y=random.Next(80,210),col=a==18?0xff968a:a==23?0x64d9fa:0xb699ff;
     Line(g,col,7,x,235,x,y);Line(g,col,6,x,y+34,x-19,y+19);Line(g,col,6,x,y+22,x+14,y+8);Oval50(g,sun,x-3,y-4,6,6);
    }
   }else if(!ice){
    for(int i=0;i<5;i++)if(a!=17)Grove(g,422+i*22,154+i*3,random.Next(59,120),Mix(tint,deep,.4),sea);
    if(a==15||a==26||a==27||a==12||a==21||a==11)for(int i=0;i<3;i++)Grove(g,6+i*29,149,105-i*14,i==0?near:tint,sea);
   }
   Shape(g,deep,0,171,63,211,180,240,0,240);Shape(g,deep,500,177,362,240,500,240);
   for(int i=0;i<28;i++){
    int x=random.Next(141),y=random.Next(171,230);if(i%2==1)x=500-x;
    if(a==15||a==12||a==20||a==27){Oval50(g,near,x-16,y-2,33,8);Oval50(g,i%3==1?0xffb4a2:tint,x-6,y-7,14,8);}
    if(a==15||a==28||a==29)Oval50(g,sun,x,y-104,4,4);
    if(a==24||a==9||a==20){Line(g,deep,3,x,243,x-22,y);Line(g,0xffcf78,5,x-22,y,x-30,y-18);}
   }
  }return bmp;
 }
}
}