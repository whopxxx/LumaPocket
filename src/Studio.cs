using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Luma
{
    internal partial class Studio
    {
        readonly Settings config;
        Scene S {get{return config.Current;}}
        Layer selected;
        int tab,scroll,layerScroll;
        readonly Stats stats=new Stats();
        readonly Renderer render=new Renderer();
        readonly Output output=new Output();
        readonly List<Scene> undo=new List<Scene>(),redo=new List<Scene>();
        readonly Dictionary<Scene,Bitmap> thumbs=new Dictionary<Scene,Bitmap>();
        readonly EventWaitHandle activate;
        readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
        NotifyIcon tray;
        ContextMenuStrip trayMenu;
        readonly bool snapshot;
        bool dirty,exit;
        bool keepBuddy;
        string toast="";
        DateTime hideToast,saveAt,sampleAt,nextScene,nextOutput;
        int lastFrames;
        const int W=1160,H=748, X=280,Y=183, PW=512,PH=384;
        const float Zoom=1.6f;
        static Point ScreenPoint(Point p){return new Point((int)((p.X-X)/Zoom),(int)((p.Y-Y)/Zoom));}
        static Rectangle View=new Rectangle(X,Y,PW,PH);
        [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr handle,int id,ref int val,int len);
        [DllImport("user32.dll")]static extern bool ReleaseCapture();
        [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr wp,IntPtr lp);
        public Studio(Settings state,EventWaitHandle wake,bool capture)
        {
            config=state;activate=wake;snapshot=capture;
            Text="Luma 3.4  ·  副屏工作室";
            FormBorderStyle=FormBorderStyle.None;
            AutoScaleMode=AutoScaleMode.None;
            StartPosition=FormStartPosition.CenterScreen;
            DoubleBuffered=true;KeyPreview=true;
            BackColor=C(Paper);
            Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            var area=Screen.FromPoint(Cursor.Position).WorkingArea;
            using(var dc=Graphics.FromHwnd(IntPtr.Zero))
                scale=snapshot?1f:Math.Min(Math.Min((area.Width-12f)/W,(area.Height-12f)/H),Math.Max(1,dc.DpiX/96));
            ClientSize=new Size((int)(W*scale),(int)(H*scale));
            AllowDrop=true;
            DragEnter+=(o,e)=>{if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
            DragDrop+=(o,e)=>{
                if(section!=0)Navigate(0);
                var paths=(string[])e.Data.GetData(DataFormats.FileDrop);
                if(paths==null || paths.Length==0)return;
                if(paths[0].EndsWith(".json",StringComparison.OrdinalIgnoreCase))Import(paths[0]);
                else Photo(paths[0]);
            };
            scroll=Math.Max(0,config.Index-5);
            stats.Reset(config.Minutes);
            if(!snapshot){
                trayMenu=new ContextMenuStrip();
                trayMenu.Opening+=(o,e)=>{
                    ClearMenu(trayMenu);
                    trayMenu.Items.Add("打开 Luma",null,(s,t)=>Restore());
                    trayMenu.Items.Add("浏览素材库",null,(s,t)=>{Restore();Navigate(1);});
                    trayMenu.Items.Add("打开游乐场",null,(s,t)=>{Restore();Navigate(2);});
                    trayMenu.Items.Add((OnDesk?"召回副屏":"伙伴到桌面")+(registered?"    "+Shortcuts[Book.Shortcut]:""),null,(s,t)=>TogglePet());
                    if(section==2 && arcade.Mode==0){
                        trayMenu.Items.Add("摸摸头",null,(s,t)=>PetAction(1));
                        trayMenu.Items.Add("喂点心",null,(s,t)=>PetAction(3));
                        trayMenu.Items.Add("今日签",null,(s,t)=>Chat("今日签"));
                        trayMenu.Items.Add("和伙伴聊天",null,(s,t)=>{Restore();FocusChat();});
                        trayMenu.Items.Add("恢复工作台画面",null,(s,t)=>{keepBuddy=false;Navigate(0);Schedule();});
                    }
                    trayMenu.Items.Add(config.Output?"暂停投屏":"开始投屏",null,(s,t)=>ToggleOutput());
                    trayMenu.Items.Add("下一个场景",null,(s,t)=>SwitchScene((config.Index+1)%config.Scenes.Count));
                    trayMenu.Items.Add("翻转 180°",null,(s,t)=>Flip());
                    trayMenu.Items.Add(stats.Running?"暂停专注":"开始专注",null,(s,t)=>StartFocus());
                    trayMenu.Items.Add(new ToolStripSeparator());
                    trayMenu.Items.Add("退出",null,(s,t)=>Quit());
                    e.Cancel=false;
                };
                tray=new NotifyIcon{Icon=Icon,Text="Luma · 副屏工作室",ContextMenuStrip=trayMenu,Visible=true};
                tray.MouseClick+=(o,e)=>{if(e.Button==MouseButtons.Left)Restore();};
            }
            if(!snapshot && !IsHandleCreated)CreateHandle();
            if(!snapshot && Book.StartWithBuddy){
                keepBuddy=true;section=2;
            }
            Sample();
            if(snapshot){
                System.Threading.Thread.Sleep(270);stats.Sample(S);
                DrawFrame(false);
            }else{
                petMotion.Tick+=(o,e)=>UpdatePet(false);
                timer.Tick+=(o,e)=>Tick();
                timer.Interval=250;
                timer.Start();
            }
            Schedule();
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int n=2;
            DwmSetWindowAttribute(Handle,33,ref n,4);
            BindShortcut();
        }
        public void Snapshot()
        {
            using(var b=new Bitmap(W,H))
            {
                using(var dc=Graphics.FromImage(b))PaintStudio(dc);
                b.Save("assets/studio.png",ImageFormat.Png);
            }
        }
        void Restore()
        {
            keepBuddy=false;
            if(!Visible)Show();
            WindowState=FormWindowState.Normal;Activate();BringToFront();Sample();Schedule();
        }
        void Quit(){exit=true;Close();Application.ExitThread();}
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if(!exit && config.Tray && e.CloseReason==CloseReason.UserClosing)
            {
                e.Cancel=true;Hide();
                tray.ShowBalloonTip(1800,"Luma","已收进系统托盘。单击图标恢复，右键可退出。",ToolTipIcon.Info);
                return;
            }
            base.OnFormClosing(e);
        }
        protected override void OnFormClosed(FormClosedEventArgs e){base.OnFormClosed(e);Application.ExitThread();}
        bool released;
        protected override void Dispose(bool disposing)
        {
            if(disposing && !released)
            {
                released=true;
                if(dirty && !snapshot)Save();
                timer.Dispose();DismissPet();petMotion.Dispose();
                if(tray!=null){tray.Visible=false;tray.Dispose();trayMenu.Dispose();}
                output.Dispose();render.Dispose();demo.Dispose();arcade.Dispose();stats.Dispose();tip.Dispose();
                ReleaseRooms();
                ClearCovers();
                ClearThumbnails();
                foreach(var font in fonts.Values)font.Dispose();
            }
            base.Dispose(disposing);
        }
        void ClearThumbnails()
        {
            foreach(var img in thumbs.Values)img.Dispose();
            thumbs.Clear();
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if(!Visible){
                if(section!=0&&!released&&!keepBuddy)Navigate(0);
                ClearThumbnails();Schedule();
            }
        }
        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if(section==2 && arcade.Playing && !released){arcade.Playing=false;PlayRefresh();}
        }
        void Sample()
        {
            stats.Sample(S,candidate);
            sampleAt=DateTime.UtcNow.AddSeconds(stats.Running?1:config.Interval);
            DrawFrame(true);
        }
        void Tick()
        {
            var now=DateTime.UtcNow;
            if(activate.WaitOne(0))Restore();
            if(!petMotion.Enabled)UpdatePet(false);
            if(dirty && now>=saveAt && drag==null && !moving && !sizing)Save();
            if(stats.Tick()){
                Life.Reward(config,5);
                if(!Book.Found(9))Life.Discover(config,9);else Life.React(config,"focus",1);
                MarkDirty();
                tray.ShowBalloonTip(4000,"专注完成","休息一下，活动活动肩颈吧。",ToolTipIcon.Info);
                System.Media.SystemSounds.Asterisk.Play();
            }
            if(now>=nextScene && config.Cycle>0 && !stats.Running && !Visible && config.Output && section==0)
                SwitchScene((config.Index+1)%config.Scenes.Count,false);
            bool advanced=section==2 && arcade.Fast;
            if(advanced){
                if(arcade.Step(config)){MarkDirty();nextOutput=DateTime.MinValue;}
                ResetRate();
            }
            if(previewUntil!=DateTime.MinValue && now>=previewUntil){
                previewUntil=DateTime.MinValue;nextOutput=DateTime.MinValue;DrawFrame(true);
            }
            if(now>=sampleAt && (Visible || config.Output))Sample();
            else if(section==2){
                if(advanced || (arcade.Mode==0 && (Visible || config.Output&&!config.Slow&&(!OnDesk||S.Animated))))
                    DrawFrame(true,arcade.Mode==0 || (advanced&&arcade.Mode==1&&arcade.Playing));
            }else if(Visible || config.Output){
                bool updateDemo=section==1 && candidate!=null && candidate.Animated;
                if((Previewing?updateDemo:S.Animated) && !config.Slow)DrawFrame(true,true);
                else if(updateDemo && Visible && !config.Slow){
                    demo.Render(candidate,stats,DateTime.Now);
                    RefreshImage(true);
                }
            }
            if(now>=hideToast && toast!=""){toast="";Invalidate();}
            if(output.Frames!=lastFrames){
                lastFrames=output.Frames;
                tray.Text="Luma · "+S.Name+" · "+output.Status;
            }
            if(output.Error!="" && tray.Text!="Luma · 等待连接")tray.Text="Luma · 等待连接";
        }
        void Schedule(){nextScene=DateTime.UtcNow.AddSeconds(config.Cycle);}
        void RefreshImage(bool gallery)
        {
            var b=gallery?new Rectangle(876,148,256,192):View;
            Invalidate(Rectangle.Ceiling(new RectangleF(b.X*scale,b.Y*scale,b.Width*scale,b.Height*scale)));
        }
        void DrawFrame(bool send,bool motion=false)
        {
            var source=render;
            render.Companion=demo.Companion=Look;
            render.Away=OnDesk;
            if(section==2){
                if(Visible || !OnDesk || arcade.Mode!=0)arcade.Redraw(config);
                ResetRate();
                if(arcade.Mode==0 && OnDesk)render.Render(S,stats,DateTime.Now);
                else source=arcade.Screen;
            }else{
                if(section==1 && candidate!=null)demo.Render(candidate,stats,DateTime.Now);
                if(Previewing)source=demo;
                else render.Render(S,stats,DateTime.Now);
            }
            if(config.Output && send && !snapshot && DateTime.UtcNow>=nextOutput){
                output.Post(source.Jpeg(config.Flip),config.Brightness);
                nextOutput=DateTime.UtcNow.AddMilliseconds(arcade.Fast?65:90);
            }
            if(Visible && WindowState!=FormWindowState.Minimized){
                if(motion && selected==null)RefreshImage(section==1);
                else Invalidate();
            }
        }
        void MarkDirty(){dirty=true;saveAt=DateTime.UtcNow.AddMilliseconds(450);}
        void Changed(bool scene=true)
        {
            MarkDirty();
            if(scene && thumbs.ContainsKey(S)){thumbs[S].Dispose();thumbs.Remove(S);}
            DrawFrame(true);
        }
        void Save()
        {
            try{config.Save();dirty=false;}
            catch(Exception e){Toast("未能保存  "+e.Message);saveAt=DateTime.UtcNow.AddSeconds(10);}
        }
        void Toast(string text)
        {
            toast=text;hideToast=DateTime.UtcNow.AddSeconds(2.6);
            Invalidate();
        }
        void ToggleOutput()
        {
            config.Output=!config.Output;
            if(!config.Output){
                output.Post(null,0);
                tray.Text="Luma · 仅预览";
            }else{nextOutput=DateTime.MinValue;if(section==0)tab=2;selected=null;}
            Changed(false);
        }
        void StartFocus()
        {
            if(!stats.Running && !HasFocus){
                int i=config.Scenes.FindIndex(s=>s.Layers.Any(l=>l.Kind=="focus" && !l.Hidden));
                if(i>=0)SwitchScene(i);
            }
            stats.Toggle();Sample();
        }
        bool HasFocus {get{return S.Layers.Any(l=>l.Kind=="focus" && !l.Hidden);}}
        void Flip(){config.Flip=!config.Flip;Changed(false);}
        void Remember(){undo.Add(S.Copy());if(undo.Count>35)undo.RemoveAt(0);redo.Clear();}
        void Edit(Action change){Remember();change();Changed();}
        void History(bool back)
        {
            var from=back?undo:redo;
            if(from.Count==0)return;
            (back?redo:undo).Add(S.Copy());
            config.Scenes[config.Index]=from.Last();from.RemoveAt(from.Count-1);
            selected=null;layerScroll=0;ClearThumbnails();Changed();
        }
        void SwitchScene(int i,bool persist=true)
        {
            keepBuddy=false;
            if(section!=0)Navigate(0,false);
            config.Index=i;tab=0;selected=null;
            scroll=Math.Max(0,Math.Min(Math.Max(0,config.Scenes.Count-6),Math.Max(i-5,Math.Min(i,scroll))));
            undo.Clear();redo.Clear();layerScroll=0;
            ClearThumbnails();Schedule();Sample();
            if(persist){dirty=true;saveAt=DateTime.UtcNow.AddMilliseconds(450);}
        }
        void NewScene(Scene s)
        {
            if(config.Scenes.Count>=24){Toast("场景已满，请先删除一个场景");return;}
            config.Scenes.Add(s);SwitchScene(config.Scenes.Count-1);
        }
        void DuplicateScene()
        {
            var s=S.Copy();s.Name=s.Name.Substring(0,Math.Min(22,s.Name.Length))+" 副本";
            NewScene(s);
        }
        void RestoreScene()
        {
            if(MessageBox.Show(this,"恢复「"+S.Name+"」的初始设计？当前更改可用撤销找回。","还原场景",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
            Edit(()=>{config.Scenes[config.Index]=S.Template>=0?Library.Decorated(S.Template):S.Blank?new Scene{Design=1,Name=S.Name,Accent=Lime,Blank=true}:Scene.Preset(S.Design);selected=null;layerScroll=0;ClearThumbnails();});
        }
        void DeleteScene()
        {
            if(config.Scenes.Count==1){Toast("请至少保留一个场景");return;}
            if(MessageBox.Show(this,"删除「"+S.Name+"」？此操作无法撤销。","删除场景",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
            config.Scenes.RemoveAt(config.Index);SwitchScene(Math.Min(config.Index,config.Scenes.Count-1));
        }
        void Import(string file)
        {
            try{NewScene(Settings.Import(file));}
            catch(Exception){Toast("无法导入，请选择有效的 Luma 场景文件");}
        }
        void Photo(string file)
        {
            try{Edit(()=>S.LoadPhoto(file));tab=0;selected=null;}
            catch(Exception){Toast("无法读取图片，请换用 JPG 或 PNG 文件");}
        }
        void Browse(bool photo)
        {
            using(var d=new OpenFileDialog{Filter=photo?"图片|*.jpg;*.jpeg;*.bmp;*.png":"Luma 场景|*.json"})
                if(d.ShowDialog(this)==DialogResult.OK){if(photo)Photo(d.FileName);else Import(d.FileName);}
        }
        void Export(bool picture)
        {
            string name=string.Concat(S.Name.Split(Path.GetInvalidFileNameChars()));
            using(var d=new SaveFileDialog{Filter=picture?"PNG 图片|*.png":"Luma 场景|*.json",FileName=name+(picture?".png":".luma.json")})
                if(d.ShowDialog(this)==DialogResult.OK)
                {
                    try{
                        if(picture)(section==2?arcade.Screen.Image:render.Image).Save(d.FileName,ImageFormat.Png);
                        else Settings.Export(d.FileName,S);
                        Toast(picture?"已保存 320 × 240 画面":"已导出场景，包含壁纸和所有图层");
                    }catch(Exception e){Toast("保存失败  "+e.Message);}
                }
        }
        void SelectLayer(Layer layer){selected=layer;tab=1;Invalidate();}
        void Add(string kind)
        {
            if(S.Layers.Count>=32){Toast("每个场景最多添加 32 个图层");return;}
            Edit(()=>{
                int size=kind=="time"?48:kind=="dial"||kind=="focus"?130:kind=="date"?15:23;
                var l=S.Add(kind,0,0,size,0xffffff,0,kind=="text"?2:0,kind=="text"?"你的文字":"");
                render.Render(S,stats,DateTime.Now);
                l.X=(320-l.Bounds.Width)/2;l.Y=(240-l.Bounds.Height)/2;
                SelectLayer(l);
            });
            if(kind=="text")EditLabel();
        }
        void DeleteLayer()
        {
            if(selected!=null)Edit(()=>{S.Layers.Remove(selected);selected=null;layerScroll=0;});
        }
        void CopyLayer()
        {
            if(selected==null || S.Layers.Count>=32)return;
            Edit(()=>{var l=selected.Copy();l.X+=6;l.Y+=6;l.Hidden=false;S.Layers.Add(l);SelectLayer(l);});
        }
        void RaiseLayer(int d)
        {
            int i=S.Layers.IndexOf(selected);
            if(i<0 || i+d<0 || i+d>=S.Layers.Count)return;
            Edit(()=>{S.Layers.RemoveAt(i);S.Layers.Insert(i+d,selected);});
        }
        void EditLabel()
        {
            Layer l=selected;
            Input("编辑文字",l.Text,80,s=>Edit(()=>l.Text=s));
        }
        void Rename(){Input("场景名称",S.Name,28,s=>Edit(()=>S.Name=s));}
        void Input(string title,string value,int max,Action<string> apply)
        {
            using(var d=new Form{Text=title,BackColor=C(Paper),FormBorderStyle=FormBorderStyle.FixedDialog,ClientSize=new Size(336,117),MinimizeBox=false,MaximizeBox=false,StartPosition=FormStartPosition.CenterParent,ShowInTaskbar=false})
            {
                var field=new TextBox{Text=value,MaxLength=max,Location=new Point(18,19),Width=300,Font=Face(17,false,"Microsoft YaHei UI"),BackColor=C(Card),ForeColor=C(Light),BorderStyle=BorderStyle.FixedSingle};
                var ok=new Button{Text="确定",BackColor=C(Lime),FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.OK,Bounds=new Rectangle(224,65,94,34)};
                var cancel=new Button{Text="取消",ForeColor=C(Soft),FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.Cancel,Bounds=new Rectangle(120,65,94,34)};
                d.Controls.AddRange(new Control[]{field,ok,cancel});d.AcceptButton=ok;d.CancelButton=cancel;
                field.SelectAll();
                if(d.ShowDialog(this)==DialogResult.OK && !string.IsNullOrWhiteSpace(field.Text))apply(field.Text.Trim());
            }
        }
        static void ClearMenu(ContextMenuStrip m){while(m.Items.Count>0)m.Items[0].Dispose();}
        class MenuColors:ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground{get{return C(Card);}}
            public override Color MenuBorder{get{return C(Edge);}}
            public override Color MenuItemBorder{get{return C(Hover);}}
            public override Color MenuItemSelected{get{return C(Hover);}}
        }
        void Choose(string[] labels,Action<int> select)
        {
            var m=new ContextMenuStrip{BackColor=C(Card),ForeColor=C(Light),ShowImageMargin=false,Renderer=new ToolStripProfessionalRenderer(new MenuColors()),Font=Face(14,false,"Microsoft YaHei UI")};
            for(int i=0;i<labels.Length;i++){
                int k=i;
                var it=m.Items.Add(labels[i],null,(o,e)=>select(k));it.Padding=new Padding(9,5,16,5);
            }
            m.Closed+=(o,e)=>BeginInvoke((Action)(()=>m.Dispose()));
            m.Show(Cursor.Position);
        }
        void SceneMenu(){Choose(new[]{"重命名","复制场景","还原预设","删除场景"},i=>new Action[]{Rename,DuplicateScene,RestoreScene,DeleteScene}[i]());}
        const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
        static bool Startup
        {
            get{try{using(var k=Registry.CurrentUser.OpenSubKey(RunKey))return k!=null && k.GetValue("LumaPanel")!=null;}catch{return false;}}
        }
        bool autostart=Startup;
        void ToggleStartup()
        {
            try{
                using(var k=Registry.CurrentUser.CreateSubKey(RunKey)){
                    if(autostart)k.DeleteValue("LumaPanel",false);
                    else k.SetValue("LumaPanel","\""+Application.ExecutablePath+"\" --tray");
                }
                autostart=Startup;Invalidate();
            }catch(Exception e){Toast(e.Message);}
        }
    }
}
