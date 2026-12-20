using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
namespace Tide {
static class Alias {
 public static string Default(){return "钓友"+Guid.NewGuid().ToString("N").Substring(0,4).ToUpperInvariant();}
 public static bool Valid(string value){
  if(string.IsNullOrEmpty(value)||value.Length>8||!value.Any(char.IsLetterOrDigit))return false;
  return value.All(ch=>char.IsLetterOrDigit(ch)||ch=='_'||ch=='-'||ch=='·');
 }
}
partial class App {
 bool editingNick;
 readonly string[] labels=new string[4];
 string DisplayName(int i){
  string n=room!=null&&room.Me==i?p.Nickname:labels[i];
  return Alias.Valid(n)?n:"钓友";
 }
 string Nick(int i){return (i==0?"房主":i+"号位")+" · "+DisplayName(i);}
 string RodLabel(int i){return (i==0?"主 ":"#"+i+" ")+DisplayName(i)+(biting.Contains(i)?" !":"");}
 void ReceiveNames(string[] v){
  if(v.Length!=5)return;
  for(int i=0;i<4;i++)labels[i]=Alias.Valid(v[i+1])?v[i+1]:null;
  UpdateNames();if(open&&(tab==7||tab==11))DrawMenu();
 }
 bool Rename(string name){
  if(!Alias.Valid(name))return false;
  string previous=p.Nickname;p.Nickname=name;Save();
  if(saveError){p.Nickname=previous;return false;}
  if(room!=null){room.SetName(name);ShareProfile();}
  return true;
 }
 void EditName(){EditIdentity(false);}
 void AddBuddy(){EditIdentity(true);}
 string AddCard(string id){
  string[] pair=id.Trim().Replace('＃','#').Split('#');
  if(pair.Length!=2||!Alias.Valid(pair[0].Trim())||!SocialData.Id(pair[1].Trim().ToUpperInvariant()))return "请输入昵称和 # 后的十位识别码。";
  string tag=pair[1].Trim().ToUpperInvariant();
  if(tag==p.Tag)return "这是你自己的名片。";
  if(p.Buddies.Any(x=>x.Tag==tag))return "这位钓友已经在列表里了。";
  int seat=SeatOf(tag);
  Buddy contact=seat<0?new Buddy{Name=pair[0].Trim(),Tag=tag}:contacts[seat];
  p.Buddies.Add(contact);Save();
  if(saveError){p.Buddies.Remove(contact);return "未能写入存档，请重试。";}
  return "";
 }
 void EditIdentity(bool adding,bool atlas=false){
  if(edit!=null)return;
  confirm="";typingJoin=false;editingNick=true;
  Rectangle a=Work;
  edit=new Form{Text=atlas?"查找图鉴":adding?"添加钓友":"修改昵称",FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,
   ShowInTaskbar=false,TopMost=true,BackColor=Art.C(Ink),AutoScaleMode=AutoScaleMode.None,
   Size=new Size(404,128),Location=new Point(Clamp(menu.Left+93,a.Left,a.Right-404),Clamp(menu.Top+68,a.Top,a.Bottom-128))};
  var title=new Label{Text=atlas?"跨水域查找图鉴":adding?"添加钓友    ·    输入或粘贴名片":"我的昵称",Left=15,Top=10,Width=355,Height=26,ForeColor=Art.C(Gold),Font=new Font("Microsoft YaHei UI",11,FontStyle.Bold)};
  var hint=new Label{Text=atlas?"输入鱼名、水域或编号，留空返回本地。":adding?"示例    海风#A7K23568BH     ·     Esc 取消":"1～8 个字，支持中文、字母、数字及 _ - ·    Esc 取消",Left=14,Top=90,Width=382,Height=29,ForeColor=Art.C(Paper),Font=new Font("Microsoft YaHei UI",9)};
  input=new TextBox{Left=16,Top=46,Width=226,Font=new Font("Microsoft YaHei UI",12),Text=atlas?atlasSearch:adding?"":p.Nickname,MaxLength=64};
  var ok=new Button{Text=atlas?"查找":adding?"添加":"保存",BackColor=Art.C(Gold),FlatStyle=FlatStyle.Flat,Location=new Point(250,43),Size=new Size(66,34)};
  var cancel=new Button{Text="取消",BackColor=Art.C(Paper),FlatStyle=FlatStyle.Flat,Location=new Point(322,43),Size=new Size(66,34)};
  edit.Controls.AddRange(new Control[]{title,hint,input,ok,cancel});
  edit.AcceptButton=ok;edit.CancelButton=cancel;
  cancel.Click+=delegate{EndEdit(false);};
  ok.Click+=delegate{
   if(!editingNick||input==null)return;
   string v=input.Text.Trim();
   if(atlas){
    if(v!=""&&!Enumerable.Range(0,Sea.Fish.Length).Any(id=>NameMatch(id,v))){hint.Text="没有匹配项，试试「鲤」「海湾」或编号 102。";hint.ForeColor=Art.C(Gold);input.Focus();return;}
    EndEdit(false);Go(1);atlasSearch=v;if(v!=""){layer60=-1;selected=-1;}if(open)DrawMenu();return;
   }
   if(adding){string reason=AddCard(v);if(reason!=""){hint.Text=reason;hint.ForeColor=Art.C(Gold);input.Focus();return;}EndEdit(false);friendPage=0;Note("已加入我的钓友，同房后更新钓鱼纪录。");if(open)DrawMenu();return;}
   if(!Alias.Valid(v)){hint.Text="请输入 1～8 个字，至少包含一个汉字、字母或数字。";hint.ForeColor=Art.C(Gold);input.Focus();return;}
   if(!Rename(v)){hint.Text="未能写入存档，原昵称已保留。";return;}
   EndEdit(false);Note("已保存昵称 · "+p.Nickname);if(open)DrawMenu();
  };
  edit.Deactivate+=delegate{if(editingNick)EndEdit(false);};
  edit.FormClosed+=delegate(object sender,FormClosedEventArgs e){if(sender==edit){edit=null;input=null;editingNick=false;}};
  edit.Show();if(input!=null){input.Focus();input.SelectAll();}
 }
}
}