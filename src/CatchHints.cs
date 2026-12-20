using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace Tide {
partial class App {
 // A catch belongs to a seat. Chat and offers keep their separate right-hand bubble.
 const int SeatWidth=124, TagWidth=120, TagHeight=48;
 readonly Layer[] catchHints=new Layer[4];
 readonly DateTime[] hintUntil=new DateTime[4];

 int ShelfHeight(int[] ids){
  if(p.HideRack||ids.Length==0)return 0;
  if(expanded<0||!ids.Contains(expanded)||racks[expanded].Count==0)return SummaryHeight;
  int rows=PageLength(expanded)>5?2:1;
  return SummaryHeight+rows*23+(PageCount(expanded)>1?21:0);
 }
 Point PartnerOrigin(int[] ids, Rectangle work){
  int width=ids.Length*SeatWidth;
  int x=origin.X-work.Left>=width?origin.X-width:origin.X+RW;
  int reserve=ShelfHeight(ids);
  return new Point(Clamp(x,work.Left,work.Right-width),
    Clamp(origin.Y+RH-119,work.Top,work.Bottom-111-reserve));
 }
 static Point CatchPoint(Rectangle work,Point group,int column,int shelf){
  int x=group.X+column*SeatWidth+(SeatWidth-TagWidth)/2;
  int y=group.Y-TagHeight-3;
  if(y<work.Top)y=group.Y+111+shelf+4;
  return new Point(Clamp(x,work.Left,work.Right-TagWidth),Clamp(y,work.Top,work.Bottom-TagHeight));
 }
 static Bitmap CatchTag(string who,int fish,int weight,int form=0){
  Bitmap b=new Bitmap(TagWidth,TagHeight,PixelFormat.Format32bppPArgb);
  using(Graphics g=Graphics.FromImage(b)){
   Art.Quality(g);Art.R(g,Ink,0,0,TagWidth,TagHeight,11);
   Art.T(g,who,3,1,114,21,11,Gold,true,1);
   string details=Sea.Forms[form]+Sea.Fish[fish].Name+"  "+Sea.Kg(weight);
   Art.T(g,details,2,20,116,24,details.Length>=14?10:12,Paper,true,1);
  }
  return b;
 }
 void ReportCatch(int id,int fish,int weight,int form=0){
  string message="钓到 "+Sea.Forms[form]+Sea.Fish[fish].Name+" · "+Sea.Kg(weight);
  LogRoom(id,message);
  if(!CanNotify(id)||joining)return;
  int[] ids=Others();int slot=Array.IndexOf(ids,id);if(slot<0)return;
  if(catchHints[id]==null)catchHints[id]=new Layer(true);
  Rectangle w=Work;
  using(Bitmap b=CatchTag((id==0?"房主":"#"+id)+" "+DisplayName(id),fish,weight,form))
   catchHints[id].Put(b,CatchPoint(w,PartnerOrigin(ids,w),slot,ShelfHeight(ids)));
  hintUntil[id]=DateTime.UtcNow.AddSeconds(4);
 }
 void HideCatchHints(){
  foreach(Layer h in catchHints)if(h!=null&&h.Visible)h.Hide();
 }
 void AlignCatches(int[] ids,Point group,Rectangle w,DateTime now){
  int shelf=ShelfHeight(ids);
  for(int id=0;id<catchHints.Length;id++){
   Layer h=catchHints[id];if(h==null||!h.Visible)continue;
   int col=Array.IndexOf(ids,id);
   if(col<0||now>=hintUntil[id]||!CanNotify(id))h.Hide();
   else h.SlideTo(CatchPoint(w,group,col,shelf));
  }
 }
 // Move existing layered windows on the mouse event. Never wait for a network frame.
 void MoveParty(Rectangle w){
  if(room==null||open||hidden||closed||joining||p.Mode==3)return;
  int[] ids=Others();if(ids.Length==0)return;
  Point group=PartnerOrigin(ids,w);
  if(friends.Visible)friends.SlideTo(group);
  if(rack.Visible)rack.SlideTo(new Point(group.X,group.Y+109));
  DateTime now=DateTime.UtcNow;AlignCatches(ids,group,w,now);AlignSpeech(ids,group,w,now);
 }
}
}
