using System;
using System.Linq;
using System.Drawing;
namespace Tide {
partial class App {
 int chestPanel;
 Item chestResult;
 int StampSeries {get{return box==3?2:box;}}
 int StampGain {get{return box==3?3:box==2?2:1;}}
 bool FreeBox {get{return box==0&&!p.Trial&&p.Total>0;}}
 int StampCost {get{return new[]{6,18,60}[quality-5]*(StampSeries==2?2:1);}}
 void ChestStep(int panel){
  chestPanel=panel;confirm="";status="";chestResult=null;
 }
 void PickChest(int n){
  if(box!=n){part=0;quality=5;}
  box=n;ChestStep(0);
 }
 string PrizeInfo(Item a){
  if(p.Equipped.Contains(p.Items.IndexOf(a)))return a.Label+" 已穿戴。";
  return a.Label+(p.AutoBest?" 已入收藏，保留同级或更高品质的装备。":" 已入收藏，可手动穿戴。");
 }
 void BestNow(){
  int n=p.EquipBest();Note(n>0?"已为 "+n+" 个部位换上最高品质渔具，外观不变。":"已穿戴现有最高品质渔具。");
 }
 void BuyChest(){
  bool free=FreeBox;int price=Sea.Price[box];
  if(!free&&p.Coins<price){Note("还差 "+(price-p.Coins)+" 金。可卖鱼，或去战报领旅程奖励。");return;}
  if(!free&&!Check("pay","再点一次确认支付。"+(box==4?"外观将自动穿戴。":p.AutoBest?"按部位自动穿戴最高品质。":"渔具将放入收藏。")))return;
  Item prize=p.Box(box,part,rng,free);
  if(prize==null){Note("未开箱，请重新选择。");return;}
  chestResult=prize;
  Note((free?"免费试用  ·  ":"印记 +"+StampGain+"  ·  ")+PrizeInfo(prize));
 }
 void Chest(Graphics g){
  if(chestPanel!=0){
   Art.T(g,new[]{"","掉落概率","印记兑换","选择定向部位"}[chestPanel],21,113,225,35,18,Ink,true);
   Button(g,"‹   返回宝箱",442,114,127,32,delegate{ChestStep(0);},Fog,Ink);
   if(chestPanel==1)OddsPanel(g);
   if(chestPanel==2)StampPanel(g);
   if(chestPanel==3)TargetPanel(g);
   return;
  }
  Art.T(g,"挑选宝箱",21,113,190,34,18,Ink,true);
  Button(g,p.AutoBest?"自动择优  ·  开":"自动择优  ·  关",171,114,149,32,delegate{
   p.AutoBest=!p.AutoBest;
   if(p.AutoBest)BestNow();else Note("已关闭自动择优，之后的新渔具只放入收藏。");
  },p.AutoBest?Mint:Fog,p.AutoBest?Teal:Muted,12);
  Button(g,"掉落概率",332,114,100,32,delegate{ChestStep(1);},Paper,Teal);
  Button(g,"印记兑换  ›",442,114,127,32,delegate{ChestStep(2);},Mint,Teal);
  Button(g,"日常   ·   "+(box<3?Sea.Boxes[box]:"综合渔具"),19,157,237,34,delegate{PickChest(0);},box<3?Ink:Fog,box<3?Paper:Muted);
  Button(g,"定向   ·   选部位",263,157,154,34,delegate{PickChest(3);},box==3?Ink:Fog,box==3?Paper:Muted);
  Button(g,"外观   ·   换装",424,157,145,34,delegate{PickChest(4);},box==4?Ink:Fog,box==4?Paper:Muted);
  int bg=new[]{0xf9edd6,0xe3ede7,0xdeecf4,0xebe5f7,0xf9e4db}[box];
  Card(g,18,203,553,203,bg);
  Art.R(g,0xfff9eb,54,228,154,154,77);
  int icon=chestResult!=null&&chestResult.Series!=4?chestResult.Part:5;
  I(g,icon,55,229,152);
  if(box<3)for(int i=0;i<3;i++){int j=i;Button(g,new[]{"随身","工坊","远洋"}[i],32+i*66,367,61,29,delegate{PickChest(j);},box==i?Ink:Paper,box==i?Paper:Teal,12);}
  Art.T(g,chestResult==null?Sea.Boxes[box]:"获得 "+chestResult.Label,245,226,309,36,20,Ink,true);
  if(box==3)Button(g,"定向部位    "+Sea.Parts[part]+"    ›",246,270,216,31,delegate{ChestStep(3);},Paper,Teal);
  else Art.T(g,new[]{"随机一件渔具，最高 S 级","随机一件渔具，最高 SR 级","随机一件渔具，最高 SSR 级","","随机一件外观，最高 SSR 级"}[box],246,266,306,32,14,Muted);
  string label=FreeBox?"免费开一次":(confirm=="pay"?"确认支付":chestResult==null?"开箱":"再开一次")+"    "+Sea.Price[box]+" 金";
  Button(g,label,245,316,286,50,BuyChest,Teal,Paper,16);
  if(box==0&&!p.Trial)Art.T(g,FreeBox?"首箱免费，之后每次 300 金":"钓到第一尾鱼后可免费开一次",245,371,285,23,12,Muted,false,1);
 }
 void OddsPanel(Graphics g){
  int s=StampSeries;
  Card(g,19,158,551,244,Light);
  Art.T(g,Sea.Boxes[box],34,170,250,28,17,Ink,true);
  Art.T(g,"累计开箱花费  "+p.BoxSpent+" 金",251,170,301,28,12,Muted,false,2);
  for(int i=0;i<6;i++){
   int x=32+i*88;Card(g,x,212,81,69,Paper);
   Art.T(g,Sea.Ranks[i+2],x,216,81,26,13,colors[i+2],true,1);
   Art.T(g,(Sea.Odds[box,i]/10.0).ToString("0.#")+"%",x,241,81,32,16,Ink,true,1);
  }
  Art.T(g,box==4?"领结、竿漆、漂色、水波各占 25%。":box==3?"只会开出「"+Sea.Parts[part]+"」。":"鱼竿与渔轮各 25%，鱼线 20%，鱼钩和浮漂各 15%。",34,293,512,29,13,Ink);
  Art.T(g,"每件有 4 种等概率款式。付费开箱每次得 "+StampGain+" 枚印记。",34,326,512,27,13,Muted);
  Art.T(g,s==2?"远洋综合和远洋定向共用印记。":box==0?"免费试用随身小箱不获得印记。":"同系列印记可用于定向兑换。",34,358,512,27,13,Muted);
 }
 void TargetPanel(Graphics g){
  Art.T(g,"选一个部位，下次打开定向箱时只会获得该类渔具。",22,160,542,30,14,Muted);
  for(int i=0;i<5;i++){
   int j=i,x=19+111*i;Button(g,"",x,213,106,149,delegate{part=j;ChestStep(0);},part==j?Mint:Light);
   I(g,i,x+11,226,84);Art.T(g,Sea.Parts[i],x,316,106,30,14,Ink,true,1);}
 }
 void StampPanel(Graphics g){
  int s=StampSeries,cost=StampCost;
  bool skin=box==4;
  Card(g,18,157,553,247,Mint);
  Art.T(g,(s==2?"远洋系列":Sea.Boxes[box])+"   ·   "+p.Badges[s]+" 枚印记",32,164,338,37,16,Teal,true);
  Art.T(g,"每次开箱 +"+StampGain,360,164,188,37,12,Muted,false,2);
  string[] heads={"部位","款式","品质"};
  for(int i=0;i<3;i++)Art.T(g,heads[i],34+176*i,210,158,25,12,Muted,true);
  Button(g,(skin?Sea.Skins[part]:Sea.Parts[part])+"   ›",32,239,164,39,delegate{part=(part+1)%(skin?4:5);confirm="";},Paper);
  Button(g,Sea.Styles[style]+"   ›",208,239,164,39,delegate{style=(style+1)%4;confirm="";},Paper);
  bool next=Sea.Odds[s,4]>0;
  Button(g,Sea.Ranks[quality]+(next?"   ›":""),384,239,164,39,next?(Action)delegate{do{quality=quality==7?5:quality+1;}while(Sea.Odds[s,quality-2]==0);confirm="";}:null,Paper);
  Art.T(g,Sea.Ranks[quality]+"  ·  "+Sea.Styles[style]+(skin?Sea.Skins[part]:Sea.Parts[part]),35,300,234,39,15,Ink,true);
  Button(g,(confirm=="redeem"?"确认兑换":"兑换")+"    "+cost+" 枚印记",282,296,266,46,delegate{
   if(p.Badges[s]<cost){Note("还差 "+(cost-p.Badges[s])+" 枚本系列印记。");return;}
   if(Check("redeem","再点一次兑换，获得物品后自动穿戴。")&&p.Redeem(s,quality,part,style))Note("兑换成功 · "+PrizeInfo(p.Items.Last()));
  },Teal,Paper,15);
  Art.T(g,s==2?"远洋两种宝箱共用印记。点选上方选项切换。":"点选上方选项切换。可兑换的品质取决于宝箱系列。",34,354,509,31,12,Muted);
 }
}
}
