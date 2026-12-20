using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Tide {
public partial class Player {
 // Small, bounded comparison for journal actions. Inventory is never serialized for a page turn.
 static readonly FieldInfo[] prefs=typeof(Player).GetFields(BindingFlags.Instance|BindingFlags.Public)
  .Where(f=>f.FieldType.IsPrimitive||f.FieldType==typeof(string)).ToArray();
 static readonly FieldInfo[] arrays=typeof(Player).GetFields(BindingFlags.Instance|BindingFlags.Public)
  .Where(f=>f.FieldType==typeof(int[])).ToArray();
 internal Player SettingsCopy(){
  Player q=(Player)MemberwiseClone();
  foreach(var field in arrays)field.SetValue(q,((int[])field.GetValue(this)).Clone());
  return q;
 }
 internal bool SameSettings(Player other){
  foreach(var field in prefs)if(!object.Equals(field.GetValue(this),field.GetValue(other)))return false;
  foreach(var field in arrays)if(!((int[])field.GetValue(this)).SequenceEqual((int[])field.GetValue(other)))return false;
  return true;
 }
 internal Player Snapshot(){
  Player q=SettingsCopy();
  q.Bag=Bag.ConvertAll(c=>c.Copy());q.Pond=Pond.ConvertAll(c=>c.Copy());q.Items=Items.ConvertAll(a=>a.Copy());
  q.Buddies=Buddies.ConvertAll(b=>b.Copy());
  q.Received=new List<string>(Received);q.Keepsakes=Keepsakes.ConvertAll(entry=>entry.Copy());
  q.History=History.ConvertAll(d=>d.Copy());if(Day!=null)q.Day=Day.Copy();
  return q;
 }
}

partial class App {
 bool pendingWrite;
 double writeAfter;
 long startedWrite,finishedWrite;
 Task writer;
 void SaveSoon(){
  if(closed||saves==null||practice)return;
  if(!pendingWrite)writeAfter=clock.Elapsed.TotalSeconds+.6;
  pendingWrite=true;
 }
 void FinishWrite(){
  if(writer!=null){writer.Wait();writer=null;}
 }
 void RequestWrite(bool force){
  if(!pendingWrite||closed||practice||saves==null)return;
  if(!force&&(clock.Elapsed.TotalSeconds<writeAfter||(writer!=null&&!writer.IsCompleted)))return;
  FinishWrite();
  var store=saves;Player copy=p.Snapshot();
  if(room!=null&&!room.Host)copy.Area=homeArea;
  pendingWrite=false;long version=++startedWrite;
  // Only the detached snapshot reaches the worker. A later transaction waits for this one.
  writer=Task.Factory.StartNew(delegate{
   try{store.Write(copy);finishedWrite=version;saveError=false;}catch{saveError=true;}
  },System.Threading.CancellationToken.None,TaskCreationOptions.None,TaskScheduler.Default);
 }
 void FlushPending(){
  FinishWrite();if(pendingWrite||saveError)Save();
 }
 void Save(){
  if(saves==null||closed||practice)return;
  FinishWrite();pendingWrite=false;int current=p.Area;
  try{
   if(room!=null&&!room.Host)p.Area=homeArea;
   startedWrite++;saves.Write(p);finishedWrite=startedWrite;saveError=false;
  }catch{saveError=true;}finally{p.Area=current;}
 }
 void Act(Action a){
  status="";
  if(saves==null){a();if(open&&!closed)DrawMenu();return;}
  var who=p;var was=p.SettingsCopy();long writes=startedWrite;
  int fish=p.Bag.Count,items=p.Items.Count,friendsBefore=p.Buddies.Count;
  a();
  if(!closed&&p==who&&writes==startedWrite){
   if(was.Coins!=p.Coins||was.Trial!=p.Trial||was.Rewards!=p.Rewards||was.Food!=p.Food||
      fish!=p.Bag.Count||items!=p.Items.Count||friendsBefore!=p.Buddies.Count||
      !was.Gear.SequenceEqual(p.Gear)||!was.Badges.SequenceEqual(p.Badges))Save();
   else if(!p.SameSettings(was))SaveSoon();
  }
  if(open&&!closed)DrawMenu();
 }
}
}
