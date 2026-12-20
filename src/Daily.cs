using System;
using System.Drawing;
using System.Globalization;
namespace Tide {
public sealed class FishingDay {
 internal FishingDay Copy(){
  var d=(FishingDay)MemberwiseClone();
  if(Biggest!=null)d.Biggest=Biggest.Copy();if(Rarest!=null)d.Rarest=Rarest.Copy();return d;
 }
 public string Date;
 public int Landed,Assists,Xp,NewSpecies,PersonalBests,Sold;
 public long Grams,Revenue;
 public Catch Biggest,Rarest;
 // A snapshot survives selling, gifting and decorating the desktop.
 static Catch Snapshot(Catch c){return new Catch{Id=c.Id,Form=c.Form,Grams=c.Grams};}
 public void Record(Catch c,int xp,bool first,bool improved){
  Landed++;Grams+=c.Grams;Xp+=xp;
  if(first)NewSpecies++;
  if(improved&&!first)PersonalBests++;
  if(Biggest==null||c.Grams>Biggest.Grams)Biggest=Snapshot(c);
  if(Rarest==null||Compare(c,Rarest)>0)Rarest=Snapshot(c);
 }
 static int Compare(Catch x,Catch y){
  int n=Sea.Fish[x.Id].Rank.CompareTo(Sea.Fish[y.Id].Rank);
  if(n==0)n=x.Form.CompareTo(y.Form);
  return n==0?x.Grams.CompareTo(y.Grams):n;
 }
}
public partial class Player {
 public FishingDay Day;
 public static string DayId(DateTime now){return now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);}
 public FishingDay Daily(){return Daily(DateTime.Now);}
 public FishingDay Daily(DateTime now){
  string key=DayId(now);
  if(Day==null||Day.Date!=key){Archive(now);Day=new FishingDay{Date=key};}
  return Day;
 }
}
partial class App {
 void ReportNumber(Graphics g,int x,string title,string amount,int bg,int fg,int secondary){
  Card(g,x,152,179,76,bg);
  Art.T(g,title,x+14,160,151,23,12,secondary,true);
  Art.T(g,amount,x+13,181,154,39,amount.Length>11?17:amount.Length>9?20:23,fg,true);
 }
 void Trophy(Graphics g,int x,bool big,Catch c){
  Card(g,x,236,273,109,big?Blue:Peach);
  Art.T(g,big?"最重一尾":"最稀有",x+14,244,134,22,13,Ink,true);
  if(c==null||c.Id<0||c.Id>=Sea.Fish.Length||c.Form<0||c.Form>=Sea.Forms.Length){
   I(g,big?0:5,x+25,275,50);
   Art.T(g,big?"还没开竿":"等待惊喜",x+101,268,162,31,16,Ink,true);
   Art.T(g,big?"亲手提竿，刷新纪录":"按鱼种稀有度评选",x+101,299,162,27,12,Muted);
   return;
  }
  Spec fish=Sea.Fish[c.Id];Pill(g,fish.Grade,x+205,245,53,colors[fish.Rank]);
  Art.Fit(g,Art.ImageOf(c),x+8,268,104,68);
  Art.T(g,c.Title,x+118,268,150,32,15,Ink,true);
  Art.T(g,c.Weight,x+118,297,149,29,14,Teal,true);
 }
 void DailyReport(Graphics g){
  FishingDay d=p.Daily();int pending=p.Pending();
  Art.T(g,practice?"今日战报 · 练习":"今日战报",21,111,191,36,19,Ink,true);
  Art.T(g,d.Date,168,112,114,36,12,Muted,true);Button(g,"近七天  ›",287,113,117,33,delegate{Go(20);},Mint,Teal);
  Button(g,pending>0?"旅程奖励  ·  "+pending+" 可领  ›":"旅程奖励  ›",412,113,159,33,delegate{Go(8);},pending>0?Gold:Light,Ink,12);
  ReportNumber(g,18,"亲手钓获",d.Landed.ToString("N0")+" 尾",Teal,Paper,0xccebe3);
  ReportNumber(g,205,"亲钓总重",Sea.Kg(d.Grams),Mint,Teal,Teal);
  ReportNumber(g,392,"渔获收入",d.Revenue.ToString("N0")+" 金",Light,Ink,Muted);
  Trophy(g,18,true,d.Biggest);Trophy(g,298,false,d.Rarest);
  Card(g,18,353,553,52,Light);
  string[] tags={"经验","新图鉴","刷新纪录","猫咪代钓","卖出鱼获"};
  string[] values={"+"+d.Xp,d.NewSpecies+" 种",d.PersonalBests+" 次",d.Assists+" 尾",d.Sold+" 件"};
  for(int i=0;i<tags.Length;i++){
   int x=19+110*i;
   if(i>0)Art.Line(g,0xdfd8c9,1,x,365,x,393);
   Art.T(g,tags[i],x,356,110,20,11,Muted,false,1);
   Art.T(g,values[i],x,374,110,27,14,Ink,true,1);
  }
 }
}
}
