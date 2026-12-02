using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32;

internal class Theme {
 internal static readonly string[] Roles="Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Hand Pin Person".Split();
 internal static readonly string[] Keys=Roles.Concat(new[]{"","Scheme Source"}).ToArray();
 internal readonly string Home,Key;
 readonly Action refresh;
 internal Theme(string home,string key,Action reload){Home=home;Key=key;refresh=reload;}
 internal string Backup {get{return Path.Combine(Home,"original.xml");}}
 internal string Asset(string role){return Path.Combine(Home,"v1",role+".cur");}
 internal bool Active(){using(var k=Registry.CurrentUser.OpenSubKey(Key))return k!=null && Roles.Take(15).All(r=>String.Equals(k.GetValue(r) as string,Asset(r),StringComparison.OrdinalIgnoreCase));}
 static XElement Capture(RegistryKey k){
   var result=new XElement("original");
   foreach(var name in Keys){
     var value=k.GetValue(name,null,RegistryValueOptions.DoNotExpandEnvironmentNames);
     if(value==null)continue;
     var kind=k.GetValueKind(name);
     if(kind!=RegistryValueKind.String && kind!=RegistryValueKind.ExpandString && kind!=RegistryValueKind.DWord)throw new IOException("当前方案的配置格式无法备份。");
     result.Add(new XElement("value",new XAttribute("name",name),new XAttribute("type",kind),value));
   }
   return result;
 }
 static void Restore(RegistryKey k,XElement saved){
   if(saved.Name!="original")throw new IOException("无法读取原方案备份。");
   foreach(var name in Keys){
     var v=saved.Elements("value").SingleOrDefault(e=>(string)e.Attribute("name")==name);
     if(v==null){k.DeleteValue(name,false);continue;}
     var kind=(RegistryValueKind)Enum.Parse(typeof(RegistryValueKind),(string)v.Attribute("type"));
     k.SetValue(name,kind==RegistryValueKind.DWord?(object)Int32.Parse(v.Value):v.Value,kind);
   }
 }
 void Extract(){
   Directory.CreateDirectory(Path.GetDirectoryName(Asset("Arrow")));
   foreach(var role in Roles.Take(15)){
     var path=Asset(role);
     using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(role+".cur"))
     using(var buffer=new MemoryStream()){
       s.CopyTo(buffer); var bytes=buffer.ToArray();
       if(File.Exists(path)&&File.ReadAllBytes(path).SequenceEqual(bytes))continue;
       var temp=path+"."+Guid.NewGuid()+".tmp";
       try{File.WriteAllBytes(temp,bytes);if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}
       finally{if(File.Exists(temp))File.Delete(temp);}
     }
   }
 }
 internal void Apply(int mode){
   Directory.CreateDirectory(Home);
   using(var guard=new FileStream(Path.Combine(Home,"switch.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
   using(var k=Registry.CurrentUser.CreateSubKey(Key)){
     var previous=Capture(k);
     if(mode==0)Extract();
     if(mode!=2 && !File.Exists(Backup)){
       var tmp=Backup+"."+Guid.NewGuid()+".tmp";
       try{previous.Save(tmp);File.Move(tmp,Backup);}finally{if(File.Exists(tmp))File.Delete(tmp);}
     }
     try{
       if(mode==2)Restore(k,XElement.Load(Backup));
       else if(mode==0){
         foreach(var role in Roles.Take(15))k.SetValue(role,Asset(role));
         k.SetValue("","猫猫Windows指针");k.SetValue("Scheme Source",1);
       }else{
         using(var schemes=Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Control Panel\Cursors\Schemes")){
           var raw=schemes==null?null:schemes.GetValue("Windows Aero") as string;
           if(String.IsNullOrEmpty(raw))throw new IOException("此电脑缺少 Windows 默认指针方案。");
           var paths=raw.Split(',');
           if(paths.Length<Roles.Length)throw new IOException("Windows 默认指针方案不完整。");
           for(int i=0;i<Roles.Length;i++)k.SetValue(Roles[i],paths[i],RegistryValueKind.ExpandString);
           k.SetValue("","Windows Aero");k.SetValue("Scheme Source",2);
         }
       }
       k.Flush();refresh();
     }catch{Restore(k,previous);k.Flush();refresh();throw;}
   }
 }
}
internal class MainWindow:Form{
 [DllImport("user32.dll",SetLastError=true)]static extern bool SystemParametersInfo(uint action,uint param,IntPtr value,uint flags);
 readonly Theme theme=new Theme(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GrayWhiteCatCursor"),@"Control Panel\Cursors",delegate{if(!SystemParametersInfo(0x57,0,IntPtr.Zero,2))throw new System.ComponentModel.Win32Exception();});
 readonly Label status=new Label();readonly Button original=new Button();
 readonly NotifyIcon tray=new NotifyIcon();
 readonly ContextMenuStrip trayMenu=new ContextMenuStrip();
 void ShowWindow(){Show();WindowState=FormWindowState.Normal;Activate();}
 protected override void OnResize(EventArgs e){base.OnResize(e);if(WindowState==FormWindowState.Minimized && tray!=null && tray.Visible)Hide();}
 protected override void Dispose(bool disposing){if(disposing){tray.Visible=false;tray.Dispose();trayMenu.Dispose();}base.Dispose(disposing);}
 MainWindow(){
  Text="猫猫Windows指针";Font=new Font("Microsoft YaHei UI",10);AutoScaleMode=AutoScaleMode.Dpi;
  ClientSize=new Size(430,280);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
  var img=new PictureBox{Left=18,Top=13,Width=92,Height=92,SizeMode=PictureBoxSizeMode.Zoom};
  using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("preview.png"))using(var pic=Image.FromStream(stream))img.Image=new Bitmap(pic);
  Controls.Add(img);
  Controls.Add(new Label{Text="猫猫Windows指针",Font=new Font(Font.FontFamily,17,FontStyle.Bold),Left=116,Top=27,AutoSize=true});
  Controls.Add(new Label{Text="15 种动作 · Windows 鼠标指针",Left=118,Top=65,AutoSize=true});
  status.SetBounds(22,112,390,45);Controls.Add(status);
  var cat=new Button();Add(cat,"应用猫猫Windows指针",22,165,184,0);
  Add(new Button(),"使用 Windows 默认指针",219,165,188,1);
  Add(original,"恢复首次切换前的方案",22,220,385,2);
  Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("cat.ico"))using(var all=new Icon(s)){
   tray.Icon=new Icon(all,SystemInformation.SmallIconSize);
  }
  tray.Text="猫猫Windows指针 · 双击打开";
  trayMenu.Items.Add("打开猫猫Windows指针",null,delegate{ShowWindow();});
  trayMenu.Items.Add("退出程序",null,delegate{Close();});
  tray.ContextMenuStrip=trayMenu;tray.DoubleClick+=delegate{ShowWindow();};tray.Visible=true;
  UpdateState(null);
 }
 void Add(Button b,string title,int x,int y,int w,int mode){b.Text=title;b.SetBounds(x,y,w,41);Controls.Add(b);
  b.Click+=delegate{try{theme.Apply(mode);UpdateState(new[]{"猫猫Windows指针已应用，关闭此窗口后仍然有效。","已切换到 Windows 默认指针。","已恢复首次切换前的指针方案。"}[mode]);}catch(Exception e){UpdateState("切换失败。"+e.Message);}};}
 void UpdateState(string msg){status.Text=msg??(theme.Active()?"当前正在使用猫猫Windows指针。":"点击下方按钮即可切换当前账户的指针。");original.Enabled=File.Exists(theme.Backup);}
 [STAThread]static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new MainWindow());}
}
