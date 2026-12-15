using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
using System.Xml.Linq;
using System.Windows.Media.Imaging;

class CalendarApp:Window {
 const string ink="#222633", muted="#858997", red="#F2596B", blue="#48ACEE";
 DateTime day=DateTime.Today,today=DateTime.Today;
 XElement data=new XElement("calendar");
 string file;
 DockPanel root=new DockPanel();
 StackPanel head=new StackPanel(),rows=new StackPanel();
 ScrollViewer scroll=new ScrollViewer();
 bool compact,showDone;
 void SwitchDone(){showDone=!showDone;Draw();}
 static Brush B(string color){return (Brush)new BrushConverter().ConvertFromString(color);}
 static TextBlock T(string s,double size,string color,bool bold=false){
 return new TextBlock{Text=s,FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};}
 static Border Box(UIElement child,string bg,double r){
 return new Border{Child=child,Background=B(bg),CornerRadius=new CornerRadius(r)};}
 static Border Click(UIElement child,Action action,string tip,double w=double.NaN,double h=30,string bg="Transparent"){
 var b=Box(child,bg,8); b.Width=w;b.Height=h;b.ToolTip=tip;b.Cursor=Cursors.Hand;
 b.MouseEnter+=(s,e)=>b.Background=B(bg=="Transparent"?"#F0F4FA":"#FFE1E6");
 b.MouseLeave+=(s,e)=>b.Background=B(bg);
 b.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;b.CaptureMouse();};
 b.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;if(!b.IsMouseCaptured)return;b.ReleaseMouseCapture();if(b.IsMouseOver)action();};
 return b;}
 static void Add(DockPanel p,UIElement el,Dock side=Dock.Left){DockPanel.SetDock(el,side);p.Children.Add(el);}
 static string Key(DateTime d){return d.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);}
 static string Week(DateTime d){return "周"+"日一二三四五六"[(int)d.DayOfWeek];}
 Border card,tab;
 bool right=true,folded,pinned=true;
 double anchor;
 DispatcherTimer hover=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(160)};
 void DockWindow(bool hide){
 hover.Stop();folded=hide;
 var a=SystemParameters.WorkArea;
 Width=hide?24:256;
 if(hide)Height=76;
 else{
 var available=new Size(Width-card.Margin.Left-card.Margin.Right-card.Padding.Left-card.Padding.Right,double.PositiveInfinity);
 head.Measure(available);rows.Measure(available);
 double needed=head.DesiredSize.Height+rows.DesiredSize.Height+card.Margin.Top+card.Margin.Bottom+card.Padding.Top+card.Padding.Bottom;
 Height=Math.Min(a.Height,Math.Max(compact?294:490,Math.Ceiling(needed)+2));
 }
 Left=right?a.Right-Width:a.Left;
 Top=Math.Max(a.Top,Math.Min(a.Bottom-Height,anchor-(hide?0:36)));
 tab.CornerRadius=right?new CornerRadius(12,0,0,12):new CornerRadius(0,12,12,0);
 Content=hide?tab:card;Topmost=hide||pinned;
 }
 void Fold(){DockWindow(true);Save();}
 void Expand(){if(folded)DockWindow(false);}
 CalendarApp(string path){
 file=path;if(File.Exists(file))data=XElement.Load(file);
 Title="日历待办";Width=256;Height=530;
 WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;
 FontFamily=new FontFamily("Microsoft YaHei UI");UseLayoutRounding=true;
 pinned=(bool?)data.Attribute("pin")??true;
 var area=SystemParameters.WorkArea;
 compact=(bool?)data.Attribute("compact")??false; right=(bool?)data.Attribute("right")??true;
 anchor=(double?)data.Attribute("anchor")??(area.Top+area.Height*.24);
 tab=Box(T("待\n办",13,"White",true),red,12);tab.Cursor=Cursors.Hand;
 hover.Tick+=(s,e)=>{hover.Stop();if(tab.IsMouseOver)Expand();};
 tab.MouseEnter+=(s,e)=>hover.Start();tab.MouseLeave+=(s,e)=>hover.Stop();
 tab.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;Expand();Activate();};
 card=Box(root,"#FDFDFF",17);card.Padding=new Thickness(9,5,9,8);card.Margin=new Thickness(5);
 card.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=13,ShadowDepth=2,Opacity=.21};DockWindow(false);
 Add(root,head,Dock.Top);scroll.Content=rows;scroll.VerticalScrollBarVisibility=ScrollBarVisibility.Auto;root.Children.Add(scroll);
 head.Background=Brushes.Transparent;head.MouseLeftButtonDown+=(s,e)=>{if(e.LeftButton==MouseButtonState.Pressed){DragMove();var a=SystemParameters.WorkArea;right=Left+Width/2>=a.Left+a.Width/2;anchor=Math.Max(a.Top,Math.Min(a.Bottom-76,Top+36));DockWindow(false);Save();}};
 var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(15)};
 timer.Tick+=(s,e)=>{if(today!=DateTime.Today){if(day==today){day=DateTime.Today;showDone=false;}today=DateTime.Today;Draw();}};timer.Start();
 Draw();}
 void Save(){
 try{data.SetAttributeValue("compact",compact);data.SetAttributeValue("pin",pinned);data.SetAttributeValue("right",right);data.SetAttributeValue("anchor",anchor);data.SetAttributeValue("x",Left);data.SetAttributeValue("y",Top);
 data.Save(file+".tmp");if(File.Exists(file))File.Replace(file+".tmp",file,file+".bak");else File.Move(file+".tmp",file);}
 catch(Exception ex){MessageBox.Show(this,"保存失败，当前更改可能丢失。\n"+ex.Message);}}
 void Go(DateTime d){if(d.Year<1902||d.Year>2099)return;if(day!=d)showDone=false;day=d;Draw();scroll.ScrollToTop();}
 void Line(StackPanel p){p.Children.Add(new Border{Height=1,Background=B("#E9EAF0"),Margin=new Thickness(0,4,0,4)});}
 void SwitchView(){compact=!compact;Draw();scroll.ScrollToTop();Save();}
 void Draw(){
 head.Children.Clear();rows.Children.Clear();
 var tools=new DockPanel{Height=27};head.Children.Add(tools);
 Add(tools,Click(T("×",16,muted),Close,"关闭",21,24),Dock.Right);
 Add(tools,Click(T("−",15,muted),()=>WindowState=WindowState.Minimized,"最小化",21,24),Dock.Right);
 Add(tools,Click(T("收起",12,red,true),Fold,"收起到屏幕边缘",42,24,"#FFF0F2"),Dock.Right);
 Add(tools,Click(T(pinned?"已置顶":"置顶",11,pinned?red:muted),()=>{Topmost=pinned=!pinned;Save();Draw();},"切换置顶",43,24));
 var grip=T("•••",13,"#BBC0CD");grip.Cursor=Cursors.SizeAll;grip.ToolTip="拖到左侧或右侧吸附";tools.Children.Add(grip);
 var bar=new DockPanel{Height=32};head.Children.Add(bar);
 Add(bar,Click(T("›",23,muted),()=>Go(compact?day.AddDays(1):day.AddMonths(1)),compact?"下一天":"下个月",24),Dock.Right);
 Add(bar,Click(T("今天",13,red,true),()=>Go(DateTime.Today),"回到今天",42),Dock.Right);
 Add(bar,Click(T("‹",23,muted),()=>Go(compact?day.AddDays(-1):day.AddMonths(-1)),compact?"上一天":"上个月",24),Dock.Right);
 var title=T(compact?"待办清单":day.ToString("yyyy年 M月"),16,ink,true);title.HorizontalAlignment=HorizontalAlignment.Left;bar.Children.Add(title);
 Line(head);
 if(!compact){
 var grid=new UniformGrid{Columns=7};head.Children.Add(grid);
 for(int i=0;i<7;i++){var label=T("周"+"日一二三四五六"[i],12,muted);label.Height=20;grid.Children.Add(label);}
 var first=new DateTime(day.Year,day.Month,1);int offset=(int)first.DayOfWeek;
 int count=(offset+DateTime.DaysInMonth(day.Year,day.Month)+6)/7*7;
 for(int i=0;i<count;i++){
 var d=first.AddDays(i-offset);bool now=d==today,sel=d==day,other=d.Month!=day.Month;
 var cell=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
 cell.Children.Add(T(d.Day.ToString(),14,now?"White":other?"#C7CAD2":ink,true));
 var badge=Box(cell,now?red:sel?"#FFF1F3":"Transparent",11);badge.Width=26;badge.Height=24;
 if(sel&&!now){badge.BorderBrush=B(red);badge.BorderThickness=new Thickness(1);}
 var stack=new StackPanel();stack.Children.Add(badge);
 var dots=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};
 foreach(var item in Items(Key(d)).Take(3))dots.Children.Add(new Border{Width=4,Height=4,CornerRadius=new CornerRadius(2),Margin=new Thickness(2,2,2,0),Background=B(Done(item)?"#CDD6E0":blue)});
 stack.Children.Add(dots);grid.Children.Add(Click(stack,()=>Go(d),Key(d),double.NaN,32));}
 Line(head);}
 var section=new DockPanel();head.Children.Add(section);
 Add(section,Click(T("＋",21,red,true),()=>Edit(null),"新增待办（Alt + T 快速添加到今天）",32),Dock.Right);
 Add(section,Click(T(Week(day)+"，"+day.ToString("M月d日")+(compact?"  ﹀":"  ︿"),12,ink,true),SwitchView,"展开或收起月历",122));
 var items=Items(Key(day)).ToList();
 section.Children.Add(T(items.Count(Done)+" / "+items.Count+" 已完成",11,muted));
 if(items.Count==0)rows.Children.Add(Click(T("＋  添加这一天的待办",13,"#4999D2"),()=>Edit(null),"新增待办",double.NaN,51));
 foreach(var item in items.Where(x=>!Done(x)))Row(item);
 var completed=items.Where(Done).ToList();
 if(completed.Count==0)showDone=false;
 else{
 var group=new DockPanel{Margin=new Thickness(9,0,10,0)};
 Add(group,T(showDone?"⌃":"⌄",15,muted,true),Dock.Right);
 var caption=T("已完成（"+completed.Count+"）",12,"#687388",true);
 caption.HorizontalAlignment=HorizontalAlignment.Left;group.Children.Add(caption);
 var button=Click(group,SwitchDone,showDone?"收起已完成":"展开已完成",double.NaN,29);
 button.Background=B("#F0F4FA");button.MouseLeave+=(s,e)=>button.Background=B("#F0F4FA");
 button.Margin=new Thickness(0,5,0,1);rows.Children.Add(button);
 if(showDone)foreach(var item in completed)Row(item);
 }

 Line(rows);var upcoming=T("即将到来",13,muted,true);upcoming.HorizontalAlignment=HorizontalAlignment.Left;rows.Children.Add(upcoming);
 var future=Items(null).Where(x=>!Done(x)&&String.CompareOrdinal((string)x.Attribute("date"),Key(day))>0).ToList();
 if(future.Count==0){var empty=T("之后暂无待办",12,muted);empty.Margin=new Thickness(0,16,0,0);rows.Children.Add(empty);}
 foreach(var x in future)Row(x);
 if(!folded)DockWindow(false);}
 bool Done(XElement x){return (bool)x.Attribute("done");}
 System.Collections.Generic.IEnumerable<XElement> Items(string date){
 return data.Elements("task").Where(x=>date==null||(string)x.Attribute("date")==date).OrderBy(Done).ThenBy(x=>(string)x.Attribute("date")).ThenBy(x=>(string)x.Attribute("time")==""?"99":(string)x.Attribute("time"));}
 void Toggle(XElement x){if(!Done(x))showDone=false;x.SetAttributeValue("done",!Done(x));Save();Draw();}
 void Row(XElement x){
 bool done=Done(x);string c=done?"#ADB3BF":blue;
 var panel=new DockPanel{Margin=new Thickness(2,6,2,2)};
 var check=Box(T(done?"✓":"",12,"White",true),done?c:"Transparent",5);check.Width=18;check.Height=18;check.BorderBrush=B(c);check.BorderThickness=new Thickness(1.5);
 Add(panel,check);Add(panel,new Border{Width=3,CornerRadius=new CornerRadius(2),Background=B(c),Margin=new Thickness(6,6,7,6)});
 Add(panel,Click(T("⋯",16,muted),()=>Edit(x),"编辑或删除",26),Dock.Right);
 Add(panel,T((string)x.Attribute("time"),13,done?muted:ink,true),Dock.Right);
 var col=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
 var name=T(x.Value,13,done?muted:ink,true);name.HorizontalAlignment=HorizontalAlignment.Left;name.TextTrimming=TextTrimming.CharacterEllipsis;
 if(done)name.TextDecorations=TextDecorations.Strikethrough;col.Children.Add(name);
 var date=T((string)x.Attribute("date"),11,muted);date.HorizontalAlignment=HorizontalAlignment.Left;date.Margin=new Thickness(0,3,0,0);col.Children.Add(date);
 panel.Children.Add(col);rows.Children.Add(Click(panel,()=>Toggle(x),x.Value+(done?" · 恢复":" · 完成"),double.NaN,51));}
 class TimePicker:StackPanel {
 public ComboBox hour=new ComboBox(),minute=new ComboBox();
 public string Value{get{return hour.SelectedIndex<1?"":hour.SelectedItem+":"+minute.SelectedItem;}}
 public TimePicker(string initial){
 Orientation=Orientation.Horizontal;
 foreach(var box in new[]{hour,minute}){
 box.Width=78;box.Height=32;box.FontSize=14;box.VerticalContentAlignment=VerticalAlignment.Center;box.MaxDropDownHeight=210;
 box.Items.Add("--");for(int i=0;i<(box==hour?24:60);i++)box.Items.Add(i.ToString("00"));
 box.SelectedIndex=0;Children.Add(box);
 var unit=T(box==hour?"时":"分",12,muted);unit.Margin=new Thickness(5,0,10,0);Children.Add(unit);}
 Children.Add(Click(T("清空",12,red),()=>{hour.SelectedIndex=minute.SelectedIndex=0;},"不设时间",44));
 DateTime t;if(DateTime.TryParseExact(initial,"H:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out t)){hour.SelectedIndex=t.Hour+1;minute.SelectedIndex=t.Minute+1;}
 hour.SelectionChanged+=(s,e)=>{if(hour.SelectedIndex==0)minute.SelectedIndex=0;else if(minute.SelectedIndex==0)minute.SelectedIndex=1;};
 minute.SelectionChanged+=(s,e)=>{if(minute.SelectedIndex==0)hour.SelectedIndex=0;else if(hour.SelectedIndex==0)hour.SelectedIndex=DateTime.Now.Hour+1;};
 }}
 [System.Runtime.InteropServices.DllImport("user32.dll",SetLastError=true)]
 static extern bool RegisterHotKey(IntPtr h,int id,uint modifiers,uint key);
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern bool UnregisterHotKey(IntPtr h,int id);
 Window editor;
 const int HotId=2711;
 protected override void OnSourceInitialized(EventArgs e){
 base.OnSourceInitialized(e);
 var h=new System.Windows.Interop.WindowInteropHelper(this).Handle;
 var source=System.Windows.Interop.HwndSource.FromHwnd(h);
 source.AddHook(HotMessage);
 if(RegisterHotKey(h,HotId,0x4001,0x54)){
 Closing+=(s,args)=>{if(!args.Cancel)UnregisterHotKey(h,HotId);};
 }else Dispatcher.BeginInvoke(new Action(()=>MessageBox.Show(this,"Alt + T 注册失败，请检查是否被其他程序占用。","日历待办")));
 }
 IntPtr HotMessage(IntPtr h,int msg,IntPtr id,IntPtr param,ref bool handled){
 if(msg==0x312&&id.ToInt32()==HotId){
 handled=true;
 Dispatcher.BeginInvoke(new Action(()=>{
 if(editor!=null){if(editor.WindowState==WindowState.Minimized)editor.WindowState=WindowState.Normal;editor.Activate();return;}
 Edit(null,true);
 }));
 }
 return IntPtr.Zero;
 }
 void Edit(XElement x,bool quick=false){
 var target=quick?DateTime.Today:day;
 var p=new StackPanel{Margin=new Thickness(20)};
 var w=new Window{Owner=quick?null:this,Topmost=quick,WindowStartupLocation=quick?WindowStartupLocation.CenterScreen:WindowStartupLocation.CenterOwner,Width=310,SizeToContent=SizeToContent.Height,ResizeMode=ResizeMode.NoResize,Content=p,Title=(x==null?"新增待办  ":"编辑待办  ")+(x==null?Key(target):(string)x.Attribute("date")),FontFamily=FontFamily,Background=Brushes.White};
 var name=new TextBox{Text=x==null?"":x.Value,Padding=new Thickness(7),FontSize=14};
 var time=new TimePicker(x==null?"":(string)x.Attribute("time"));
 p.Children.Add(name);var label=T("时间（可选）",12,muted);label.Margin=new Thickness(0,12,0,5);label.HorizontalAlignment=HorizontalAlignment.Left;p.Children.Add(label);p.Children.Add(time);
 var error=T("",12,red);error.Height=25;p.Children.Add(error);
 Action save=()=>{
 string value=time.Value;
 if(name.Text.Trim()==""){error.Text="请输入待办内容";return;}
 if(x==null){x=new XElement("task",new XAttribute("date",Key(target)),new XAttribute("done",false));data.Add(x);}
 x.Value=name.Text.Trim();x.SetAttributeValue("time",value);Save();w.Close();Draw();};
 var buttons=new DockPanel();p.Children.Add(buttons);
 if(x!=null)Add(buttons,Click(T("删除",13,red),()=>{x.Remove();Save();w.Close();Draw();},"删除",54));
 Add(buttons,Click(T("保存",13,red,true),save,"回车保存",76,32,"#FFF0F2"),Dock.Right);
 Add(buttons,Click(T("取消",13,muted),w.Close,"取消",60),Dock.Right);
 w.KeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Enter)save();if(e.Key==System.Windows.Input.Key.Escape)w.Close();};w.Loaded+=(s,e)=>{w.Activate();name.Focus();name.SelectAll();};editor=w;try{w.ShowDialog();}finally{editor=null;}}
 [STAThread]static void Main(string[] args){
 bool test=args.Contains("--test");
 string dir=test?Environment.CurrentDirectory:Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DailyCalendarCN");
 Directory.CreateDirectory(dir);
 string path=Path.Combine(dir,test?Guid.NewGuid()+".xml":"tasks.xml");
 if(test){
 var a=new CalendarApp(path);a.Go(new DateTime(2026,6,15));
 foreach(string s in new[]{"办公室周例会","市场部周例会","杭州出差"})a.data.Add(new XElement("task",new XAttribute("date",s=="杭州出差"?"2026-06-16":Key(a.day)),new XAttribute("time","08:00"),new XAttribute("done",false),s));
 var item=a.Items(null).First();a.Toggle(item);
 var b=new CalendarApp(path);b.Go(a.day);
 if(b.Items(Key(a.day)).Last().Value!=item.Value||!b.Done(b.Items(null).Last()))throw new Exception();
 int ph=(int)Math.Ceiling(b.Height);var v=(Border)b.Content;v.Measure(new Size(256,ph));v.Arrange(new Rect(0,0,256,ph));v.UpdateLayout();
 var bmp=new RenderTargetBitmap(256,ph,96,96,PixelFormats.Pbgra32);bmp.Render(v);
 var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));using(var f=File.Create("preview.png"))png.Save(f);
 b.SwitchView();if(b.rows.Children.Count!=5||((TextBlock)b.rows.Children[3]).Text!="即将到来"||!((string)((Border)b.rows.Children[4]).ToolTip).Contains("杭州出差")||!new CalendarApp(path).compact)throw new Exception();
 var tp=new TimePicker("");if(tp.Value!="")throw new Exception();tp.hour.SelectedIndex=9;if(tp.Value!="08:00")throw new Exception();tp.minute.SelectedIndex=31;if(tp.Value!="08:30"||new TimePicker("23:59").Value!="23:59")throw new Exception();tp.hour.SelectedIndex=0;if(tp.Value!="")throw new Exception();
 var screen=SystemParameters.WorkArea;
 if((string)((Border)b.rows.Children[1]).ToolTip!="展开已完成")throw new Exception("collapsed");
 b.SwitchDone();if(b.rows.Children.Count!=6||!((string)((Border)b.rows.Children[2]).ToolTip).Contains("办公室周例会"))throw new Exception("expanded");
 b.Toggle(b.Items(null).First(x=>!b.Done(x)));if(b.showDone||b.rows.Children.Count!=4)throw new Exception("group");
 b.SwitchDone();b.Toggle(b.Items(null).First(x=>x.Value=="市场部周例会"));b.SwitchDone();
 double start=b.Height;
 for(int i=0;i<7;i++)b.data.Add(new XElement(b.data.Elements("task").Last()));
 b.Draw();
 if(b.rows.Children.Count!=12||b.Height<=start)throw new Exception("growth");
 for(int i=0;i<screen.Height/50;i++)b.data.Add(new XElement(b.data.Elements("task").First(x=>!b.Done(x))));
 b.Draw();
 if(b.Height!=screen.Height||b.Top!=screen.Top)throw new Exception("bounds");
 b.data=XElement.Load(path);b.Draw();if(b.Height!=start)throw new Exception("shrink");
 b.Fold();if(b.Width!=24||b.Content!=b.tab)throw new Exception();b.Expand();if(b.Width!=256||b.Content!=b.card)throw new Exception();a.Toggle(item);if(a.Done(item)||a.Items(null).First()!=item)throw new Exception();
 File.Delete(path);File.Delete(path+".bak");return;}
 bool fresh;using(var mutex=new System.Threading.Mutex(true,"Local\\DailyCalendarCN",out fresh)){
 if(!fresh){MessageBox.Show("日历待办已运行，请从任务栏打开。");return;}
 try{new Application().Run(new CalendarApp(path));}catch(Exception ex){MessageBox.Show(ex.Message,"日历待办");}}}
}











