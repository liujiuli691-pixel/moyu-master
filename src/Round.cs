using System;
using System.Linq;
using System.Drawing;
namespace Tide {
// The room ledger counts fresh manual landings only, independent of the shared collection.
sealed class RoundBook {
 internal readonly long[] Count=new long[4],Weight=new long[4],Value=new long[4];
 internal void Clear(int seat){Count[seat]=Weight[seat]=Value[seat]=0;}
 internal void Record(int seat,int fish,int grams,int form){
  Count[seat]++;Weight[seat]+=grams;Value[seat]+=Sea.Sell(fish,grams,form);
 }
 internal string Snapshot(){
  return "ROUND|"+string.Join("|",Enumerable.Range(0,4).Select(i=>Count[i]+","+Weight[i]+","+Value[i]).ToArray());
 }
 internal bool Restore(string[] rows){
  if(rows.Length!=5)return false;
  var temp=new RoundBook();
  for(int i=0;i<4;i++){
   string[] f=rows[i+1].Split(',');
   if(f.Length!=3||!long.TryParse(f[0],out temp.Count[i])||!long.TryParse(f[1],out temp.Weight[i])||
    !long.TryParse(f[2],out temp.Value[i])||temp.Count[i]<0||temp.Count[i]>100000000||
    temp.Weight[i]<temp.Count[i]||temp.Weight[i]>(long)Sea.MaxGrams*temp.Count[i]||
    temp.Value[i]<0||temp.Value[i]>6000L*temp.Count[i])return false;
  }
  Array.Copy(temp.Count,Count,4);Array.Copy(temp.Weight,Weight,4);Array.Copy(temp.Value,Value,4);return true;
 }
}
partial class App {
 const int SummaryHeight=36;
 int expanded=-1;
 bool roundReady;
 readonly RoundBook session=new RoundBook();
 void ResetRound(){
  expanded=-1;roundReady=false;
  for(int i=0;i<4;i++)session.Clear(i);
 }
 void SendLanding(Catch fish){
  if(fish==null){Net("WAIT");return;}
  if(practice){session.Record(0,fish.Id,fish.Grams,fish.Form);MatchPeer(0,fish.Id);}
  if(room!=null&&!room.Host&&!modernRoom&&fish.Id>=12){Net("WAIT");return;}
  Net("GET|"+fish.Id+"|"+fish.Grams+(room!=null&&!practice?"|"+fish.Form:""));
 }
 void ToggleShelf(int id){
  if(!seats.Contains(id)||id==room.Me)return;
  if(expanded==id)expanded=-1;
  else if(racks[id].Count!=0){expanded=id;rackPage[id]=0;}
  else return;
  SocialTick(null,null);
 }
 static string CompactNumber(long n){
  if(n>=100000000)return (n/100000000.0).ToString("0.##")+"亿";
  if(n>=10000)return (n/10000.0).ToString("0.##")+"万";
  return n.ToString();
 }
 void DrawSummary(Graphics g,int id,int x){
  bool shown=expanded==id,has=racks[id].Count>0;
  long count=session.Count[id],grams=session.Weight[id];
  string kg=grams<100000? (grams/1000.0).ToString("0.###"):grams<10000000?(grams/1000.0).ToString("0.#"):CompactNumber(grams/1000);
  string line1=CompactNumber(count)+" 尾   "+kg+" kg";
  string line2=(!practice&&!roundReady&&totals[id]!=grams?"同屏估值 ":"估值 ")+CompactNumber(session.Value[id])+" 金";
  Art.R(g,shown?Teal:Ink,x,0,120,SummaryHeight-2,9);
  Art.T(g,line1,x+1,0,has?102:118,17,line1.Length>15?9:11,Paper,true,1);
  Art.T(g,line2,x+1,16,has?102:118,17,line2.Length>13?9:10,Gold,true,1);
  if(has){
   int sign=shown?-1:1;
   Art.Line(g,Mint,1.8f,x+102,16-sign,x+107,16+sign*3);
   Art.Line(g,Mint,1.8f,x+107,16+sign*3,x+112,16-sign);
  }
 }
}
}
