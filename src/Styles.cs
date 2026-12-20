using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
namespace Tide {
public partial class Player {
 public int Charm;
 public int Zoom,Cat,RodPaint,FloatPaint,Food=6,Assisted;
 public bool Help,HideRack;
 public string Code {get{return "TIDE-"+Cat+RodPaint+FloatPaint+(Charm>0?Charm.ToString():"");}}
 public static bool Looks(string s){return s!=null&&(s.Length==8||s.Length==9&&s[8]>='0'&&s[8]<='3')&&s.StartsWith("TIDE-",StringComparison.Ordinal)&&s[5]>='0'&&s[5]<='6'&&s[6]>='0'&&s[6]<='3'&&s[7]>='0'&&s[7]<='3';}
 public bool Dress(string code){if(!Looks(code))return false;Cat=code[5]-48;RodPaint=code[6]-48;FloatPaint=code[7]-48;Charm=code.Length==9?code[8]-48:0;return true;}
 public Catch HelpReel(Random random){
  if(!Help||NoCat||Food<1)return null;
  if(--Food==0)Help=false;
  if(random.Next(4)!=0)return null;
  var common=Sea.Pool[Area].Where(i=>Sea.Fish[i].Rank<=2&&Sea.Fish[i].Low<Limit).ToArray();
  if(common.Length==0)return null;
  int id=common[random.Next(common.Length)];
  int grams=random.Next((int)(Sea.Fish[id].Low*1000),Math.Min((int)(Limit*1000),(int)(Sea.Fish[id].Ref*1000)+1));
  Catch c=new Catch{Id=id,Grams=grams,Value=Math.Max(1,Sea.Sell(id,grams,0)/2),Fresh=!StowNew,From="猫咪托管"};
  Assisted++;Daily().Assists++;Bag.Add(c);return c;
 }
}
partial class App {
 static string[] CatNames={"围巾与海风","麦田小橘","奶泡船长","星夜巫师","樱花团子","雨天鸭鸭","森林邮差"};
 static string[] RodNames={"原色","薄荷","珊瑚","深海"},FloatNames={"原色","琥珀","青梅","葡萄"};
 Player outfit=new Player();
 bool sizing; Point anchor;
 int Percent{get{return p.Zoom==0?new[]{78,100,140}[p.Size]:p.Zoom;}}
 void SetSize(int n){
  p.Zoom=Clamp(n,20,150);Point pt=new Point(anchor.X-(p.Left?0:RW),anchor.Y-RH);
  Place(pt,Screen.FromPoint(new Point(anchor.X+(p.Left?1:-1),anchor.Y-1)).WorkingArea);
  Render();if(open)using(Bitmap b=PaintMenu())menu.Put(b,journalRect.Location);
 }
 void EndSize(){if(!sizing)return;sizing=false;menu.Capture=false;Save();}
 void BeginSize(){anchor=new Point(origin.X+(p.Left?0:RW),origin.Y+RH);sizing=true;menu.Capture=true;}
 void Slide(int x){SetSize(20+(int)Math.Round(130.0*(x-37)/232));}
 void HookSlider(){
  menu.MouseMove+=delegate(object o,MouseEventArgs e){if(sizing)Slide(e.X);};
  menu.MouseUp+=delegate(object o,MouseEventArgs e){if(sizing){Slide(e.X);EndSize();}};
  menu.MouseCaptureChanged+=delegate{if(!menu.Capture)EndSize();};
 }
 void ScaleSettings(Graphics g){
  Card(g,18,288,274,119,Mint);
  Art.T(g,"桌面大小",30,293,105,26,14,Ink,true);
  Button(g,Percent+"%",205,295,74,24,delegate{BeginSize();SetSize(100);EndSize();},Paper,Teal);
  int x=37+(Percent-20)*232/130;
  Art.Line(g,0xb2cdc6,6,37,334,269,334);Art.Line(g,Teal,6,37,334,x,334);
  Art.R(g,Teal,x-9,325,18,18,9);Art.R(g,Paper,x-5,329,10,10,5);
  Art.T(g,"20%              点击百分比复位              150%",29,344,250,17,10,Muted,true,1);
  Button(g,p.Left?"朝右":"朝左",28,367,68,32,delegate{p.Left=!p.Left;Render();},Paper);
  Button(g,p.NoCat?"显示猫":"隐藏猫",100,367,84,32,delegate{p.NoCat=!p.NoCat;if(p.NoCat)p.Help=false;Render();},Paper);
  Button(g,"回到主屏",188,367,92,32,delegate{p.X=int.MinValue;Reposition();Render();},Paper);
 }
 void TimeoutReel(){
  bool auto=p.Help&&!p.NoCat&&p.Food>0;
  Catch c=p.HelpReel(rng);if(c!=null)RefreshShelf(true);Net("WAIT");
  ignored=Math.Min(2,ignored+1);
  if(c==null){if(ignored<2)React(8,1.7);p.Lost++;}
  else if(ignored<2){lift=.42;React(3,2.3);if(p.Mode!=3)ShowMsg("猫咪代钓 · 不计入亲钓榜",c,3);}
  ResetWait(0);if(auto)Save();else SaveSoon();
  if(ignored<2&&auto&&p.Food==0&&c==null&&p.Mode!=3)ShowMsg("猫粮用完了，已结束托管",null,2.6);
 }
 void PetPage(Graphics g){
  Card(g,18,116,553,103,Peach);Art.Fit(g,Art.Pal(p,3),29,123,92,86);
  Art.T(g,CatNames[p.Cat],130,126,222,27,18,Ink,true);
  Art.T(g,"轻抚 "+p.Pats+" 次    ·    投喂 "+p.Fed+" 次",130,155,244,25,13,Muted,true);
  Art.T(g,"划过伸爪  ·  轻抚眯眼  ·  单击冒爱心",130,180,260,24,12,Muted);
  Button(g,"喂零食  × "+p.Treats,401,129,149,35,Feed,Paper,Ink);
  Button(g,"衣橱  /  换装",401,171,149,35,delegate{Go(10);},Teal,Paper);
  Card(g,18,228,553,127,Mint);
  Art.T(g,"猫咪托管   ·   猫粮 "+p.Food+" 份",34,238,335,26,16,Ink,true);
  Art.T(g,"错过咬钩才用 1 份，25% 概率钓到普通鱼。",34,268,360,25,13,Muted);
  Art.T(g,"半价出售，不计亲钓进度。已代钓 "+p.Assisted+" 尾。",34,295,367,22,12,Muted);
  Art.T(g,"亲钓补粮 · 现有猫粮预计代钓 "+(p.Food*.25).ToString("0.##")+" 尾。",34,319,360,21,12,Teal,true);
  Button(g,p.Help?"结束托管":"开启托管",401,242,149,43,delegate{
  if(p.NoCat){Note("请先在偏好里显示小猫。");return;}
  if(!p.Help&&p.Food==0){Note("先补充猫粮。");return;}p.Help=!p.Help;Note(p.Help?"托管开启，随时可以自己提竿。":"已结束托管。");},p.Help?Ink:Teal,Paper);
  Button(g,"补 5 份  ·  10 金",401,295,149,41,delegate{if(p.Coins<10||p.Food>25){Note("需要 10 金和 5 份空位。");return;}p.Food+=5;p.Coins-=10;},Paper);
  Button(g,"小猫动作",20,368,135,39,delegate{Go(13);});
  Button(g,"皮肤广场",161,368,136,39,delegate{Website(true);},Blue);
  Button(g,"钓友榜",303,368,123,39,delegate{Go(11);});
  Button(g,"回到渔场",432,368,138,39,delegate{Go(0);},Ink,Paper);
 }
 void Website(bool plaza,bool support=false){
  string file=Path.Combine(folder,"site",support?"support.html":plaza?"plaza.html":"index.html");
  if(!File.Exists(file)){Note("请从完整试玩包解压 site 文件夹。");return;}
  try{Process.Start(new ProcessStartInfo(file){UseShellExecute=true});CloseMenu();}catch{Note("请打开 site 目录中的 index.html。");}
 }
 void Wardrobe(Graphics g){
  Head(g,"我的衣橱","仅改变外观  ·  "+outfit.Code);
  for(int i=0;i<7;i++){int j=i,x=19+79*i;
   Button(g,"",x,153,76,105,delegate{outfit.Cat=j;},outfit.Cat==i?Mint:Light);
   Art.Fit(g,i==0?Art.Cats[0]:Art.Suits[i-1],x+4,158,67,71);
   if(outfit.Cat==i)Art.Charm(g,outfit.Charm,x+33,202);Art.T(g,i==0?"初遇":CatNames[i],x,231,76,20,11,outfit.Cat==i?Teal:Ink,true,1);}
  Card(g,18,268,553,92,Blue);
  Art.T(g,"竿漆",32,271,56,26,12,Ink,true);Art.T(g,"浮漂",32,301,56,26,12,Ink,true);Art.T(g,"胸针",32,331,56,26,12,Ink,true);
  for(int i=0;i<4;i++){int j=i,x=82+i*85;
    Button(g,RodNames[i],x,271,80,26,delegate{outfit.RodPaint=j;},outfit.RodPaint==i?Teal:Paper,outfit.RodPaint==i?Paper:Muted);
    Button(g,FloatNames[i],x,301,80,26,delegate{outfit.FloatPaint=j;},outfit.FloatPaint==i?Teal:Paper,outfit.FloatPaint==i?Paper:Muted);Button(g,new[]{"无","铃铛","星星","小鱼"}[i],x,331,80,26,delegate{outfit.Charm=j;},outfit.Charm==i?Teal:Paper,outfit.Charm==i?Paper:Muted);}
  Button(g,"粘贴装扮码",428,275,132,34,delegate{try{if(!outfit.Dress(Clipboard.GetText().Trim().ToUpperInvariant()))Note("请先在皮肤广场复制 TIDE- 开头的装扮码。");else Note("预览已更新，点确认穿戴后保存。");}catch{Note("暂时无法读取装扮码。");}},Ink,Paper);
  Button(g,"复制搭配",428,318,132,34,delegate{CopyCode(outfit.Code);},Paper);
  Button(g,"返回",20,370,100,37,delegate{Go(9);});
  Button(g,"皮肤广场",126,370,118,37,delegate{Website(true);},Peach);
  Button(g,"重置预览",250,370,129,37,delegate{outfit.Dress(p.Code);});
  Button(g,"确认穿戴",385,370,181,37,delegate{p.Dress(outfit.Code);p.NoCat=false;ShareProfile();Note("已穿戴 · "+CatNames[p.Cat]);},Teal,Paper);
 }
 void CopyCode(string s){try{Clipboard.SetText(s);Note("已复制 "+s);}catch{Note("暂时无法复制，请重试。");}}
}
}
