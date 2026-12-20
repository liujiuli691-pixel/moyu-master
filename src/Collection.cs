using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Tide {
public partial class Player {
 // Rank alone determines the buyback. Neither base rod levels nor cosmetics are sold.
 static readonly int[] TradeIn={8,15,30,60,120,240,480,960};
 public static int RecyclePrice(Item a){
  return a.Series==4||a.Rank<0||a.Rank>=TradeIn.Length?0:TradeIn[a.Rank];
 }
 public bool CanRecycle(int i){
  return i>=0&&i<Items.Count&&!Items[i].Protected&&RecyclePrice(Items[i])>0&&!Equipped.Contains(i);
 }
 public int[] ByRarity(int filter){
  return Enumerable.Range(0,Items.Count)
   .Where(i=>filter==0||(filter==1?Items[i].Series!=4:Items[i].Series==4))
   .OrderByDescending(i=>Items[i].Rank).ThenByDescending(i=>i).ToArray();
 }
 public sealed class TradeReceipt {
  internal List<Item> Before,After;
  internal int[] OldIndices;
  public int Gold,Count;
 }
 public TradeReceipt SellIdleGear(){
  var kept=new List<Item>();var source=new List<int>();int[] remap=new int[Items.Count];
  long gold=0;
  for(int i=0;i<Items.Count;i++){
   if(CanRecycle(i)){gold+=RecyclePrice(Items[i]);remap[i]=-1;continue;}
   remap[i]=kept.Count;kept.Add(Items[i]);source.Add(i);
  }
  if(gold==0||gold+Coins>int.MaxValue)return null;
  var receipt=new TradeReceipt{Before=Items,After=kept,OldIndices=source.ToArray(),
    Gold=(int)gold,Count=Items.Count-kept.Count};
  int[] gear=Equipped.Select(i=>i<0?-1:remap[i]).ToArray();
  Items=kept;Equipped=gear;Coins+=receipt.Gold;return receipt;
 }
 public bool UndoTrade(TradeReceipt sale){
  if(sale==null||sale.After!=Items||sale.OldIndices.Length!=Items.Count||Coins<sale.Gold)return false;
  for(int k=0;k<Items.Count;k++)if(Items[k]!=sale.Before[sale.OldIndices[k]])return false;
  int[] gear=Equipped.Select(i=>i<0?-1:sale.OldIndices[i]).ToArray();
  Items=sale.Before;Equipped=gear;Coins-=sale.Gold;return true;
 }
}

partial class App {
 int collectionFilter;
 Player.TradeReceipt recentSale;
 void CashOut(){
  recentSale=p.SellIdleGear();
  if(recentSale==null){Note("没有可出售的闲置渔具，或金币已达上限。");return;}
  ipage=0;
  Note("已卖 "+recentSale.Count+" 件，收入 "+recentSale.Gold.ToString("N0")+" 金。离开收藏页前可以撤销。");
 }
 void UndoCashOut(){
  if(p.UndoTrade(recentSale)){ipage=0;Note("已退回 "+recentSale.Count+" 件渔具，扣回 "+recentSale.Gold.ToString("N0")+" 金。");}
  else Note("物品或余额已变动，无法撤销。");
  recentSale=null;
 }
 string QualityLabel(Item a){return a.Part==4?"时限+"+(a.Rank-1)+"秒":"成功率+"+((a.Rank-1)*.2).ToString("0.#")+"%";}
 string EffectLabel(Item a,int index){
  if(a.Series==4)return "外观配色";
  var effects=new[]{"提竿时间 +4 秒","追踪进度偶尔 +1","捕获率 +3 个百分点","每尾经验 +3"};
  int old=p.Equipped[a.Part];
  bool duplicate=p.Equipped.Take(5).Any(i=>i>=0&&i!=old&&p.Items[i].Style==a.Style);
  if(duplicate)return "同款不叠加 · "+QualityLabel(a);
  if(old<0||old==index)return effects[a.Style]+" · "+QualityLabel(a);
  var worn=p.Items[old];if(worn.Style==a.Style)return effects[a.Style]+" · 效果相同";
  string impact=p.Equipped.Take(5).Any(i=>i>=0&&i!=old&&p.Items[i].Style==worn.Style)?"":"替换"+Sea.Styles[worn.Style]+" · ";
  return impact+effects[a.Style];
 }
 void GearTile(Graphics g,int index,int x,int y){
  Item a=p.Items[index];bool worn=p.Equipped.Contains(index),skin=a.Series==4;
  Card(g,x,y,273,99,worn?Mint:Light);
  I(g,skin?5:a.Part,x+7,y+9,55);
  Pill(g,Sea.Ranks[a.Rank],x+15,y+69,39,colors[a.Rank]);
  Art.T(g,Sea.Styles[a.Style]+(skin?Sea.Skins[a.Part]:Sea.Parts[a.Part]),x+68,y+5,128,24,15,Ink,true);
  Art.T(g,worn?"已穿戴":skin?"外观":a.Protected?"已保护":"闲置",x+191,y+5,70,24,11,worn?Teal:a.Protected?0x99421e:Muted,true,2);
  Art.T(g,EffectLabel(a,index),x+68,y+30,199,20,11,Muted);
  if(skin)Art.T(g,"外观保留",x+68,y+58,104,32,12,Muted);
  else{
   Art.T(g,Player.RecyclePrice(a)+" 金",x+68,y+58,60,32,12,worn||a.Protected?Muted:Teal,true);
   Button(g,a.Protected?"解锁":"保护",x+126,y+58,62,32,delegate{
    a.Protected=!a.Protected;SaveSoon();Note(a.Protected?"已保护 "+a.Label+"，卸下后也不会被卖出。":"已解锁 "+a.Label+"。");
   },a.Protected?Peach:Paper,a.Protected?0x944621:Ink,12);
  }
  Button(g,worn?"卸下":"穿戴",x+194,y+58,67,32,delegate{
   p.Equip(index);Note((worn?"已卸下 ":"已穿戴 ")+a.Label);
  },worn?Teal:Paper,worn?Paper:Teal,12);
 }
 void Collect(Graphics g){
  int[] ids=p.ByRarity(collectionFilter);
  int[] idle=ids.Where(i=>p.CanRecycle(i)).ToArray();
  long sum=idle.Sum(i=>(long)Player.RecyclePrice(p.Items[i]));
  ipage=Clamp(ipage,0,Math.Max(0,(ids.Length-1)/4));
  Art.T(g,"收藏  "+ids.Length+" 件",20,113,153,34,18,Ink,true);
  Art.T(g,"稀有度 ↓",171,114,96,32,12,Muted,true,1);
  for(int n=0;n<3;n++){int t=n;bool selected=collectionFilter==n;
   Button(g,new[]{"全部","渔具","外观"}[t],284+n*96,115,90,30,delegate{
    collectionFilter=t;ipage=0;confirm="";
   },selected?Ink:Fog,selected?Paper:Muted,12);
  }
  if(ids.Length==0){
   Art.Fit(g,Art.Cats[2],214,177,161,100);
   Art.T(g,recentSale!=null?"已售出闲置渔具，可在下方撤销。":collectionFilter==2?"外观箱中的装扮会收在这里。":"开箱获得的渔具会收在这里。",22,287,546,31,14,Muted,true,1);
  }
  for(int i=0;i<4&&ipage*4+i<ids.Length;i++)GearTile(g,ids[ipage*4+i],18+i%2*280,152+i/2*105);
  Pages(g,ipage,ids.Length,4,delegate{ipage--;},delegate{ipage++;});
  if(recentSale!=null)Button(g,"撤销出售",177,370,121,37,UndoCashOut,Peach,0x99421e,13);
  else Button(g,"一键装配",177,370,121,37,BestNow,Mint,Teal,13);
  bool sell=idle.Length>0;
  string label=sell?"一键卖出 "+idle.Length+" 件   +"+sum.ToString("N0")+" 金":collectionFilter==2?"外观不可出售":"暂无闲置渔具";
  Button(g,label,306,368,262,41,sell?(Action)CashOut:null,sell?Teal:Fog,sell?Paper:Muted,14);
 }
}
}
