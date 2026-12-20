using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Tide {
partial class App {
 const int W=590,H=468,Ink=0x202e47,Paper=0xfffbf1,Teal=0x186d70,Muted=0x5c6c78,Fog=0xf0ebdf,Red=0xb54031,Gold=0xffd38a;
 int[] colors={0x627082,0x445c72,0x207151,0x26649c,0x8553aa,0xb14c13,0x9a7011,0xb13456};
 class Hit{public Rectangle Box;public Action Click;}
 List<Hit> hits=new List<Hit>();Point pointer=new Point(-1,-1);
 int tab=0,book,selected,bpage,box=0,part,style,quality=5,ipage;
 string status="",confirm="";
 string[] tabs={"渔场","图鉴","鱼篓","渔具","寻宝","收藏","同钓","偏好"};
 Rectangle confirmBox;
 void Press(Point pt){if(!open)return;if(editingNick){EndEdit(false);return;}if(edit!=null)EndEdit(true);Hit h=hits.LastOrDefault(x=>x.Box.Contains(pt));if(h!=null){if(confirm=="sell"||confirm=="one"||confirm=="unlockAll"){if(!confirmBox.Contains(pt))status=confirm="";}confirmBox=h.Box;Act(h.Click);}}
 void Button(Graphics g,string t,int x,int y,int w,int h,Action act,int bg=Fog,int fg=Ink,int size=13){
 Rectangle q=new Rectangle(x,y,w,h);bool hot=q.Contains(pointer)&&act!=null;
 Art.R(g,hot?0xdfeee7:bg,x,y,w,h,8);if(act!=null)hits.Add(new Hit{Box=q,Click=act});
 Art.T(g,t,x+2,y,w-4,h,size,hot?Teal:fg,true,1);}
 void Head(Graphics g,string t,string extra){Art.T(g,t,22,111,246,37,19,Ink,true);Art.T(g,extra,248,112,319,35,12,Muted,false,2);}
 void Go(int n){if(n!=5)recentSale=null;if(n==5&&tab!=5)collectionFilter=0;wheelCarry=0;bool reset=tab==10&&n!=10;tab=n;if(room==null)inviteName=null;if(n==4)ChestStep(0);if(n==10){outfit.WearMedal=p.WearMedal;outfit.FindCount=(int[])p.FindCount.Clone();outfit.Dress(p.Code);outfit.NoCat=false;outfit.Left=p.Left;outfit.Area=p.Area;}if(reset&&open)Render();if(n==11)friendPage=0;status=confirm="";pointer=new Point(-1,-1);if(n==1){atlasSearch="";atlasFilter=0;atlasRank=-1;selected=p.Target>=0?p.Target:p.NextTarget(p.Area);book=Sea.Fish[selected].Area;layer60=Sea.Kind(selected);}if(n==2){bagGroup=0;bpage=0;}if(n==18)waterPage=p.Area/3;if(n==21)rivalPage=0;if(n==5)ipage=0;}
 void Note(string s){status=s;confirm="";}
 bool Check(string id,string msg){if(confirm==id){confirm="";return true;}confirm=id;status=msg;return false;}
 Bitmap PaintMenu(){
 cards.Clear();hits.Clear();wheelUp=wheelDown=null;Bitmap b=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
 using(Graphics g=Graphics.FromImage(b)){
 Art.Quality(g);Art.R(g,Ink,0,0,W,H,21);Art.R(g,Paper,1,1,W-2,H-2,20);
 Art.R(g,Ink,0,0,W,68,20);Art.R(g,Ink,0,27,W,41,1);
 Header(g);hits.Add(new Hit{Box=new Rectangle(10,2,57,60),Click=delegate{Go(9);}});
 switch(tab){case 0:Home(g);break;case 1:Book(g);break;case 2:Basket(g);break;case 3:Gear(g);break;case 4:Chest(g);break;case 5:Collect(g);break;case 6:Settings(g);break;case 7:Lobby(g);break;case 8:Journey(g);break;case 9:PetPage(g);break;case 10:Wardrobe(g);break;case 11:FriendsPage(g);break;case 12:GiftPage(g);break;case 13:BeachPal(g);break;case 14:OfferPage(g);break;case 15:UpdatePanel(g);break;case 16:DailyReport(g);break;case 17:Office(g);break;case 18:WaterMap(g);break;case 19:FindBook(g);break;case 20:SevenDays(g);break;case 21:Rivals(g);break;case 22:Harbor(g);break;case 23:StudyPage(g);break;case 24:Market(g);break;case 25:Workshop(g);break;case 26:StampPage(g);break;case 27:Mastery(g);break;case 28:WaterDetail(g);break;case 29:PondPage(g);break;case 30:FillPond(g);break;case 31:GardenPage(g);break;}
 Navigation(g);
 bool feedback=status.Length>0||saveError;
 Art.R(g,saveError?Peach:feedback?Mint:0xf2eee4,18,76,554,30,10);
 Art.T(g,saveError?"存档失败 · 请检查 磁盘可用空间和权限":status.Length>0?status:tab==18?"点风景看详情   ·   每片水域 16 种原生鱼、64 个生态型   ·   滚轮翻页":tab==31?"造景预览   ·   滚轮换景   ·   每片水域收集 16 种后可布置   ·   素景免费":tab==29?"点击鱼看详情，点击右上角切换背景。鱼塘最多额外提供 6 份笔记。":tab==30?"点击直接放入，随时可以收回。鱼塘里的鱼不会被卖出或赠送。":tab==22?"亲钓获得研究笔记   ·   首次发现 +3，重复 +1   ·   无需连续签到":tab==23?"选定后，下次亲手钓到这条鱼时获得指定形态。取消全额返还笔记。":tab==24?"每日三份收购单   ·   交付获得原价和额外金币   ·   不动已保护、展示或纪念鱼":tab==25?"鱼饵升级永久生效   ·   每级提高偏好权重，升到 2、4 级减少新鱼追踪次数":tab==26?"同一房间内两人亲钓相同鱼种，就会留下纪念。可保存到游戏目录。":tab==27?"完成不同阶段的收集即可领奖，卖掉鱼也会保留进度。":tab==28?"每周轮换活跃季节   ·   所有生态型全年都能钓到":tab==19?"仅亲手捞起的物品点亮图鉴，卖出后图鉴和发现次数保留。":tab==20?"最近七个自然日  ·  只统计本机记录  ·  猫咪代钓单列":tab==21?"每周一重新计分  ·  仅亲手钓获  ·  同房时互相同步":tab==17?"会议中可随时双击托盘金色鱼钩或按 "+KeyText()+" 恢复垂钓。":tab==3?"先看升级效果  ·  点两次确认花费  ·  提高承重需要鱼竿搭配渔轮或鱼线":tab==1?"本季「"+Sea.Seasons[Sea.Season]+"」生态型更活跃   ·   点水域名换图册，点研究看形态":tab==16?(practice?"练习港单独统计，离开后恢复正式战报。":"每天零点重新统计。猫咪代钓单列，赠鱼不计入亲钓。"):tab==4&&chestPanel==0?(box==4?"外观开箱后直接穿戴。":p.AutoBest?"开箱和兑换时自动穿戴最高品质渔具，同品质保留当前款式。":"自动择优已关闭，渔具会放进收藏。"):tab==6?(keyId==0?KeyName(DesiredKey(p))+" 暂不可用，双击托盘鱼钩可隐藏或恢复。":"按 "+KeyText()+" 隐藏或恢复   ·   也可双击托盘金色鱼钩"):tab==5?"一键卖出所有页的闲置渔具，自动保留穿戴中、已保护的渔具和外观。":tab==2&&bagGroup==3?"同种同形态保留一件  ·  优先留受保护、手动展示的，其次留最重的":tab==2?"左上切分类  ·  点击图片摆放或收回  ·  拖出自由摆放  ·  保护和手动展示不卖":tab==7&&room!=null?"同钓时双击桌面小猫发消息   ·   回车发送   ·   Esc 取消":tab==0&&p.Target>=0?TrackingTip(p.Target):tab==0?"点昵称改名  ·  点头像换装  ·  同钓时双击小猫发消息":"左键摸猫   ·   右键手册   ·   "+KeyText()+" 隐藏",24,76,542,30,12,saveError?Red:status.Length>0?Teal:Muted,true,1);}
 return b;}
 void Home(Graphics g){
 int area=p.Area;
 Art.T(g,Sea.Areas[area],20,112,197,35,19,Ink,true);
 Art.T(g,Player.WeatherText(),196,112,211,35,12,Muted,true,2);
 Button(g,"更换水域   "+(area+1)+" / "+Sea.Areas.Length,418,114,153,31,delegate{Go(18);},Teal,Paper);
 Card(g,18,152,273,169,Mint);
 Art.Fit(g,Art.Lands[area],26,157,257,126);
 Art.T(g,(room==null?"独钓":room.Host?"房主选址":"跟随房主")+"     ·     已发现 "+p.FishIn(area)+" / 80",22,284,261,32,13,Teal,true,1);
 hits.Add(new Hit{Box=new Rectangle(25,156,258,153),Click=delegate{Details(area);}});
 int focus=p.Target;
 if(focus<0)focus=p.NextTarget(area);
 var f=Sea.Fish[focus];bool ready=p.CanLand(focus),away=f.Area!=area,finished=p.RewardAt(area);
 Card(g,299,152,272,169,Blue);
 Art.T(g,finished?"水域里程碑":p.Target<0?"下一尾建议":p.Tracking()?"追踪中":"追踪暂停",313,159,155,23,12,Teal,true);
 Art.T(g,finished?"已发现 "+p.FishIn(area)+" 种":f.Name,313,183,149,32,f.Name.Length>=8?14:17,Ink,true);
 if(finished)I(g,5,478,159,72);else Art.Fit(g,Art.Portrait(focus),451,160,109,69);
 Art.T(g,finished?p.RewardLine(area):!ready?"承重不足   ·   最轻 "+f.Low+" kg":away?"目标水域   ·   "+Sea.Areas[f.Area]:"推荐 "+Sea.Baits[Sea.Favorite(focus)]+"   ·   进度 "+p.Study[focus]+" / "+p.TrackGoal(focus),313,227,246,28,13,Muted,true);
 Button(g,finished?"领取奖励":!ready?"升级渔具":away?"前往水域":p.Target<0?"开始追踪":"追踪详情",312,263,145,44,delegate{
  if(finished){ClaimWater(area);return;}
  if(!ready){Go(3);return;}if(away){Travel(f.Area);return;}
  if(p.Target<0){p.Track(focus);Note(TrackingTip(focus));}else Go(1);
 },Teal,Paper,14);
 Button(g,"远水手册",463,263,96,44,delegate{Go(22);},Ink,Gold,13);
 Card(g,18,329,553,81,Light);
 Button(g,"鱼饵工坊  ›",28,332,111,25,delegate{Go(25);},Mint,Teal,12);Art.T(g,"提竿才扣费  ·  余额不足切换为蚯蚓",163,331,389,25,12,Muted,false,2);
 for(int i=0;i<4;i++){int j=i,x=25+136*i;
 Button(g,"",x,359,129,44,delegate{p.Bait=j;Note(Sea.Baits[j]+" · "+(j==0?"免费":"每次提竿 "+Sea.BaitCost[j]+" 金")+"，偏好这种鱼饵的鱼更容易出现。");},p.Bait==i?Mint:Paper);
 I(g,8+i,x+6,363,36);Art.T(g,Sea.Baits[i],x+51,361,76,20,13,Ink,true);Art.T(g,i==0?"免费":Sea.BaitCost[i]+" 金",x+51,381,75,18,11,Teal);
 if(i==p.Bait)Art.R(g,Teal,x+4,374,3,14,1);}
 }
 string TrackingTip(int id){
  if(!p.CanLand(id))return Sea.Fish[id].Name+" · 追踪暂停，承重不足。前往渔具提升承重，原进度保留。";
  if(p.Area!=Sea.Fish[id].Area)return "追踪暂停 · "+Sea.Fish[id].Name+" 在"+Sea.Areas[Sea.Fish[id].Area]+"，换到对应水域继续。";
  return "正在追踪 "+Sea.Fish[id].Name+"   ·   "+p.Study[id]+" / "+p.TrackGoal(id)+"   ·   满进度必遇，仍需成功提竿";
 }
 Action wheelUp,wheelDown;int wheelCarry;
 void JournalWheel(int delta){
  if(!open||hidden||closed||held!=null||edit!=null||sizing||delta==0)return;
  if(wheelCarry*delta<0)wheelCarry=0;
  wheelCarry+=delta;
  int steps=wheelCarry/120;wheelCarry%=120;
  for(int i=0;i<Math.Min(5,Math.Abs(steps));i++){
   Action turn=steps>0?wheelUp:wheelDown;if(turn==null)break;
   confirm=status="";turn();DrawMenu();
  }
 }
 void Pages(Graphics g,int page,int count,int n,Action prev,Action next){
  int pages=Math.Max(1,(count+n-1)/n);
  wheelUp=page>0?prev:null;wheelDown=page+1<pages?next:null;
  Button(g,"‹",19,371,34,35,wheelUp,Fog,wheelUp==null?0xa49f94:Ink,19);
  Art.T(g,(page+1)+" / "+pages,53,371,81,35,13,Ink,true,1);
  Button(g,"›",134,371,34,35,wheelDown,Fog,wheelDown==null?0xa49f94:Ink,19);
 }
 void Settings(Graphics g){
 QuickAudio(g,true,18);QuickAudio(g,false,230);
 Button(g,"小猫互动",443,117,127,37,delegate{Go(9);},Blue,Ink,13);
 Button(g,"办公设置  ›",443,160,127,37,delegate{Go(17);},Mint,Teal,13);
 Card(g,18,205,552,74,Light);Art.T(g,"垂钓节奏",30,209,112,24,14,Ink,true);
 Art.T(g,new[]{"每 1～3 分钟","每 30～60 秒","每 6～12 秒","每 3～8 分钟"}[p.Mode]+"  ·  提竿 "+p.HookSeconds+" 秒",146,209,411,24,12,Muted,false,2);
 for(int i=0;i<4;i++){int j=i;Button(g,Sea.Modes[i],27+i*135,237,130,34,delegate{p.Mode=j;ResetWait(5);Net("WAIT");Note("已切换，下一尾约 5 秒后到来。");},p.Mode==i?Teal:Paper,p.Mode==i?Paper:Ink);}
 ScaleSettings(g);
 Card(g,300,288,270,119,Light);Art.T(g,"快速隐藏",312,292,107,27,14,Ink,true);Button(g,available!=null?"有新版本":"版本更新",455,291,104,27,CheckFromMenu,Mint,Teal,12);
 QuickKeys(g);
 Button(g,"暂时隐藏",311,362,112,35,Toggle,Paper);
 Button(g,"保存并退出",431,362,128,35,delegate{if(Check("exit","再点击一次保存并退出。"))Quit();},0xf4dfd4,Red);}
 }
}
