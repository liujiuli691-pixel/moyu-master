using System;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
namespace Tide {
public partial class Sea {
 public const int PerWater=80,Native=16,MaxGrams=50000000;
 public static int[][] Pool;
 public static int[] Tint,Local,Preferred;
 public static string[] Scene,Biome;
 public static readonly string[] Seasons={"春汛","盛夏","金秋","冬潮"};
 static readonly string[] habitats={"荷塘","山溪","高湖","浅海","海港","远洋","冰原","深海"};
 static readonly string[] marks={"原生 柳岸 荷荫 苇丛 泉眼","原生 花涧 飞瀑 石滩 寒潭","原生 溪口 向阳 浅湾 冰湖","原生 浅礁 潟湖 潮池 暗礁","原生 浮桥 防波堤 锚地 暗港","原生 暖流 浪尖 风带 冷涡","原生 雪融 日照 流冰 冰下","原生 热泉 蓝洞 海岭 裂谷"};
 public static string[][] Habitat;
 static readonly double[] Sizes={.076,.23,.55,1.2,.11,.42,1.3,2.2,.83,2.8,4.7,8.6,3.5,16.5,46,115};
 public static int SeasonOn(DateTime day){return ((day.Date-new DateTime(2020,1,6)).Days/7%4+4)%4;}
 public static int Season{get{return SeasonOn(DateTime.Today);}}
 public static int Kind(int id){return Local[id]/Native;}
 public static int Root(int id){return Pool[Fish[id].Area][Local[id]%Native];}
 public static bool InSeason(int id){return Kind(id)==Season+1;}
 public static int GoalFor(int id){return id<36?Pity[Fish[id].Rank]:new[]{3,4,5,7,9,14,24,45}[Fish[id].Rank];}
 public static int SkinType(string name){
  if("鳗鳝鳅".Contains(name.Last())||name.EndsWith("带鱼"))return 1;
  if(name.Contains("鳐")||name.Contains("蝠鲼")||name.EndsWith("鲽")||name.Contains("比目鱼"))return 2;
  if(name.Contains("海马")||name.Contains("海龙"))return 3;
  if(name.Contains("鲨"))return 4;
  if(name.Contains("旗鱼")||name.Contains("剑鱼")||name.Contains("枪鱼")&&!name.Contains("金枪"))return 5;
  if(name.Contains("金鱼")||name.Contains("龙睛")||name.Contains("斗鱼")||name.Contains("锦鲤")||name.Contains("琉金")||name.Contains("兰寿")||name.Contains("凤尾"))return 6;
  if(name.Contains("翻车")||name.Contains("月鱼")||name.Contains("鲳")||name.Contains("蝶鱼")||name.Contains("神仙"))return 7;
  if(name.Contains("鮟鱇")||name.Contains("灯")||name.Contains("巨口"))return 8;
  if(name.Contains("鲶")||name.Contains("鲟")||name.Contains("黄颡"))return 9;
  if(name.Contains("蓑鲉")||name.Contains("狮子鱼")||name.Contains("鲉")||name.Contains("石斑"))return 10;
  if(name.Contains("飞鱼")||name.Contains("翼鱼"))return 11;
  return 0;
 }
 public static double Multiplier(int a){return a<9?new[]{1,1.3,1.6,1.35,1.5,1.55,1.65,1.75,1.8}[a]:1.5+(a-9)*.015;}
 static Sea(){
  string[] rows;
  using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("waters.txt"))){
   rows=reader.ReadToEnd().Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);
  }
  int n=rows.Length;
  if(n!=30||Fish.Length!=36)throw new InvalidDataException("world version");
  Array.Resize(ref Areas,n);Array.Resize(ref Need,n);
  Pool=new int[n][];Habitat=new string[n][];Tint=new int[n];Biome=new string[n];Scene=new string[n];
  var specs=new List<Spec>(Fish);Local=new int[n*PerWater];Preferred=new int[Local.Length];
  for(int a=0;a<n;a++){
   var row=rows[a].Split('|');string[] names=row[5].Split(' ');
   if(names.Length!=16||(a<9&&(Areas[a]!=row[0]||Need[a]!=int.Parse(row[1]))))throw new InvalidDataException(row[0]);
   Areas[a]=row[0];Need[a]=int.Parse(row[1]);Biome[a]=row[2];Tint[a]=Convert.ToInt32(row[3],16);Scene[a]=row[4];
   int env=Array.IndexOf(habitats,Biome[a]);Habitat[a]=marks[env].Split(' ');Pool[a]=new int[PerWater];
   for(int slot=0;slot<PerWater;slot++){
    int k=slot%Native,h=slot/Native;
    bool old=a<9&&slot<4;
    int id=old?4*a+k:specs.Count;
    Pool[a][slot]=id;Local[id]=slot;
    if(old){if(names[k]!=Fish[id].Name)throw new InvalidDataException(names[k]);continue;}
    string name=(h>0?Habitat[a][h]:"")+names[k];
    int rank=new[]{0,1,2,3,0,1,2,3,1,2,3,4,4,5,6,7}[k];
    if(h!=0)rank=Math.Min(7,rank+(h==4&&k>=11?1:0)+(k<10&&(k+h+a)%4==0?1:0));
    if(a>5&&rank<3)rank++;
    if(a>=16&&rank<2)rank++;
    var baseSpec=h==0?null:specs[Pool[a][k]];
    int type=SkinType(names[k]);
    double size=Sizes[k]*(.75+((a*31+k*7)%12)*.06);
    if(type==6||type==3)size=Math.Min(2.1,size);
    if(type==4||type==5||names[k].Contains("金枪鱼"))size=Math.Max(size,18+3*a);
    if(type==2)size=Math.Max(size,4+a);
    if(k==15&&a>=12)size*=1+(a-10)*.3;
    if(names[k].Contains("鲸鲨"))size=3400;
    if(baseSpec!=null){size=baseSpec.Ref*new[]{1.0,.63,1.38,2.05,3.0}[h];rank=Math.Min(7,Math.Max(rank,baseSpec.Rank-(h==1?1:0)));}
    if(h==4&&k==15&&a>=22)size=18000+500*(a-22);
    size=Math.Max(.008,Math.Round(size,3));
    double low=Math.Max(.002,Math.Round(size*(size>300?.48:.22),3)),high=Math.Min(49000,Math.Round(size*(size>300?2.22:3.8),3));
    int bait=(rank>=5&&h%2==0)?3:(k+a+2*h+(h==3?1:0))%4;
    Preferred[id]=bait;
    double rate=new[]{18.0,15,10,6,3,1.2,.4,.09}[rank];
    string hint=(h==0?new[]{"水面结群","沿岸巡游","绕障觅食","逆流伏击"}[k%4]:Seasons[h-1]+"活跃 · "+Habitat[a][h])+"   喜"+Baits[bait]+"   "+low.ToString("0.###")+"–"+high.ToString("0.###")+" kg";
    specs.Add(new Spec(name,rank,size,low,high,a,rate,hint));
   }
  }
  Fish=specs.ToArray();
  if(Fish.Length!=2400||Fish.Select(f=>f.Name).Distinct().Count()!=Fish.Length)throw new InvalidDataException("duplicate fish");
 }
}
public partial class Player {
 public int[] DateCaught=new int[Sea.Fish.Length],CoStamp=new int[Sea.Fish.Length],Survey=new int[Sea.Areas.Length],BaitSkill=new int[4];
 public int Notes,FormTarget=-1,FormWanted,Orders,OrderMask,OrderArea=-1;
 public string OrderDay;
 public int CoreCount{get{return Sea.Pool.Sum(pool=>pool.Take(16).Count(id=>Count[id]>0));}}
 public int NextTarget(int a){
  int chosen=-1,score=int.MaxValue,season=Sea.Season+1;
  foreach(int id in Sea.Pool[a]){
   var f=Sea.Fish[id];int cost=(!CanLand(id)?100000:0)+(Count[id]>0?10000:0)+(Sea.Kind(id)==0?0:Sea.Kind(id)==season?90:140)+f.Rank*10+Math.Min(20,Count[id]);
   if(cost<score){score=cost;chosen=id;}
  }
  return chosen;
 }
 public int GearQuality(int part){int i=Equipped[part];return i>=0&&i<Items.Count&&Items[i].Series!=4?Math.Max(0,Items[i].Rank-1):0;}
 public int LabCost(int i){return BaitSkill[i]>=5?0:new[]{220,1100,4400,15500,48000}[BaitSkill[i]];}
 public bool ImproveBait(int i){
  int cost=LabCost(i);if(cost<=0||Coins<cost)return false;
  Coins-=cost;BaitSkill[i]++;return true;
 }
 public double Taste(int i){return 2+BaitSkill[i]*.35;}
 public int TrackGoal(int id){
  int goal=Sea.GoalFor(id);
  if(id<36)return goal;
  return Math.Max(2,goal-(Bait==Sea.Favorite(id)?BaitSkill[Bait]/2:0)-(Sea.InSeason(id)?goal/5:0));
 }
 public static readonly int[] FormCost={0,16,40,120,240};
 public bool Research(int id,int form){
  if(id<0||id>=Sea.Fish.Length||Count[id]==0||FormTarget>=0||form<1||form>4||(Morph[id]&(1<<form))!=0||Notes<FormCost[form])return false;
  Notes-=FormCost[form];FormTarget=id;FormWanted=form;Target=id;return true;
 }
 public void CancelResearch(){
  if(FormTarget<0)return;Notes+=FormCost[FormWanted];FormTarget=-1;FormWanted=0;
 }
 public static int[] Steps={4,12,24,40,60,80};
 public int StageAt(int a){return Steps.Count(k=>k<=FishIn(a));}
 public int PaidAt(int a){return Math.Max(Survey[a],(AlbumRewards&(1<<a))!=0?1:0);}
 public bool RewardAt(int a){return StageAt(a)>PaidAt(a);}
 public int RewardNotes(int a){return PaidAt(a)==0?0:PaidAt(a)*8;}
 public string RewardLine(int a){return PaidAt(a)==0?"随身印记 × 2   ·   猫零食 × 1":"研究笔记 × "+RewardNotes(a)+"   ·   远洋印记 × "+PaidAt(a);}
 public bool ValidWorld(){
  return DateCaught.Length==Sea.Fish.Length&&CoStamp.Length==Sea.Fish.Length&&Survey.Length==Sea.Areas.Length&&Survey.All(t=>t>=0&&t<=6)
   &&Notes>=0&&FormTarget>=-1&&FormTarget<Sea.Fish.Length&&(FormTarget==-1?FormWanted==0:FormWanted>=1&&FormWanted<=4)
   &&BaitSkill.Length==4&&BaitSkill.All(t=>t>=0&&t<=5)&&OrderArea>=-1&&OrderArea<Sea.Areas.Length&&OrderMask>=0&&OrderMask<8;
 }
}
}