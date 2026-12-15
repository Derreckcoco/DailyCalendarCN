using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Windows.Forms;
class Setup {
 static string name="日历待办";
 static void Link(string folder,string exe){
 string path=Path.Combine(folder,name+".lnk");
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
 dynamic link=shell.CreateShortcut(path);
 if(File.Exists(path)&&!string.Equals((string)link.TargetPath,exe,StringComparison.OrdinalIgnoreCase))throw new Exception("已有同名快捷方式，请先重命名 "+path);
 link.TargetPath=exe;link.WorkingDirectory=Path.GetDirectoryName(exe);link.Save();
 }
 static void Extract(string exe){
 using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("calendar")){
 using(var output=File.Create(exe+".new"))stream.CopyTo(output);
 if(File.Exists(exe))File.Replace(exe+".new",exe,null);else File.Move(exe+".new",exe);
 }}
 [STAThread]static int Main(string[] args){
 try{
 if(args.Length==1&&args[0]=="--test"){
 string tmp=Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory,Guid.NewGuid().ToString())).FullName;
 string test=Path.Combine(tmp,name+".exe");Extract(test);Link(tmp,test);Console.WriteLine(tmp);return 0;}
 string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","DailyCalendarCN");
 string exe=Path.Combine(dir,name+".exe");
 if(MessageBox.Show("安装到 "+dir+"，并创建桌面快捷方式。\n已有待办和偏好设置会保留。\n\n请先退出正在运行的日历待办。继续安装吗？",name,MessageBoxButtons.OKCancel)!=DialogResult.OK)return 0;
 Directory.CreateDirectory(dir);Extract(exe);
 Link(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),exe);
 if(MessageBox.Show("要在登录 Windows 时自动打开日历待办吗？",name,MessageBoxButtons.YesNo)==DialogResult.Yes)Link(Environment.GetFolderPath(Environment.SpecialFolder.Startup),exe);
 Process.Start(exe);return 0;
 }catch(Exception e){if(args.Length==0)MessageBox.Show(e.Message,name);return 1;}
 }}
