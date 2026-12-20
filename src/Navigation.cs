using System;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace Tide {
partial class App {
 static readonly int[] destinations={0,1,2,3,4,5,7,6};
 int ActiveSection(){
  switch(tab){
   case 19:case 23:case 27:return 1;case 24:case 29:case 30:case 31:return 2;case 25:return 3;case 26:return 7;case 22:case 28:return 0;
   case 18:case 20:case 8:case 16:return 0;
   case 9:case 10:case 13:case 15:case 17:return 6;
   case 21:case 11:case 12:case 14:return 7;
   default:return tab;
  }
 }
 void Navigation(Graphics g){
  Art.Line(g,0xe2dccc,1,17,413,573,413);
  for(int k=0;k<8;k++){
   int dest=destinations[k];bool active=ActiveSection()==dest;
   var bounds=new Rectangle(11+k*71,415,71,49);
   bool hot=bounds.Contains(pointer);
   int cx=bounds.Left+35;
   if(active||hot)Art.R(g,active?Teal:Mint,cx-31,416,62,46,12);
   NavSymbol(g,k,cx-12,419,active,hot);
   Art.T(g,tabs[k],cx-31,442,62,18,11,active?Paper:hot?Teal:Ink,true,1);
   hits.Add(new Hit{Box=bounds,Click=delegate{Go(dest);}});
  }
 }
 static void NavSymbol(Graphics g,int k,int left,int top,bool active,bool hover){
  var state=g.Save();g.TranslateTransform(left,top);
  Color line=Art.C(active?Paper:hover?Teal:0x344c61);
  Color fill=Art.C(active?0x5d9998:0xb7dbd1);
  Color dot=Art.C(active?0xffd888:0xe5a144);
  using(var p=new Pen(line,1.75f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
  using(var a=new Pen(dot,2){StartCap=LineCap.Round,EndCap=LineCap.Round})
  using(var shade=new SolidBrush(fill))
  using(var gold=new SolidBrush(dot))
  using(var solid=new SolidBrush(line)){
   switch(k){
    case 0: // sun, mountain and ripples
     g.FillEllipse(gold,14,2,6,6);
     Point[] land={new Point(2,15),new Point(9,5),new Point(14,12),new Point(17,9),new Point(22,15)};
     g.FillPolygon(shade,land);g.DrawLines(p,land);g.DrawLine(p,2,15,22,15);
     g.DrawLine(p,5,18,12,18);g.DrawLine(p,15,18,20,18);g.DrawLine(p,8,21,16,21);break;
    case 1: // open field guide
     using(var path=new GraphicsPath()){
      path.AddBezier(2,5,5,3,9,3,12,6);path.AddBezier(12,6,15,3,19,3,22,5);
      path.AddLine(22,5,22,19);path.AddBezier(22,19,19,17,15,17,12,20);
      path.AddBezier(12,20,9,17,5,17,2,19);path.CloseFigure();
      g.FillRectangle(shade,3,5,8,12);g.DrawPath(p,path);
     }
     g.DrawLine(p,12,6,12,20);g.DrawLine(a,18,5,18,10);g.DrawLine(p,5,9,8,10);break;
    case 2: // creel
     g.DrawArc(p,6,2,12,13,180,180);
     Point[] basket={new Point(3,10),new Point(21,10),new Point(19,20),new Point(5,20)};
     g.FillPolygon(shade,basket);g.DrawPolygon(p,basket);
     Art.R(g,active?0x5d9998:0xb7dbd1,2,7,20,4,2);
     g.DrawLine(p,2,8,22,8);g.DrawLine(p,3,11,21,11);
     g.DrawLine(p,8,14,9,17);g.DrawLine(a,12,14,12,17);g.DrawLine(p,16,14,15,17);break;
    case 3: // fishing rod and reel
     g.DrawBezier(p,3,20,7,10,12,3,20,4);g.DrawLine(p,20,4,20,14);
     g.DrawLine(a,3,21,6,16);g.FillEllipse(shade,7,13,6,6);g.DrawEllipse(p,7,13,6,6);
     g.DrawLine(p,13,16,15,18);g.FillEllipse(gold,18,12,4,6);g.DrawLine(p,20,18,20,20);break;
    case 4: // treasure chest
     g.FillRectangle(shade,3,9,18,11);g.DrawRectangle(p,3,10,18,10);
     g.DrawBezier(p,3,10,3,2,21,2,21,10);g.DrawLine(p,7,6,7,10);g.DrawLine(p,17,6,17,10);
     Art.R(g,active?0xffd888:0xe5a144,9,9,6,7,2);g.FillEllipse(solid,11,11,2,3);break;
    case 5: // collectible star
     g.DrawLine(p,3,19,3,6);g.DrawLine(p,3,6,6,6);
     g.FillRectangle(shade,6,3,15,18);g.DrawRectangle(p,6,3,15,18);
     var star=new PointF[10];for(int j=0;j<10;j++){
      double u=j*Math.PI/5-Math.PI/2,r=j%2==0?6:2.85;
      star[j]=new PointF(13.5f+(float)(Math.Cos(u)*r),12+(float)(Math.Sin(u)*r));
     }
     g.FillPolygon(gold,star);break;
    case 6: // two anglers
     g.FillEllipse(gold,14,5,6,6);g.DrawArc(p,13,13,9,11,264,96);
     g.FillEllipse(shade,5,3,8,8);g.DrawEllipse(p,5,3,8,8);
     g.DrawBezier(p,2,20,2,11,16,11,16,20);g.DrawLine(p,2,20,16,20);g.DrawLine(p,19,19,22,19);break;
    case 7: // adjustments
     for(int j=0;j<3;j++){
      int x=new[]{8,16,10}[j],y=5+j*7;
      g.DrawLine(p,3,y,21,y);g.FillEllipse(j==1?gold:shade,x-2.5f,y-2.5f,5,5);
      g.DrawEllipse(p,x-2.5f,y-2.5f,5,5);
     }break;
   }
  }
  g.Restore(state);
 }
}
}
