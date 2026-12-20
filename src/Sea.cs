using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml.Serialization;
namespace Tide {
public class Spec {
 public string Name,Grade,Hint;
 public double Ref,Low,High,Rate;
 public int Area,Rank;
 public Spec(string name,int rank,double avg,double low,double high,int area,double rate,string hint){
 Name=name;Rank=rank;Grade=Sea.Ranks[rank];Ref=avg;Low=low;High=high;Area=area;Rate=rate;Hint=hint;}
}
public class Catch {
 internal Catch Copy(){return (Catch)MemberwiseClone();}
 public string From;
 public bool Displayed;public int DeskX,DeskY;
 public int Id,Grams,Form,Value;
 public bool Locked,Fresh;
 public int Curio;
 public bool Odd {get{return Curio!=0;}}
 public int Rank {get{return Odd?Finds.All[Curio].Rank:Sea.Fish[Id].Rank;}}
 public bool Precious {get{return Rank>=5||Form>0;}}
 public string Title {get{return Odd?Finds.All[Curio].Name:Sea.Forms[Form]+Sea.Fish[Id].Name;}}
 public string Weight {get{return Odd?Finds.All[Curio].Group:Sea.Kg(Grams);}}
}
public class Item {
 internal Item Copy(){return (Item)MemberwiseClone();}
 public int Part,Rank,Style,Series;
 public bool Protected;
 public string Label {get{return Sea.Ranks[Rank]+" · "+Sea.Styles[Style]+(Series==4?Sea.Skins[Part]:Sea.Parts[Part]);}}
}
public static partial class Sea {
 public static string[] Ranks={"E","D","C","B","A","S","SR","SSR"},Forms={"","白化","黄金","星辉","月影"},
 Areas={"宁静池塘","山间溪流","珊瑚海湾","芦花浅滩","枫叶湖","潮汐港","极光冰川","沉船海峡","月落深渊"},Parts={"鱼竿","渔轮","鱼线","鱼钩","浮漂"},Styles={"潮音","探星","礁石","暖阳"},
 Skins={"领结","竿漆","漂色","水波"},Modes={"办公","休闲","快钓","极简"},Baits={"蚯蚓","麦粒","小虾","星光饵"},
 Boxes={"随身小箱","工坊箱","远洋综合","远洋定向","外观箱"};
 public static int[] Money={20,30,45,70,120,220,450,900},BaitCost={0,3,8,30},Price={300,1200,3000,4500,2000},Need={0,3,10,18,28,42,60,85,120};
 public static int[] Tier={0,300,1200,3600,9000,21000,42000,60000,90000,126000,168000,240000},Ratio={40,25,15,10,10};
 public static double[] Cap={2,5,12,30,80,200,500,1200,3000,8000,20000,50000};
 public static int[,] Odds={{650,270,70,10,0,0},{350,350,230,60,10,0},{200,350,300,120,25,5},{200,350,300,120,25,5},{0,450,350,160,39,1}};
 public static int[] Pity={3,4,5,6,8,10,12,15};
 public static Spec[] Fish={
 new Spec("白条",0,.09,.025,.23,0,44,"浅水成群，免费蚯蚓也能引来。"),
 new Spec("鲫鱼",1,.35,.08,1.75,0,36,"喜食麦粒，池边常见。"),
 new Spec("鲤鱼",2,5,.45,24,0,16,"麦粒诱鱼。升级轮线能留住大个体。"),
 new Spec("红白锦鲤",4,1.5,.42,4,0,4,"星光饵偏爱的池塘稀客。"),
 new Spec("河鲈",2,.65,.18,3.2,1,49,"溪流常客，喜欢小虾。"),
 new Spec("虹鳟",3,1.8,.47,8,1,32,"银粉色侧线，喜欢小虾。"),
 new Spec("青鲶",4,9,1.7,48,1,16,"大个体力量强，先补齐竿轮线。"),
 new Spec("金尾龙睛",5,.55,.13,2,1,3,"细长的尾鳍，追逐星光饵。"),
 new Spec("小丑鱼",2,.12,.03,.34,2,64,"贴近礁石，小虾能引它出洞。"),
 new Spec("蓝纹神仙",4,.3,.07,.9,2,30,"喜食小虾，背鳍宛如风帆。"),
 new Spec("蓝鳍金枪鱼",6,60,6,350,2,5.8,"海湾深处的大鱼，建议承重 80 kg。"),
 new Spec("星海龙鱼",7,12,1.5,65,2,.2,"星光饵与定向追踪可增加相遇机会。"),
 new Spec("麦穗鱼",1,.07,.015,.16,3,42,"芦苇根边的小鱼群会围着麦粒打转。"),
 new Spec("青鳉",2,.025,.004,.05,3,35,"蚯蚓落在浅滩，水面上就有银光。"),
 new Spec("胭脂鱼",4,3,.55,13,3,20,"沿着芦苇荡觅食，偏爱小虾。"),
 new Spec("芦花鳜",5,5,1,25,3,3,"背鳍有芦花斑，在星光里浮出水面。"),
 new Spec("赤眼鳟",2,.6,.1,2,4,50,"红叶下寻找落水的麦粒。"),
 new Spec("镜鲤",3,4,.5,18,4,34,"一排镜鳞反光，麦粒最合口味。"),
 new Spec("斑点狗鱼",5,10,1.8,45,4,15,"藏在树影里伏击游动的小虾。"),
 new Spec("枫火金鱼",6,.5,.08,1.6,4,1,"尾如枫叶，追着星光饵游。"),
 new Spec("银鲳",2,.55,.1,2.2,5,54,"码头阴影里的银盘，爱吃小虾。"),
 new Spec("花身鯻",3,.45,.1,1.7,5,29,"潮池退水时常见，蚯蚓就能引来。"),
 new Spec("针鱼",4,1.2,.3,5,5,15,"贴着浮桥游，喜欢小虾。"),
 new Spec("灯塔旗鱼",6,52,4,260,5,2,"背鳍像风帆，追逐星光饵。"),
 new Spec("冰湖白鲑",3,1.4,.23,6,6,55,"在冰层下觅食，用小虾试试。"),
 new Spec("北极红点鲑",4,3,.45,14,6,32,"腹部橙红，偏爱蚯蚓。"),
 new Spec("雪纹狼鱼",5,12,2,40,6,12,"爱在冰岩背面伏击小虾。"),
 new Spec("极光鳐",7,30,5,200,6,1,"冰面下的彩带，偏爱星光饵。"),
 new Spec("礁石鲷",3,1.1,.15,6,7,55,"藏在旧缆绳附近，爱吃小虾。"),
 new Spec("豹纹石斑",4,8,1.2,32,7,32,"斑点藏在船板阴影中，偏爱小虾。"),
 new Spec("幽灵海鳗",6,13,3,60,7,12,"绕着沉船的舷窗打转，偏爱蚯蚓。"),
 new Spec("王冠狮子鱼",7,2,.4,7,7,1,"华丽的背棘随星光展开。"),
 new Spec("月灯鱼",3,.18,.02,.6,8,53,"星星点点的光斑，追逐小虾。"),
 new Spec("深渊鮟鱇",5,9,1.6,40,8,36,"一盏冷光诱灯，偏爱蚯蚓。"),
 new Spec("新月翻车鱼",6,260,15,960,8,10.5,"巨大的银月，建议承重 200 kg。"),
 new Spec("星河皇带鱼",7,90,10,380,8,.5,"长鳍如银河，追逐星光饵。")};
 public static int Favorite(int id){
  if(id>=36)return Preferred[id];
  if(id>=12)return new[]{1,0,2,3,1,1,2,3,2,0,2,3,2,0,2,3,2,2,0,3,2,0,3,3}[id-12];
  return id==1||id==2?1:id==4||id==5||id==8||id==9?2:id==3||Fish[id].Rank>=5?3:0;
 }
 public static string Kg(long g){return (g/1000.0).ToString("0.0##",System.Globalization.CultureInfo.InvariantCulture)+" kg";}
 public static int Sell(int id,int g,int form){
 Spec f=Fish[id];return (int)Math.Round(Money[f.Rank]*Multiplier(f.Area)*Math.Min(1.6,.7+.3*g/(f.Ref*1000))*new[]{1.0,1.25,1.5,2,2.25}[form],MidpointRounding.AwayFromZero);}
 public static int Roll(int series,int v){for(int i=0;i<6;i++){v-=Odds[series,i];if(v<0)return i+2;}throw new InvalidOperationException();}
 public static int Part(int v){return v<25?0:v<50?1:v<70?2:v<85?3:4;}
}
public partial class Player {
 public string Nickname=Alias.Default();
 public bool AutoBest=true;
 public bool QuietCat; public int Treats=1,Pats,Fed;
 public int Salvaged,Coins,XP,Area,Bait,Mode,Size=1,X=int.MinValue,Y,Target=-1,Key,Total,Lost,BoxSpent;
 public bool Left,NoCat,Trial,Helped;
 public long Grams;
 public int[] Gear={1,1,1,1,1},Count=new int[Sea.Fish.Length],Record=new int[Sea.Fish.Length],Study=new int[Sea.Fish.Length],Morph=new int[Sea.Fish.Length],Badges=new int[5],
 Equipped={-1,-1,-1,-1,-1,-1,-1,-1,-1};
 public List<Catch> Bag=new List<Catch>();
 public List<Item> Items=new List<Item>();
 public int Level{get{return 1+(int)Math.Sqrt(XP/40.0);}}
 public int Found{get{return Count.Count(x=>x>0);}}
 public int Power{get{return Math.Min(Gear[0],Math.Max(Gear[1],Gear[2]));}}
 public double Limit{get{return Sea.Cap[Power-1];}}
 public int Cost(int p){return Gear[p]>=12?0:Sea.Tier[Gear[p]]*Sea.Ratio[p]/100;}
 public bool Upgrade(int p){int c=Cost(p);if(c<=0||Coins<c)return false;Coins-=c;Gear[p]++;return true;}
 public static bool CanSell(Catch c){return !c.Locked&&!c.Displayed&&c.Value>0&&(string.IsNullOrEmpty(c.From)||c.From=="猫咪托管");}
 public int Sale(Catch single=null){
  Func<Catch,bool> chosen=x=>(single==null||x==single)&&CanSell(x);
  int sum=Bag.Where(chosen).Sum(x=>x.Value);Coins=checked(Coins+sum);
  int sold=Bag.RemoveAll(x=>chosen(x));Sales+=sold;
  if(sold>0){var d=Daily();d.Sold+=sold;d.Revenue+=sum;}return sum;
 }
 public bool Style(int s){for(int part=0;part<5;part++){int i=Equipped[part];if(i>=0&&i<Items.Count&&Items[i].Style==s)return true;}return false;}
 public int Skin(int p){int i=Equipped[p+5];return i<0?-1:Items[i].Style;}
 public void Equip(int i){var a=Items[i];int n=a.Part+(a.Series==4?5:0);Equipped[n]=Equipped[n]==i?-1:i;}
 public int EquipBest(){
  int changed=0;
  for(int slot=0;slot<5;slot++){
   int best=Equipped[slot];
   for(int i=Items.Count-1;i>=0;i--){
    Item a=Items[i];if(a.Series==4||a.Part!=slot)continue;
    if(best<0||a.Rank>Items[best].Rank)best=i;
   }
   if(best!=Equipped[slot]){Equipped[slot]=best;changed++;}
  }
  return changed;
 }
 void KeepPrize(Item a){
  Items.Add(a);
  if(a.Series==4)Equip(Items.Count-1);
  else if(AutoBest)EquipBest();
 }
 public Item Box(int series,int part,Random r,bool trial){
 if(trial){if(Trial||Total<1)return null;series=0;Trial=true;}
 else{int c=Sea.Price[series];if(Coins<c)return null;Coins-=c;BoxSpent+=c;Badges[series==3?2:series]+=series==3?3:series==2?2:1;}
 var a=new Item{Series=series,Rank=Sea.Roll(series,r.Next(1000)),Part=series==3?part:series==4?r.Next(4):Sea.Part(r.Next(100)),Style=r.Next(4)};
 KeepPrize(a);return a;}
 public bool Redeem(int series,int quality,int part,int style){
 int s=series==3?2:series;if(Sea.Odds[s,quality-2]==0)return false;
 int k=new[]{6,18,60}[quality-5]*(s==2?2:1);if(Badges[s]<k)return false;
 Badges[s]-=k;KeepPrize(new Item{Series=s,Part=part,Rank=quality,Style=style});return true;}
 public bool Precise,EdgeChat,IntroShown;
 public bool Tracking(){return Target>=0&&Sea.Fish[Target].Area==Area&&CanLand(Target);}
 public bool CanLand(int id){
  var f=Sea.Fish[id];double ratio=Math.Round(f.Low*1000)/1000.0/Limit;
  return ratio<=1.8&&LandingChance(f,ratio)>0;
 }
 public double Penalty{get{return .05*(Math.Min(3,Math.Max(0,Power-Gear[1]))+Math.Min(3,Math.Max(0,Power-Gear[2])));}}
 double LandingChance(Spec f,double ratio){
  return Math.Min(.995,.995-.28*ratio*ratio-.013*f.Rank+.002*(GearQuality(0)+GearQuality(1)+GearQuality(2)+GearQuality(3))+.008*(Gear[3]-1)+(Style(2)?.03:0)-Penalty);
 }
 public double HookSeconds{get{return new[]{35,20,12,60}[Mode]+(Gear[4]-1)*1.5+(Style(0)?4:0)+GearQuality(4);}}
 public Player Preview(params int[] parts){
  var q=(Player)MemberwiseClone();q.Gear=(int[])Gear.Clone();
  foreach(int part in parts){if(q.Gear[part]<12)q.Gear[part]++;}return q;
 }
 public int[] NextParts(){
  // One step needs the rod and either the reel or the line at the next tier.
  int next=Power+1;if(next>Sea.Cap.Length)return new int[0];
  var parts=new List<int>(2);
  if(Gear[0]<next)parts.Add(0);
  if(Math.Max(Gear[1],Gear[2])<next)
   parts.Add(Gear[1]==Gear[2]?2:Gear[1]>Gear[2]?1:2);
  return parts.ToArray();
 }
 public bool UpgradeSet(int[] parts){
  if(parts.Length==0||!NextParts().SequenceEqual(parts))return false;
  int gold=parts.Sum(i=>Cost(i));if(gold>Coins)return false;
  Coins-=gold;foreach(int i in parts)Gear[i]++;return true;
 }
 public void Track(int id){Target=Target==id?-1:id;}
 
