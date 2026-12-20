using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
namespace Tide {
public class MemoryFish {
 public int Id;public string Name,Date;
 internal MemoryFish Copy(){return (MemoryFish)MemberwiseClone();}
}
public partial class Player {
 public List<MemoryFish> Keepsakes=new List<MemoryFish>();
}
partial class App {
 int cardPos;
 Bitmap JointCard(MemoryFish rec){
  int id=rec.Id,a=Sea.Fish[id].Area;
  var b=new Bitmap(1040,406);
  using(var g=Graphics.FromImage(b)){
   Art.Quality(g);g.ScaleTransform(2,2);g.Clear(Art.C(Ink));Art.R(g,Paper,6,6,508,191,11);
   var clip=g.Save();g.SetClip(new Rectangle(14,30,492,144));Art.Fit(g,Art.Lands[a],14,-20,492,236);g.Restore(clip);
   Art.R(g,Ink,14,14,492,31,8);
   Art.T(g,"同钓手记    /    "+Sea.Areas[a],27,14,284,31,14,Gold,true);
   Art.T(g,rec.Date,316,14,176,31,12,Paper,true,2);
   Art.Fit(g,Art.Pal(p,3),41,56,115,102);
   Art.Fit(g,Art.Cats[6],364,56,115,102);
   Art.Fit(g,Art.Portrait(id),166,49,188,103);
   Art.R(g,Ink,14,155,492,35,8);
   Art.T(g,p.Nickname,19,155,144,35,14,Paper,true,1);
   Art.T(g,Sea.Fish[id].Name,161,155,198,35,15,Gold,true,1);
   Art.T(g,rec.Name,361,155,141,35,14,Paper,true,1);
  }return b;
 }
 void StampPage(Graphics g){
  Head(g,"双人纪念","收藏 "+p.StampCount()+" 枚印记    ·    每个条目保留初次同钓");
  int n=p.Keepsakes.Count;cardPos=Clamp(cardPos,0,Math.Max(0,n-1));
  if(n==0){
   Card(g,18,151,553,202,Blue);Art.Fit(g,Art.Cats[1],210,165,169,102);
   Art.T(g,"和钓友各自钓起同一种鱼，就能留下合影。",32,275,526,28,16,Ink,true,1);
   Art.T(g,"旧版印记保留计数。再次同钓可补齐合影。",32,308,526,24,12,Muted,true,1);
  }else{
   var record=p.Keepsakes[n-cardPos-1];
   using(var card=JointCard(record))Art.Fit(g,card,22,150,546,208);
   Pages(g,cardPos,n,1,delegate{cardPos--;},delegate{cardPos++;});
   Button(g,"保存合影",180,370,121,37,delegate{
    try{
     string dir=Path.Combine(folder,"同钓合影");Directory.CreateDirectory(dir);
     string path=Path.Combine(dir,"同钓-"+(record.Id+1)+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".png");
     using(var card=JointCard(record))card.Save(path,System.Drawing.Imaging.ImageFormat.Png);
     Note("已保存到游戏目录下的「同钓合影」文件夹。");
    }catch{Note("未能保存合影，请检查目录权限。");}
   },Gold,Ink);
  }
  Button(g,"本周榜单",308,370,124,37,delegate{Go(21);},Mint,Teal);
  Button(g,"去同钓",440,370,131,37,delegate{Go(7);},Teal,Paper);
 }
}
}