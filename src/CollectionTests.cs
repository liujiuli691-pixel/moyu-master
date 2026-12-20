using System;
using System.Drawing;
using System.IO;
using System.Linq;
namespace Tide {
partial class App {
 void CheckCollection(string root){
  bool sound=true;int previous=-1;
  for(int i=0;i<80;i++){int next=Purr.Next();sound&=next>=0&&next<Purr.Count&&next!=previous;previous=next;}
  Assert(sound&&Purr.Count==6,"six recorded meows with no back-to-back repeats");
  p=new Player{Nickname="海盐",Coins=1000,Zoom=100};saves=null;Reposition();
  OpenMenu(0);
  for(int i=0;i<8;i++){
   var pt=new Point(46+i*71,436);
   Assert(hits.Count(h=>h.Box.Contains(pt))==1&&hits.All(h=>!h.Box.Contains(new Point(pt.X,88))),"one icon target, no old tab "+i);
   Press(pt);Assert(tab==destinations[i],"bottom icon opens "+tabs[i]);
  }
  Press(new Point(46,435));Shot31(root,"home34");
  Practice();DrawMenu();Press(new Point(401,438));
  Assert(p.Items.Count==8&&p.Equipped[4]==4&&p.Items[5].Protected,"sandbox gear samples and locked item");
  Shot31(root,"gear34");
  var initial=p.Items.ToArray();int balance=p.Coins;int[] sockets=p.Equipped.ToArray();
  Assert(p.ByRarity(0).SequenceEqual(new[]{4,5,1,6,3,7,2,0}),"all items by rank with newest first for ties");
  JournalWheel(-120);Assert(ipage==1,"rarity sorting covers next page");
  Press(new Point(450,386));
  Assert(p.Items.Count==3&&initial.Where((it,i)=>i==4||i==5||i==6).SequenceEqual(p.Items),"one action sells across pages and skips equipped, protected and cosmetics");
  Assert(p.Coins==balance+510&&p.Equipped[4]==0&&p.Gear[4]==3&&ipage==0,"exact payout and remap of equipped gear");
  Shot31(root,"sold34");
  Assert(p.SellIdleGear()==null&&p.Coins==balance+510,"no duplicate payout");
  Press(new Point(229,384));
  Assert(p.Items.SequenceEqual(initial)&&p.Coins==balance&&p.Equipped.SequenceEqual(sockets),"one action restores exact inventory and wallet");
  Press(new Point(447,225));Assert(!p.Items[5].Protected,"unlock correct item by sorted index");
  Press(new Point(447,225));Assert(p.Items[5].Protected,"protect correct item by sorted index");
  Press(new Point(521,226));Assert(p.Equipped[0]==5,"equip sorted item by actual index");
  Press(new Point(515,128));Assert(collectionFilter==2&&p.ByRarity(2).Length==1,"only cosmetic filter");
  Press(new Point(491,388));Assert(p.Items.Count==8&&p.Coins==balance,"skins exempt from recycling");
  Press(new Point(411,130));Assert(collectionFilter==1&&p.ByRarity(1).Length==7,"gear filter");
  Press(new Point(473,435));Press(new Point(482,389));
  Assert(edit!=null&&edit.Bottom<journalRect.Top+415,"message editor clears bottom navigation");
  EndEdit(false);LeaveRoom();CloseMenu();timer.Stop();
  Assert(p.Items.Count==0&&p.Coins==1000,"sandbox gear never merges into real inventory");
  for(int i=0;i<5;i++)p.Items.Add(new Item{Part=i,Rank=i+2,Style=i%4,Series=2});
  p.Items.Add(new Item{Part=2,Rank=6,Style=3,Series=4});
  p.Equip(2);p.Equip(5);p.Items[4].Protected=true;
  var receipt=p.SellIdleGear();
  Assert(receipt.Count==3&&p.Style(2)&&p.Skin(2)==3&&p.Equipped[7]==2,"preserve both gear and accessory sockets");
  var store=new Saves(Path.Combine(root,"gear-save"));store.Write(p);var check=store.Read();
  Assert(check.Valid()&&check.Items[1].Protected&&check.Coins==p.Coins&&check.Equipped.SequenceEqual(p.Equipped),"lock status, sell price and equipment survive save");
  Assert(p.UndoTrade(receipt)&&!p.UndoTrade(receipt)&&p.Coins==1000,"undo only once");
  p.Coins=int.MaxValue;Assert(p.SellIdleGear()==null&&p.Items.Count==6,"overflow cancels without touching inventory");
 }
}
}
