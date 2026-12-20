using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Tide {
partial class App {
 sealed class ChatInput:TextBox {
  internal bool Composing;
  protected override void WndProc(ref Message m){
   if(m.Msg==0x010D)Composing=true; // WM_IME_STARTCOMPOSITION
   if(m.Msg==0x010E||m.Msg==0x0008)Composing=false;
   base.WndProc(ref m);
  }
  protected override bool ProcessDialogKey(Keys keyData){
   if(Composing&&(keyData&Keys.KeyCode)==Keys.Return)return false;
   return base.ProcessDialogKey(keyData);
  }
 }
 sealed class PendingLine {
  public string Text;
  public double Until;
 }
 readonly List<PendingLine> sentLines=new List<PendingLine>();
 readonly Queue<string> retryLines=new Queue<string>();
 string chatResult="";
 double resultUntil;
 string ChatLabel(){
  if(sentLines.Count!=0)return "正在发送…";
  return chatResult!=""?chatResult:retryLines.Count>0?"未确认草稿 "+retryLines.Count+" 条":"";
 }
 void ResetChat(){retryLines.Clear();sentLines.Clear();chatResult="";resultUntil=0;}
 void ChatFeedback(string label){
  chatResult=label;resultUntil=clock.Elapsed.TotalSeconds+6;
 }
 void ChatReturned(int id,string text){
  if(id!=room.Me)return;
  int i=sentLines.FindIndex(m=>m.Text==text);
  if(i<0)return;
  sentLines.RemoveAt(i);
  ChatFeedback(practice?"已发到练习港":"已发到房间");
 }
 void PollChat(double now){
  bool dirty=false;
  while(sentLines.Count>0&&sentLines[0].Until<=now){
   string text=sentLines[0].Text;sentLines.RemoveAt(0);
   bool kept=false;
   if(edit==null&&draft.Length==0&&retryLines.Count==0){draft=text;kept=true;}
   else if(edit!=null&&retryLines.Count==0&&!typingJoin&&!editingNick&&input!=null&&input.TextLength==0){
    input.Text=text;input.SelectionStart=text.Length;kept=true;
   }
   if(!kept&&retryLines.Count<32){retryLines.Enqueue(text);kept=true;}
   ChatFeedback(kept?"房间未确认 · 已留草稿":"房间未确认，草稿已满");
   if(!open&&!chatOff&&p.Mode!=3)ShowMsg(chatResult,null,4);
   dirty=true;
  }
  if(chatResult!=""&&now>=resultUntil){chatResult="";dirty=true;}
  if(dirty&&open&&tab==7)DrawMenu();
 }
 void SubmitRoomChat(Button send){
  if(edit==null||input==null||editingNick||typingJoin)return;
  ChatInput field=input as ChatInput;
  if(field!=null&&field.Composing)return;
  string text=input.Text.Trim().Replace('|','｜').Replace('\r',' ').Replace('\n',' ').Replace('\t',' ');
  string message="CHAT|"+text;
  string error=!ChatReady()?"等待钓友加入":!Room.Valid(message)?"请输入有效文字":"";
  if(error==""&&retryLines.Count+sentLines.Count>=32&&retryLines.Count<32)error="请等待房间确认";
  if(error==""&&!practice&&!room.TrySend(message))error="暂未发送，请重试";
  if(error!=""){
   send.Text="重试";input.BackColor=Art.C(Peach);
   if(open&&tab==7){Note(error);DrawMenu();}else if(!chatOff&&p.Mode!=3)ShowMsg(error,null,2.5);
   input.Focus();return;
  }
  sentLines.Add(new PendingLine{Text=text,Until=clock.Elapsed.TotalSeconds+8});
  EndEdit(false);historyPage=0;rankView=false;
  if(open&&tab==7)status="";
  // Network rooms display the sender's copy only on the host's echo.
  if(practice)LocalNet(message);
  if(open&&tab==7)DrawMenu();
 }
}
}
