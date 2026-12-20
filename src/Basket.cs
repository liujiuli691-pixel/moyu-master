using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
namespace Tide {
partial class App {
 int orderMode,bagGroup;
 static readonly string[] groups50={"全部","鱼类","奇物","重复"};
 IEnumerable<Catch> Filtered(){
  if(bagGroup==1)return p.Bag.Where(c=>!c.Odd);
  if(bagGroup==2)return p.Bag.Where(c=>c.Odd);
  if(bagGroup==3)return p.Bag.Where(c=>c.Value>0).GroupBy(c=>new{c.Curio,c.Id,c.Form})
   .SelectMany(group=>group.OrderByDescending(c=>!Player.CanSell(c)).ThenByDescending(c=>c.Grams).Skip(1));
  return p.Bag;
 }
 Catch saleFish;
 static readonly string[] orderLabels={"稀有优先","最新入篓","重量优先","售价优先"};
 IEnumerable<Catch> SortedFish(){
  var newest=p.Bag.AsEnumerable().Reverse();
  if(orderMode==1)return newest;
  if(orderMode==2)return newest.OrderByDescending(c=>c.Grams);
  if(orderMode==3)return newest.OrderByDescending(c=>c.Value);
  return newest.OrderByDescending(c=>c.Rank);
 }
 void SellFish(Catch single){
  if(deal!=null||offering!=null){Note("请先处理赠送或交换邀请。");return;}
  var chosen=Filtered().Where(c=>(single==null||c==single)&&Player.CanSell(c)).ToArray();
  if(chosen.Length==0){Note("目前没有可售渔获。已保护、展示中和纪念鱼都会保留。");return;}
  long gold=chosen.Sum(c=>(long)c.Value);
  string key=single==null?"sell":"one";
  if(confirm!=key||single!=saleFish){
   saleFish=single;confirm=key;
   status="再点一次出售"+(single==null?"全部 "+chosen.Length+" 件渔获":single.Title+" "+single.Weight)+"，获得 "+gold.ToString("N0")+" 金。"+(chosen.Any(c=>c.Precious)?"含珍品，请留意。":"图鉴和纪录保留。");
   return;
  }
  saleFish=null;confirm="";SellSet(chosen,false);
 }
 void ProtectBatch(){
  var scope=Filtered().ToList();int n=scope.Count(c=>c.Locked&&c.Value>0);
  if(n>0){
   if(!Check("unlockAll","再点一次解除 "+n+" 件渔获的保护。不会出售，也不会收回展示。"))return;
   foreach(Catch c in scope)if(c.Value>0)c.Locked=false;
   SaveSoon();Note("已解除 "+n+" 件渔获的保护。");
  }else{
   int count=0;foreach(Catch c in scope)if(c.Value>0&&(c.Precious||!c.Odd&&c.Grams==p.Record[c.Id])){c.Locked=true;count++;}
   if(count>0)SaveSoon();Note(count>0?"已保护 "+count+" 件纪录或珍品。":"鱼篓里暂无纪录鱼或特殊形态。");
  }
 }
 void FishTile(Graphics g,Catch c,int x,int y){
  bool trophy=c.Value<=0;bool pending=confirm=="one"&&saleFish==c;
  int bg=c.Displayed?Mint:pending?Peach:Light;
  Card(g,x,y,273,99,bg);
  cards[c]=new Rectangle(x+3,y+3,103,92);
  Art.Fit(g,Art.ImageOf(c),x+6,y+21,96,61);
  Pill(g,Sea.Ranks[c.Rank],x+8,y+6,35,colors[c.Rank]);
  Art.T(g,c.Title,x+110,y+6,156,24,15,Ink,true);
  Art.T(g,c.Weight+(trophy?"":"   ·   "+c.Value.ToString("N0")+" 金"),x+110,y+31,157,20,12,Muted);
  if(c.Displayed)Button(g,"收回桌面展示",x+109,y+58,153,32,delegate{Recall(c);},Teal,Paper);
  else if(trophy)Art.T(g,"纪念鱼 · 仅展示",x+110,y+58,151,32,12,Teal,true);
  else if(c.Locked)Button(g,"已保护   ·   解锁",x+109,y+58,153,32,delegate{c.Locked=false;SaveSoon();Note("已解除保护。");},Peach,0x944621);
  else{
   Button(g,"保护",x+109,y+58,67,32,delegate{c.Locked=true;SaveSoon();Note("已保护 "+c.Title+"，批量出售会保留它。");},Paper,Ink);
   Button(g,pending?"确认卖出":"出售",x+181,y+58,81,32,delegate{SellFish(c);},pending?Ink:Mint,pending?Paper:Teal);
  }
  string label=c.Displayed?"已展示":trophy?c.From:c.Fresh?"桌面渔获":c.Odd?"奇物":c.Form>0?Sea.Forms[c.Form]:p.Record[c.Id]==c.Grams?"个人纪录":"";
  if(!string.IsNullOrEmpty(label))Art.T(g,label,x+4,y+76,99,19,10,Teal,true,1);
 }
 void Basket(Graphics g){
  int cnt=p.Bag.Count(c=>c.Displayed||c.Fresh),locked=Filtered().Count(c=>c.Locked&&c.Value>0);
  var list=new HashSet<Catch>(Filtered());var sale=list.Where(Player.CanSell).ToArray();
  bpage=Clamp(bpage,0,Math.Max(0,(list.Count-1)/4));
  Button(g,groups50[bagGroup]+"  "+list.Count+"   ›",19,115,124,31,delegate{bagGroup=(bagGroup+1)%4;bpage=0;},Ink,Paper,13);
  Button(g,orderLabels[orderMode]+"  ›",149,115,108,31,delegate{orderMode=(orderMode+1)%4;bpage=0;},Blue,Teal,12);
  if(CanUndo50())Button(g,"撤销出售",265,115,137,31,UndoFish,Peach,Ink,12);
  else if(room==null)Button(g,p.StowNew?"新获直入篓":"新获摆桌面",265,115,137,31,delegate{p.StowNew=!p.StowNew;Note(p.StowNew?"新渔获将直接入篓。":"新渔获将排在桌面左上角。");},Mint,Teal,12);
  else Button(g,deal==null?"赠送 / 交换":"查看邀请",265,115,137,31,OpenOfferList,Mint,Teal,12);
  Button(g,"全桌收回  "+cnt,410,115,96,31,cnt>0?(Action)delegate{Recall(null);}:null,cnt>0?Ink:Fog,cnt>0?Paper:Muted,12);
  Button(g,"鱼市",511,115,59,31,delegate{Go(24);},Peach,Ink,12);
  if(list.Count==0){
   Art.Fit(g,Art.Cats[1],215,180,160,97);
   Art.T(g,bagGroup==0?"等浮漂下沉，点一下鱼竿。":"暂无"+groups50[bagGroup]+"渔获，点左上角切换分类。",34,288,520,34,16,Muted,true,1);
  }
  int i=0;
  foreach(Catch c in SortedFish().Where(list.Contains).Skip(bpage*4).Take(4)){
   FishTile(g,c,18+i%2*280,153+i/2*105);i++;
  }
  Pages(g,bpage,list.Count,4,delegate{bpage--;},delegate{bpage++;});
  Button(g,locked>0?(confirm=="unlockAll"?"确认解锁":"本类解锁")+"  "+locked:"保护纪录与珍品",176,370,139,37,p.Bag.Count>0?(Action)ProtectBatch:null,Fog,p.Bag.Count>0?Ink:Muted,12);
  string label=sale.Length==0?"暂无可售":(confirm=="sell"?"确认出售 ":"出售 ")+sale.Length+" 件  +"+sale.Sum(c=>(long)c.Value).ToString("N0")+" 金";
  Button(g,label,323,368,245,41,sale.Length>0?(Action)delegate{SellFish(null);}:null,sale.Length==0?Fog:confirm=="sell"?Ink:Teal,sale.Length==0?Muted:Paper,14);
 }
}
}
