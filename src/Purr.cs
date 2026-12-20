using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
namespace Tide {
public partial class Player { public bool MuteMeow; }
static class Purr {
 // Luke100000, Kitten meows (CC0). Six different takes, see art/audio/credits.txt.
 public const int Count=6;
 static readonly byte[][] clips=new byte[Count][];
 static readonly Random voice=new Random();
 static int playing,last=-1;
 [DllImport("winmm.dll",EntryPoint="PlaySoundW")]
 static extern bool PlaySound(byte[] sound,IntPtr module,uint flags);
 public static byte[] Clip(int variant){
  if(clips[variant]!=null)return clips[variant];
  using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream("kitten"+variant+".wav")){
   if(s==null)throw new FileNotFoundException("Kitten sound missing");
   using(BinaryReader r=new BinaryReader(s))return clips[variant]=r.ReadBytes((int)s.Length);
  }
 }
 public static int Next(){
  int n=last<0?0:voice.Next(Count-1);
  if(last>=0&&n>=last)n++;
  last=n;return n;
 }
 public static void Play(){
  if(Interlocked.Exchange(ref playing,1)!=0)return;
  ThreadPool.QueueUserWorkItem(delegate{
   try{PlaySound(Clip(Next()),IntPtr.Zero,0x0006);}
   catch(IOException){}catch(DllNotFoundException){}catch(EntryPointNotFoundException){}
   finally{Interlocked.Exchange(ref playing,0);}
  });
 }
}
}
