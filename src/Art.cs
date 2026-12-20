using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
namespace Tide {
static partial class Art {
 public static Bitmap[] Cats=new Bitmap[9],Fish=new Bitmap[Sea.Fish.Length];
 public static Bitmap[] Lands=new Bitmap[Sea.Areas.Length],Suits=new Bitmap[6];
 public static Bitmap Pal(Player p,int pose){return p.Cat>0?Suits[p.Cat-1]:Cats[pose];}
 public static Icon Logo;
 public static Bitmap[] Icons=new Bitmap[12];
 static Bitmap Sheet(string key){using(Stream f=Assembly.GetExecutingAssembly().GetManifestResourceStream(key+".png"))using(Bitmap a=new Bitmap(f)){return new Bitmap(a);}}
 public static void Init(){
 InitAtlas();
 using(Bitmap a=Sheet("friends"))for(int i=0;i<6;i++)Suits[i]=a.Clone(new Rectangle(i%3*512,i/3*512,512,512),PixelFormat.Format32bppArgb);
 using(Bitmap a=Sheet("land"))for(int i=0;i<3;i++)Lands[i]=a.Clone(new Rectangle(0,i*512+5,1024,502),PixelFormat.Format32bppArgb);
 using(Bitmap a=Sheet("pet")){
 int[] x={15,495,1024,1530};
 for(int i=0;i<6;i++)Cats[i+3]=a.Clone(Rectangle.FromLTRB(x[i%3],i/3*512+24,x[i%3+1],i/3*512+500),PixelFormat.Format32bppArgb);}
 using(Bitmap a=Sheet("icons")){
 int wi=a.Width/4,he=a.Height/3;
 for(int i=0;i<12;i++)Icons[i]=a.Clone(new Rectangle(i%4*wi,i/4*he,wi,he),PixelFormat.Format32bppArgb);}
 using(Bitmap a=Sheet("cats")){
 Cats[0]=a.Clone(new Rectangle(141,61,538,592),PixelFormat.Format32bppArgb);
 Cats[1]=a.Clone(new Rectangle(757,302,630,353),PixelFormat.Format32bppArgb);
 Cats[2]=a.Clone(new Rectangle(1575,61,510,592),PixelFormat.Format32bppArgb);}
 using(Bitmap a=Sheet("fish")){
 int[][] xx={new[]{27,352,696,1136,1535},new[]{16,362,724,1141,1535},new[]{25,347,670,1122,1535}};
 int[] yy={55,326,642,963};
 for(int i=0;i<12;i++){int j=i/4,k=i%4;Fish[i]=a.Clone(Rectangle.FromLTRB(xx[j][k],yy[j],xx[j][k+1],yy[j+1]),PixelFormat.Format32bppArgb);}}
 using(Bitmap b=new Bitmap(48,48)){
 using(Graphics g=Graphics.FromImage(b)){Quality(g);Fit(g,Cats[0],0,0,48,48);}
 IntPtr h=b.GetHicon();using(Icon ico=Icon.FromHandle(h)){Logo=(Icon)ico.Clone();}DestroyIcon(h);}
 }
 [DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr h);
 public static void Quality(Graphics g){g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;}
 public static void Fit(Graphics g,Bitmap img,float x,float y,float w,float h){float z=Math.Min(w/img.Width,h/img.Height);float a=img.Width*z,b=img.Height*z;g.DrawImage(img,x+(w-a)/2,y+(h-b)/2,a,b);}
 public static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
 public static void R(Graphics g,int c,float x,float y,float w,float h,float r){if(w<=0||h<=0)return;float d=Math.Min(2*r,Math.Min(w,h));using(GraphicsPath p=new GraphicsPath())using(Brush b=new SolidBrush(C(c))){p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();g.FillPath(b,p);}}
 public static void T(Graphics g,string text,float x,float y,float w,float h,float size,int color,bool bold=false,int align=0){
 using(Font f=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
 using(Brush b=new SolidBrush(C(color)))using(StringFormat fmt=new StringFormat()){
 fmt.FormatFlags=StringFormatFlags.NoWrap;fmt.Trimming=StringTrimming.EllipsisCharacter;fmt.Alignment=(StringAlignment)align;fmt.LineAlignment=StringAlignment.Center;
 g.DrawString(text,f,b,new RectangleF(x,y,w,h),fmt);}}
 public static void Line(Graphics g,int col,float w,float x,float y,float x2,float y2){using(Pen p=new Pen(C(col),w)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,x,y,x2,y2);}}
 public static readonly int[] Paint={0x257d82,0x6854ae,0xd77333,0xbc3846};
 public static void Charm(Graphics g,int n,float x,float y){
  if(n==0)return;var st=g.Save();g.TranslateTransform(x,y);
  R(g,0x37304a,-8,-8,16,16,8);
  if(n==1){R(g,0xffbe40,-6,-6,12,12,6);Line(g,0x9e4e24,1.4f,-5,0,5,0);R(g,0x753728,-1,2,2,3,1);R(g,0xfff5b3,-3,-4,4,2,1);}
  if(n==2){var pts=new PointF[10];for(int i=0;i<10;i++){double z=i*Math.PI/5-Math.PI/2;float r=(i%2==0?7.3f:3.5f);pts[i]=new PointF((float)Math.Cos(z)*r,(float)Math.Sin(z)*r);}using(var br=new SolidBrush(C(0xffdf89)))g.FillPolygon(br,pts);}
  if(n==3){R(g,0x87eee1,-6,-4,10,8,4);Line(g,0x87eee1,2.4f,3,0,6,-3);Line(g,0x87eee1,2.4f,3,0,6,3);R(g,0x1c4454,-4,-2,2,2,1);}g.Restore(st);}
 public static void Rig(Graphics g,Player p,bool bite,double sec,double lift,bool fx,int poseOverride=-1,bool hookZone=false,CatGesture cue=CatGesture.None,double cueTime=0,float gazeX=0,float gazeY=0,float focus=0,bool subtle=false,bool fixedRod=false,bool outline=false){
 bool pull=bite&&!subtle&&!fixedRod;
 float a=(float)lift, wave=(float)Math.Sin(sec*4);
 float hx=134,hy=144, tx=39+39*a,ty=57+(pull?15+wave*4:0)-44*a;
 int rod=p.Skin(1)<0?(p.Gear[0]>3?0x22797b:0x263454):Paint[p.Skin(1)];
 int bob=p.Skin(2)<0?0xe45139:Paint[p.Skin(2)], water=p.Skin(3)<0?Sea.Tint[p.Area]:Paint[p.Skin(3)];
 if(p.RodPaint>0)rod=new[]{0,0x178978,0xce524f,0x365c9d}[p.RodPaint];
 if(p.FloatPaint>0)bob=new[]{0,0xf99c29,0x34aa82,0x9262db}[p.FloatPaint];
 float fy=145+(fixedRod||subtle?0:bite?wave*4+5:wave*1.2f)-75*a;
 if(p.Left){g.TranslateTransform(222,0);g.ScaleTransform(-1,1);}
 float lean=cue==CatGesture.Rub?(float)(2.6*Math.Sin(8.66*cueTime)*Math.Sin(2.166*cueTime)):0;
 float hop=cue==CatGesture.Tap&&cueTime<.38?(float)(4*Math.Sin(cueTime*Math.PI/.38)):0;
 float tilt=poseOverride==0||poseOverride==6?gazeX*6:bite?gazeX*3:0;
 if(tilt!=0||focus>0)hop-=gazeY*2.2f;
 if(fx){
 for(int j=0;j<(subtle?2:bite?3:1);j++){float r=subtle?8+(float)((sec*9+j*8)%16):bite?8+(float)((sec*19+j*10)%30):15+wave;
 using(Pen z=new Pen(Color.FromArgb(subtle?135:bite?180:128,C(water)),bite&&!subtle?1.55f:1.15f))g.DrawEllipse(z,39-r,150-r*.20f,2*r,r*.40f);}
 Line(g,0xfff5da,2.2f,tx,ty,tx,fy);Line(g,0x40526a,.95f,tx,ty,tx,fy);
 if(bite&&!subtle){T(g,"!",102,43+wave*2,30,38,30,0xdf4c2b,true,1);}
 if(!p.NoCat&&cue!=CatGesture.None){
  var signalState=g.Save();
  if(p.Cat!=0||poseOverride==2)g.TranslateTransform(0,cue==CatGesture.Tap?-4:-10);
  CatSignals(g,cue,cueTime);g.Restore(signalState);
 }
 var accent=g.Save();g.TranslateTransform(lean+tilt*.52f,-hop);
 if(!p.NoCat&&p.WearMedal&&p.PairFound){
   R(g,0x263454,179,112,20,20,10);R(g,0xfeca66,181,114,16,16,8);
   for(int j=0;j<2;j++){int px=183+j*6;R(g,0x64392b,px+2,118,3,6,1);R(g,0x64392b,px,122,5,3,1);}
  }
 if(!p.NoCat&&p.Charm>0){float py=poseOverride==2?117:poseOverride==3?120:123;if(p.Cat==0&&poseOverride==1)py=139;Charm(g,p.Charm,161,py);}
 if(!p.NoCat&&cue==CatGesture.None&&poseOverride==3){T(g,"♥",163,68+wave*2,31,22,17,0xe75445,true,1);}if(!p.NoCat&&p.Skin(0)>=0)R(g,Paint[p.Skin(0)],164,125,14,6,3);
 g.Restore(accent);return;}
 if(!p.NoCat){
 var catState=g.Save();g.TranslateTransform(lean+170,153-hop);g.RotateTransform(tilt);g.TranslateTransform(-170,-153);
 int pose=poseOverride>=0?poseOverride:bite||a>.01?2:sec%24>13?1:0;float h=(pose==1?42:72)+(float)Math.Sin(sec*2.6)*.75f;
 if(p.Cat==0)Fit(g,Cats[pose],128,153-h,85,h);
 else{float rise=pose==2?6:pose==3?3:0;Fit(g,Pal(p,pose),128,74-(float)Math.Sin(sec*2)*1.25f-rise,82,80);if(pose==1)T(g,"z z",186,61,37,22,12,0x2e7c87,true);}
 if(focus>0)PetEyes(g,p,pose,p.Cat==0?h:80,p.Cat==0?153-h:74-(float)Math.Sin(sec*2)*1.25f,gazeX,gazeY,focus);
 g.Restore(catState);}
 using(GraphicsPath path=new GraphicsPath()){
 path.AddBezier(hx,hy,111,95,80+a*22,42+(pull?15:0)-a*26,tx,ty);
 // Nonzero alpha makes this exact curved sector clickable in a layered window.
 if(hookZone&&bite)using(GraphicsPath zone=(GraphicsPath)path.Clone()){
  zone.AddLine(tx,ty,tx,fy);zone.AddLine(tx,fy,hx,hy);zone.CloseFigure();
  var mask=outline?Color.FromArgb(54,15,144,131):Color.FromArgb(1,96,128,128);
  using(var faint=new SolidBrush(mask))g.FillPath(faint,zone);
  using(var edge=new Pen(outline?C(0x278276):mask,outline?3:8){LineJoin=LineJoin.Round})g.DrawPath(edge,zone);
 }
 using(Pen glow=new Pen(Color.FromArgb(14,255,255,255),12))g.DrawPath(glow,path);
 using(Pen rim=new Pen(C(0xfff3d6),5))g.DrawPath(rim,path);
 using(Pen pen=new Pen(C(rod),3.45f))g.DrawPath(pen,path);}
 for(int k=0;k<3;k++){float rr=3-k*.6f;using(Pen gold=new Pen(C(0xdca14b),1.5f))g.DrawEllipse(gold,tx-rr+k*4,ty-rr,rr*2,rr*2);}
 Line(g,0x302333,9,124,125,hx+3,hy+4);Line(g,0xbc7645,5,124,125,hx+3,hy+4);Line(g,0xf4c477,3,123,129,129,126);
 R(g,0x242d44,106,120,17,17,9);R(g,0xe0aa59,108,122,13,13,7);R(g,rod,111,125,7,7,4);
 Line(g,0x252d44,2,114,129,108,139);R(g,0xd68743,103,137,7,5,2);
 R(g,0x343049,tx-5.5f,fy-10,11,16,6);R(g,0xfff9dc,tx-4,fy-8,8,12,4);R(g,bob,tx-4,fy-9,8,7,3);
 }
}
class Layer:Form {
 [StructLayout(LayoutKind.Sequential,Pack=1)]struct Blend{public byte op,flags,alpha,format;}
 [DllImport("user32.dll",SetLastError=true)]static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr dest,ref Point pos,ref Size size,IntPtr src,ref Point offset,int key,ref Blend blend,int flags);
 [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr h);
 [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr h);
 [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);
 [DllImport("user32.dll")]public static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")]public static extern bool UnregisterHotKey(IntPtr h,int id);
 public Action Toggle;public Action<IntPtr> RawMouse;bool through;
 public Layer(bool passive){through=passive;ShowInTaskbar=false;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;TopMost=true;Text="摸鱼大师 · TIDE";Icon=Art.Logo;AutoScaleMode=AutoScaleMode.None;}
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{CreateParams a=base.CreateParams;a.ExStyle|=0x08080080|(through?32:0);return a;}}
 protected override void WndProc(ref Message m){if(m.Msg==0xff&&RawMouse!=null)RawMouse(m.LParam);if(m.Msg==0x21){m.Result=(IntPtr)3;return;}if(m.Msg==0x312&&Toggle!=null){Toggle();return;}base.WndProc(ref m);}
 [StructLayout(LayoutKind.Sequential)]struct NativeBounds {public int x,y,r,b;}
 [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr hwnd,out NativeBounds rc);
 public Rectangle Actual {get{NativeBounds r;return GetWindowRect(Handle,out r)?Rectangle.FromLTRB(r.x,r.y,r.r,r.b):Bounds;}}
 [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int w,int h,uint flags);
 public void SlideTo(Point pt){
  if(Actual.Location!=pt)SetWindowPos(Handle,IntPtr.Zero,pt.X,pt.Y,0,0,0x215); // no resize, activation or z-order changes
 }
 public void Put(Bitmap bmp,Point pt){
 IntPtr dc=CreateCompatibleDC(IntPtr.Zero), h=bmp.GetHbitmap(Color.FromArgb(0)),old=SelectObject(dc,h);
 try{var size=bmp.Size;var z=Point.Empty;var blend=new Blend{alpha=255,format=1};
 if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref pt,ref size,dc,ref z,0,ref blend,2))throw new System.ComponentModel.Win32Exception();}
 finally{SelectObject(dc,old);DeleteObject(h);DeleteDC(dc);}
 if(!Visible)Show();}
}
}
