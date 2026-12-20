using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Collections.Generic;
namespace Tide {
public partial class Player {
 public List<Catch> Pond=new List<Catch>();
 public int PondBackground;
 public int PondBonus{
  get{
   var fish=Pond.Where(c=>string.IsNullOrEmpty(c.From)&&c.Value>0).ToArray();
   return Math.Min(6,fish.Select(c=>Sea.Fish[c.Id].Area).Distinct().Count()+(fish.Any(c=>c.Rank>=5)?1:0)+(fish.Any(c=>c.Form>0)?1:0));
  }
 }
 public bool PondValid(){
  return Pond!=null&&Pond.Count<=6&&PondBackground>=0&&PondBackground<Sea.Areas.Length&&
   Pond.All(c=>c!=null&&!c.Fresh&&!c.Displayed&&!c.Odd&&c.Id>=0&&c.Id<Sea.Fish.Length&&c.Form>=0&&c.Form<5&&c.Grams>0&&c.Grams<=Sea.MaxGrams&&c.Value>=0);
 }
}
partial class App {
 int pondPage,pondSelected=-1;
 bool pondUnique;
 bool PondAllowed(Catch c){return !c.Displayed&&!c.Odd&&c.Grams>0;}
 void PondTransfer(Catch c,bool add){
  if(deal!=null||offering!=null){Note("先完成或取消交换，再移动鱼。");return;}
  var from=add?p.Bag:p.Pond;var to=add?p.Pond:p.Bag;int i=from.IndexOf(c);
  if(i<0||to.Contains(c)||add&&(p.Pond.Count>=6||!PondAllowed(c))){Note("鱼塘已满，或这条鱼的状态有变化。");return;}
  bool fresh=c.Fresh;from.RemoveAt(i);to.Add(c);c.Fresh=false;
  Save();
  if(saveError&&!practice){to.Remove(c);from.Insert(i,c);c.Fresh=fresh;Note("未能写入存档，鱼已留在原处。");return;}
  receipt50=null;ShareRack();RefreshShelf();
  pondSelected=add?p.Pond.Count-1:-1;Go(29);Note(c.Title+(add?" 已游入鱼塘，不参与出售。":" 已回到鱼篓，保留原保护状态。"));
 }
 void PondDraw(Graphics g,int x,int y,int i){
  var f=p.Pond[i];bool chosen=pondSelected==i;
  if(chosen)Art.R(g,0xe8fbf3,x+1,y+1,167,68,13);
  var state=g.Save();
  if(i%2==1){g.TranslateTransform(x+169,y);g.ScaleTransform(-1,1);}else g.TranslateTransform(x,y);
  Art.Fit(g,Art.ImageOf(f),10,0,144,64);g.Restore(state);
  Pill(g,Sea.Ranks[f.Rank],x+4,y+2,32,colors[f.Rank]);
  hits.Add(new Hit{Box=new Rectangle(x,y,169,70),Click=delegate{pondSelected=i;}});
 }
 void PaintPond(Graphics g,int zone,bool decor){
  var clip=g.Save();g.SetClip(new Rectangle(18,151,553,211));Art.Fit(g,Art.Lands[zone],18,63,553,275);
  using(var grad=new LinearGradientBrush(new Point(18,199),new Point(18,363),Art.C(0x9cddda),Art.C(0x3e829c)))g.FillRectangle(grad,18,199,554,164);
  for(int i=0;i<44;i++){
   int u=22+i*79%550,v=198+i*31%163;
   using(var pen=new Pen(Color.FromArgb(105,241,255,255),1.5f)){
    if(i%3==0)g.DrawEllipse(pen,u,v,4+i%6,4+i%6);else g.DrawLine(pen,u,v,u+22,v);
   }
  }
  for(int i=0;i<39;i++){
   int u=16+i*15,h=346+i%3*3;
   Art.Line(g,0x377c75,4,u,363,u+4,h);Art.Line(g,0x66aca2,3,u,361,u-5,h+3);
  }
  g.Restore(clip);
  if(decor)GardenFrame(g,zone);
  int firstHit=hits.Count;
  for(int i=0;i<6;i++){
   int x=33+i%3*176,y=205+i/3*74;
   if(i<p.Pond.Count)PondDraw(g,x,y,i);
   else if(tab==29)Button(g,"＋  放入",x+42,y+20,87,32,delegate{pondPage=0;Go(30);},0xcdeae3,Teal,12);
  }
  if(tab==31)hits.RemoveRange(firstHit,hits.Count-firstHit);
 }
 void PondPage(Graphics g){
  if(pondSelected>=p.Pond.Count)pondSelected=-1;
  Art.T(g,"我的鱼塘   "+p.Pond.Count+" / 6",19,111,142,37,16,Ink,true);Button(g,"造景",165,114,61,32,delegate{PreviewGarden(p.PondBackground);},Gold,Ink,12);
  Art.T(g,"每亲钓 10 尾  ·  笔记 +"+p.PondBonus,228,111,180,35,12,Teal,true,2);
  Button(g,Sea.Areas[p.PondBackground]+"  ›",418,113,153,33,delegate{
   int bg=p.PondBackground;
   for(int i=1;i<=Sea.Areas.Length;i++){
    int a=(bg+i)%Sea.Areas.Length;
    if(practice||p.Total>=Sea.Need[a]){p.PondBackground=a;break;}
   }
   Note(p.PondBackground==bg?"亲钓解锁更多水域后可换景。":"已更换鱼塘背景，不影响当前垂钓水域。");
  },Blue,Ink);
  PaintPond(g,p.PondBackground,p.GardenOwned(p.PondBackground)&&!p.GardenHidden);
  if(pondSelected>=0){
   var c=p.Pond[pondSelected];
   Art.T(g,c.Title+"   "+c.Weight+(string.IsNullOrEmpty(c.From)?"":"   ·   "+c.From),23,367,336,39,13,Ink,true);
   Button(g,"收回鱼篓",360,368,107,39,delegate{PondTransfer(c,false);},Mint,Teal);
  }else{
   Button(g,"挑选鱼",18,368,103,39,delegate{pondPage=0;Go(30);},Teal,Paper);
   Art.T(g,"亲钓每个水域 +1，含 S 级以上、特殊形态各 +1",124,367,342,39,12,Muted,true,1);
  }
  Button(g,"手册",475,368,96,39,delegate{Go(22);},Ink,Paper);
 }
 void FillPond(Graphics g){
  var fish=p.Bag.Where(PondAllowed).OrderByDescending(c=>c.Rank).ThenByDescending(c=>c.Form).ThenByDescending(c=>c.Grams);
  var items=(pondUnique?fish.GroupBy(c=>Sea.Fish[c.Id].Area).Select(gr=>gr.First()):fish.AsEnumerable()).ToArray();
  Art.T(g,"挑选一尾鱼",20,113,180,34,17,Ink,true);
  Button(g,pondUnique?"每处最稀有":"全部候选  "+items.Length,210,113,173,34,delegate{pondUnique=!pondUnique;pondPage=0;},Mint,Teal);
  Button(g,"返回鱼塘",391,113,180,34,delegate{Go(29);},Ink,Paper);
  pondPage=Clamp(pondPage,0,Math.Max(0,(items.Length-1)/6));
  for(int i=0;i<6&&pondPage*6+i<items.Length;i++){
   var c=items[pondPage*6+i];int x=18+i%3*186,y=152+i/3*106;
   Button(g,"",x,y,180,100,delegate{PondTransfer(c,true);},Light);
   Art.Fit(g,Art.ImageOf(c),x+26,y+2,126,57);Pill(g,Sea.Ranks[c.Rank],x+6,y+5,36,colors[c.Rank]);
   Art.T(g,c.Title,x+2,y+55,176,22,13,Ink,true,1);
   Art.T(g,Sea.Areas[Sea.Fish[c.Id].Area]+"  ·  "+c.Weight,x+2,y+76,176,21,11,Muted,true,1);
  }
  if(items.Length==0)Art.T(g,"鱼篓里还没有候选鱼。手动展示的鱼要先收回。",20,212,550,95,15,Muted,true,1);
  Pages(g,pondPage,items.Length,6,delegate{pondPage--;},delegate{pondPage++;});
  Art.T(g,"保护状态会保留。纪念鱼和代钓鱼不增加笔记。",174,367,394,39,12,Muted,true,2);
 }
}
}