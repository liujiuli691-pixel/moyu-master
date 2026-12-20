using System;
using System.Collections.Generic;
using System.Linq;
namespace Tide {
partial class App {
 class Receipt50 {
  internal Player Owner;
  internal int Gold,Wallet,Sales,Kept,Orders,Mask,Zone;internal string OrderDay;
  internal void RestoreOrders(Player p){p.Orders=Orders;p.OrderMask=Mask;p.OrderArea=Zone;p.OrderDay=OrderDay;}
  internal Catch[] Retained;
  internal List<Catch> Before,After;
  internal double Expires;
  internal FishingDay Day;
 }
 Receipt50 receipt50;
 bool CanUndo50(){
  var r=receipt50;
  return r!=null&&r.Owner==p&&p.Coins==r.Wallet&&p.Sales==r.Sales&&p.Day==r.Day&&p.Bag==r.After&&
   r.Day.Date==Player.DayId(DateTime.Today)&&clock.Elapsed.TotalSeconds<r.Expires;
 }
 void ExpireUndo(){
  if(receipt50!=null&&!CanUndo50()){receipt50=null;if(!open&&!hidden)DrawShelf();}
 }
 void SellSet(Catch[] choices,bool desk,int order=-1){
  if(order>=0&&(order>=3||p.Done(order)||choices.Length!=1||choices[0]!=p.Candidate(order))){Note("无可交付的目标。");return;}
  if(deal!=null||offering!=null){Note("请先处理赠送或交换邀请。");ShowMsg(status,null,3);return;}
  var set=new HashSet<Catch>(choices.Where(c=>Player.CanSell(c)&&(!desk||VisibleCatch(c))));
  long gold=set.Sum(c=>(long)c.Value)+(order<0?0:Player.Premium(order));
  if(set.Count==0||set.Count!=choices.Length||p.Bag.Count(set.Contains)!=set.Count||gold+p.Coins>int.MaxValue){
   Note("渔获状态已变化，或金币已达上限。");ShowMsg(status,null,3);return;
  }
  var d=p.Daily();
  var r=new Receipt50{Owner=p,Before=p.Bag,After=p.Bag.Where(x=>!set.Contains(x)).ToList(),Gold=(int)gold,Day=d,Expires=clock.Elapsed.TotalSeconds+10};
  r.OrderDay=p.OrderDay;r.Mask=p.OrderMask;r.Zone=p.OrderArea;r.Orders=p.Orders;
  if(order>=0){
   string today=Player.DayId(DateTime.Today);
   if(p.OrderDay!=today){p.OrderArea=p.OrderZone;p.OrderDay=today;p.OrderMask=0;}
   p.OrderMask|=1<<order;p.Orders++;
  }
  r.Kept=r.After.Count;r.Retained=r.After.ToArray();int n=set.Count;d.Sold+=n;d.Revenue+=gold;
  r.Wallet=p.Coins+=r.Gold;r.Sales=p.Sales+=n;p.Bag=r.After;
  Save();
  if(saveError&&!practice){
   r.RestoreOrders(p);p.Coins-=r.Gold;p.Sales-=n;p.Bag=r.Before;d.Sold-=n;d.Revenue-=gold;
   Note("存档失败，本次出售已取消。");ShowMsg(status,null,4);return;
  }
  receipt50=r;ShareRack();RefreshShelf();
  Note("卖出 "+n+" 件，收入 "+gold.ToString("N0")+" 金。10 秒内可撤销，后续交易会结束撤销。");
  if(desk)ShowMsg("卖出 "+n+" 件   +"+gold.ToString("N0")+" 金",null,2.5);
 }
 void UndoFish(){
  var r=receipt50;
  if(!CanUndo50()||deal!=null||offering!=null){Note("交易状态已变化或已超时。");ExpireUndo();return;}
  // Allow subsequent catches. Never restore a gifted, moved or otherwise removed specimen.
  var before=new HashSet<Catch>(r.Before);
  if(r.After.Count<r.Kept||!r.After.Take(r.Kept).SequenceEqual(r.Retained)||r.After.Skip(r.Kept).Any(before.Contains)){
   receipt50=null;Note("鱼篓已变化，不能撤销。");RefreshShelf();return;
  }
  int count=r.Before.Count-r.Kept;
  var paid=new Receipt50{OrderDay=p.OrderDay,Mask=p.OrderMask,Zone=p.OrderArea,Orders=p.Orders};r.RestoreOrders(p);
  p.Bag=r.Before.Concat(r.After.Skip(r.Kept)).ToList();p.Coins-=r.Gold;p.Sales-=count;
  r.Day.Sold-=count;r.Day.Revenue-=r.Gold;Save();
  if(saveError&&!practice){
   paid.RestoreOrders(p);p.Bag=r.After;p.Coins+=r.Gold;p.Sales+=count;r.Day.Sold+=count;r.Day.Revenue+=r.Gold;Note("存档失败，未能撤销。");return;
  }
  receipt50=null;ShareRack();RefreshShelf();Note("已恢复 "+count+" 件渔获，扣回 "+r.Gold+" 金。");ShowMsg(status,null,2);
 }
}
}
