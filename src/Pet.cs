using System;
using System.Drawing;
using System.Windows.Forms;
namespace Tide {
partial class App {
 readonly Timer tapTimer=new Timer();
 Point firstTap;double lastMeow=-3;
 void SetupPetTap(){
  rig.MouseLeave+=delegate{ForgetStroke();};
  tapTimer.Interval=Math.Max(160,SystemInformation.DoubleClickTime);
  tapTimer.Tick+=delegate{tapTimer.Stop();if(!down)PatCat();};
 }
 void CatTap(Point pos){
  if(hidden||closed||p.NoCat||open)return;
  ClearPetMotion();
  if(ChatReady()){
   Size d=SystemInformation.DoubleClickSize;
   if(tapTimer.Enabled&&Math.Abs(pos.X-firstTap.X)<=d.Width&&Math.Abs(pos.Y-firstTap.Y)<=d.Height){
    tapTimer.Stop();Editor(false,true);return;
   }
   tapTimer.Stop();firstTap=pos;tapTimer.Start();return;
  }
  PatCat();
 }
 void PatCat(){
  if(hidden||closed||open||p.NoCat||p.QuietCat||elapsed-lastMeow<.65)return;
  lastMeow=elapsed;p.Pats++;
  BeginGesture(CatGesture.Tap,1.24);SaveSoon();
  if(p.CatAudible&&tray!=null)Purr.Play();
 }
 int emote,strokeDir;
 double emoteUntil,gestureStart,gestureEnd,strokeAt=-5;
 float strokeEdge;
 bool overCat;
 CatGesture gesture;
 CatGesture CurrentGesture {
  get{
   if(closed||hidden||open||down||tapTimer.Enabled||p.NoCat||p.QuietCat||elapsed>=gestureEnd)return CatGesture.None;
   if(gesture!=CatGesture.Tap&&lift>.02)return CatGesture.None;
   return gesture;
  }
 }
 double GestureTime {get{return Math.Max(0,elapsed-gestureStart);}}
 void ForgetStroke(){strokeDir=0;strokeAt=-5;overCat=false;}
 void ClearPetMotion(){
  ForgetStroke();gesture=CatGesture.None;gestureEnd=0;
 }
 void BeginGesture(CatGesture kind,double duration){
  gesture=kind;gestureStart=elapsed;gestureEnd=elapsed+duration;
  if(kind!=CatGesture.Peek)emoteUntil=0;
  if(timer.Enabled)timer.Interval=40;
  Render();
 }
 int Pose(){
  if((bite&&!Subtle)||lift>.02)return 2;
  if(down&&moved&&!p.QuietCat)return 6;
  switch(CurrentGesture){
   case CatGesture.Tap:return GestureTime<.46?2:3;
   case CatGesture.Rub:return 3;
   case CatGesture.Peek:return 6;
  }
  if(elapsed<emoteUntil)return emote;
  if(!p.QuietCat){
   if(remain<2.0)return 6;
   if(interest>.06f)return 0;
   double t=elapsed%64;
   if(t>12&&t<15)return 5;
   if(t>24&&t<43)return 1;
   if(t>=43&&t<46)return 4;
   if(t>=54&&t<57)return 6;
  }
  return 0;
 }
 void React(int id,double duration){
  ClearPetMotion();
  if(p.QuietCat||p.NoCat)return;
  emote=id;emoteUntil=elapsed+duration;
 }
 void Stroke(float x,float y){
  // Coordinates are local to the cat after scaling and reversing the rig.
  if(down||open||closed||hidden||lift>.02||p.NoCat||p.QuietCat||tapTimer.Enabled||
     edit!=null||x<137||x>211||y<72||y>154){
   ForgetStroke();return;
  }
  if(CurrentGesture==CatGesture.Tap||CurrentGesture==CatGesture.Rub||elapsed<emoteUntil)return;
  if(!overCat){
   overCat=true;
   if(CurrentGesture!=CatGesture.Peek)BeginGesture(CatGesture.Peek,.83);
  }
  // A straight crossing is only a look. Count a stroke after a distinct return pass.
  if(y>131||x>196){strokeDir=0;strokeAt=-5;return;}
  if(elapsed-strokeAt>.85){strokeDir=0;strokeEdge=x;}
  strokeAt=elapsed;
  const float distance=12f;
  if(strokeDir==0){
   if(Math.Abs(x-strokeEdge)>=distance){strokeDir=Math.Sign(x-strokeEdge);strokeEdge=x;}
   return;
  }
  float progress=(x-strokeEdge)*strokeDir;
  if(progress>=0){strokeEdge=x;return;}
  if(progress>-distance)return;
  strokeDir=0;strokeAt=-5;p.Pats++;
  BeginGesture(CatGesture.Rub,1.45);SaveSoon();
 }
 void Feed(){
 if(p.Treats<=0){Note("每钓到 3 尾获得 1 份猫零食，不消耗鱼篓里的鱼。");return;}
 if(p.NoCat||p.QuietCat){Note("在偏好里显示小猫并开启互动，即可喂食。");return;}
 if(bite){Note("先提竿再回来喂猫吧。");return;}
 p.Treats--;p.Fed++;React(7,3.6);CloseMenu();}
 void BeachPal(Graphics g){
 Card(g,18,116,553,99,Peach);
 Art.Fit(g,Art.Cats[3],23,120,117,89);
 Art.T(g,"围巾与海风",149,126,210,29,18,Ink,true);
 Art.T(g,"轻抚 "+p.Pats+" 次    ·    投喂 "+p.Fed+" 次",149,157,247,22,13,Muted,true);
 Art.T(g,"划过伸爪，来回轻抚眯眼，单击回应。",149,181,238,23,12,Muted);
 Button(g,"喂零食  × "+p.Treats,400,142,151,43,Feed,Teal,Paper);
 Card(g,18,225,552,132,Mint);
 Art.T(g,"猫咪手记",34,232,220,26,15,Ink,true);
 int[] poses={1,4,5,6,3,7};
 for(int i=0;i<6;i++){int x=25+90*i;Art.Fit(g,Art.Cats[poses[i]],x,259,80,63);
 Art.T(g,new[]{"午睡","伸展","舔爪","好奇","喜欢","开饭"}[i],x,323,80,24,12,Teal,true,1);}
 Button(g,"返回猫咪互动",20,369,166,38,delegate{Go(9);});
 Art.T(g,"每钓 3 尾得 1 份零食，离线不会挨饿。",192,369,372,38,13,Muted,false,2);}
}
}
