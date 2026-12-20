using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;

namespace Tide {
static class GameInstaller {
 const string Area=".moyu-update",Name="摸鱼大师.exe",Ready="ready.bin",Backup="previous.bak";
 internal static string Stage(string root){
  string dest=Path.Combine(root,Area);Directory.CreateDirectory(dest);
  Release.Require((File.GetAttributes(dest)&FileAttributes.ReparsePoint)==0);
  return dest;
 }
 static void Write(string file,byte[] data){
  if(File.Exists(file))Release.Require((File.GetAttributes(file)&FileAttributes.ReparsePoint)==0);
  using(var stream=new FileStream(file,FileMode.Create,FileAccess.Write,FileShare.None)){
   stream.Write(data,0,data.Length);stream.Flush(true);
  }
 }
 internal static void Prepare(Release entry,string root,byte[] content){
  string stage=Stage(root),ready=Path.Combine(stage,Ready);
  Release.Require(Path.GetFileName(Application.ExecutablePath)==Name&&entry.Version>Release.VersionOf(Application.ExecutablePath));
  Release.Require(entry.Size==content.Length&&Release.Digest(content)==entry.Hash);
  Write(ready,content);entry.VerifyFile(ready);
  Write(Path.Combine(stage,Release.Index),entry.Manifest);
  // The installer is a copy of this already running client, never an unverified binary.
  Write(Path.Combine(stage,"apply.exe"),File.ReadAllBytes(Application.ExecutablePath));
 }
 internal static void HandOff(string root,string resume){
  string stage=Stage(root);
  var proc=Process.Start(new ProcessStartInfo(Path.Combine(stage,"apply.exe"),
    "--install "+Process.GetCurrentProcess().Id+resume){WorkingDirectory=stage,UseShellExecute=false});
  if(proc==null)throw new IOException();proc.Dispose();
 }
 static Process Launch(string path,string options){
  return Process.Start(new ProcessStartInfo(path,options){WorkingDirectory=Path.GetDirectoryName(path),UseShellExecute=false});
 }
 internal static int Install(string[] args){
  string exe=Application.ExecutablePath,stage=Path.GetDirectoryName(exe);
  if(Path.GetFileName(exe)!="apply.exe"||Path.GetFileName(stage)!=Area||args.Length<2)return 4;
  string root=Directory.GetParent(stage).FullName,live=Path.Combine(root,Name),ready=Path.Combine(stage,Ready);
  string old=Path.Combine(stage,Backup);bool swapped=false,restart=false;
  try{
   Release.Require(Stage(root)==stage);
   int id=int.Parse(args[1]);
   try{using(var parent=Process.GetProcessById(id)){if(!parent.WaitForExit(25000))return 4;}}
   catch(ArgumentException){}
   restart=true;
   var entry=Release.Read(File.ReadAllBytes(Path.Combine(stage,Release.Index)),ReleaseTrust.PublicKey);
   Release.Require(Release.Digest(File.ReadAllBytes(live))==Release.Digest(File.ReadAllBytes(exe)));
   Release.Require(entry.Version>Release.VersionOf(live));
   entry.VerifyFile(ready);
   string nonce=Guid.NewGuid().ToString("N");
   int x,y;
   string resume=args.Length==4&&int.TryParse(args[2],out x)&&int.TryParse(args[3],out y)?" "+x+" "+y:"";
   using(var signal=new EventWaitHandle(false,EventResetMode.ManualReset,@"Local\MoyuReady-"+nonce)){
    for(int i=0;;i++){
     try{File.Replace(ready,live,old);swapped=true;break;}
     catch(IOException){if(i==9)throw;Thread.Sleep(150);}
    }
    using(var child=Launch(live,"--updated "+nonce+resume)){
     for(int i=0;i<200;i++){
      if(signal.WaitOne(100)&&!child.WaitForExit(350))return 0;
      if(child.HasExited)break;
     }
     if(!child.HasExited){restart=false;return 5;}
    }
   }
   throw new IOException("Updated client failed to start");
  }catch(Exception err){
   try{
    if(swapped)File.Replace(old,live,Path.Combine(stage,"failed.bin"));
    File.WriteAllText(Path.Combine(stage,"last-failure.txt"),DateTime.Now.ToString("s")+" "+err.GetType().Name);
    if(restart)using(var again=Launch(live,"--recovered")){}
   }catch{}
   return 3;
  }
 }
 internal static void ReadySignal(string id){
  Guid parsed;if(!Guid.TryParseExact(id,"N",out parsed))return;
  try{using(var handle=EventWaitHandle.OpenExisting(@"Local\MoyuReady-"+parsed.ToString("N")))handle.Set();}
  catch(WaitHandleCannotBeOpenedException){}
 }
}
}
