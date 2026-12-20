using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
namespace Tide {
partial class App {
 const int FishW=132,FishH=90;
 readonly Dictionary<Catch,Layer> displays=new Dictionary<Catch,Layer>();
 bool arrange;Catch held;Point pressAt,grabOffset;bool started,fromShelf;
 Layer dragWindow,ghost;
 Rectangle journalRect;
 Dictionary<Catch,Rectangle> cards=new Dictionary<Catch,Rectangle>();
 bool OnFish(IntPtr h){return arrange&&displays.Values.Any(w=>w.IsHandleCreated&&w.Handle==h);}
 static Point ClampFish(Point center){
 Rectangle r=Screen.FromPoint(center).WorkingArea;
 return new Point(Clamp(center.X,r.Left+FishW/2,r.Right-FishW/2),Clamp(center.Y,r.Top+FishH/2,r.Bottom-FishH/2));}
 static Point TopOfFish(Point center){return new Point(center.X-FishW/2,center.Y-FishH/2);}
 static Bitmap MakeFish(Catch c,bool label){
 Bitmap b=new Bitmap(FishW,FishH,PixelFormat.Format32bppPArgb);
 using(Graphics g=Graphics.FromImage(b)){
 Art.Quality(g);float w=Math.Max(77,Math.Min(128,92+20*(float)(c.Grams/1000.0/Sea.Fish[c.Id].Ref)));
 if(c.Form>0){int tone=new[]{0,0xa2d2e8,0xf4b243,0xb491dd,0x7f81e8}[c.Form];
 for(int i=0;i<3;i++){float x=10+i*9,y=16-(i%2)*8;Art.Line(g,tone,1.8f,x,y-3,x,y+3);Art.Line(g,tone,1.8f,x-3,y,x+3,y);}}
 Art.Fit(g,Art.ImageOf(c),(FishW-w)/2f,0,w,70);
 if(label){Art.R(g,Ink,1,68,130,21,9);Art.T(g,c.Title+" "+c.Weight,3,68,126,21,10,Gold,true,1);}
 }return b;}
 void ReleaseDisplays(){
 foreach(Layer w in displays.Values)w.Dispose();
 displays.Clear();}
 void HideDisplays(){HideShelf();CancelDrag();ReleaseDisplays();arrange=false;}
 void SyncDisplays(bool force=false){
 if(closed||hidden){HideDisplays();return;}
 if(!open){if(!actions50.Visible&&!shelfDrag)RefreshShelf();}else HideShelf();
 bool editMode=open&&tab==2;
 if(arrange!=editMode){ReleaseDisplays();arrange=editMode;}
 foreach(Catch c in displays.Keys.Where(c=>!c.Displayed||!p.Bag.Contains(c)).ToArray()){displays[c].Dispose();displays.Remove(c);}
 foreach(Catch fish in p.Bag.Where(c=>c.Displayed)){
 Catch c=fish;
 Point pos=TopOfFish(ClampFish(new Point(c.DeskX,c.DeskY)));
 Layer layer;
 displays.TryGetValue(c,out layer);
 if(open&&journalRect.IntersectsWith(new Rectangle(pos,new Size(FishW,FishH)))){
 if(layer!=null)layer.Hide();continue;}
 if(held==c&&started)continue;
 if(layer==null){
 layer=new Layer(!editMode);displays.Add(c,layer);
 if(editMode){
 layer.Cursor=Cursors.SizeAll;
 layer.MouseDown+=delegate(object o,MouseEventArgs e){if(e.Button==MouseButtons.Left)StartDrag(c,(Layer)o,Cursor.Position,true);
 else if(e.Button==MouseButtons.Right){menu.BeginInvoke(new Action(delegate{if(open&&arrange)Recall(c);}));}};
 ConnectDrag(layer);}
 }
 if(force||!layer.Visible||layer.Location!=pos)using(Bitmap b=MakeFish(c,editMode))layer.Put(b,pos);
 }}
 void Recall(Catch c){
 if(held!=null)CancelDrag();
 if(c==null){foreach(var f in p.Bag){f.Displayed=false;f.Fresh=false;}Note("已收回桌面上的鱼，仍保留在鱼篓。");}
 else{c.Fresh=false;c.Displayed=false;Note(c.Title+" 已收回鱼篓。");}
 Save();ShareRack();SyncDisplays();if(open)DrawMenu();}
 Catch CardAt(Point pt){foreach(var c in cards)if(c.Value.Contains(pt))return c.Key;return null;}
 void SetupDesk(){
 ConnectDrag(menu);
 menu.MouseDown+=delegate(object o,MouseEventArgs e){
 if(e.Button==MouseButtons.Right){CloseMenu();return;}
 if(e.Button!=MouseButtons.Left)return;
 if(tab==6&&e.X>=26&&e.X<=280&&e.Y>=321&&e.Y<=350){BeginSize();Slide(e.X);return;}
 Catch fish=tab==2?CardAt(e.Location):null;
 if(fish!=null&&!editingNick)StartDrag(fish,menu,Cursor.Position,false);else Press(e.Location);};}
 void ConnectDrag(Layer w){
 w.MouseMove+=delegate{if(held!=null&&dragWindow==w)PreviewDrag(Cursor.Position);};
 w.MouseUp+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left&&held!=null&&dragWindow==w)Drop(Cursor.Position);};
 w.MouseCaptureChanged+=delegate{if(held!=null&&dragWindow==w&&!w.Capture)CancelDrag();};}
 void StartDrag(Catch c,Layer source,Point at,bool existing){
 if(!open||tab!=2||held!=null||hidden||closed)return;
 held=c;dragWindow=source;pressAt=at;started=false;fromShelf=existing;confirm="";
 Point old=ClampFish(new Point(c.DeskX,c.DeskY));
 grabOffset=existing?new Point(old.X-at.X,old.Y-at.Y):Point.Empty;
 source.Capture=true;
 }
 Point Destination(Point at){return ClampFish(new Point(at.X+grabOffset.X,at.Y+grabOffset.Y));}
 void PreviewDrag(Point at){
 if(held==null)return;if(!started&&Math.Abs(at.X-pressAt.X)+Math.Abs(at.Y-pressAt.Y)<5)return;
 started=true;ShowRecipients();
 if(ghost==null)ghost=new Layer(true);
 using(Bitmap b=MakeFish(held,true))ghost.Put(b,TopOfFish(Destination(at)));}
 void FinishDrag(){
 held=null;started=false;
 if(dragWindow!=null){Layer w=dragWindow;dragWindow=null;if(w.Capture)w.Capture=false;}
 if(ghost!=null){ghost.Dispose();ghost=null;}}
 void CancelDrag(){if(held!=null)FinishDrag();}
 void Drop(Point at){
 if(held==null)return;
 Catch c=held;bool dragged=started||Math.Abs(at.X-pressAt.X)+Math.Abs(at.Y-pressAt.Y)>=5;Point pt=Destination(at);bool old=fromShelf;
 int to=dragged?GiftAt(at):-1;FinishDrag();friends.Hide();
 if(to>=0){Offer(c,to);return;}
 if(!dragged){
 if(c.Displayed&&!old){Recall(c);return;}
 if(c.Value>0){c.Fresh=!c.Fresh;p.DeskFolded=false;deskPage=Math.Max(0,(p.Bag.TakeWhile(i=>i!=c).Count(VisibleCatch))/10);SaveSoon();Note(c.Fresh?"已加入左上角渔获区。":"已从渔获区收回。");}
 else Note("按住图片，拖到手册外再松开。");}
 else if(journalRect.Contains(at)){
 if(old){Recall(c);return;}
 Note("请把鱼拖到手册外。");}
 else{
 c.Fresh=false;c.Displayed=true;c.DeskX=pt.X;c.DeskY=pt.Y;p.Decorated=true;Save();ShareRack();
 Note("已摆上桌面。收起手册后鼠标会穿透，打开鱼篓可移动。");}
 if(open)DrawMenu();}
}
}
