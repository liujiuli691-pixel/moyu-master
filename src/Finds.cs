using System;
using System.Collections.Generic;
using System.Linq;
namespace Tide {
internal sealed class Finds {
 internal readonly string Name,Group,Story;
 internal readonly int Rank,Gold,Odds;
 Finds(string title,int tier,int money,int odds,string group,string text){
  Name=title;Rank=tier;Gold=money;Odds=odds;Group=group;Story=text;
 }
 // Per 10,000 salvage strikes. A drifting supply case goes straight into stamps.
 internal static readonly Finds[] All={null,
  new Finds("废铁",0,5,2350,"生活杂物","小猫嫌它太重，拖不动。"),
  new Finds("旧皮鞋 · 左",0,2,1150,"生活杂物","鞋底有半枚爪印。另一只呢？"),
  new Finds("旧皮鞋 · 右",0,2,1150,"生活杂物","鞋底有半枚爪印。凑一双试试。"),
  new Finds("空罐头",0,3,1350,"生活杂物","标签上画着一条金枪鱼。"),
  new Finds("小闹钟",1,15,615,"遗失物","停在了下午五点半。"),
  new Finds("旧手表",3,38,410,"遗失物","表带内侧刻着一个小小的锚。"),
  new Finds("拉马奇诺的皮鞋",4,168,65,"遗失物","抛过光的鞋面，海水也洗不掉。"),
  new Finds("小金条",4,50,380,"宝藏","阳光照在上面，像一小块黄油。"),
  new Finds("船长怀表",5,680,24,"沉船遗物","指针倒着走，记录归航的时辰。"),
  new Finds("海盗金币",6,2888,5,"沉船遗物","海图上没有这座岛。"),
  new Finds("潮汐王冠",7,18888,1,"神秘奇物","王冠内传来一阵很轻的潮声。")};
 internal static int Roll(int v){
  if(v<0||v>=10000)throw new ArgumentOutOfRangeException();
  for(int i=1;i<All.Length;i++)if((v-=All[i].Odds)<0)return i;
  return 0;
 }
}
public partial class Player {
 public int[] FindCount=new int[Finds.All.Length];
 public int DeskLeft=int.MinValue,DeskTop,AlbumRewards;
 public bool DeskFolded,StowNew,PrivateRack,WearMedal;
 public bool PairFound{get{return FindCount[2]>0&&FindCount[3]>0;}}
 internal Catch Salvage(int roll){
  if(Coins<Sea.BaitCost[Bait])Bait=0;
  Coins-=Sea.BaitCost[Bait];Salvaged++;
  int index=Finds.Roll(roll);
  if(index==0){Badges[0]++;return null;}
  var find=new Catch{Curio=index,Value=Finds.All[index].Gold,Fresh=!StowNew};
  FindCount[index]++;Bag.Add(find);return find;
 }
 internal void ExpandAtlas(){
  int count=Count.Length;
  if((count==12||count==36)&&Record.Length==count&&Study.Length==count&&Morph.Length==count){
   Array.Resize(ref Count,Sea.Fish.Length);Array.Resize(ref Record,Sea.Fish.Length);
   Array.Resize(ref Study,Sea.Fish.Length);Array.Resize(ref Morph,Sea.Fish.Length);
  }
  if(WeekBest.Length==36||WeekBest.Length==12)Array.Resize(ref WeekBest,Sea.Fish.Length);
  for(int id=0;id<36;id++)if(id<32?(SharedSpecies&(1<<id))!=0:(SharedNew&(1<<(id-32)))!=0)CoStamp[id]=1;
 }
 public int FishIn(int a){return Sea.Pool[a].Count(id=>Count[id]>0);}
 internal bool ClaimArea(int a){
  if(a<0||a>=Sea.Areas.Length||!RewardAt(a))return false;
  int step=PaidAt(a);
  if(step==0){AlbumRewards|=1<<a;Badges[0]+=2;Treats++;}
  else{Notes+=RewardNotes(a);Badges[2]+=step;}
  Survey[a]=step+1;return true;
 }
 public string Week;
 public int[] WeekTop=new int[5],WeekBest=new int[Sea.Fish.Length];
 internal static DateTime Monday(DateTime now){return now.Date.AddDays(-(((int)now.DayOfWeek+6)%7));}
 internal static string WeekKey(){return DayId(Monday(DateTime.Today));}
 internal static int ChallengeFish(){int w=Math.Abs((Monday(DateTime.Today)-new DateTime(2020,1,6)).Days/7);return Sea.Pool[w%9][(w/9*13+5)%80];}
 internal void RecordWeek(Catch fish){
  if(fish.Odd||!string.IsNullOrEmpty(fish.From))return;
  if(Week!=WeekKey()){Week=WeekKey();Array.Clear(WeekBest,0,WeekBest.Length);Array.Clear(WeekTop,0,5);}
  WeekBest[fish.Id]=Math.Max(WeekBest[fish.Id],fish.Grams);
  if(fish.Grams>WeekTop[4]){WeekTop[4]=fish.Grams;Array.Sort(WeekTop);Array.Reverse(WeekTop);}
 }
 public List<FishingDay> History=new List<FishingDay>();
 internal void Archive(DateTime now){
  if(Day!=null){History.RemoveAll(d=>d.Date==Day.Date);History.Add(Day.Copy());}
  string floor=DayId(now.Date.AddDays(-6));
  History.RemoveAll(d=>string.CompareOrdinal(d.Date,floor)<0||string.CompareOrdinal(d.Date,DayId(now))>=0);
 }
}
}
