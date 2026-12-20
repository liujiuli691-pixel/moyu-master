using System;
using System.Drawing;
using System.Linq;
namespace Tide {
partial class App {
 int atlasFilter,waterPage,findPage,findIndex=1;
 void Travel(int a){
  if(p.Area==a){Go(0);return;}
  if(room!=null&&!room.Host){Note("当前水域由房主选择。");return;}
  if(!practice&&p.Total<Sea.Need[a]){Note("再亲钓 "+(Sea.Need[a]-p.Total)+" 尾就能解锁"+Sea.Areas[a]+"。");return;}
  p.Area=a;Net("AREA|"+a);Net("WAIT");ResetWait(5);Go(0);Note("已前往"+Sea.Areas[a]+"，合上手册后开始。");
 }
 void ClaimWater(int a){
  string reward=p.RewardLine(a);if(p.ClaimArea(a))Note(Sea.Areas[a]+" · 已领取 "+reward);
 }
 void WaterMap(Graphics g){
  Art.T(g,practice?"水域地图 · 练习全开放":"水域地图",20,113,250,34,18,Ink,true);
  Art.T(g,"亲钓 "+p.Total+" 尾",230,113,189,34,13,Muted,true,2);
  Button(g,"返回渔场",438,114,132,32,delegate{Go(0);},Mint,Teal);
  for(int i=0;i<3;i++){
   int a=waterPage*3+i,x=18+i*186;bool on=a==p.Area,ok=practice||p.Total>=Sea.Need[a],reward=p.RewardAt(a);
   Card(g,x,154,180,208,on?Mint:Light);
   Art.T(g,Sea.Areas[a],x+10,157,112,30,15,Ink,true);Art.T(g,Sea.Biome[a],x+116,158,54,29,11,Muted,true,2);
   Art.Fit(g,Art.Lands[a],x+6,190,168,82);
   hits.Add(new Hit{Box=new Rectangle(x+4,154,172,118),Click=delegate{Details(a);}});
   Button(g,reward?"领取阶段奖励  ›":"图鉴   "+p.FishIn(a)+" / 80    ›",x+10,277,160,31,delegate{
    if(reward){ClaimWater(a);return;}FocusOn(Sea.Pool[a][0]);
   },reward?Gold:Paper,Ink,12);
   Button(g,on?"正在垂钓":ok?"前往这里":"还差 "+(Sea.Need[a]-p.Total)+" 尾",x+10,315,160,37,delegate{Travel(a);},ok?Teal:Fog,ok?Paper:Muted);
  }
  Pages(g,waterPage,Sea.Areas.Length,3,delegate{waterPage--;},delegate{waterPage++;});
  for(int i=0;i<10;i++){int j=i;Button(g,(i+1).ToString(),182+39*i,372,35,33,delegate{waterPage=j;},i==waterPage?Teal:Light,i==waterPage?Paper:Muted,12);}
 }
 void FindBook(Graphics g){
  int count=p.FindCount.Count(x=>x>0);
  Art.T(g,"奇物图鉴    "+count+" / "+(Finds.All.Length-1),20,112,247,33,18,Ink,true);
  Art.T(g,p.PairFound?"成就  ·  好事成双":"寻找一双旧皮鞋",250,112,171,33,13,p.PairFound?Teal:Muted,true,2);
  Button(g,"鱼类图鉴   ›",439,114,132,32,delegate{Go(1);},Teal,Paper);
  for(int i=0;i<6;i++){
   int id=1+findPage*6+i;if(id>=Finds.All.Length)break;
   var f=Finds.All[id];bool got=p.FindCount[id]>0;
   int x=18+i%3*186,y=153+i/3*65;
   Button(g,"",x,y,180,60,delegate{findIndex=id;},id==findIndex?Mint:Light);
   if(got)Art.Fit(g,Art.OddPic[id],x+5,y+5,49,48);else Art.T(g,"?",x+4,y+3,48,49,27,Muted,true,1);
   Art.T(g,got?f.Name:f.Group,x+55,y+6,121,24,12,Ink,true);
   Art.T(g,Sea.Ranks[f.Rank]+"   ·   "+(got?"发现 "+p.FindCount[id]+" 次":"未收集"),x+55,y+29,120,24,12,colors[f.Rank],true);
  }
  var focus=Finds.All[findIndex];bool known=p.FindCount[findIndex]>0;
  Card(g,18,286,552,76,Blue);
  if(known)Art.Fit(g,Art.OddPic[findIndex],28,289,77,67);else I(g,5,33,294,55);
  Art.T(g,(known?focus.Name:focus.Group)+"    ·    "+Sea.Ranks[focus.Rank]+"    ·    "+focus.Gold+" 金",114,294,440,27,15,Ink,true);
  Art.T(g,known?focus.Story:"亲钓 3 尾后有机会捞到。奇物中出现概率 "+(focus.Odds/100.0).ToString("0.##")+"%。",114,323,440,25,12,Muted);
  Pages(g,findPage,Finds.All.Length-1,6,delegate{findPage--;findIndex=1;},delegate{findPage++;findIndex=7;});
  Button(g,p.PairFound?(p.WearMedal?"摘下双鞋勋章":"戴上双鞋勋章"):"集齐左右鞋解锁勋章",180,371,210,35,p.PairFound?(Action)delegate{p.WearMedal=!p.WearMedal;Render();}:null,p.PairFound?Peach:Fog,p.PairFound?Ink:Muted,12);
  Button(g,"鱼篓中的奇物",400,371,170,35,delegate{Go(2);bagGroup=2;},Ink,Paper);
 }
 void SevenDays(Graphics g){
  var today=p.Daily();DateTime now=DateTime.Today;
  var days=Enumerable.Range(0,7).Select(i=>i==0?today:p.History.FirstOrDefault(d=>d.Date==Player.DayId(now.AddDays(-i)))??new FishingDay()).ToList();
  Art.T(g,"近七天   ·   "+days.Sum(d=>d.Landed)+" 尾    "+Sea.Kg(days.Sum(d=>d.Grams)),21,112,395,34,17,Ink,true);
  Button(g,"今日战报",438,114,132,32,delegate{Go(16);},Mint,Teal);
  string[] labels50={"日期","亲钓","总重","代钓","新鱼种","渔获收入"};int[] col={20,102,181,291,360,432,570};
  for(int i=-1;i<7;i++){
   int y=153+32*(i+1);var d=days[Math.Max(0,i)];
   string[] vals=i<0?labels50:new[]{i==0?"今天":now.AddDays(-i).ToString("MM / dd"),d.Landed+"",Sea.Kg(d.Grams),d.Assists+"",d.NewSpecies+"",d.Revenue.ToString("N0")+" 金"};
   if(i<=0||i%2==0)Art.R(g,i<0?Ink:i==0?Mint:Light,18,y,553,30,8);
   for(int j=0;j<vals.Length;j++)Art.T(g,vals[j],col[j],y,col[j+1]-col[j],30,12,i<0?Paper:i==0?Teal:Ink,true,1);
  }
 }
}
}
