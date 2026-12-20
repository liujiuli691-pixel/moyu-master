using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Net;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
namespace Tide {
sealed class Release {
 internal const string Product="MoyuDesktop.win-x64.1";
 internal const string Index="stable.txt";
 internal const int Limit=128*1024*1024;
 internal Version Version;
 internal string Hash,Description;
 internal int Size;internal byte[] Manifest;
 internal class Patch {internal string Id;internal int Size;}
 internal readonly Dictionary<string,Patch> Patches=new Dictionary<string,Patch>();
 internal static Version VersionOf(string file){
  var v=FileVersionInfo.GetVersionInfo(file);
  return new Version(v.FileMajorPart,v.FileMinorPart,v.FileBuildPart,v.FilePrivatePart);
 }
 internal static string Digest(byte[] data){
  using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(data)).Replace("-","");
 }
 static bool Hex(string text){return text.Length==64&&text.All(c=>c>='A'&&c<='F'||c>='0'&&c<='9');}
 internal static void Require(bool condition){if(!condition)throw new InvalidDataException("Invalid release package");}
 internal static Release Read(byte[] index,string pub){
  Require(index.Length<16384);
  string[] envelope=Encoding.ASCII.GetString(index).Trim().Split('.');
  Require(envelope.Length==2);
  byte[] data=Convert.FromBase64String(envelope[0]),signature=Convert.FromBase64String(envelope[1]);
  using(var rsa=new RSACryptoServiceProvider(new CspParameters(24){Flags=CspProviderFlags.CreateEphemeralKey})){
   rsa.PersistKeyInCsp=false;rsa.FromXmlString(pub);
   Require(rsa.VerifyData(data,"SHA256",signature));
  }
  string[] row=Encoding.UTF8.GetString(data).Split('\n');
  Require(row.Length>=5&&row.Length<=21&&row[0]==Product);
  var a=new Release{Version=new Version(row[1]),Size=int.Parse(row[2]),Hash=row[3],Description=row[4],Manifest=index};
  Require(a.Version.Revision>=0&&a.Size>0&&a.Size<=Limit&&Hex(a.Hash)&&a.Description.Length<=100);
  for(int i=5;i<row.Length;i++){
   var f=row[i].Split('|');Require(f.Length==3&&Hex(f[0])&&Hex(f[1]));
   int n=int.Parse(f[2]);Require(n>=12&&n<a.Size);
   a.Patches.Add(f[0],new Patch{Id=f[1],Size=n});
  }
  return a;
 }
 // Reuse one unchanged block (usually the embedded art) from a verified old file.
 internal byte[] Merge(byte[] prior,byte[] patch){
  Require(patch.Length>=12);
  int at=BitConverter.ToInt32(patch,0),len=BitConverter.ToInt32(patch,4),head=BitConverter.ToInt32(patch,8);
  Require(at>=0&&head>=0&&len>0&&len<=prior.Length&&at<=prior.Length-len&&head<=patch.Length-12&&patch.Length-12+len==Size);
  var body=new byte[Size];Buffer.BlockCopy(patch,12,body,0,head);
  Buffer.BlockCopy(prior,at,body,head,len);
  Buffer.BlockCopy(patch,12+head,body,head+len,patch.Length-12-head);
  Require(Digest(body)==Hash);return body;
 }
 internal void VerifyFile(string path){
  Require(new FileInfo(path).Length==Size&&Digest(File.ReadAllBytes(path))==Hash&&VersionOf(path)==Version);
 }
}
sealed class UpdateFeed {
 internal const string LatestPage="https://github.com/liujiuli691-pixel/moyu-master/releases/latest";
 internal const string DefaultSource=LatestPage+"/download/";
 readonly Uri origin; readonly string local;
 internal bool Offline {get{return origin==null;}}
 internal UpdateFeed(string root){
  string config=Path.Combine(root,"更新源.txt");
  string value=File.Exists(config)?File.ReadAllText(config).Trim():DefaultSource;
  if(value==""){local=Path.Combine(root,"site","updates");return;}
  origin=new Uri(value.TrimEnd('/')+"/",UriKind.Absolute);
  Release.Require(origin.Scheme==Uri.UriSchemeHttps&&origin.UserInfo==""&&origin.Query==""&&origin.Fragment=="");
 }
 internal static bool AllowedRedirect(Uri uri){
  return uri.IsAbsoluteUri&&uri.Scheme==Uri.UriSchemeHttps&&uri.IsDefaultPort&&uri.UserInfo==""&&uri.Fragment==""&&
   (uri.Host=="github.com"||uri.Host=="release-assets.githubusercontent.com"||uri.Host=="objects.githubusercontent.com");
 }
 byte[] Fetch(string name,int limit,Action<int> progress){
  if(Offline){
   string path=Path.Combine(local,name);
   Release.Require(new FileInfo(path).Length<=limit);return File.ReadAllBytes(path);
  }
  // A client built with the Framework compiler may otherwise negotiate legacy TLS.
  System.Net.ServicePointManager.SecurityProtocol=(System.Net.SecurityProtocolType)3072;
  var next=new Uri(origin,name);
  for(int hop=0;hop<=4;hop++){
  var req=(HttpWebRequest)WebRequest.Create(next);
  req.UserAgent="MoyuMaster-Windows";
  req.AllowAutoRedirect=false;req.Timeout=10000;req.ReadWriteTimeout=15000;
  req.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
  using(var response=(HttpWebResponse)req.GetResponse())
  {
  int code=(int)response.StatusCode;
  if(code==301||code==302||code==303||code==307||code==308){
   string location=response.Headers["Location"];
   Release.Require(origin.AbsoluteUri==DefaultSource&&!string.IsNullOrWhiteSpace(location));
   next=new Uri(next,location);Release.Require(AllowedRedirect(next));continue;
  }
  using(var stream=response.GetResponseStream())using(var output=new MemoryStream()){
   Release.Require(response.StatusCode==HttpStatusCode.OK&&response.ContentLength<=limit);
   byte[] buf=new byte[65536];int n;var time=Stopwatch.StartNew();int shown=-1;
   while((n=stream.Read(buf,0,buf.Length))!=0){
    Release.Require(output.Length+n<=limit&&time.Elapsed.TotalMinutes<6);
    output.Write(buf,0,n);int pct=(int)(100*output.Length/limit);
    if(progress!=null&&pct!=shown){shown=pct;progress(pct);}
   }
   return output.ToArray();
  }
 }
  }
  throw new InvalidDataException("Too many redirects");
 }
 internal Release Latest(){
  if(Offline&&!File.Exists(Path.Combine(local,Release.Index)))return null;
  return Release.Read(Fetch(Release.Index,16384,null),ReleaseTrust.PublicKey);
 }
 internal byte[] Download(Release entry,string exe,Action<int> progress,out bool usedPatch){
  usedPatch=false;
  if(entry.Patches.Count>0){
   byte[] previous=File.ReadAllBytes(exe);Release.Patch delta;
   if(entry.Patches.TryGetValue(Release.Digest(previous),out delta)){
    try{
     byte[] diff=Fetch(delta.Id+".delta",delta.Size,progress);
     Release.Require(diff.Length==delta.Size&&Release.Digest(diff)==delta.Id);
     byte[] body=entry.Merge(previous,diff);usedPatch=true;return body;
    }catch(IOException){}catch(WebException){}catch(InvalidDataException){}
   }
  }
  byte[] full=Fetch(entry.Hash+".bin",entry.Size,progress);
  Release.Require(full.Length==entry.Size&&Release.Digest(full)==entry.Hash);return full;
 }
}
}
