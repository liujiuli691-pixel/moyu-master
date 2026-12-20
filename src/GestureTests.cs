using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Imaging;
namespace Tide {
partial class App {
 void TestPass(int x,int y){
  Move(rig,new MouseEventArgs(MouseButtons.None,0,(int)Math.Round((p.Left?222-x:x)*Scale),(int)Math.Round(y*Scale),0));
 }
 void CheckCatGestures(string root){
  saves=null;tapTimer.Stop();timer.Stop();remain=12;lift=0;elapsed=64;emoteUntil=0;
  down=open=hidden=bite=false;
  foreach(int zoom in new[]{20,100,145,150})foreach(bool flipped in new[]{false,true}){
   p=new Player{Zoom=zoom,Left=flipped};Reposition();ClearPetMotion();elapsed+=3;
   double previous=lastMeow;TestPass(142,104);TestPass(163,102);TestPass(181,105);
   Assert(p.Pats==0&&CurrentGesture==CatGesture.Peek&&Pose()==6&&lastMeow==previous,"crossing is silent "+zoom+" mirror "+flipped);
   TestPass(179,104);Assert(p.Pats==0,"jitter is not petting "+zoom+" mirror "+flipped);
   TestPass(150,105);TestPass(186,102);
   Assert(p.Pats==1&&CurrentGesture==CatGesture.Rub&&Pose()==3&&lastMeow==previous,"return stroke makes notes only "+zoom+" mirror "+flipped);
   CatTap(new Point(168,111));Assert(p.Pats==2&&CurrentGesture==CatGesture.Tap&&Pose()==2&&lastMeow==elapsed,"click takes priority "+zoom+" mirror "+flipped);
   elapsed+=.51;TestPass(170,110);Assert(CurrentGesture==CatGesture.Tap&&Pose()==3,"hover cannot replace heart");
   elapsed+=1;Assert(CurrentGesture==CatGesture.None,"transient gesture ends");
  }
  p=new Player{Zoom=100};Reposition();ClearPetMotion();elapsed+=3;double quiet=lastMeow;
  TestPass(152,111);TestPass(176,111);TestPass(91,102);TestPass(150,109);
  Assert(p.Pats==0,"crossing out of the cat clears stroke");
  elapsed+=1.1;TestPass(184,98);Assert(p.Pats==0,"slow unrelated passes do not count");
  ClearPetMotion();p.QuietCat=true;TestPass(153,115);CatTap(new Point(180,110));
  Assert(CurrentGesture==CatGesture.None&&lastMeow==quiet&&p.Pats==0,"quiet cat suppresses both");
  p.QuietCat=false;p.NoCat=true;TestPass(175,115);CatTap(new Point(180,110));
  Assert(CurrentGesture==CatGesture.None&&lastMeow==quiet,"hidden cat doesn't react");
  p.NoCat=false;down=moved=true;TestPass(145,109);TestPass(175,109);TestPass(145,109);
  Assert(p.Pats==0&&lastMeow==quiet&&CurrentGesture==CatGesture.None,"dragging makes no gesture");
  down=moved=false;bite=true;TestPass(150,104);Assert(Pose()==2&&CurrentGesture==CatGesture.Peek,"bite retains alert pose while showing hover marks");
  bite=false;TestPass(149,103);OpenMenu(0);Assert(CurrentGesture==CatGesture.None,"menu clears gesture");
  Practice();CloseMenu();timer.Stop();
  int oldCount=p.Pats;CatTap(new Point(178,108));TestPass(153,110);
  Assert(tapTimer.Enabled&&CurrentGesture==CatGesture.None,"pending room click blocks pass");
  CatTap(new Point(178,108));Assert(edit!=null&&CurrentGesture==CatGesture.None&&lastMeow==quiet&&p.Pats==oldCount,"double click chat never emits a heart or a sound");
  EndEdit(false);LeaveRoom();timer.Stop();
  using(var sheet=new Bitmap(800,520))using(Graphics canvas=Graphics.FromImage(sheet)){
   canvas.Clear(Art.C(0x29384d));Art.Quality(canvas);
   for(int row=0;row<2;row++)for(int col=0;col<4;col++){
    p=new Player{Zoom=150,Cat=row,Charm=1};elapsed=128;remain=10;ClearPetMotion();
    if(col>0){gesture=(CatGesture)col;gestureStart=elapsed-.27;gestureEnd=elapsed+1;}
    using(var art=Sprite(false))using(var fxFrame=Sprite(true)){
     var old=canvas.Save();canvas.SetClip(new Rectangle(col*200,row*260,200,260));
     canvas.DrawImageUnscaled(art,col*200-150,row*260-12);
     canvas.DrawImageUnscaled(fxFrame,col*200-150,row*260-12);
     Art.T(canvas,new[]{"待机","划过","来回轻抚","单击"}[col],200*col,row*260+220,200,34,15,Paper,true,1);
     canvas.Restore(old);
    }
   }
   sheet.Save(Path.Combine(root,"pet-gestures.png"),ImageFormat.Png);
  }
 }
}
}
