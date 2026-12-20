using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace Tide {
partial class App {
 readonly Layer shelf50=new Layer(false),tip50=new Layer(true),actions50=new Layer(false);
 readonly Timer hoverTimer=new Timer{Interval=310},menuGuard=new Timer{Interval=60};
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
 Catch[] fresh=new Catch[0];
 Catch hovering;int deskPage,actionRow=-1;
 const int CellW=44,CellH=38;
 Point dragStart,oldShelf;
 bool shelfDrag;
 string actionTitle;Point actionPos;
 readonly List<KeyValuePair<string,Action>> rows=new List<KeyValuePair<string,Action>>();
 int LastPage{get{return Math.Max(0,(fresh.Length-1)/10);}}
 bool VisibleCatch(Catch c){return c.Fresh&&!c.Displayed&&c.Value>0;}
 void SetupShelf(){
  shelf50.MouseMove+=delegate(object sender,MouseEventArgs e){
   if(shelfDrag){
    Point m=Cursor.Position,pos=FitShelf(new Point(oldShelf.X+m.X-dragStart.X,oldShelf.Y+m.Y-dragStart.Y));
    shelf50.SlideTo(pos);return;
   }
   var c=AtShelf(e.Location);
   shelf50.Cursor=e.Y<23&&e.X<25?Cursors.SizeAll:Cursors.Hand;
   if(c==hovering||actions50.Visible)return;
   EndTip();hovering=c;if(c!=null)hoverTimer.Start();
  };
  shelf50.MouseEnter+=delegate{if(!hidden&&!open&&LastPage>0)ObserveOutside();};
  shelf50.MouseLeave+=delegate{EndTip();if(!actions50.Visible&&!open)StopOutside();};
  shelf50.MouseCaptureChanged+=delegate{if(!shelf50.Capture)shelfDrag=false;};
  shelf50.MouseWheel+=delegate(object o,MouseEventArgs e){if(!observingMouse&&!actions50.Visible&&!shelfDrag)WheelShelf(e.Delta);};
  shelf50.MouseDown+=delegate(object sender,MouseEventArgs e){
   EndTip();DismissActions();
   if(closed||open||hidden)return;
   var c=AtShelf(e.Location);
   if(e.Button==MouseButtons.Right){OpenActions(c,Cursor.Position);return;}
   if(e.Button!=MouseButtons.Left)return;
   if(e.Y<23){
    if(e.X<25){shelfDrag=true;dragStart=Cursor.Position;oldShelf=shelf50.Actual.Location;shelf50.Capture=true;}
    else if(e.X>=157&&CanUndo50())UndoFish();
    else if(e.X>=97&&!p.DeskFolded&&LastPage>0)TurnDesk(e.X<124?-1:1);
    else if(fresh.Length>0){p.DeskFolded=!p.DeskFolded;SaveSoon();DrawShelf();}
   }else if(c!=null){hovering=c;TipAt(c);}
  };
  shelf50.MouseUp+=delegate{
   if(!shelfDrag)return;shelfDrag=false;shelf50.Capture=false;
   p.DeskLeft=shelf50.Actual.Left;p.DeskTop=shelf50.Actual.Top;SaveSoon();
  };
  hoverTimer.Tick+=delegate{hoverTimer.Stop();if(hovering!=null&&!open&&!hidden&&shelf50.Visible&&AtShelf(shelf50.PointToClient(Cursor.Position))==hovering)TipAt(hovering);};
  actions50.MouseMove+=delegate(object o,MouseEventArgs e){
   int i=e.Y<36?-1:(e.Y-36)/31;if(i!=actionRow){actionRow=i;DrawActions();}
  };
  actions50.MouseLeave+=delegate{if(actions50.Visible){actionRow=-1;DrawActions();}};
  actions50.MouseDown+=delegate(object o,MouseEventArgs e){
   if(e.Button!=MouseButtons.Left||e.Y<36){DismissActions();return;}
   int i=(e.Y-36)/31;
   if(i>=rows.Count||rows[i].Value==null)return;
   Action run=rows[i].Value;DismissActions();run();
  };
  menuGuard.Tick+=delegate{if((GetAsyncKeyState(27)&0x8000)!=0)DismissActions();};
 }
 void EndTip(){hoverTimer.Stop();tip50.Hide();hovering=null;}
 void DismissActions(){
  if(!actions50.Visible)return;
  menuGuard.Stop();actions50.Hide();rows.Clear();if(!open)StopOutside();
 }
 void HideShelf(){if(!open&&observingMouse)StopOutside();shelfDrag=false;if(shelf50.Capture)shelf50.Capture=false;EndTip();DismissActions();shelf50.Hide();}
 void ResetShelf(){
  p.DeskLeft=int.MinValue;p.DeskTop=0;p.DeskFolded=false;SaveSoon();RefreshShelf(true);
 }
 int wheel50;
 void WheelShelf(int delta){if(wheel50*delta<0)wheel50=0;wheel50+=delta;int n=wheel50/120;wheel50%=120;if(n!=0)TurnDesk(-n);}
 void TurnDesk(int d){deskPage=Clamp(deskPage+d,0,LastPage);EndTip();DrawShelf();}
 Catch AtShelf(Point pt){
  if(p.DeskFolded||pt.X<0||pt.Y<27||pt.X>=CellW*5||pt.Y>=27+2*CellH)return null;
  int i=deskPage*10+(pt.Y-27)/CellH*5+pt.X/CellW;
  return i<fresh.Length?fresh[i]:null;
 }
 void RefreshShelf(bool latest=false){
  if(open||hidden||closed){HideShelf();return;}
  EndTip();fresh=p.Bag.Where(VisibleCatch).ToArray();
  deskPage=latest?LastPage:Clamp(deskPage,0,LastPage);DrawShelf();
 }
 Point FitShelf(Point pos){
  var r=Screen.FromPoint(pos).WorkingArea;
  return new Point(Clamp(pos.X,r.Left,r.Right-220),Clamp(pos.Y,r.Top,r.Bottom-103));
 }
 Bitmap ShelfImage(){
  var b=new Bitmap(220,103);
  using(var g=Graphics.FromImage(b)){
   Art.Quality(g);
   if(fresh.Length>0){
    Art.R(g,Ink,0,0,94,23,10);
    for(int i=0;i<6;i++)Art.R(g,0x94b3bd,9+i%2*5,6+i/2*4,2,2,1);
    Art.T(g,(p.DeskFolded?"＋ ":"")+(LastPage>0&&!p.DeskFolded?(deskPage+1)+" / "+(LastPage+1):"渔获 "+fresh.Length),19,0,72,23,11,Gold,true,1);
    if(LastPage>0&&!p.DeskFolded){
     for(int k=0;k<2;k++){Art.R(g,Ink,98+28*k,0,25,23,8);Art.T(g,k==0?"‹":"›",98+28*k,-2,25,23,18,(k==0?deskPage>0:deskPage<LastPage)?Paper:Muted,true,1);}
    }
    if(!p.DeskFolded)for(int i=0;i<10&&deskPage*10+i<fresh.Length;i++){
     var c=fresh[deskPage*10+i];int x=i%5*CellW,y=27+i/5*CellH;
     Art.R(g,Paper,x,y,40,34,9);Art.Fit(g,Art.ImageOf(c),x+2,y+1,36,29);
     Art.R(g,colors[c.Rank],x+10,y+30,20,3,1);
     if(c.Locked){
      Art.R(g,Ink,x+28,y,12,13,4);
      using(var pen=new Pen(Art.C(Gold),1.2f))g.DrawEllipse(pen,x+32,y+2,4,6);
      Art.R(g,Gold,x+31,y+6,6,5,1);
     }
    }
   }
   if(CanUndo50()){Art.R(g,Teal,157,0,63,23,9);Art.T(g,"撤销出售",157,0,63,23,11,Paper,true,1);}
  }return b;
 }
 void DrawShelf(){
  if(open||hidden||closed||fresh.Length==0&&!CanUndo50()){HideShelf();return;}
  var work=Screen.PrimaryScreen.WorkingArea;
  var pos=p.DeskLeft==int.MinValue?new Point(work.Left+14,work.Top+16):new Point(p.DeskLeft,p.DeskTop);
  using(var bmp=ShelfImage())shelf50.Put(bmp,FitShelf(pos));
 }
 static Point PopupSpot(Point m,int w,int h){
  Rectangle r=Screen.FromPoint(m).WorkingArea;
  return new Point(Clamp(m.X+w+12>r.Right?m.X-w-10:m.X+12,r.Left,r.Right-w),Clamp(m.Y+h+12>r.Bottom?m.Y-h-8:m.Y+12,r.Top,r.Bottom-h));
 }
 Bitmap TipImage(Catch c){
  var b=new Bitmap(240,86);using(var g=Graphics.FromImage(b)){
   Art.Quality(g);Art.R(g,Ink,0,0,240,86,13);
   Art.R(g,Paper,8,10,60,64,10);Art.Fit(g,Art.ImageOf(c),10,12,56,60);
   Art.T(g,c.Title,76,6,121,25,14,Paper,true);
   Pill(g,Sea.Ranks[c.Rank],198,8,34,colors[c.Rank]);
   Art.T(g,c.Weight+"   ·   "+c.Value.ToString("N0")+" 金",76,31,162,23,12,Gold,true);
   Art.T(g,(c.Locked?"已保护":c.From??(c.Odd?"奇物":Sea.Areas[Sea.Fish[c.Id].Area]))+"   ·   右键管理",76,54,160,22,11,0xb2dbd2);
  }return b;
 }
 void TipAt(Catch c){if(actions50.Visible||p.DoNotDisturb)return;using(var b=TipImage(c))tip50.Put(b,PopupSpot(Cursor.Position,b.Width,b.Height));}
 void Row(string label,Action action){rows.Add(new KeyValuePair<string,Action>(label,action));}
 void OpenActions(Catch c,Point m){
  EndTip();rows.Clear();actionPos=m;actionRow=-1;
  actionTitle=c==null?"桌面渔获 · 全部页":c.Title+"   ·   "+Sea.Ranks[c.Rank]+"   "+c.Value+" 金";
  if(c!=null){
   Row(c.Locked?"已保护，解锁后可卖":"卖出这件     +"+c.Value+" 金",Player.CanSell(c)?(Action)delegate{RequestDeskSale(new[]{c});}:null);
   Row("收回鱼篓",delegate{Stow(new[]{c});});
   Row(c.Locked?"解除保护":"保护这件",delegate{c.Locked=!c.Locked;SaveSoon();RefreshShelf();});
  }
  var group=fresh.ToArray();var sale=group.Where(Player.CanSell).ToArray();
  Row("一键卖出  "+sale.Length+" 件   +"+sale.Sum(x=>(long)x.Value).ToString("N0")+" 金",sale.Length==0?null:(Action)delegate{RequestDeskSale(sale);});
  Row("全部收回鱼篓   ·   "+group.Length+" 件",group.Length==0?null:(Action)delegate{Stow(group);});
  Row("打开鱼篓   ›",delegate{OpenMenu(2);});
  DrawActions();ObserveOutside();menuGuard.Start();
 }
 void Stow(IEnumerable<Catch> group){
  foreach(var c in group)c.Fresh=false;
  SaveSoon();RefreshShelf();
 }
 void RequestDeskSale(Catch[] set){
  if(!set.Any(c=>c.Precious)){SellSet(set,true);return;}
  var regular=set.Where(c=>!c.Precious).ToArray();rows.Clear();actionRow=-1;
  actionTitle="含 "+(set.Length-regular.Length)+" 件 S 以上或特殊形态";
  if(regular.Length>0)Row("保留珍品  ·  只卖普通 "+regular.Length+" 件",delegate{SellSet(regular,true);});
  Row("确认卖出 "+set.Length+" 件   +"+set.Sum(x=>(long)x.Value)+" 金",delegate{SellSet(set,true);});
  Row("取消",delegate{});DrawActions();ObserveOutside();menuGuard.Start();
 }
 Bitmap ActionsImage(){
  var b=new Bitmap(224,42+31*rows.Count);using(var g=Graphics.FromImage(b)){
   Art.Quality(g);Art.R(g,Ink,0,0,b.Width,b.Height,14);
   Art.R(g,Paper,1,34,222,b.Height-35,12);
   Art.T(g,actionTitle,12,0,202,34,13,Gold,true);
   for(int i=0;i<rows.Count;i++){
    int y=36+31*i;bool enabled=rows[i].Value!=null;
    if(actionRow==i&&enabled)Art.R(g,Mint,6,y,212,30,8);
    Art.T(g,rows[i].Key,15,y,200,31,12,!enabled?0x9e9b90:rows[i].Key.StartsWith("确认")?Red:actionRow==i?Teal:Ink,true);
   }
  }return b;
 }
 void DrawActions(){using(var b=ActionsImage())actions50.Put(b,PopupSpot(actionPos,b.Width,b.Height));}
}
}
