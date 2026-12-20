using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
namespace Tide {
partial class App {
 int layer60,atlasRank=-1,detailWater,subject60;
 string atlasSearch="";
 void FocusOn(int id){Go(1);book=Sea.Fish[id].Area;selected=id;layer60=Sea.Kind(id);}
 void Details(int a){detailWater=a;Go(28);}
 void ResearchPage(int id){subject60=id;Go(23);}
 static bool NameMatch(int id,string term){
  var f=Sea.Fish[id];int code;
  return f.Name.Contains(term)||Sea.Areas[f.Area].Contains(term)||int.TryParse(term.TrimStart('#'),out code)&&code==id+1;
 }
 int[] Choices(){
  IEnumerable<int> ids=atlasSearch!=""?Enumerable.Range(0,Sea.Fish.Length).Where(i=>NameMatch(i,atlasSearch)):Sea.Pool[book].AsEnumerable();
  if(layer60>=0)ids=ids.Where(i=>Sea.Kind(i)==layer60);
  if(atlasRank>=0)ids=ids.Where(i=>Sea.Fish[i].Rank==atlasRank);
  if(atlasFilter==1)ids=ids.Where(i=>p.Count[i]==0);
  if(atlasFilter==2)ids=ids.Where(i=>p.CanLand(i)&&(practice||Sea.Fish[i].Area==p.Area||p.Total>=Sea.Need[Sea.Fish[i].Area]));
  if(atlasFilter==3)ids=ids.Where(i=>p.Count[i]>0);
  return ids.ToArray();
 }
 void FishShadow(Graphics g,int id,int x,int y,int width,int height){
  var img=Art.Portrait(id);
  using(var filters=new ImageAttributes()){
   var m=new ColorMatrix();m.Matrix00=m.Matrix11=m.Matrix22=0;m.Matrix40=.45f;m.Matrix41=.55f;m.Matrix42=.59f;m.Matrix33=.54f;
   filters.SetColorMatrix(m);g.DrawImage(img,new Rectangle(x,y,width,height),0,0,img.Width,img.Height,GraphicsUnit.Pixel,filters);
  }
  Art.T(g,"?",x,y,width,height,19,Paper,true,1);
 }
 void Book(Graphics g){
  var match=Choices();int ix=Array.IndexOf(match,selected);if(ix<0&&match.Length>0){selected=match[0];ix=0;}
  bool global=atlasSearch!="";
  Button(g,global?atlasSearch+"  ×":Sea.Areas[book]+"  ▾",18,114,123,32,delegate{if(global)Go(1);else{Go(18);waterPage=book/3;}},Ink,Paper);
  Button(g,"查找",146,114,59,32,delegate{EditIdentity(false,true);},Blue,Ink);
  Button(g,new[]{"全部","未收集","可追踪","已收集"}[atlasFilter]+"  ›",210,114,91,32,delegate{atlasFilter=(atlasFilter+1)%4;},Mint,Teal);
  Button(g,atlasRank<0?"品质  ›":Sea.Ranks[atlasRank]+"  ›",306,114,70,32,delegate{atlasRank=atlasRank<0?7:atlasRank-1;},Fog,Ink);
  Button(g,"总览",381,114,66,32,delegate{Go(27);},Light,Teal);
  Button(g,"奇物图鉴  ›",452,114,119,32,delegate{Go(19);},Ink,Paper);
  for(int j=0;j<6;j++){int h=j-1;
   string label=h<0?"全册":h==0?"原生":(Sea.Season==h-1?"● ":"")+(global?Sea.Seasons[h-1]:Sea.Habitat[book][h]);
   Button(g,label,18+j*93,151,88,27,delegate{layer60=h;},layer60==h?Teal:Light,layer60==h?Paper:Muted,12);
  }
  if(match.Length==0){Art.T(g,"当前条件下没有鱼种",20,220,550,48,17,Muted,true,1);Button(g,"清空筛选",210,281,170,40,delegate{layer60=atlasRank=-1;atlasFilter=0;},Mint,Teal);return;}
  int page=ix/4,pages=(match.Length+3)/4;
  if(page>0)wheelUp=delegate{selected=match[page*4-4];};
  if(page+1<pages)wheelDown=delegate{selected=match[page*4+4];};
  Button(g,"‹",18,185,26,103,wheelUp,Fog,wheelUp==null?Muted:Ink,18);
  Button(g,"›",545,185,26,103,wheelDown,Fog,wheelDown==null?Muted:Ink,18);
  for(int i=0;i<4&&i+page*4<match.Length;i++){
   int id=match[page*4+i],x=49+i*124;var f=Sea.Fish[id];bool known=p.Count[id]>0;
   Button(g,"",x,185,119,103,delegate{selected=id;},selected==id?Teal:Fog);
   Art.R(g,selected==id?0xe0f2e9:0xf8f5ec,x+2,187,115,99,6);
   Art.T(g,"#"+(id+1).ToString("0000"),x+6,187,56,18,10,Muted,true);
   Art.T(g,f.Grade,x+72,187,40,18,11,colors[f.Rank],true,2);
   if(known)Art.Fit(g,Art.Portrait(id),x+4,205,110,57);else FishShadow(g,id,x+9,206,101,55);
   Art.T(g,f.Name,x+2,261,115,23,f.Name.Length>8?10:12,known?Ink:Muted,true,1);
  }
  int fish=selected;var target=Sea.Fish[fish];bool blocked=!p.CanLand(fish),away=p.Area!=target.Area,tracking=p.Target==fish;
  int prog=p.Study[fish],goal=p.TrackGoal(fish);
  Card(g,18,295,553,115,Light);
  Art.T(g,target.Name,29,299,205,26,16,Ink,true);
  Art.T(g,(page+1)+" / "+pages+" 页   ·   "+match.Length+" 条",223,298,153,26,12,Muted,true,2);
  Art.T(g,(global?Sea.Areas[target.Area]+" · ":"")+target.Hint,29,325,350,22,12,Muted);
  Art.T(g,p.Count[fish]>0?"亲钓 "+p.Count[fish]+" 尾    ·    最重 "+Sea.Kg(p.Record[fish]):"尚未发现    ·    参考体重 "+target.Ref+" kg",29,347,351,23,12,Ink,true);
  string hint=blocked?"承重不足":away?"前往"+Sea.Areas[target.Area]:prog>=goal-1?"下次必遇":"推荐"+Sea.Baits[Sea.Favorite(fish)];
  Art.T(g,(tracking?"追踪中":"追踪进度")+"   "+prog+" / "+goal+"   ·   "+hint,29,370,347,22,12,blocked?Red:Teal,true);
  Art.R(g,0xd2dad0,29,396,344,5,2);if(prog>0)Art.R(g,Teal,29,396,344f*Math.Min(prog,goal)/goal,5,2);
  Button(g,tracking?"停止追踪":"追踪这条鱼",389,301,171,31,delegate{p.Track(fish);Note(p.Target==-1?"已停止追踪，进度保留。":TrackingTip(fish));},Teal,Paper);
  Button(g,"形态与纪录  ›",389,337,171,31,delegate{ResearchPage(fish);},Paper,Ink);
  Button(g,blocked?"升级渔具  ›":away?"前往"+Sea.Areas[target.Area]:"换用"+Sea.Baits[Sea.Favorite(fish)],389,373,171,30,delegate{
   if(blocked)Go(3);else if(away)Travel(target.Area);else{p.Bait=Sea.Favorite(fish);Note("已选择"+Sea.Baits[p.Bait]+"，每次提竿 "+Sea.BaitCost[p.Bait]+" 金。");}
  },Mint,Teal);
 }
 void WaterDetail(Graphics g){
  int a=detailWater;bool ok=practice||p.Total>=Sea.Need[a];int n=p.FishIn(a);
  Head(g,Sea.Areas[a]+"   ·   "+Sea.Biome[a],"已发现 "+n+" / 80    ·    "+(ok?"已解锁":"解锁需亲钓 "+Sea.Need[a]+" 尾"));
  Card(g,18,151,277,205,Blue);Art.Fit(g,Art.Lands[a],24,158,265,128);
  Art.T(g,Sea.Scene[a].Substring(0,Math.Min(18,Sea.Scene[a].Length)),30,291,251,24,13,Ink,true);
  Art.T(g,Sea.Scene[a].Length>18?Sea.Scene[a].Substring(18):"",30,317,251,23,13,Muted,true);
  for(int h=0;h<5;h++){
   int idx=Sea.Pool[a][16*h],y=151+41*h;
   int c=Sea.Pool[a].Skip(16*h).Take(16).Count(i=>p.Count[i]>0);
   Button(g,"",304,y,267,37,delegate{FocusOn(idx);},h==Sea.Season+1?Mint:Light);
   Art.T(g,Sea.Habitat[a][h],314,y,93,37,14,Ink,true);
   Art.T(g,h==0?"全年":Sea.Seasons[h-1]+(h==Sea.Season+1?" ●":""),409,y,70,37,12,Teal,true);
   Art.T(g,c+" / 16   ›",478,y,81,37,13,Muted,true,2);
  }
  Button(g,"地图",18,367,96,39,delegate{Go(18);waterPage=a/3;});
  Button(g,p.RewardAt(a)?"领取  ·  "+p.RewardLine(a):n==80?"全册已完成":"再发现 "+(Player.Steps[p.StageAt(a)]-n)+" 种可领奖",121,367,280,39,delegate{if(p.RewardAt(a))ClaimWater(a);else FocusOn(p.NextTarget(a));},p.RewardAt(a)?Gold:Mint,Ink);
  Button(g,a==p.Area?"返回渔场":ok?"前往这里":"还差 "+(Sea.Need[a]-p.Total)+" 尾",408,367,163,39,delegate{Travel(a);},ok?Teal:Fog,ok?Paper:Muted);
 }
}
}