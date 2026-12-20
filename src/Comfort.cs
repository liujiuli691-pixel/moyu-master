using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
namespace Tide {
public partial class Player {
 public bool DoNotDisturb,KeyChosen,ManualUpdates;
 public int HideKey;
 public bool CatAudible { get{return !DoNotDisturb&&!QuietCat&&!MuteMeow&&!NoCat;} }
}
partial class App {
 void GearButton(Graphics g){
  Rectangle area=new Rectangle(495,16,35,34);
  Button(g,"",area.X,area.Y,area.Width,area.Height,delegate{Go(6);},p.DoNotDisturb?Teal:0x384560);
  Color c=Art.C(area.Contains(pointer)?Teal:Paper);
  var st=g.Save();g.TranslateTransform(512.5f,33);
  using(var line=new Pen(c,2.3f)){line.StartCap=line.EndCap=LineCap.Round;
   for(int i=0;i<8;i++){g.DrawLine(line,0,-7,0,-9);g.RotateTransform(45);}
   g.DrawEllipse(line,-7,-7,14,14);line.Width=1.8f;g.DrawEllipse(line,-2.5f,-2.5f,5,5);
  }g.Restore(st);
  if(available!=null)Art.R(g,Gold,522,14,9,9,5);
 }
 void ToggleDnd(){
  p.DoNotDisturb=!p.DoNotDisturb;
  if(p.DoNotDisturb){
   notice=0;toast.Hide();bubble.Hide();chatHint.Hide();ClearTips();HideUpdate();
  }
  Note(p.DoNotDisturb?"勿扰已开启。消息留在同钓记录，鱼获自动入篓。":"已退出勿扰，恢复原来的猫声和气泡设置。");
 }
 void SoundSetting(){
  p.MuteMeow=!p.MuteMeow;
  Note(p.MuteMeow?"猫声已关闭，动作和表情保留。":p.DoNotDisturb?"偏好已保存，退出勿扰后恢复猫声。":p.QuietCat?"开启猫咪互动后，单击小猫就会有声音。":"单击小猫会轻声回应，划过和拖动保持安静。");
 }
 void QuickAudio(Graphics g,bool dnd,int x){
  bool on=dnd?p.DoNotDisturb:!p.MuteMeow;
  bool paused=!dnd&&on&&!p.CatAudible,active=on&&!paused;
  int bg=active?(dnd?Ink:Teal):Light,fg=active?Paper:Ink,soft=active?0xd2e9e3:Muted;
  var target=new Rectangle(x,117,205,80);
  Card(g,x,117,205,80,bg);hits.Add(new Hit{Box=target,Click=dnd?(Action)ToggleDnd:SoundSetting});
  if(target.Contains(pointer))Art.R(g,Gold,x+78,190,49,3,2);
  var st=g.Save();g.TranslateTransform(x+30,157);
  using(var pen=new Pen(Art.C(fg),2.6f){StartCap=LineCap.Round,EndCap=LineCap.Round})
  using(var fill=new SolidBrush(Art.C(dnd&&on?Gold:fg))){
   if(dnd){
    g.FillEllipse(fill,-14,-14,29,29);using(var cut=new SolidBrush(Art.C(bg)))g.FillEllipse(cut,-5,-18,24,24);
    g.FillEllipse(fill,6,-11,5,5);g.FillEllipse(fill,13,-4,3,3);
   }else{
    g.FillPolygon(fill,new[]{new Point(-15,-5),new Point(-9,-5),new Point(-2,-12),new Point(-2,12),new Point(-9,5),new Point(-15,5)});
    if(p.CatAudible){g.DrawArc(pen,-6,-8,14,16,-52,104);g.DrawArc(pen,-10,-14,25,28,-52,104);}
    else{g.DrawLine(pen,5,-5,14,5);g.DrawLine(pen,5,5,14,-5);}
   }
  }
  g.Restore(st);
  Art.T(g,dnd?"勿扰模式":"猫咪声音",x+54,128,90,29,16,fg,true);
  Art.T(g,paused?"暂停":on?"开":"关",x+146,128,51,29,12,active?Gold:Muted,true,1);
  Art.T(g,dnd?"静音并收起桌面弹框":p.DoNotDisturb?(on?"退出勿扰后恢复":"退出勿扰后仍静音"):!on?"保留表情与动作":p.QuietCat||p.NoCat?"猫咪互动已暂停":"单击时轻声回应",x+54,156,150,25,11,soft);
 }
 void QuickKeys(Graphics g){
  bool preset=keyId!=0&&activeHideKey==Keys.F8,custom=keyId!=0&&!preset;
  Button(g,"F8",311,321,112,35,delegate{string msg=ApplyHideKey(Keys.F8);if(msg!=null)Note(msg);},
   preset?Teal:Paper,preset?Paper:Ink,14);
  Button(g,"自定义",431,321,128,35,OpenKeyEditor,custom?Teal:Paper,custom?Paper:Ink,13);
 }
}
}
