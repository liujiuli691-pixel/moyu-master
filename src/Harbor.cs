using System;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Collections.Generic;
namespace Tide {
public partial class Player {
 public int Awards60;
 public static readonly int[] Goals60={16,48,100,180,300,480,80,240,600,1200,1800,2400};
 public bool Paid60(int i){return (Awards60&(1<<i))!=0;}
 public bool Pay60(int i){
  if(i<0||i>=12||Paid60(i)||(i<6?CoreCount:Found)<Goals60[i])return false;
  Awards60|=1<<i;Notes+=12*(i%6+1);Badges[2]+=2*(i%6+1);return true;
 }
 public int SeenForms{get{return Morph.Sum(x=>((x>>1)&1)+((x>>2)&1)+((x>>3)&1)+((x>>4)&1));}}
}
partial class App {
 void FullTour(){
  if(!practice)return;
  p.Gear=new[]{12,12,12,12,12};p.Notes=560;p.Coins=225000;p.Mode=2;p.Area=11;p.Food=28;
  foreach(int id in Sea.Pool[p.Area].Take(32).Concat(Sea.Pool[29].Skip(76))){
   var f=Sea.Fish[id];int grams=(int)(f.Ref*1000);
   p.Count[id]++;p.Total++;p.Grams+=grams;p.Record[id]=grams;p.Morph[id]=1;
   p.Bag.Add(new Catch{Id=id,Grams=grams,Value=Sea.Sell(id,grams,0)});
  }
  foreach(int id in new[]{0,3,10,2399}){var c=p.Bag.First(f=>f.Id==id);p.Bag.Remove(c);p.Pond.Add(c);}
  Go(22);Note("全水域练习 · 满级渔具与样本只在本次练习有效。到「同钓」退出。");DrawMenu();
 }
 void Harbor(Graphics g){
  Head(g,"远水手册","本周 "+Sea.Seasons[Sea.Season]+"   ·   研究笔记 "+p.Notes.ToString("N0")+"   ·   "+p.Found+" / 2400");
  int id=p.FormTarget>=0?p.FormTarget:p.Target>=0?p.Target:p.Bag.Where(c=>!c.Odd&&p.Count[c.Id]>0).Select(c=>c.Id).DefaultIfEmpty(-1).Last();
  if(id<0)id=Array.FindIndex(p.Count,v=>v>0);if(id<0)id=p.NextTarget(p.Area);
  int[] routes={18,27,23,24,25,26};
  string[] titles={"水域地图","收集里程碑","形态研究","今日鱼市","鱼饵工坊","双人纪念"};
  string[] lines={Sea.Areas[p.Area]+"  ·  "+p.FishIn(p.Area)+" / 80","原生 "+p.CoreCount+" / 480",p.FormTarget<0?Sea.Fish[id].Name:"研究"+Sea.Forms[p.FormWanted]+"中","今日完成 "+p.DoneToday()+" / 3",Sea.Baits[p.Bait]+"   Lv."+(p.BaitSkill[p.Bait]+1),"同钓印记 "+p.StampCount()+" 枚"};
  for(int j=0;j<6;j++){
   int dest=routes[j],x=18+280*(j%2),y=151+71*(j/2);
   Button(g,"",x,y,273,65,delegate{if(dest==23)ResearchPage(id);else Go(dest);},j==0?Ink:j==3?Peach:j==1||j==4?Mint:Blue);
   if(j==0)Art.Fit(g,Art.Lands[p.Area],x+9,y+7,81,52);
   else if(j==2)Art.Fit(g,Art.Portrait(id),x+9,y+6,81,54);
   else if(j==5)Art.Fit(g,Art.Pal(p,3),x+20,y+5,58,54);
   else I(g,j==1?5:j==3?6:8+p.Bait,x+24,y+9,48);
   Art.T(g,titles[j],x+96,y+7,149,26,15,j==0?Paper:Ink,true);
   Art.T(g,lines[j],x+96,y+32,165,24,12,j==0?Gold:Muted,true);
   Art.T(g,"›",x+245,y+8,21,28,19,j==0?Paper:Teal,true,1);
  }
  Button(g,"我的鱼塘",18,369,124,38,delegate{pondSelected=-1;Go(29);},Teal,Paper);
  Button(g,"旅程  "+p.Pending()+" 待领",148,369,127,38,delegate{Go(8);},p.Pending()>0?Gold:Light,Ink);
  Button(g,"奇物图鉴",281,369,126,38,delegate{Go(19);});
  Button(g,"本周钓友榜  ›",413,369,158,38,delegate{Go(21);},Teal,Paper);
 }
 void StudyPage(Graphics g){
  int id=subject60;var f=Sea.Fish[id];bool got=p.Count[id]>0;
  Head(g,"形态研究","笔记 "+p.Notes+"   ·   "+Sea.Areas[f.Area]+"   ·   "+Sea.Habitat[f.Area][Sea.Kind(id)]);
  Card(g,18,151,553,76,Mint);Art.Fit(g,Art.Portrait(id),21,154,121,69);
  Art.T(g,f.Name+"   "+f.Grade,145,156,275,31,17,Ink,true);
  int key=p.DateCaught[id];string day=key==0?"":("   ·   "+key.ToString("0000-00-00"));
  Art.T(g,got?"最重 "+Sea.Kg(p.Record[id])+day:"先亲手钓到一尾，即可研究特殊形态。",145,186,306,30,12,Muted,true);
  Button(g,"图鉴  ›",457,169,99,38,delegate{FocusOn(id);},Paper,Teal);
  for(int i=0;i<4;i++){
   int k=i+1,x=18+i*140;bool own=(p.Morph[id]&(1<<k))!=0,doing=p.FormTarget==id&&p.FormWanted==k;
   Card(g,x,234,133,123,doing?Peach:Light);
   Art.Fit(g,Art.ImageOf(new Catch{Id=id,Form=k}),x+8,235,117,61);
   Art.T(g,Sea.Forms[k]+(own?"  ✓":""),x+6,292,121,23,13,own?Teal:Ink,true,1);
   Button(g,own?"已收集":doing?"取消研究":Player.FormCost[k]+" 笔记",x+7,318,119,31,own?null:(Action)delegate{
    if(doing){p.CancelResearch();Note("已退回笔记，保留追踪进度。");return;}
    if(!got){Note("先亲钓这条鱼，之后就可以研究。");return;}
    if(p.FormTarget>=0){ResearchPage(p.FormTarget);Note("已有进行中的研究，取消后可另选。");return;}
    if(p.Notes<Player.FormCost[k]){Note("还差 "+(Player.FormCost[k]-p.Notes)+" 份笔记。亲钓或领取收集奖励均可获得。");return;}
    if(Check("research"+id+"_"+k,"再点一次使用 "+Player.FormCost[k]+" 份笔记研究"+Sea.Forms[k]+f.Name+"，同时切换追踪。")&&p.Research(id,k))
     Note("已指定"+Sea.Forms[k]+"形态。下次亲手钓到"+f.Name+"就能收集。");
   },own?Paper:doing?Gold:p.Notes>=Player.FormCost[k]&&got?Teal:Fog,own||doing||p.Notes<Player.FormCost[k]||!got?Ink:Paper,12);
  }
  Button(g,"返回手册",18,368,129,39,delegate{Go(22);});
  Button(g,"全部形态  ·  "+p.SeenForms+" / 9600",153,368,212,39,delegate{Go(27);},Mint,Teal);
  Button(g,p.Target==id?"查看追踪  ›":"追踪这条鱼  ›",371,368,200,39,delegate{p.Target=id;FocusOn(id);Note(TrackingTip(id));},Teal,Paper);
 }
 bool bonusPage;
 void Mastery(Graphics g){
  int done=bonusPage?p.Found:p.CoreCount;
  Button(g,"原生  "+p.CoreCount+" / 480",18,114,173,32,delegate{bonusPage=false;},bonusPage?Light:Teal,bonusPage?Ink:Paper);
  Button(g,"全册  "+p.Found+" / 2400",196,114,178,32,delegate{bonusPage=true;},bonusPage?Teal:Light,bonusPage?Paper:Ink);
  Button(g,"形态研究  "+p.SeenForms,379,114,192,32,delegate{ResearchPage(p.FormTarget>=0?p.FormTarget:selected);},Blue,Ink);
  for(int j=0;j<6;j++){
   int k=j+(bonusPage?6:0),x=18+j%2*280,y=153+j/2*70,need=Player.Goals60[k];bool paid=p.Paid60(k),ok=done>=need;
   Card(g,x,y,273,64,paid?Light:ok?Peach:Blue);
   Art.T(g,(bonusPage?"累计收集 ":"原生鱼种 ")+need,x+12,y+5,160,25,15,Ink,true);
   Art.T(g,"笔记 "+12*(j+1)+"   ·   远洋印记 "+(2*j+2),x+12,y+29,167,24,12,Muted,true);
   Button(g,paid?"已领取":ok?"领取":"差 "+(need-done),x+185,y+14,77,35,paid?null:(Action)delegate{
    if(p.Pay60(k))Note("奖励已放入研究笔记和寻宝印记。");else Go(18);
   },ok&&!paid?Teal:Paper,ok&&!paid?Paper:Muted,12);
   Art.R(g,Teal,x+13,y+55,244f*Math.Min(need,done)/need,3,1);
  }
  Button(g,"远水手册",18,370,127,37,delegate{Go(22);});
  Button(g,"图鉴查找",152,370,142,37,delegate{EditIdentity(false,true);},Mint,Teal);
  int zone=Array.FindIndex(Sea.Areas,a=>p.RewardAt(Array.IndexOf(Sea.Areas,a)));
  Button(g,zone<0?"查看水域进度":"待领取  ·  "+Sea.Areas[zone],301,370,270,37,delegate{Details(zone<0?p.Area:zone);},zone<0?Teal:Gold,zone<0?Paper:Ink);
 }
 void Workshop(Graphics g){
  Head(g,"鱼饵工坊","金币  "+p.Coins.ToString("N0")+"   ·   每种最高 6 级");
  for(int i=0;i<4;i++){
   int k=i,cost=p.LabCost(k),x=18+i%2*280,y=151+i/2*107;
   Card(g,x,y,273,101,p.Bait==k?Mint:Light);I(g,8+k,x+11,y+10,44);
   Art.T(g,Sea.Baits[k]+"  Lv."+(p.BaitSkill[k]+1),x+63,y+6,137,25,15,Ink,true);
   Art.T(g,"偏好 ×"+p.Taste(k).ToString("0.##")+"    追踪 −"+(p.BaitSkill[k]/2)+" 竿",x+63,y+32,198,22,12,Muted,true);
   Button(g,p.Bait==k?"已使用":"使用",x+10,y+61,78,31,delegate{p.Bait=k;Note("已选"+Sea.Baits[k]+"，每次提竿 "+Sea.BaitCost[k]+" 金。");},Paper,Teal,12);
   Button(g,cost==0?"已满级":"升级   "+cost.ToString("N0")+" 金",x+94,y+61,167,31,cost==0?null:(Action)delegate{
    if(p.Coins<cost){Note("还差 "+(cost-p.Coins)+" 金。可在今日鱼市交货。");return;}
    if(Check("bait"+k,"再点确认花费 "+cost+" 金，偏好权重提高至 "+(p.Taste(k)+.35).ToString("0.##")+" 倍。")&&p.ImproveBait(k))Note(Sea.Baits[k]+" 已升至 "+(p.BaitSkill[k]+1)+" 级。");
   },cost>0&&cost<=p.Coins?Teal:Paper,cost>0&&cost<=p.Coins?Paper:Muted,12);
  }
  Button(g,"远水手册",18,369,135,38,delegate{Go(22);});
  Button(g,"升级渔具",161,369,130,38,delegate{Go(3);},Mint,Teal);
  Button(g,"今日鱼市  ›",299,369,272,38,delegate{Go(24);},Ink,Paper);
 }
}
}