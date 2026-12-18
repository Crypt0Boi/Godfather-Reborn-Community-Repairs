using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using System.Runtime.InteropServices;
[assembly: AssemblyTitle("Reborn Community Repairs")]
[assembly: AssemblyDescription("Unofficial cumulative fixes for Godfather Reborn | EU BLES00043")]
[assembly: AssemblyProduct("Reborn Community Repairs")]
[assembly: AssemblyVersion("4.0.0.0")]
[assembly: AssemblyFileVersion("4.0.0.0")]

internal class Setup : Form {
 const string TitleText="Reborn Community Repairs";
 static Color Paper=Color.FromArgb(246,243,236),Ink=Color.FromArgb(34,33,32),Wine=Color.FromArgb(115,30,36),Gold=Color.FromArgb(232,197,133);
 TextBox path,log;
 Label state;
 Button choose,go,exit;
 ProgressBar bar;
 bool busy,undo;
 Game target;
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 T Add<T>(T c,int x,int y,int w,int h) where T:Control {
  c.SetBounds(x,y,w,h);Controls.Add(c);return c;
 }
 Label Caption(string t,int x,int y,int w,int h,float size,Color color,Color bg,bool bold=false,string family="Segoe UI"){
  return Add(new Label{Text=t,Font=new Font(family,size,bold?FontStyle.Bold:FontStyle.Regular),BackColor=bg,ForeColor=color,TextAlign=ContentAlignment.MiddleLeft},x,y,w,h);
 }
 Button Btn(string t,int x,int y,int w,Color bg,Color fg,EventHandler click){
  var b=Add(new Button{Text=t,FlatStyle=FlatStyle.Flat,ForeColor=fg,BackColor=bg,Cursor=Cursors.Hand,Font=new Font("Segoe UI",10,FontStyle.Bold)},x,y,w,39);
  b.FlatAppearance.BorderSize=0;b.Click+=click;return b;
 }
 internal Setup(){
  Text=TitleText+"  |  v4.0 beta";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  Font=new Font("Segoe UI",10);ForeColor=Ink;BackColor=Paper;
  StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
  ClientSize=new Size(706,574);
  var head=Add(new Panel{BackColor=Ink},0,0,706,102);head.Controls.Add(Caption("PUBLIC BETA     /     BLES00043     /     WINDOWS  x64",30,12,540,24,9,Gold,Ink,true));
  head.Controls.Add(Caption("Community Repairs",27,34,500,54,27,Paper,Ink,true,"Georgia"));
  head.Controls.Add(Caption("v4.0",601,33,100,45,20,Gold,Ink,true,"Georgia"));
  
  Add(new Panel{BackColor=Wine},0,102,706,4);
  Caption("Godfather Reborn by Whompay    /    The Don’s Edition",30,117,650,28,12,Ink,Paper,true);
  Caption("Combat audio, character footing, distant surfaces, police targeting and shadows.\nXbox button art, trigger controls, motion replacements, choke and garrote fixes.",30,148,650,49,10,Ink,Paper);
  Caption("REBORN INSTALLATION FOLDER",30,211,640,23,9,Wine,Paper,true);
  path=Add(new TextBox{Font=new Font("Segoe UI",11),BorderStyle=BorderStyle.FixedSingle,AllowDrop=true},30,243,520,32);
  path.DragEnter+=(s,e)=>{if(!busy && e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
  path.DragDrop+=(s,e)=>{if(!busy){path.Text=((string[])e.Data.GetData(DataFormats.FileDrop))[0];Inspect();}};
  path.TextChanged+=delegate{target=null;go.Enabled=false;state.Text="Press Enter to check this folder.";};
  path.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Inspect();}};
  path.Leave+=delegate{if(!busy && path.Text.Length>0 && target==null)Inspect();};
  choose=Btn("Browse…",562,236,114,Ink,Color.White,delegate{Browse();});
  state=Caption("Choose the folder containing Play The Godfather.cmd.",30,281,648,36,10,Ink,Paper,true);
  log=Add(new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,BackColor=Paper,ForeColor=Color.FromArgb(69,65,60),Text="Requires an existing EU v1.01 build and the original Reborn build tools. Close the game first.\r\n\r\nSetup builds locally and backs up two files. No game download is required."},30,324,646,106);
  bar=Add(new ProgressBar{Maximum=100},30,442,646,6);
  Btn("Guide & controls".Replace("&","&&"),30,461,158,Paper,Wine,delegate{Read("Guide and controls","Guide");});
  Btn("Credits",188,461,85,Paper,Wine,delegate{Read("Credits and licenses","Credits");});
  exit=Btn("Close",367,461,96,Color.FromArgb(226,221,210),Ink,delegate{Close();});
  go=Btn("Install repairs",475,461,201,Wine,Color.White,async delegate{await Start();});go.Enabled=false;
  Caption("Use only with a trusted local build. This fan-made patch is independent of the original project.",30,516,650,39,9,Color.DimGray,Paper);
  FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};
  Shown+=delegate{Browse();};
 }
 void Read(string title,string name){
  using(var f=new Form{Text=title,Width=740,Height=610,StartPosition=FormStartPosition.CenterParent,MinimizeBox=false,ShowInTaskbar=false}){
   var t=new TextBox{Dock=DockStyle.Fill,Font=new Font("Segoe UI",11),Multiline=true,ReadOnly=true,WordWrap=true,ScrollBars=ScrollBars.Vertical,BackColor=Paper,ForeColor=Ink,Text=Game.Text(name).Replace("\r","").Replace("\n","\r\n")};
   f.Controls.Add(t);f.Padding=new Padding(15);f.BackColor=Paper;f.Shown+=delegate{t.Select(0,0);};f.ShowDialog(this);
  }
 }
 void Browse(){
  using(var dlg=new FolderBrowserDialog{Description="Select your existing Godfather Reborn folder, godfather-recomp or build-install.",ShowNewFolderButton=false}){
   string folder=Path.GetDirectoryName(Application.ExecutablePath);
   try{dlg.SelectedPath=Game.FindRoot(folder);}catch{if(Directory.Exists(path.Text))dlg.SelectedPath=path.Text;}
   if(dlg.ShowDialog(this)==DialogResult.OK){path.Text=dlg.SelectedPath;Inspect();}
  }
 }
 internal void Inspect(){
  go.Enabled=false;target=null;bar.Value=0;go.Text="Install repairs";undo=false;
  try{
   var g=new Game(path.Text);string status=g.Status();path.Text=g.Root;
   if(status=="local"){
    state.Text="All v4 repairs and Xbox prompts are already installed.";
    log.Text="This copy was installed with the earlier local patch. Use its original Undo command to restore those backups. No changes are needed.";return;
   }
   undo=status!="ready";
   state.Text=undo?(status=="recover"?"Interrupted installation detected. Restore the backups.":"Community Repairs v4 is installed."): "Reborn folder found. Ready to check and build.";
   log.Text=undo?"Restore replaces the patched executable and prompt atlas with the two verified originals.":"Setup checks the source revision and rebuilds the affected modules. This may take several minutes.\r\n\r\nIt preserves saves and settings. Run this installer again to restore the originals.";
   target=g;go.Text=undo?"Restore originals":"Install repairs";go.Enabled=true;
  }catch(Exception e){state.Text="Check the selected folder.";log.Text=e.Message;}
 }
 void Report(string line){
  if(InvokeRequired){BeginInvoke(new Action<string>(Report),line);return;}
  log.AppendText(line+Environment.NewLine);log.ScrollToCaret();
 }
 async Task Start(){
  var g=target;if(busy||g==null)return;
  if(MessageBox.Show(this,(undo?"Restore original files":"Install all repairs and Xbox prompts")+" in\n\n"+g.Root+"\n\nThis replaces GodfatherRecomp.exe and gf_kbm_glyphs.bin."+(undo?"":"\nA local backup of both files will be saved. Any other executable mods will be replaced."),TitleText,MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return;
  busy=true;path.Enabled=go.Enabled=exit.Enabled=choose.Enabled=false;log.Clear();bar.Style=ProgressBarStyle.Marquee;
  state.Text=undo?"Restoring the originals…":"Preparing the cumulative patch…";
  bool ok=false;
  try{await Task.Run(()=>g.Execute(undo,Report));ok=true;}
  catch(Exception e){state.Text="Setup stopped. See details below.";Report(e.Message);}
  finally{busy=false;bar.Style=ProgressBarStyle.Continuous;path.Enabled=exit.Enabled=choose.Enabled=go.Enabled=true;}
  if(ok){
   bool restored=undo;Inspect();bar.Value=100;
   state.Text=restored?"Original files restored and verified.":"All repairs installed and verified.";
   log.Text=restored?"You can close this window and start the game normally.":"Launch the game with your usual shortcut. Keep the .gfr4-original files and CommunityRepairs-v4.sha256 for removal.";
  }
 }
 [STAThread] public static int Main(string[] args){
  SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  try{
   if(args.Length==2 && args[0]=="--finish"){
    Game.Need(Game.Admin(),"Administrator approval is required to finish.");
    var parts=Game.Decode(args[1]).Split('\n');
    Game.Need(parts.Length==4 && (parts[3]=="restore"||parts[3]=="apply"),"Invalid operation.");
    var g=new Game(parts[0]);
    bool restore=parts[3]=="restore";
    if(!restore)Game.Need(Path.GetFileName(parts[1]).StartsWith("GFR4-") && Directory.Exists(parts[1]),"Invalid staging folder.");
    if(MessageBox.Show((restore?"Restore original files":"Install the local rebuild and Xbox icons")+"\n\n"+g.Port+"\n\nApprove only if you just started this operation.",TitleText,MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return 2;
    g.Commit(parts[1],parts[2].Split(','),restore);return 0;
   }
   Application.Run(new Setup());return 0;
  }catch(Exception e){MessageBox.Show(e.Message,TitleText,MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}
 }
}