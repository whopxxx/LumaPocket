using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.ComponentModel;

namespace Luma
{
    // One reusable premultiplied DIB. Windows skips the transparent pixels in hit testing.
    internal sealed class PetSurface : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)] struct Header
        {
            public int Length,Width,Height;
            public ushort Planes,Depth;
            public int Compression,Bytes,X,Y,Colors,Important;
        }
        [StructLayout(LayoutKind.Sequential,Pack=1)] struct Blend
        {
            public byte Op,Flags,Opacity,Alpha;
        }
        [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr source);
        [DllImport("gdi32.dll")]static extern IntPtr CreateDIBSection(IntPtr dc,ref Header header,uint mode,out IntPtr bits,IntPtr memory,uint offset);
        [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
        [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
        [DllImport("user32.dll",SetLastError=true)]static extern bool UpdateLayeredWindow(IntPtr window,IntPtr screen,ref Point dest,ref Size size,IntPtr dc,ref Point origin,int color,ref Blend blend,int flags);
        IntPtr dc,dib,old;
        public Bitmap Image {get; private set;}
        public PetSurface(int w,int h)
        {
            try{
                dc=CreateCompatibleDC(IntPtr.Zero);
                var header=new Header{Length=Marshal.SizeOf(typeof(Header)),Width=w,Height=-h,Planes=1,Depth=32};
                IntPtr bits;
                dib=CreateDIBSection(dc,ref header,0,out bits,IntPtr.Zero,0);
                if(dc==IntPtr.Zero||dib==IntPtr.Zero||bits==IntPtr.Zero)throw new Win32Exception();
                old=SelectObject(dc,dib);
                Image=new Bitmap(w,h,w*4,PixelFormat.Format32bppPArgb,bits);
            }catch{Dispose();throw;}
        }
        public void Present(IntPtr handle,Point at)
        {
            var blend=new Blend{Opacity=255,Alpha=1};
            var size=Image.Size;var origin=Point.Empty;
            if(!UpdateLayeredWindow(handle,IntPtr.Zero,ref at,ref size,dc,ref origin,0,ref blend,2))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }
        public void Dispose()
        {
            if(Image!=null){Image.Dispose();Image=null;}
            if(old!=IntPtr.Zero){SelectObject(dc,old);old=IntPtr.Zero;}
            if(dib!=IntPtr.Zero){DeleteObject(dib);dib=IntPtr.Zero;}
            if(dc!=IntPtr.Zero){DeleteDC(dc);dc=IntPtr.Zero;}
        }
    }

    internal sealed partial class DesktopPet:Form
    {
        readonly Settings config;
        readonly BuddyLife life;
        readonly Action touch,home,save;
        readonly Func<Point,bool> dropped;
        PetSurface surface;
        Point start,origin;
        bool moving,shifted;
        DateTime showUntil;
        string said;
        int lastFrame=-1;
        public bool Animating {get;private set;}
        public DesktopPet(Settings cfg,BuddyLife buddy,Action onClick,Action onHome,Action persist,Func<Point,bool> onDrop,ContextMenuStrip menu)
        {
            config=cfg;life=buddy;touch=onClick;home=onHome;save=persist;dropped=onDrop;
            AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.None;
            StartPosition=FormStartPosition.Manual;ShowInTaskbar=false;TopMost=true;
            Text="Luma · 口袋伙伴";ContextMenuStrip=menu;
            Cursor=Cursors.SizeAll;
            SetStyle(ControlStyles.StandardDoubleClick,true);
        }
        protected override bool ShowWithoutActivation{get{return true;}}
        protected override CreateParams CreateParams{
            get{
                var p=base.CreateParams;
                p.ExStyle|=0x80000|0x80|0x08000000; // Layered, tool window, no activate
                return p;
            }
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing){
                if(surface!=null){surface.Dispose();surface=null;}
                if(ContextMenuStrip!=null){var menu=ContextMenuStrip;ContextMenuStrip=null;menu.Dispose();}
            }
            base.Dispose(disposing);
        }
        public void Place(Point? at)
        {
            var b=config.Buddy;
            int n=b.DesktopSize;
            int w=Math.Max(258,n+4),h=n+76;
            if(surface!=null)surface.Dispose();
            surface=new PetSurface(w,h);
            Size=surface.Image.Size;
            if(at.HasValue)Location=new Point(at.Value.X-w/2,at.Value.Y-h+n/2);
            else if(b.DesktopX!=int.MinValue && b.DesktopY!=int.MinValue)
                Location=new Point(Math.Max(-99999,Math.Min(99999,b.DesktopX)),Math.Max(-99999,Math.Min(99999,b.DesktopY)));
            else{
                var area=Screen.FromPoint(Cursor.Position).WorkingArea;
                Location=new Point(area.Right-w-28,area.Bottom-h-16);
            }
            Fit();
        }
        void Fit(){
            var area=Screen.FromRectangle(Bounds).WorkingArea;
            Left=Math.Max(area.Left,Math.Min(Left,area.Right-Width));
            Top=Math.Max(area.Top,Math.Min(Top,area.Bottom-Height));
        }
        public void Follow(Point pointer){
            Location=new Point(pointer.X-Width/2,pointer.Y-Height+config.Buddy.DesktopSize/2);
        }
        public void Remember(){
            config.Buddy.DesktopX=Left;config.Buddy.DesktopY=Top;save();
        }
        public void RenderPet(bool force)
        {
            if(surface==null || IsDisposed)return;
            int f=Renderer.Frame(DateTime.Now);
            var look=config.Buddy.Look;
            var pose=BuddyPose.At(look,BuddyPose.Seconds,life.Mood,life.Motion,life.Progress);
            Animating=pose.Busy&&!config.Slow&&(look.Girl>=0||look.Portrait>=0);
            if(!force && !Animating && f==lastFrame)return;
            lastFrame=f;
            var line=life.VisibleLine(config);
            if(said!=line){said=line;showUntil=DateTime.UtcNow.AddSeconds(6);}
            int n=config.Buddy.DesktopSize;
            using(var g=Graphics.FromImage(surface.Image)){
                g.Clear(Color.Transparent);g.SmoothingMode=SmoothingMode.AntiAlias;
                if(DateTime.UtcNow<showUntil && !string.IsNullOrEmpty(said)){
                    using(var path=Studio.Round(3,2,Width-6,55,14))
                    using(var b=new SolidBrush(Art.A(0x211e30,242))){
                        g.FillPath(b,path);
                        g.FillPolygon(b,new[]{new Point(Width/2-9,56),new Point(Width/2,66),new Point(Width/2+9,56)});
                    }
                    var glyphs=new System.Globalization.StringInfo(said);
                    int count=glyphs.LengthInTextElements;
                    if(count<=15)Renderer.Label(g,said,11,19,Width-22,19,Color.White,"Microsoft YaHei UI",true);
                    else for(int i=0;i<2;i++){
                        int first=(count+1)/2;
                        string part=i==0?glyphs.SubstringByTextElements(0,first):glyphs.SubstringByTextElements(first);
                        Renderer.Label(g,part,11,8+22*i,Width-22,17,Color.White,"Microsoft YaHei UI",true);
                    }
                }
                g.TranslateTransform((Width-n)/2,Height-n-2);
                int room=Math.Max(0,Math.Min(12,(Width-n)/2-2));
                g.TranslateTransform(pose.X*room/110f,0);
                pose.Paint(g,config.Buddy.Look,n,f,true);
            }
            surface.Present(Handle,Location);
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if(e.Button!=MouseButtons.Left)return;
            if(e.Clicks==2){moving=false;Capture=false;home();return;}
            moving=true;shifted=false;origin=Location;start=Cursor.Position;Capture=true;
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if(!moving)return;
            Point p=Cursor.Position;
            int x=p.X-start.X,y=p.Y-start.Y;
            if(!shifted && Math.Abs(x)+Math.Abs(y)<5)return;
            shifted=true;Location=new Point(origin.X+x,origin.Y+y);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if(!moving || e.Button!=MouseButtons.Left)return;
            moving=false;Capture=false;
            if(!shifted){touch();return;}
            if(dropped(Cursor.Position))return;
            Fit();Remember();
        }
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if(!Capture && moving && Control.MouseButtons!=MouseButtons.None)moving=false;
        }
    }
}
