using System;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
namespace Tide {
public partial class Player {
 public int SharedSpecies;
 public string SharedWith,SharedDate;
 public int LastShared=-1,SharedNew;
 internal void Stamp(int index,string name){
  if(index<0||index>=Sea.Fish.Length)return;
  CoStamp[index]=1;
  if(!Keepsakes.Any(z=>z.Id==index))Keepsakes.Add(new MemoryFish{Id=index,Name=name,Date=DayId(DateTime.Today)});
  LastShared=index;SharedDate=DayId(DateTime.Today);SharedWith=name;
 }
 internal int StampCount(){return CoStamp.Count(n=>n>0);}
 internal int BestWeek{get{return Week==WeekKey()?WeekBest[ChallengeFish()]:0;}}
 internal int FiveWeek{get{return Week==WeekKey()?WeekTop.Sum():0;}}
 internal string WeekLine(){return "WEEK|"+WeekKey()+"|"+BestWeek+"|"+FiveWeek;}
}
partial class App {
 bool listFive,modernRoom;
 int rivalPage;
 readonly HashSet<int>[] landedHere={new HashSet<int>(),new HashSet<int>(),new HashSet<int>(),new HashSet<int>()};
 void MatchPeer(int seat,int id){
  if(room==null||room.Me<0||!seats.Contains(seat)||!landedHere[seat].Add(id))return;
  foreach(int i in Others())if((seat==room.Me||seat==i)&&landedHere[room.Me].Contains(id)&&landedHere[i].Contains(id)){
   p.Stamp(id,DisplayName(i));SaveSoon();break;
  }
 }
 void Rivals(Graphics g){
  int fish=Player.ChallengeFish();string week=Player.WeekKey();
  var mine=Self();mine.Week=week;mine.Best=p.BestWeek;mine.Five=p.FiveWeek;
  var list=new[]{mine}.Concat(contacts.Where(b=>b!=null)).Concat(p.Buddies)
   .GroupBy(b=>b.Tag).Select(group=>group.First()).OrderByDescending(b=>b.Week==week?(listFive?b.Five:b.Best):-1).ToList();
  Button(g,"同种最大",18,114,119,33,delegate{listFive=false;rivalPage=0;},listFive?Fog:Ink,listFive?Muted:Paper);
  Button(g,"最重五尾",142,114,119,33,delegate{listFive=true;rivalPage=0;},listFive?Ink:Fog,listFive?Paper:Muted);
  Button(g,p.PrivateRack?"只分享成绩":"分享鱼架和成绩",269,114,166,33,delegate{p.PrivateRack=!p.PrivateRack;ShareRack();Note(p.PrivateRack?"已收回共享鱼架。亲钓动态和成绩仍然可见。":"分享鱼架，优先展示最高品质。");},Mint,Teal,12);
  Button(g,"回钓友榜",442,114,129,33,delegate{Go(11);},Light,Ink);
  Card(g,18,155,553,66,Blue);
  if(listFive)I(g,6,33,161,52);else Art.Fit(g,Art.Portrait(fish),23,158,91,59);
  Art.T(g,listFive?"本周最重的五尾合计":"本周目标   ·   "+Sea.Fish[fish].Name,117,158,273,33,16,Ink,true);
  Art.T(g,listFive?"不足五尾按实际重量计":Sea.Areas[Sea.Fish[fish].Area]+"   ·   建议 "+Sea.Baits[Sea.Favorite(fish)],117,188,269,25,12,Muted);
  Button(g,listFive?"看战报":"看目标",414,170,143,35,delegate{Go(listFive?16:1);if(!listFive){FocusOn(fish);}},Paper,Teal);
  rivalPage=Clamp(rivalPage,0,(list.Count-1)/3);
  for(int i=0;i<3;i++){
   int index=rivalPage*3+i;if(index>=list.Count)break;
   var b=list[index];bool me=b.Tag==p.Tag;int y=227+46*i;
   Card(g,18,y,553,42,me?Mint:Light);
   int score=b.Week!=week?-1:listFive?b.Five:b.Best;
   Art.T(g,score>0?"#"+(index+1):"—",24,y,51,42,13,Teal,true,1);
   Art.T(g,b.Name+(me?"  ·  我":""),77,y,147,42,13,Ink,true);
   Art.T(g,me?"本机":practice?"模拟钓友":SeatOf(b.Tag)>=0?"同房":b.Week==week?"同步 "+b.SyncTime:"本周未同步",230,y,174,42,11,Muted);
   Art.T(g,score<0?"未同步":score==0?"暂无成绩":Sea.Kg(score),396,y,160,42,14,Ink,true,2);
  }
  Pages(g,rivalPage,list.Count,3,delegate{rivalPage--;},delegate{rivalPage++;});
  string last=p.LastShared>=0&&p.LastShared<Sea.Fish.Length?p.SharedWith+"  ·  "+Sea.Fish[p.LastShared].Name:"同一房间钓到同一种鱼即可点亮";
  Button(g,"同钓纪念 "+p.StampCount()+"   ·   "+last+"   ›",176,368,392,38,delegate{Go(26);},Mint,Teal,12);
 }
}
}
