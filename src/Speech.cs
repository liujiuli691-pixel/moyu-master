using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Tide {
partial class App {
 sealed class Saying {
  public readonly Layer Window=new Layer(true);
  public DateTime Until;
  public string Text,Name;
  public Size Size;
  public int Tip=-1;
  public bool Above;
 }
 readonly Saying[] speech=new Saying[4];
 int CatCenter(){return origin.X+(int)((p.NoCat?111:p.Left?52:170)*Scale);}
 Point CatInput(Rectangle w,int width){
  int y=origin.Y+(int)(56*Scale)-44;
  if(y<w.Top)y=origin.Y+RH+4;
  return new Point(Clamp(CatCenter()-width/2,w.Left,w.Right-width),Clamp(y,w.Top,w.Bottom-40));
 }
 void StopSpeech(int id){
  Saying s=speech[id];if(s==null)return;
  s.Until=DateTime.MinValue;s.Window.Hide();
 }
 void ClearTips(){HideCatchHints();for(int i=0;i<4;i++)StopSpeech(i);}
 void DisposeTips(){
  foreach(Layer h in catchHints)if(h!=null)h.Dispose();
  foreach(Saying s in speech)if(s!=null)s.Window.Dispose();
 }
 void Speak(int id,string message){
  LogRoom(id,message);
  if(closed||hidden||open||chatOff||p.DoNotDisturb||p.Mode==3||joining||!seats.Contains(id)||muted.Contains(id))return;
  Saying s=speech[id]??(speech[id]=new Saying());
  s.Name=id==room.Me?"我":DisplayName(id);s.Text=message;s.Tip=-1;
  s.Until=DateTime.UtcNow.AddSeconds(Math.Min(10,4+message.Length/18.0));
  using(var b=new Bitmap(1,1))using(var g=Graphics.FromImage(b))using(var f=new Font("Microsoft YaHei UI",13,GraphicsUnit.Pixel)){
   Art.Quality(g);
   var size=g.MeasureString(message,f,196);
   int width=Clamp((int)Math.Ceiling(size.Width)+24,Math.Max(90,s.Name.Length*12+24),220);
   int height=(int)Math.Ceiling(g.MeasureString(message,f,width-20).Height);
   s.Size=new Size(width,Clamp(34+height,53,224));
  }
  int[] ids=Others();Rectangle w=Work;AlignSpeech(ids,PartnerOrigin(ids,w),w,DateTime.UtcNow);
 }
 static Bitmap TalkBitmap(Saying s,bool mine){
  int w=s.Size.Width,h=s.Size.Height,dy=s.Above?0:7,x=s.Tip;
  int bg=mine?0x14696b:Ink;
  var b=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
  using(Graphics g=Graphics.FromImage(b)){
   Art.Quality(g);Art.R(g,bg,0,dy,w,h-7,11);
   int y=s.Above?h-9:9;
   using(var brush=new SolidBrush(Art.C(bg)))
    g.FillPolygon(brush,new[]{new Point(x-7,y),new Point(x,s.Above?h:0),new Point(x+7,y)});
   Art.T(g,s.Name,10,dy+3,w-20,17,11,mine?0xb5f6e6:Gold,true);
   using(var f=new Font("Microsoft YaHei UI",13,GraphicsUnit.Pixel))
   using(var fmt=new StringFormat{Trimming=StringTrimming.EllipsisCharacter})
    g.DrawString(s.Text,f,Brushes.White,new RectangleF(10,dy+20,w-20,h-29),fmt);
  }
  return b;
 }
 // Each seat has an independent, click-through bubble. Repaint only on text or arrow changes.
 void AlignSpeech(int[] ids,Point group,Rectangle w,DateTime now){
  if(room==null||room.Me<0)return;
  List<Rectangle> occupied=null;
  for(int order=-1;order<ids.Length;order++){
   bool mine=order<0;int id=mine?room.Me:ids[order];Saying s=speech[id];
   if(s==null||s.Until==DateTime.MinValue)continue;
   if(s.Until<=now||hidden||open||chatOff||p.DoNotDisturb||p.Mode==3||muted.Contains(id)){StopSpeech(id);continue;}
   if(occupied==null){
    occupied=new List<Rectangle>();
    foreach(var h in catchHints)if(h!=null&&h.Visible)occupied.Add(h.Actual);
    if(toast.Visible)occupied.Add(toast.Actual);
    if(edit!=null&&edit.Visible)occupied.Add(edit.Bounds);
    occupied.Add(new Rectangle(origin.X,origin.Y+(int)(50*Scale),RW,RH-(int)(50*Scale)));
    occupied.Add(new Rectangle(group.X,group.Y,ids.Length*SeatWidth,111+ShelfHeight(ids)));
   }
   int cx=mine?CatCenter():group.X+order*SeatWidth+(contacts[id]==null?62:91);
   int top=mine?origin.Y+(int)(59*Scale):group.Y+7;
   int bottom=mine?origin.Y+RH:group.Y+111+ShelfHeight(ids);
   int x=Clamp(cx-s.Size.Width/2,w.Left,w.Right-s.Size.Width);
   var box=new Rectangle(x,top-s.Size.Height-3,s.Size.Width,s.Size.Height);
   for(int side=0;side<2;side++){
    box.Y=side==0?top-box.Height-3:bottom+4;
    for(int move=0;move<=occupied.Count;move++){
     int hit=occupied.FindIndex(r=>box.IntersectsWith(r));
     if(hit<0)break;
     box.Y=side==0?occupied[hit].Top-box.Height-3:occupied[hit].Bottom+3;
    }
    if(w.Contains(box))break;
   }
   if(box.Bottom>w.Bottom)box.Y=Clamp(top-box.Height-3,w.Top,w.Bottom-box.Height);
   int tip=Clamp(cx-box.X,12,box.Width-12);bool above=box.Y<top;
   if(s.Tip!=tip||s.Above!=above||!s.Window.Visible){
    s.Tip=tip;s.Above=above;
    using(Bitmap b=TalkBitmap(s,mine))s.Window.Put(b,box.Location);
   }else s.Window.SlideTo(box.Location);
   occupied.Add(box);
  }
 }
}
}
