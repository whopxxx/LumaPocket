using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Diagnostics;
namespace Luma
{
    class Check
    {
        static void MakeIcon()
        {
            int[] sizes={16,24,32,48,64,128,256};
            using(var io=new BinaryWriter(File.Create("assets/Luma.ico")))
            {
                io.Write((short)0);io.Write((short)1);io.Write((short)sizes.Length);
                io.BaseStream.Position=6+16*sizes.Length;
                for(int i=0;i<sizes.Length;i++){
                    int n=sizes[i];
                    using(var b=new Bitmap(n,n))
                    using(var g=Graphics.FromImage(b))
                    using(var ms=new MemoryStream())
                    {
                        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        using(var brush=new SolidBrush(Art.C(0x1c2119)))g.FillEllipse(brush,0,0,n,n);
                        Studio.Mark(g,.065f*n,.065f*n,.87f*n);
                        b.Save(ms,ImageFormat.Png);
                        int position=(int)io.BaseStream.Position;
                        io.BaseStream.Position=6+i*16;
                        io.Write((byte)n);io.Write((byte)n);io.Write((short)0);io.Write((short)1);
                        io.Write((short)32);io.Write((int)ms.Length);io.Write(position);
                        io.BaseStream.Position=position;io.Write(ms.ToArray());
                    }
                }
            }
        }
        [STAThread]
        static void Main(string[] args){
            try{Run(args);}
            catch(Exception ex){Console.Error.WriteLine(ex.Message);Console.Error.WriteLine(ex.StackTrace);Environment.ExitCode=1;}
        }
        static void Run(string[] args){
            if(args.Length==1 && args[0]=="--live-test"){Live();return;}
            if(args.Length==1 && args[0]=="--motion-test"){Motion();return;}
            if(args.Length==1 && args[0]=="--preflight"){
                System.Windows.Forms.Application.EnableVisualStyles();
                var local=Settings.Load();
                Console.WriteLine("v3 config - scenes="+local.Scenes.Count+" index="+local.Index+" brightness="+local.Brightness+" output="+local.Output+" hearts="+local.Hearts);
                local.Output=false;
                using(var token=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset))
                using(var trial=new Studio(local,token,false))trial.CheckStartup();
                return;
            }
            if(args.Length==1 && args[0]=="--buddy-test"){BuddyTest();return;}
            System.Windows.Forms.Application.EnableVisualStyles();
            MakeIcon();Hero.Build();WalkPreview.Build();WalkPreview.Build(true);WalkPreview.Duet();WalkPreview.Examples();
            var clock=new DateTime(2026,12,23,16,28,43);
            using(var st=new Stats())
            using(var r=new Renderer())
            using(var b=new Bitmap(996,504))
            using(var g=Graphics.FromImage(b))
            {
                g.Clear(Color.FromArgb(30,31,34));
                st.Values=new double[]{26,53,18,46,21,67,3145728,12876,35120,62,2430,36,16,2,50};
                st.Samples=48;
                for(int j=0;j<48;j++)st.History[0,j]=.3+Math.Sin(j*1.23)*.16 + Math.Sin(j*.6)*.125+(j%9==4?.38:0);
                for(int i=0;i<6;i++){
                    var s=Scene.Preset(i);
                    s.Validate();
                    r.Render(s,st,clock);
                    var jpeg=r.Jpeg(false);
                    using(var ms=new MemoryStream(jpeg))
                    using(var f=Image.FromStream(ms))if(f.Width!=240||f.Height!=320)throw new Exception("rotation");
                    Console.WriteLine("{0} {1} B  {2}",s.Name,jpeg.Length,string.Join(" ",s.Layers.Select(l=>l.Bounds.ToString())));
                    g.DrawImageUnscaled(r.Image,9+(i%3)*330,7+(i/3)*250);
                }
                b.Save("assets/scenes.png",ImageFormat.Png);
                Extras.Build(st,r,clock);
            }
            var settings=new Settings();
            for(int i=0;i<6;i++)settings.Scenes.Add(Scene.Preset(i));
            using(var wake=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset))
            using(var ui=new Studio(settings,wake,true))ui.CheckEditor();
            var demo=new Settings();
            for(int i=0;i<6;i++)demo.Scenes.Add(Scene.Preset(i));
            using(var wake=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset))
            using(var ui=new Studio(demo,wake,true))ui.CheckLibrary();
            var play=new Settings();for(int i=0;i<6;i++)play.Scenes.Add(Scene.Preset(i));
            using(var wake=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset))
            using(var ui=new Studio(play,wake,true))ui.CheckBuddies();
            FullBodyCheck.Run();
            try{Console.WriteLine(PanelUsb.Probe());}catch(Exception e){Console.WriteLine(e.Message);}
        }
        static void BuddyTest()
        {
            var cfg=Settings.Load();
            if(!cfg.Output)throw new InvalidOperationException("投屏已暂停");
            Console.WriteLine("Scenes="+cfg.Scenes.Count+", Index="+cfg.Index+", Brightness="+cfg.Brightness+", Hearts="+cfg.Hearts);
            var original=cfg.Buddy.Look.Copy();
            using(var stats=new Stats())
            using(var game=new Arcade())
            using(var device=new PanelUsb())
            using(var r=new Renderer()){
                stats.Sample(cfg.Current);
                int count=0;var sw=Stopwatch.StartNew();
                device.Open();
                try{
                    cfg.Buddy.Look.Dress(3);cfg.Buddy.Look.Room=1;
                    game.Life.Chat(cfg,"摘星星");
                    for(int i=0;i<12;i++){
                        if(i==6)cfg.Buddy.Look.DressAnime(3);
                        game.Redraw(cfg);device.Send(game.Screen.Jpeg(cfg.Flip),cfg.Brightness);
                        count++;System.Threading.Thread.Sleep(205);
                    }
                    cfg.Buddy.Look=original.Copy();cfg.Buddy.Look.Motion=1;
                    cfg.Buddy.Look.DressAnime(3);game.Life.Perform(1);
                    for(int i=0;i<24;i++){
                        game.Redraw(cfg);device.Send(game.Screen.Jpeg(cfg.Flip),cfg.Brightness);
                        count++;System.Threading.Thread.Sleep(114);
                    }
                    game.Life.Begin(cfg);
                    cfg.Buddy.Look.Dress(0);game.Open(1,cfg);game.SelectGame(1);game.Toggle();
                    for(int i=0;i<24;i++){
                        if(i==4 || i==9)game.PlayKey(System.Windows.Forms.Keys.Space);
                        game.Step(cfg);game.Redraw(cfg);device.Send(game.Screen.Jpeg(cfg.Flip),cfg.Brightness);
                        count++;System.Threading.Thread.Sleep(92);
                    }
                    var overlay=Library.Decorated(25);
                    r.Companion=cfg.Buddy.Look;
                    for(int i=0;i<6;i++){
                        if(i==3)overlay=Library.Decorated(29);
                        r.Render(overlay,stats,DateTime.Now);device.Send(r.Jpeg(cfg.Flip),cfg.Brightness);
                        count++;System.Threading.Thread.Sleep(185);
                    }
                }finally{
                    r.Companion=original;stats.Sample(cfg.Current);
                    r.Render(cfg.Current,stats,DateTime.Now);device.Send(r.Jpeg(cfg.Flip),cfg.Brightness);
                }
                Console.WriteLine("USB OK - {0} frames plus restore, {1} ms",count,sw.ElapsedMilliseconds);
            }
        }
        static void Motion()
        {
            var cfg=Settings.Load();
            if(!cfg.Output)throw new InvalidOperationException("当前未开启投屏");
            Console.WriteLine("Saved state: "+cfg.Scenes.Count+" scenes, "+cfg.Current.Name+", brightness "+cfg.Brightness);
            using(var device=new PanelUsb())
            using(var r=new Renderer())
            using(var stats=new Stats()){
                var a=new Arcade();
                int count=0;
                var s=Library.Decorated(0);
                stats.Sample(s);
                device.Open();
                try{
                    var sw=Stopwatch.StartNew();
                    for(int i=0;i<16;i++){
                        if(i%4==0)stats.Sample(s);
                        r.Render(s,stats,DateTime.Now);
                        device.Send(r.Jpeg(cfg.Flip),cfg.Brightness);count++;
                        System.Threading.Thread.Sleep(240);
                    }
                    for(int i=0;i<10;i++){
                        a.Redraw(cfg);
                        device.Send(a.Screen.Jpeg(cfg.Flip),cfg.Brightness);count++;
                        System.Threading.Thread.Sleep(240);
                    }
                    a.Open(1,cfg);a.Toggle();
                    for(int i=0;i<44;i++){
                        if(i%9==0)a.Move(i%2==0?1:-1);
                        a.Step(cfg);a.Redraw(cfg);
                        device.Send(a.Screen.Jpeg(cfg.Flip),cfg.Brightness);count++;
                        System.Threading.Thread.Sleep(94);
                    }
                    Console.WriteLine("USB OK: "+count+" motion frames, "+sw.ElapsedMilliseconds+" ms");
                }finally{
                    a.Dispose();
                    stats.Sample(cfg.Current);
                    r.Render(cfg.Current,stats,DateTime.Now);
                    device.Send(r.Jpeg(cfg.Flip),cfg.Brightness);
                }
            }
        }
        static void Live()
        {
            try{
                Console.WriteLine(PanelUsb.Probe());
                var scene=Scene.Preset(0);
                using(var device=new PanelUsb())
                using(var r=new Renderer())
                using(var st=new Stats()){
                    st.Sample(scene);
                    System.Threading.Thread.Sleep(300);
                    device.Open();
                    for(int i=1;i<=18;i++){
                        st.Sample(scene);
                        r.Render(scene,st,DateTime.Now);
                        byte[] frame=r.Jpeg(false);
                        var timer=System.Diagnostics.Stopwatch.StartNew();
                        device.Send(frame,25);
                        Console.WriteLine("Frame {0:D2}   {1} B   USB {2} ms",i,frame.Length,timer.ElapsedMilliseconds);
                        System.Threading.Thread.Sleep(1000);
                    }
                }
            }catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}
        }
    }

    internal partial class Studio
    {
        internal void CheckEditor()
        {
            using(var canvas=new Bitmap(W,H))
            using(var dc=Graphics.FromImage(canvas))
            {
                Action paint=()=>{dc.ResetTransform();PaintStudio(dc);};
                Action<int,int> click=(x,y)=>{paint();var hit=Target(new Point(x,y));if(hit==null)throw new Exception("Missing button");hit.Click();};
                click(84,240);
                if(config.Index!=1)throw new Exception("scene selection");
                click(996,94);
                click(951,209);
                if(selected==null)throw new Exception("layer selection");
                click(1100,298);
                if(selected.Style!=3)throw new Exception("style selection");
                paint();
                canvas.Save("dist/layer-test.png",ImageFormat.Png);
                CopyLayer();
                int count=S.Layers.Count;
                DeleteLayer();
                History(true);
                if(S.Layers.Count!=count)throw new Exception("undo");
                History(false);
                if(S.Layers.Count!=count-1)throw new Exception("redo");
                click(1106,94);
                paint();canvas.Save("dist/device-test.png",ImageFormat.Png);
                SwitchScene(0);
                Add("metric");
                start=new Point(100,100);
                moving=true; startX=selected.X; startY=selected.Y;
                int prev=selected.X;
                OnMouseMove(new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,X+192,Y+160,0));
                EndDrag();
                if(selected.X!=prev+20)throw new Exception("move layer");
                selected.Hidden=true;
                Edit(()=>selected.X=-50);
                S.Validate();
                S.Shade=100;
                S.LoadPhoto("assets/scenes.png");
                if(S.Shade!=0)throw new Exception("photo hidden");
                string path="dist/test.luma.json";
                Settings.Export(path,S);
                var imported=Settings.Import(path);
                if(imported.Photo!=S.Photo || imported.Layers.Count!=S.Layers.Count)throw new Exception("import");
                File.Delete(path);
                var ser=new System.Web.Script.Serialization.JavaScriptSerializer();
                var options=ser.Deserialize<Settings>(ser.Serialize(config));
                if(options.Scenes.Count!=6 || options.Current.Photo!=S.Photo)throw new Exception("save");
                foreach(var s in options.Scenes){
                    s.Validate();
                    for(int n=0;n<4;n++){
                        s.Font=n;s.Twelve=n%2==0;
                        render.Render(s,stats,DateTime.Now);
                    }
                }
                var stress=new Scene{Name="边界检查",Solid=0x274354,Accent=Lime};
                var metric=stress.Add("metric",0,0,8,-1,6,3);
                foreach(int size in new int[]{8,15,24,50,78,110})
                foreach(double v in new double[]{-1,0,1,90,12876,1048576,189000000}){
                    metric.Size=size;
                    stats.Values[6]=v;
                    render.Render(stress,stats,DateTime.Now);
                    if((render.Image.GetPixel(319,239).ToArgb()&0xffffff)!=stress.Solid)throw new Exception("solid fill");
                }
                for(int i=0;i<Stats.Names.Length;i++)
                for(int j=0;j<4;j++){
                    metric.Source=i;metric.Style=j;
                    render.Render(stress,stats,DateTime.Now);
                }
                var bad=stress.Copy();bad.Layers[0].Source=-1;
                try{bad.Validate();throw new Exception("invalid source accepted");}catch(InvalidDataException){}
                Console.WriteLine("OK - small arcs, all metrics and styles, solid fill, invalid source");
                Console.WriteLine("OK - select, move, undo, redo, import, export, settings, font variants");
            }
        }
    }
}
