using System;
using System.Drawing;
using System.Linq;
namespace Tide {
public partial class Player {
 public int Rewards,Sales;
 public bool Decorated;
 public static string[] Milestones={"初见水花","第一笔生意","陈列一尾鱼","配齐轻便竿组","发现五种鱼","发现八种鱼","探索三片水域","发现十二种鱼"};
 public static string[] Directions={"成功钓到任意一尾","从鱼篓卖出一尾","把鱼拖到桌面","五件渔具都升到 2 级","按图鉴线索换饵","打开图鉴追踪目标","每处亲钓至少一种","发现十二种，获得称号"};
 public static int[] Bounty={300,600,900,1600,3000,8200,4500,12000};
 public int StageProgress(int i){
 switch(i){case 0:return Total;case 1:return Sales;case 2:return Decorated?1:0;
 case 3:return Gear.Count(t=>t>=2);case 6:return Enumerable.Range(0,3).Count(a=>FishIn(a)>0);
 default:return Found;}}
 public int Goal(int i){return new[]{1,1,1,5,5,8,3,12}[i];}
 public bool Earned(int i){return (Rewards&(1<<i))!=0;}
 public bool Finished(int i){return StageProgress(i)>=Goal(i);}
 public int Pending(){return Enumerable.Range(0,8).Count(i=>Finished(i)&&!Earned(i));}
 public bool Claim(int i){if(Earned(i)||!Finished(i))return false;
 Coins=checked(Coins+Bounty[i]);Rewards|=1<<i;return true;}
 public static int Weather{get{return (int)(DateTime.UtcNow.Ticks/TimeSpan.TicksPerMinute/5%3);}}
 public static string WeatherText(){return new[]{"晴朗 · 常见鱼活跃","小雨 · 稀有鱼活跃","潮汐 · 追踪增强"}[Weather];}
}
partial class App {
 const int Light=0xf4efe5,Mint=0xdceee5,Peach=0xfae5cb,Blue=0xe0ebf2;
 void Card(Graphics g,int x,int y,int w,int h,int col=Light){
 Art.R(g,col,x,y,w,h,13);}
 void Pill(Graphics g,string t,int x,int y,int w,int c,int fg=Paper){
 Art.R(g,c,x,y,w,20,8);Art.T(g,t,x,y,w,20,11,fg,true,1);}
 void I(Graphics g,int id,int x,int y,int size){Art.Fit(g,Art.Icons[id],x,y,size,size);}
 void Journey(Graphics g){
 Head(g,p.Found>=12?"首册 · 潮汐收藏家":"第一册   /   潮汐手记","每个目标可领一次  ·  已领奖 "+Enumerable.Range(0,8).Count(p.Earned)+" / 8");
 for(int i=0;i<8;i++){
 int j=i,x=18+i%2*280,y=151+i/2*65;bool done=p.Finished(i),paid=p.Earned(i);
 int goal=p.Goal(i),n=Math.Min(goal,p.StageProgress(i));
 Card(g,x,y,273,58,paid?Light:done?Mint:Blue);
 I(g,new[]{4,6,7,0,1,5,8,7}[i],x+9,y+10,36);
 Art.T(g,Player.Milestones[i],x+53,y+5,131,24,14,Ink,true);
 Art.T(g,done?"奖励  "+Player.Bounty[i]+" 金":Player.Directions[i],x+53,y+28,145,22,11,Muted);
 Button(g,paid?"已领取":done?"领取":n+" / "+goal,x+192,y+12,73,34,delegate{
 if(p.Claim(j))Note((j==7?"获得「潮汐收藏家」  ·  ":"已领取  ")+Player.Bounty[j]+" 金币");
 else if(!p.Earned(j))Go(new[]{0,2,2,3,1,1,0,1}[j]);
 },paid?Paper:done?Teal:Paper,paid?Muted:done?Paper:Ink,12);
 }}
 void Header(Graphics g){
 Art.Fit(g,Art.Pal(p,0),12,4,54,60);
 Button(g,p.Nickname,69,9,129,29,EditName,0x354662,Paper,14);
 Art.T(g,practice?"练习港  ·  体验中":p.CoreCount==480?"万 水 归 航":p.Found>=800?"远 洋 学 者":p.Found>=240?"巡 海 师":p.Found>=60?"百 川 探 客":p.Found>=12?"潮 汐 收 藏 家":"摸鱼大师   /   0.6.1",69,39,129,19,11,Gold,true,1);
 Art.T(g,"Lv."+p.Level+"   "+CompactNumber(p.XP)+" XP",201,7,132,24,13,Paper,true);
 Art.T(g,CompactNumber(p.Total)+" 尾  ·  "+(p.Grams<1000000?Sea.Kg(p.Grams):CompactNumber(p.Grams/1000)+" kg"),201,32,131,25,p.Total>999||p.Grams>=1000000?11:12,0xc2d7de);
 Button(g,"战报",335,14,65,38,delegate{Go(16);},tab==16?Mint:Gold,Ink,14);
 I(g,6,403,22,22);Art.T(g,p.Coins.ToString("N0"),425,9,67,46,p.Coins>=1000000?10:13,Gold,true,1);GearButton(g);
 Button(g,"×",539,16,33,34,CloseMenu,0x384560,Paper,21);}
}
}
