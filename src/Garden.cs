using System;
using System.Linq;
using System.Drawing;
namespace Tide {
public partial class Player {
 public int GardenSet;
 public bool GardenHidden;
 public static int LandscapeCost(int a){return 10000+3500*a;}
 public bool GardenOwned(int a){return (GardenSet&(1<<a))!=0;}
 public bool Landscape(int a){
  if(a<0||a>=Sea.Areas.Length||Total<Sea.Need[a]||GardenOwned(a)||FishIn(a)<16||Coins<LandscapeCost(a))return false;
  Coins-=LandscapeCost(a);GardenSet|=1<<a;PondBackground=a;GardenHidden=false;return true;
 }
}
partial class App {
 static string[] pondNames={"浅荷","竹声","海葵","飞絮","秋果","航标","银霜","遗珠","月盏","听泉","盐晶","椰风","晚莲","云镜","鲸落","萤灯","朱砂","雾钟","红珊","冰花","丰年","春藤","焰石","蓝晶","麦浪","星图","青蔓","金叶","极星","云帆"};
 int gardenFor;
 static void GardenFrame(Graphics g,int a){
  int accent=Sea.Tint[a];
  var rand=new Random(611+a);
  using(var p60=new Pen(Art.C(0xffd38a),3))g.DrawRectangle(p60,19,151,551,210);
  int theme=(a==0||a==3||a==12||a==20||a==27)?0:(a==2||a==11||a==18||a==26)?1:(a==6||a==10||a==13||a==19||a==23)?2:(a==4||a==9||a==16||a==21||a==24)?3:4;
  for(int i=0;i<23;i++){
   int x=27+i*24,y=rand.Next(337,351),bright=Art.Tint60(accent,0xffd474,.42);
   if(theme==0){Art.Dot60(g,0x2d7665,x-11,y,24,8);for(int k=-1;k<=1;k++)Art.Dot60(g,k==0?0xffe7ba:0xff9b95,x+k*4-4,y-6-Math.Abs(k)*3,8,11);}
   if(theme==1){Art.Line(g,i%2==0?0xe66e6d:0xf8ab83,5,x,357,x,y-5);Art.Line(g,0xfe927d,4,x,351,x-6,y-6);Art.Line(g,0xffb582,3,x,348,x+6,y-3);}
   if(theme==2){Art.Gem60(g,i%2==0?0xc3ffff:0x8dd3e9,x,y-7,9,15);Art.Gem60(g,0xf6ffff,x-1,y-12,4,8);}
   if(theme==3){Art.Line(g,0x775738,3,x,356,x+5,y);Art.Dot60(g,bright,x-8,y-5,12,9);Art.Dot60(g,0xffc04b,x+4,y-10,7,15);}
   if(theme==4){Art.Dot60(g,0xffedb5,x-4,y-6,8,8);Art.Gem60(g,0xffb64c,x,y-6,4,8);Art.Dot60(g,0xffedb5,x+5,y-10,3,3);}
   if(i%2==1)Art.Gem60(g,0xffedbd,rand.Next(27,558),rand.Next(162,198),3,5);
  }
  Art.R(g,Ink,233,157,125,27,10);Art.T(g,"典藏  ·  "+pondNames[a],233,157,125,27,13,Gold,true,1);
 }
 void PreviewGarden(int a){gardenFor=a;Go(31);}
 void GardenPage(Graphics g){
  int a=gardenFor,cost=Player.LandscapeCost(a),got=p.FishIn(a);bool owned=p.GardenOwned(a),active=owned&&a==p.PondBackground&&!p.GardenHidden;
  int count=Enumerable.Range(0,Sea.Areas.Length).Count(p.GardenOwned);
  Head(g,Sea.Areas[a]+"  /  "+pondNames[a],"鱼塘造景   "+count+" / 30    ·    只改变外观");
  PaintPond(g,a,true);
  wheelUp=delegate{gardenFor=(gardenFor+29)%30;};wheelDown=delegate{gardenFor=(gardenFor+1)%30;};
  Button(g,"‹",18,370,41,37,wheelUp,Fog,Ink,19);
  Button(g,"›",65,370,41,37,wheelDown,Fog,Ink,19);
  Button(g,"我的鱼塘",113,370,103,37,delegate{Go(29);},Mint,Teal);
  Button(g,owned?"查看水域":"图鉴 "+got+" / 16",222,370,126,37,delegate{Details(a);},Blue,Ink);
  Button(g,active?"恢复素景":owned?"应用造景":"布置   "+cost.ToString("N0")+" 金",355,369,216,39,delegate{
   if(owned){p.PondBackground=a;p.GardenHidden=active;Go(29);return;}
   if(!practice&&p.Total<Sea.Need[a]||got<16){Note("解锁水域，收集其中任意 16 种后即可布置。");return;}
   if(p.Coins<cost){Note("还差 "+(cost-p.Coins).ToString("N0")+" 金。基础背景始终免费。");return;}
   if(!Check("garden"+a,"再点一次花费 "+cost.ToString("N0")+" 金永久解锁「"+pondNames[a]+"」，不影响收益。"))return;
   if(practice){p.Coins-=cost;p.GardenSet|=1<<a;p.PondBackground=a;p.GardenHidden=false;}
   else if(!p.Landscape(a)){Note("条件已变化，请再试。");return;}
   Go(29);Note("已布置「"+pondNames[a]+"」。随时可以恢复素景。");
  },active?Light:owned?Teal:Gold,owned&&!active?Paper:Ink);
 }
}
static partial class Art {
 internal static int Tint60(int a,int b,double t){return Mix(a,b,t);}
 internal static void Dot60(Graphics g,int col,int x,int y,int w,int h){Oval50(g,col,x,y,w,h);}
 internal static void Gem60(Graphics g,int col,int x,int y,int w,int h){Shape(g,col,x-w,y,x,y-h,x+w,y,x,y+h);}
}
}