using System;
using System.Linq;
using System.Drawing;
namespace Tide {
public partial class Player {
 public bool Done(int k){return OrderDay==DayId(DateTime.Today)&&(OrderMask&(1<<k))!=0;}
 public int DoneToday(){return Enumerable.Range(0,3).Count(Done);}
 public int OrderZone{get{
  if(OrderDay==DayId(DateTime.Today)&&OrderArea>=0)return OrderArea;
  int day=(DateTime.Today-new DateTime(2020,1,6)).Days;
  return Math.Abs(day)%Sea.Need.Count(v=>v<=Total);
 }}
 public int OrderFish{get{
  int[] options={0,1,4,5,8,9,10};
  return Sea.Pool[OrderZone][options[Math.Abs((DateTime.Today-new DateTime(2020,1,6)).Days)%options.Length]];
 }}
 public Catch Candidate(int k){
  int zone=OrderZone,target=OrderFish;
  return Bag.Where(c=>!c.Odd&&CanSell(c)&&string.IsNullOrEmpty(c.From)&&!c.Precious&&
   (k==0?c.Rank<3:k==1?Sea.Fish[c.Id].Area==zone:c.Id==target))
   .OrderBy(c=>c.Id==target&&k!=2).ThenBy(c=>c.Value).FirstOrDefault();
 }
 public static int Premium(int k){return new[]{35,90,220}[k];}
}
partial class App {
 Catch quote60;
 void SubmitOrder(int k){
  if(deal!=null||offering!=null){Note("请先处理赠送或交换邀请。");return;}
  var c=p.Candidate(k);
  if(p.Done(k)||c==null){Note("订单状态已变化，请重新选择。");return;}
  string orderKey="order"+Player.DayId(DateTime.Today)+"_"+k;
  int bonus=Player.Premium(k);
  if(confirm!=orderKey||c!=quote60){
   quote60=c;confirm=orderKey;status="再点确认交付 "+c.Title+" "+c.Weight+"，原价 "+c.Value+" 金，另加 "+bonus+" 金。支持撤销。";return;
  }
  quote60=null;confirm="";SellSet(new[]{c},false,k);
 }
 void Market(Graphics g){
  int zone=p.OrderZone,fish=p.OrderFish;
  Head(g,"今日鱼市","已交 "+p.DoneToday()+" / 3   ·   累计 "+p.Orders+" 单   ·   午夜换单");
  for(int i=0;i<3;i++){
   int k=i,y=151+70*i;bool paid=p.Done(k);var c=paid?null:p.Candidate(k);
   Card(g,18,y,553,64,paid?Light:c==null?Blue:Mint);
   if(c!=null)Art.Fit(g,Art.Portrait(c.Id),25,y+5,88,51);
   else if(i==1)Art.Fit(g,Art.Lands[zone],24,y+4,87,56);
   else if(i==2)Art.Fit(g,Art.Portrait(fish),24,y+4,87,56);
   else I(g,6,45,y+11,43);
   Art.T(g,new[]{"早市  ·  任一 E 至 C 级鱼","水产铺  ·  "+Sea.Areas[zone],"定向收购  ·  "+Sea.Fish[fish].Name}[k],121,y+4,284,27,15,Ink,true);
   Art.T(g,paid?"已收购，明天再来":(c==null?"需亲钓一尾普通形态":c.Title+"  "+c.Weight)+"   ·   加价 "+Player.Premium(k)+" 金",121,y+31,296,25,12,Muted);
   Button(g,paid?"已完成":c==null?(k==0?"返回渔场":k==1?"前往水域":"查看目标"):"交货  +"+(c.Value+Player.Premium(k)),423,y+12,135,39,paid?null:(Action)delegate{
    if(c!=null)SubmitOrder(k);else if(k==0)Go(0);else if(k==1)Travel(zone);else FocusOn(fish);
   },paid?Paper:c==null?Paper:Teal,paid?Muted:c==null?Ink:Paper);
  }
  Button(g,"远水手册",18,370,124,37,delegate{Go(22);});
  Button(g,CanUndo50()?"撤销上笔":"查看鱼篓",149,370,144,37,delegate{if(CanUndo50())UndoFish();else Go(2);},Mint,Teal);
  Art.T(g,"优先交付低价鱼，自动保留珍品",296,370,268,37,12,Muted,true,2);
 }
}
}