 public int Pick(Random r){
 if(Total==0&&Area==0)return 0;
 if(Tracking()&&Study[Target]>=TrackGoal(Target)-1)return Target;
 int[] ids=Sea.Pool[Area];double[] w=new double[ids.Length];int weather=Weather,season=Sea.Season;
 for(int i=0;i<ids.Length;i++){
  int id=ids[i];Spec f=Sea.Fish[id];if(!CanLand(id))continue;
  bool like=Sea.Favorite(id)==Bait;
  double climate=weather==0&&f.Rank<=2?1.15:weather==1&&f.Rank>=3?1.5:weather==2&&id==Target?1.65:1;
  double ecology=i<16?1.5:i/16==season+1?1.35:.52;
  double rate=id<36?f.Rate*.56:f.Rate;
  w[i]=rate*climate*ecology*(like?Taste(Bait):1);
  if(id==Target)w[i]=w[i]*4+22+65.0*Study[id]/TrackGoal(id);
 }
 double z=r.NextDouble()*w.Sum();for(int i=0;i<ids.Length;i++){if(w[i]<=0)continue;z-=w[i];if(z<=0)return ids[i];}return ids.First(CanLand);}
 public Catch Reel(Random r,out string report){
 if(Coins<Sea.BaitCost[Bait])Bait=0;Coins-=Sea.BaitCost[Bait];
 int id=Pick(r);Spec f=Sea.Fish[id];
 if(Tracking())Study[Target]=Math.Min(Sea.GoalFor(Target),Study[Target]+(Style(1)&&r.Next(10)==0?2:1));
 int g=(int)Math.Round(1000*(f.Low+(f.High-f.Low)*Math.Pow(r.NextDouble(),3.3)));
 double ratio=g/1000.0/Limit;
 if(Total>0&&(ratio>1.8||r.NextDouble()>=LandingChance(f,ratio))){
 Lost++;report=ratio>1?"大鱼脱钩 · 试试升级竿轮线":"鱼溜走了，再等下一尾";return null;}
 int v=r.Next(10000);int form=v>=9998?4:v<5?3:v<50?2:v<250?1:0;
 if(id==FormTarget){form=FormWanted;FormTarget=-1;FormWanted=0;}
 bool first=Count[id]==0, record=g>Record[id];int xp=8+f.Rank*6+(first?18:0)+(Style(3)?3:0);
 var c=new Catch{Id=id,Grams=g,Form=form,Value=Sea.Sell(id,g,form),Locked=false,Fresh=!StowNew};
 if(record)DateCaught[id]=int.Parse(DateTime.Today.ToString("yyyyMMdd",System.Globalization.CultureInfo.InvariantCulture));
 Notes+=(first?3:1)+((Total+1)%10==0?PondBonus:0);
 RecordWeek(c);Bag.Add(c);Food=Math.Min(30,Food+1);Total++;if(Total%3==0)Treats++;Count[id]++;Record[id]=Math.Max(Record[id],g);Morph[id]|=1<<form;Grams+=g;XP+=xp;Daily().Record(c,xp,first,record);
 Study[id]=0;if(Target==id)Target=-1;
 report=(first?"新图鉴":record?"新纪录":form>0?"特殊形态":"已入篓")+"  +"+xp+" XP";return c;}
 public bool Valid(){return PondValid()&&ValidWorld()&&Charm>=0&&Charm<=3&&(Zoom==0||Zoom>=20&&Zoom<=150)&&Cat>=0&&Cat<=6&&RodPaint>=0&&RodPaint<4&&FloatPaint>=0&&FloatPaint<4&&Coins>=0&&Area>=0&&Area<Sea.Areas.Length&&Mode>=0&&Mode<4&&Bait>=0&&Bait<4&&Size>=0&&Size<3&&Key>=0&&Key<4&&Target>=-1&&Target<Sea.Fish.Length&&Gear.Length==5&&Gear.All(n=>n>0&&n<=12)&&Record.Length==Sea.Fish.Length&&Study.Length==Sea.Fish.Length&&Morph.Length==Sea.Fish.Length&&Count.Length==Sea.Fish.Length&&Total==Count.Sum()&&Badges.Length==5&&Equipped.Length==9&&Equipped.All(i=>i>=-1&&i<Items.Count)&&Bag.All(c=>c.Id>=0&&c.Id<Sea.Fish.Length&&c.Form>=0&&c.Form<Sea.Forms.Length&&c.Value>=0&&c.Curio>=0&&c.Curio<Finds.All.Length&&(!c.Odd||c.Grams==0&&c.Form==0&&c.Value==Finds.All[c.Curio].Gold)&&!(c.Fresh&&c.Displayed))&&FindCount.Length==Finds.All.Length&&WeekTop.Length==5&&WeekBest.Length==Sea.Fish.Length;}
}
public class Saves {
 public string FileName;static XmlSerializer xml=new XmlSerializer(typeof(Player));public bool Recovery;
 public Saves(string folder){Directory.CreateDirectory(folder);FileName=Path.Combine(folder,"tide.xml");}
 public Player Read(){bool exists=false;foreach(string ext in new[]{"",".bak",".new"}){
 string path=FileName+ext;if(!File.Exists(path))continue;exists=true;
 try{using(var s=File.OpenRead(path)){Player p=(Player)xml.Deserialize(s);p.ExpandAtlas();if(p.Valid()){Recovery=ext!="";return p;}}}catch{}}
 if(exists)throw new IOException("存档校验未通过，已保留原文件。");return new Player();}
 public void Write(Player p){
 if(!p.Valid())throw new IOException("无法保存当前数据");string tmp=FileName+".new";
 using(var stream=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){xml.Serialize(stream,p);stream.Flush(true);}
 if(File.Exists(FileName))File.Replace(tmp,FileName,FileName+(Recovery?".invalid":".bak"));else File.Move(tmp,FileName);Recovery=false;}
}
}
