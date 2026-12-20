using System;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
namespace Tide {
partial class App {
 Catch offering,answer;int dest=-1;bool swap,incoming,agreed;
 string deal,otherTag;int pickIndex;
 bool SendOfferFrame(string msg){
  if(practice){LocalNet(msg);return true;}
  return room!=null&&room.Me>=0&&room.TrySend(msg);
 }
 void ClearDeal(){offering=answer=null;deal=null;otherTag=null;swap=incoming=agreed=false;dest=-1;pickIndex=0;}
 void CancelDeal(){if(deal!=null)Net("PASS|"+otherTag+"|"+deal);ClearDeal();Go(2);}
 void OpenOfferList(){
  if(deal!=null||offering!=null){Go(12);return;}
  dest=Others().FirstOrDefault(i=>contacts[i]!=null);if(!Others().Contains(dest)||contacts[dest]==null){Note("请等一位新版钓友加入房间。");return;}
  pickIndex=0;Go(14);}
 void Offer(Catch c,int seat){
  if(deal!=null){Go(12);return;}
  if(c.Odd){Note("奇物只供自己收藏，不能赠送。");return;}
  if(!p.Bag.Contains(c)||contacts[seat]==null||c.Value<=0){Note("已收取的纪念鱼无法再次赠送。");return;}
  ClearDeal();dest=seat;otherTag=contacts[seat].Tag;offering=c;Go(12);}
 void OfferPage(Graphics g){
  if(room==null||dest<0||contacts[dest]==null){Head(g,"对方已离开","回到鱼篓重试");return;}
  var fish=SortedFish().Where(f=>!f.Odd&&f.Value>0).ToList();
  Head(g,incoming?"选一尾鱼回赠":"选择礼物","也可以从鱼篓拖到对方的鱼竿旁");
  int n=0;foreach(int k in Others().Where(i=>contacts[i]!=null)){int a=k;if(!incoming||a==dest)Button(g,DisplayName(k),20+183*n++,152,179,34,delegate{dest=a;},a==dest?Teal:Fog,a==dest?Paper:Ink);}
  if(fish.Count==0){Art.T(g,"暂时没有可赠送的鱼",25,205,540,100,15,Muted,true,1);}
  pickIndex=Clamp(pickIndex,0,Math.Max(0,(fish.Count-1)/4));for(int j=0;j<4&&j+pickIndex*4<fish.Count;j++){
   Catch c=fish[pickIndex*4+j];int x=18+139*j;Button(g,"",x,197,135,160,delegate{
    if(incoming){offering=c;Go(12);}else Offer(c,dest);},Light);
   Art.Fit(g,Art.ImageOf(c),x+7,208,120,76);Art.T(g,c.Title,x+2,290,131,27,14,Ink,true,1);
   Art.T(g,c.Weight+(c.Locked?" · 已保护":""),x+2,319,131,25,11,Muted,true,1);}
  Pages(g,pickIndex,fish.Count,4,delegate{pickIndex--;},delegate{pickIndex++;});
  Button(g,"返回",425,370,140,36,delegate{Go(incoming?12:2);});}
 void GiftPage(Graphics g){
  if(dest<0||room==null||contacts[dest]==null||contacts[dest].Tag!=otherTag){Head(g,"会话已结束","回到同钓查看消息。");return;}
  Head(g,(incoming?"收到":"发起")+(swap?"交换":"赠鱼"),DisplayName(dest)+"  #"+otherTag);
  for(int i=0;i<2;i++){int x=19+i*280;Catch f=i==0?offering:answer;
   Card(g,x,156,271,162,i==0?Peach:Mint);
   Art.T(g,i==0?"我送出":DisplayName(dest)+" 送出",x+8,161,255,22,13,Ink,true,1);
   if(f==null)Art.T(g,swap?"等待选鱼":"无需回赠",x+10,199,251,71,16,Muted,true,1);
   else{Art.Fit(g,Art.ImageOf(f),x+53,183,165,84);Art.T(g,f.Title+"  ·  "+f.Weight,x+8,265,255,23,14,Ink,true,1);
   Art.T(g,i==0&&f.Locked?"已保护 · 确认后将送出":"仅作纪念，不可出售或转赠",x+8,288,255,22,12,i==0&&f.Locked?Red:Muted,false,1);}}
  Art.T(g,"双方确认后原鱼移出鱼篓。保留亲钓图鉴，纪念鱼可摆桌面。",22,324,545,32,12,Muted,true,1);
  Button(g,deal==null?"返回":"取消邀请",20,370,121,36,CancelDeal);
  if(deal==null)Button(g,swap?"模式 · 交换":"模式 · 赠送",149,370,150,36,delegate{swap=!swap;confirm="";},Mint,Teal);
  else if(incoming&&swap&&!agreed)Button(g,"选择回赠",149,370,150,36,delegate{Go(14);});
  bool can=deal==null||incoming&&!agreed&&(!swap||offering!=null)||!incoming&&agreed;
  Button(g,!can?"等待对方":deal==null?"发送邀请":incoming?"同意接收":"确认交付",310,370,256,36,delegate{
   if(!can)return;
   if(offering!=null&&!p.Bag.Contains(offering)){CancelDeal();Note("鱼已售出，请重新选择。");return;}
   if(offering!=null&&offering.Locked&&!Check("locked","包含已保护的鱼，再点一次确认。"))return;
   if(deal==null){
    deal=SocialData.NewId();
    if(!SendOfferFrame("OFFER|"+otherTag+"|"+deal+"|"+SocialData.Line(offering)+"|"+(swap?1:0))){deal=null;Note("邀请未发出，请检查房间后重试。");return;}
    if(practice){agreed=true;if(swap)answer=new Catch{Id=7,Grams=728,Form=2};Note("练习钓友已同意，请确认交付。");}
    else Note("已发送。可在鱼篓的赠送 / 交换里查看。");}
   else if(incoming){if(!SendOfferFrame("TAKE|"+otherTag+"|"+deal+"|"+(swap?SocialData.Line(offering):"-"))){Note("未能发送确认，请稍后重试。");return;}agreed=true;Note("已同意，等待发起人确认交付。");}
   else FinishDeal(true);
  },can?Teal:Fog,can?Paper:Muted);}
 void FinishDeal(bool send){
  if(offering!=null&&!p.Bag.Contains(offering)||p.Received.Contains(deal)){CancelDeal();Note("鱼已不在篓中或交易已完成。");return;}
  int index=offering==null?-1:p.Bag.IndexOf(offering);if(index>=0)p.Bag.RemoveAt(index);
  if(answer!=null){answer.Locked=true;answer.Value=0;answer.From=DisplayName(dest)+" 赠";p.Bag.Add(answer);}
  p.Received.Add(deal);Save();if(saveError){
   p.Received.Remove(deal);if(answer!=null)p.Bag.Remove(answer);if(index>=0)p.Bag.Insert(index,offering);CancelDeal();Note("存档失败，未保存交付。");return;}
  if(send&&!SendOfferFrame("DONE|"+otherTag+"|"+deal)){
   p.Received.Remove(deal);if(answer!=null)p.Bag.Remove(answer);if(index>=0)p.Bag.Insert(index,offering);
   Save();CancelDeal();Note("连接不可用，已撤回交付。");return;
  }
  string s=answer==null?"已送出 "+offering.Title:"赠给我 "+answer.Title+" "+answer.Weight;
  int peer=dest;ClearDeal();ShareRack();if(open){Go(2);Note(answer==null&&send?s:DisplayName(peer)+" · "+s);}if(send&&s.StartsWith("已送出"))Post(room.Me,s+" → "+DisplayName(peer));else Post(peer,s);SyncDisplays();
 }
 void DealMessage(int i,string[] a){
  if(a[2]=="OFFER"){
   if(p.Received.Contains(a[4])||deal!=null||offering!=null||muted.Contains(i)){Net("PASS|"+contacts[i].Tag+"|"+a[4]);return;}
   ClearDeal();dest=i;otherTag=contacts[i].Tag;deal=a[4];incoming=true;answer=SocialData.Parse(a[5]);swap=a[6]=="1";
   Post(i,(swap?"想和你交换 ":"想送你 ")+answer.Title+"，请在鱼篓查看。");if(open)Note("有新邀请，点鱼篓的「赠送 / 交换」查看。");return;}
  if(i!=dest||deal!=a[4]||otherTag!=contacts[i].Tag)return;
  if(a[2]=="PASS"){ClearDeal();Post(i,"已取消本次邀请。");if(open)Note("本次邀请已取消。");}
  else if(a[2]=="TAKE"&&!incoming&&!agreed&&swap==(a[5]!="-")){agreed=true;if(swap)answer=SocialData.Parse(a[5]);Post(i,"已同意，请在鱼篓中确认交付。");if(open)Note("对方已同意，请确认交付。");}
  else if(a[2]=="DONE"&&incoming&&agreed)FinishDeal(false);
 }
}
}
