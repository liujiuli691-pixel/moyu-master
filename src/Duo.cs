using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
namespace Tide {
partial class App {
 // Reuse the original transparent game sprites for an isolated training sequence.
 static Bitmap DuoFrame(double sec,bool context){
 Bitmap b=new Bitmap(852,440,PixelFormat.Format32bppPArgb);
 using(Graphics g=Graphics.FromImage(b)){
 Art.Quality(g);
 if(context){
 g.Clear(Art.C(0xfffefd));Art.R(g,0xeef2f4,0,0,852,36,1);
 string[] h={"项目","一月","二月","三月","小计","","",""};
 for(int j=0;j<8;j++){
 int x=j*106;Art.Line(g,0xdce4e8,1,x,0,x,410);
 Art.T(g,h[j],x,0,106,36,13,0x536c79,true,1);}
 for(int k=0;k<=11;k++)Art.Line(g,0xe2e8e9,1,0,36+k*34,852,36+k*34);
 string[] lines={"交通","住宿","餐饮","办公","其他"};
 int[,] data={{2450,1900,2630},{3700,3250,3600},{1820,1930,2050},{820,560,640},{310,450,250}};
 for(int i=0;i<5;i++){int total=0;Art.T(g,lines[i],13,36+34*i,84,34,14,Muted);for(int j=0;j<3;j++){
 total+=data[i,j];Art.T(g,data[i,j].ToString("N0"),108+j*106,36+i*34,91,34,14,Muted,false,2);}
 Art.T(g,total.ToString("N0"),427,36+i*34,91,34,14,Ink,true,2);}
 using(Pen q=new Pen(Art.C(0x36866c),2))g.DrawRectangle(q,106,138,106,34);
 Art.R(g,0xf1f4f5,0,410,852,30,1);
 Art.T(g,"本机双人演示     /     模拟表格",15,410,360,30,12,Muted,true);
 Art.T(g,"100%",728,410,106,30,12,Muted,true,1);}
 if(!context){Art.R(g,Ink,630,36,204,32,11);Art.T(g,"同钓演示    ·    "+Math.Max(1,19-(int)sec)+" 秒后返回",630,36,204,32,13,Gold,true,1);}
 bool hooked=sec>=3&&sec<6, me=sec>12&&sec<15;
 double u=Math.Max(0,Math.Min(1,(sec-6)/1.1));
 double v=Math.Max(0,Math.Min(1,(sec-15)/.9));
 Player other=new Player{Area=1,NoCat=true},own=new Player{Area=1};
 var st=g.Save();g.TranslateTransform(482,266);
 g.ScaleTransform(.65f,.65f);
 for(int i=0;i<2;i++)Art.Rig(g,other,hooked,sec,Math.Sin(u*Math.PI),i==1);
 if(u>0&&u<1){g.TranslateTransform((float)(40+65*u),(float)(141-108*4*u*(1-u)-70*u));g.RotateTransform((float)(65-80*u));Art.Fit(g,Art.Fish[5],-44,-24,88,48);}
 g.Restore(st);
 Art.R(g,Ink,493,374,120,21,9);Art.T(g,"1号位 · 阿橘"+(hooked?"  !":""),495,374,116,21,11,Paper,true,1);
 st=g.Save();g.TranslateTransform(617,240);
 for(int i=0;i<2;i++)Art.Rig(g,own,me,sec,Math.Sin(Math.PI*v),i==1,me?2:sec>=6&&sec<=11?6:sec>15?3:0);
 if(v>0&&v<1){g.TranslateTransform((float)(40+65*v),(float)(141-98*4*v*(1-v)-70*v));g.RotateTransform((float)(65-80*v));Art.Fit(g,Art.Fish[4],-31,-16,62,32);}
 g.Restore(st);
 if(sec>=6.8&&sec<10){
 using(Bitmap tag=CatchTag("#1 阿橘",5,2380))g.DrawImageUnscaled(tag,493,213);
 }else if(sec>=10&&sec<14){
 Art.R(g,Ink,589,98,249,86,13);Art.T(g,"1号位 · 阿橘",602,103,223,23,13,Gold,true);
 Art.T(g,"你那边也咬钩啦！",602,127,223,43,14,Paper);}
 if(sec>=15.3){
 Art.R(g,Ink,538,182,302,76,15);Art.Fit(g,Art.Fish[4],544,187,91,63);Art.T(g,"河鲈   C",640,186,191,27,15,Gold,true);Art.T(g,"0.82 kg   ·   估价 63 金",640,211,192,20,12,Paper);Art.T(g,"新图鉴   +38 XP",640,230,194,22,12,0xa8dfd1,true);}
 }
 return b;}
}
}
