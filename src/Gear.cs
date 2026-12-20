using System;
using System.Drawing;
using System.Linq;
namespace Tide {
partial class App {
 string GearEffect(int i){
  if(p.Cost(i)==0)return "已达最高等级";
  var q=p.Preview(i);
  if(i==4)return "提竿  "+p.HookSeconds+" → "+q.HookSeconds+" 秒";
  if(i==3)return "上钩加成  "+((p.Gear[3]-1)*.8).ToString("0.#")+"% → "+(p.Gear[3]*.8).ToString("0.#")+"%";
  if(q.Limit!=p.Limit)return "承重  "+p.Limit+" → "+q.Limit+" kg";
  if(q.Penalty<p.Penalty)return "脱钩惩罚  "+p.Penalty.ToString("0%")+" → "+q.Penalty.ToString("0%");
  return "承重仍为 "+p.Limit+" kg";
 }
 void BuyParts(int[] parts,bool package){
  int cost=parts.Sum(n=>p.Cost(n));if(cost<=0)return;
  var q=p.Preview(parts);
  if(p.Coins<cost){
   if(Check("basket"+string.Join("",parts),"还差 "+(cost-p.Coins).ToString("N0")+" 金，再点同一按钮查看鱼篓，不会自动出售。"))Go(2);
   return;
  }
  string title=string.Join(" + ",parts.Select(i=>Sea.Parts[i]));
  string result=package?"承重 "+p.Limit+" → "+q.Limit+" kg":GearEffect(parts[0]);
  if(q.Penalty>p.Penalty)result+=" · 轮线落后，脱钩惩罚 "+q.Penalty.ToString("0%");
  if(!Check((package?"set":"gear")+string.Join("",parts),"再点确认升级"+title+"，花费 "+cost.ToString("N0")+" 金 · "+result))return;
  if(package?p.UpgradeSet(parts):p.Upgrade(parts[0]))
   Note(title+"已升级  ·  "+result+(p.Tracking()?"  ·  正在追踪"+Sea.Fish[p.Target].Name:""));
 }
 void Gear(Graphics g){
  var steps=p.NextParts();int sum=steps.Sum(n=>p.Cost(n));
  bool max=steps.Length==0;
  string title=string.Join(" + ",steps.Select(i=>Sea.Parts[i]));
  Head(g,"承重  "+p.Limit.ToString("N0")+" kg",max?"承重已满级":"下一档需要提升  "+title);
  for(int i=0;i<5;i++){
   int j=i,x=18+i%2*280,y=151+i/2*88,c=p.Cost(i);
   bool ready=c>0&&c<=p.Coins,needed=steps.Contains(i);
   Card(g,x,y,273,81,needed?Mint:Light);
   I(g,i,x+7,y+10,43);
   Art.T(g,Sea.Parts[i]+"  Lv."+p.Gear[i],x+54,y+5,106,25,14,Ink,true);
   Art.T(g,GearEffect(i),x+54,y+37,211,22,11,needed?Teal:Muted);
   Button(g,c>0?"升级 · "+c.ToString("N0")+" 金":"已满级",x+158,y+6,106,32,c==0?null:(Action)delegate{BuyParts(new[]{j},false);},ready?Teal:Paper,ready?Paper:Muted,c>9999?11:12);
   for(int k=0;k<12;k++)Art.R(g,k<p.Gear[i]?Teal:0xdad8cf,x+17+k*20,y+63,16,5,2);
  }
  Card(g,298,327,273,81,Ink);
  if(max){
   Art.T(g,"承重已满级",312,335,248,27,15,Gold,true);
   Art.T(g,"可以继续提升稳定性、鱼钩和浮漂。",312,365,248,26,12,Paper);return;
  }
  var next=p.Preview(steps);
  Art.T(g,"推荐  "+title,310,332,156,28,13,Paper,true);
  Art.T(g,p.Limit+" → "+next.Limit+" kg",436,332,122,28,12,Gold,true,2);
  Button(g,"升级 · "+sum.ToString("N0")+" 金",310,363,126,35,delegate{BuyParts(steps,true);},Gold,Ink,12);
  if(sum>p.Coins)Button(g,"差 "+(sum-p.Coins).ToString("N0")+"  ·  鱼篓 ›",442,363,118,35,delegate{Go(2);},0x374861,Paper,11);
  else Art.T(g,"升级后余 "+(p.Coins-sum).ToString("N0"),440,362,117,35,11,Paper,false,2);
 }
}
}
