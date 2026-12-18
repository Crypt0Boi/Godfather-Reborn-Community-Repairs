using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Principal;

internal sealed class Game {
 internal const string Xbox="953BFA60891DF30087ED69EDDFBB2AD0F61382E21637089D12D58AAF02FF0252";
 internal const string Original="9378FF1FB44A3B6CE7D84BDB882FD9688A67C4B80F01C0784CD5CEA3D5CDAE56";
 const string Local="3B82E449569E2C1FFE13053F30C36F5BEA44716A9126DA3B9A9256DCBCDAAA6D";
 internal readonly string Root,Port,State;
 internal readonly string[] Paths;
 internal string Backup(int i){return Paths[i]+".gfr4-original";}
 internal static void Need(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);}
 internal static string Hash(string path){
   using(var h=SHA256.Create())using(var f=File.OpenRead(path))return BitConverter.ToString(h.ComputeHash(f)).Replace("-","");
 }
 internal static string FindRoot(string path){
   var d=new DirectoryInfo(Path.GetFullPath(path.Trim().Trim('"')));
   for(int i=0;d!=null && i<3;i++,d=d.Parent){
    string p=Path.Combine(d.FullName,"godfather-recomp");
    if(File.Exists(Path.Combine(p,@"build-install\GodfatherRecomp.exe")) && File.Exists(Path.Combine(p,@"assets\gf_kbm_glyphs.bin")))return d.FullName;
   }
   throw new InvalidOperationException("Choose the Reborn folder containing Play The Godfather.cmd, godfather-recomp or build-install. Both the standard executable and controller atlas must be present.");
 }
 internal Game(string root){
  Root=FindRoot(root); Port=Path.Combine(Root,"godfather-recomp");
  Paths=new[]{Path.Combine(Port,@"build-install\GodfatherRecomp.exe"),Path.Combine(Port,@"assets\gf_kbm_glyphs.bin")};
  State=Path.Combine(Port,"CommunityRepairs-v4.sha256");
 }
 static void Plain(string path){
  if(Directory.Exists(path)||File.Exists(path))Need((File.GetAttributes(path)&FileAttributes.ReparsePoint)==0,"Linked update target blocked. Select the physical Reborn installation directory.");
 }
 internal void Safety(){
  Plain(Root);Plain(Port);Plain(State);
  for(int i=0;i<2;i++){Plain(Path.GetDirectoryName(Paths[i]));Plain(Paths[i]);Plain(Backup(i));}
  Need(!Process.GetProcessesByName("GodfatherRecomp").Any()&&!Process.GetProcessesByName("GodfatherRecomp-compat").Any(),"Close the game, then try again.");
 }
 internal string[] Record(){
  var a=File.ReadAllLines(State);
  Need(a.Length==4 && a.All(x=>System.Text.RegularExpressions.Regex.IsMatch(x,"^[0-9A-F]{64}$")) && a[1]==Original && a[3]==Xbox,"Damaged recovery record. Keep your .gfr4-original files.");
  return a;
 }
 internal string Status(){
  if(File.Exists(State)){
   var a=Record();bool full=true;
   for(int i=0;i<2;i++){
    string h=Hash(Paths[i]);
    if(h==a[i]){full=false;continue;}
    Need(h==a[i+2],"Files changed since installation. Restore the matching build before removing the patch.");
    Need(File.Exists(Backup(i)) && Hash(Backup(i))==a[i],"A required backup is missing or changed. No files will be overwritten.");
   }
   return full?"installed":"recover";
  }
  Need(!File.Exists(Backup(0))&&!File.Exists(Backup(1)),"An older backup exists without its recovery record. Keep it safe before continuing.");
  var glyph=Hash(Paths[1]);
  if(glyph==Xbox && Hash(Paths[0])==Local)return "local";
  Need(glyph==Original,"A different prompt mod is installed. Restore the original controller atlas before patching.");
  Need(File.Exists(Path.Combine(Root,@".installer\venv\Scripts\python.exe")) && File.Exists(Path.Combine(Port,@"build-install\build.ninja")),"Finish the standard Reborn Setup first. Its private Python installation and build cache are required.");
  return "ready";
 }
 internal bool Writable(){
  foreach(var d in new[]{Port,Path.GetDirectoryName(Paths[0]),Path.GetDirectoryName(Paths[1])}){
   try{using(var t=new FileStream(Path.Combine(d,".gf-"+Guid.NewGuid().ToString("N")),FileMode.CreateNew,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose)){}}
   catch(UnauthorizedAccessException){return false;}
  }return true;
 }
 static void CopyChecked(string src,string dst,string expected){
  using(var r=File.OpenRead(src))using(var w=new FileStream(dst,FileMode.CreateNew,FileAccess.Write,FileShare.None)){r.CopyTo(w);w.Flush(true);}
  Need(Hash(dst)==expected,"Staged file did not pass verification.");
 }
 internal void Commit(string temp,string[] hashes,bool restore){
  Safety();
  var status=Status();
  Need(restore?(status=="installed"||status=="recover"):status=="ready","Installation state changed. Select the game folder again.");
  var a=restore?Record():hashes;
  Need(a.Length==4 && a.All(x=>System.Text.RegularExpressions.Regex.IsMatch(x,"^[0-9A-F]{64}$")) && a[1]==Original && a[3]==Xbox,"Unsupported prompt data.");
  string tag="."+Guid.NewGuid().ToString("N");
  var staged=Paths.Select(p=>p+tag+".new").ToArray();
  var old=Paths.Select(p=>p+tag+".previous").ToArray();
  var jobs=new List<int>();var done=new Stack<int>();
  bool marked=false;
  try{
   for(int i=0;i<2;i++){
    var h=Hash(Paths[i]);
    if(restore && h==a[i])continue;
    Need(h==a[i+(restore?2:0)],"Target changed while setup was open.");
    string src=restore?Backup(i):Path.Combine(temp,Path.GetFileName(Paths[i]));
    Plain(src);CopyChecked(src,staged[i],a[i+(restore?0:2)]);
    jobs.Add(i);
   }
   if(!restore){
    using(var writer=new StreamWriter(new FileStream(State,FileMode.CreateNew,FileAccess.Write,FileShare.None))){
     marked=true;foreach(string x in a)writer.WriteLine(x);
    }
   }
   foreach(int i in jobs){
    var previous=restore?old[i]:Backup(i);
    Need(!File.Exists(previous)&&Hash(Paths[i])==a[i+(restore?2:0)],"Target changed during installation.");
    File.Replace(staged[i],Paths[i],previous);done.Push(i);
    Need(Hash(Paths[i])==a[i+(restore?0:2)]&&Hash(previous)==a[i+(restore?2:0)],"Replacement did not pass verification.");
   }
  }catch{
   while(done.Count>0){int i=done.Pop();File.Replace(restore?old[i]:Backup(i),Paths[i],null);}
   if(marked)File.Delete(State);
   throw;
  }finally{
   foreach(var p in staged)try{File.Delete(p);}catch(IOException){}
  }
  if(restore){
   for(int i=0;i<2;i++){
    Need(Hash(Paths[i])==a[i],"Original verification failed.");
    if(File.Exists(Backup(i))){Need(Hash(Backup(i))==a[i],"Unexpected backup preserved.");File.Delete(Backup(i));}
    if(File.Exists(old[i]))File.Delete(old[i]);
   }
   File.Delete(State);
  }
 }
 internal static string Text(string n){using(var r=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(n)))return r.ReadToEnd();}
 internal static void Clean(string t){
  if(t!=null && Directory.Exists(t) && Path.GetFileName(t).StartsWith("GFR4-") &&
   String.Equals(Path.GetDirectoryName(t).TrimEnd('\\'),Path.GetTempPath().TrimEnd('\\'),StringComparison.OrdinalIgnoreCase)){
    try{Directory.Delete(t,true);}catch(IOException){}catch(UnauthorizedAccessException){}
  }
 }
 internal static bool Admin(){return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);}
 internal static string Encode(string s){return Convert.ToBase64String(Encoding.UTF8.GetBytes(s));}
 internal static string Decode(string s){return Encoding.UTF8.GetString(Convert.FromBase64String(s));}
 internal static string Quote(string p){return "\""+p+"\"";}
 internal void Execute(bool restore,Action<string> log){
  Safety();string temp=null;
  Need(restore?File.Exists(State):Status()=="ready","This installation does not require that operation.");
  string[] a=restore?Record():new[]{Hash(Paths[0]),Hash(Paths[1]),"",Xbox};
  try{
   if(!restore){
    Need(!Admin(),"Open this installer as a normal user. It will request permission if needed to replace files.");
    temp=Path.Combine(Path.GetTempPath(),"GFR4-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
    string pyz=Path.Combine(temp,"patch.pyz");
    using(var src=Assembly.GetExecutingAssembly().GetManifestResourceStream("payload"))
    using(var dst=new FileStream(pyz,FileMode.CreateNew,FileAccess.Write))src.CopyTo(dst);
    var start=new ProcessStartInfo(Path.Combine(Root,@".installer\venv\Scripts\python.exe"),"-I -B "+Quote(pyz)+" "+Quote(Root)){
      WorkingDirectory=temp,CreateNoWindow=true,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8};
    using(var p=Process.Start(start)){
     var errors=p.StandardError.ReadToEndAsync();
     string line,last="";while((line=p.StandardOutput.ReadLine())!=null){last=line;log(line);}
     p.WaitForExit();Need(p.ExitCode==0,"Rebuild failed. "+last+"\n"+errors.Result);
    }
    a[2]=Hash(Path.Combine(temp,"GodfatherRecomp.exe"));
    Need(Hash(Path.Combine(temp,"gf_kbm_glyphs.bin"))==Xbox,"The generated atlas did not match v4.");
   }
   log(restore?"Restoring verified originals...":"Backing up and replacing the two game files...");
   if(Writable())Commit(temp,a,restore);
   else{
    string msg=String.Join("\n",new[]{Root,temp??"",String.Join(",",a),restore?"restore":"apply"});
    var info=new ProcessStartInfo(Assembly.GetExecutingAssembly().Location,"--finish "+Encode(msg)){UseShellExecute=true,Verb="runas"};
    using(var p=Process.Start(info)){p.WaitForExit();Need(p.ExitCode==0,"The protected folder update did not complete.");}
   }
   Need(Hash(Paths[0])==a[restore?0:2]&&Hash(Paths[1])==a[restore?1:3],"Final verification failed.");
  }finally{Clean(temp);}
 }
}