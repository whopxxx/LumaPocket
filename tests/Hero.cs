using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace Luma
{
    // The README art uses the same mark, screen and character as Studio.
    internal static class Hero
    {
        const int W=1600,H=480;
        public static void Build()
        {
            Directory.CreateDirectory("assets");
            using(var art=new Bitmap(W*2,H*2))
            using(var output=new Bitmap(W,H,PixelFormat.Format24bppRgb))
            {
                using(var g=Graphics.FromImage(art))
                {
                    g.ScaleTransform(2,2);
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    g.Clear(Art.C(0x151619));
                    Light(g,1020,34,670,480,0x8f9981,78);
                    Light(g,1470,199,420,380,0xb8aed7,53);
                    Studio.Mark(g,93,154,105);
                    Type(g,"LumaPocket",221,207,516,0xf7f8f2,true);
                    Type(g,"Custom dashboards & desktop companions",99,296,638,0xbfc1c6,false);
                    Cable(g);
                    Device(g);
                    Companion(g);
                }
                using(var g=Graphics.FromImage(output))
                using(var a=new ImageAttributes())
                {
                    a.SetWrapMode(WrapMode.TileFlipXY);
                    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                    g.DrawImage(art,new Rectangle(0,0,W,H),0,0,W*2,H*2,GraphicsUnit.Pixel,a);
                }
                output.Save("assets/hero.png",ImageFormat.Png);
            }
        }

        static void Type(Graphics g,string text,float x,float y,float width,int rgb,bool bold)
        {
            using(var font=new Font("Inter",100,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
            using(var family=font.FontFamily)
            using(var type=new GraphicsPath(FillMode.Winding))
            using(var brush=new SolidBrush(Art.C(rgb)))
            using(var format=StringFormat.GenericTypographic)
            {
                type.AddString(text,family,(int)font.Style,100,PointF.Empty,format);
                var box=type.GetBounds();
                float scale=width/box.Width;
                var state=g.Save();
                g.TranslateTransform(x,y);
                g.ScaleTransform(scale,scale);
                g.TranslateTransform(-box.Left,-box.Top-box.Height/2);
                g.FillPath(brush,type);
                g.Restore(state);
            }
        }

        static void Light(Graphics g,float x,float y,float w,float h,int rgb,int opacity)
        {
            using(var p=new GraphicsPath())
            {
                p.AddEllipse(x-w,y-h,w*2,h*2);
                using(var b=new PathGradientBrush(p))
                {
                    b.CenterColor=Art.A(rgb,opacity);
                    b.SurroundColors=new[]{Art.A(rgb,0)};
                    b.SetSigmaBellShape(1);
                    g.FillPath(b,p);
                }
            }
        }

        static void Case(Graphics g,float border,float y,int top,int bottom)
        {
            float w=200+border,h=150+border;
            using(var p=Studio.Round(-w,y-h,w*2,h*2,7+border*.83f))
            using(var b=new LinearGradientBrush(new PointF(0,y-h-1),new PointF(0,y+h+1),Art.C(top),Art.C(bottom)))
                g.FillPath(b,p);
        }

        static void Device(Graphics g)
        {
            var state=g.Save();
            g.TranslateTransform(1081,231);
            g.RotateTransform(-5);
            for(int i=54;i>=0;i-=2)
            {
                float w=217+i,h=164+i;
                using(var p=Studio.Round(-w,21-h,2*w,2*h,26+i))
                using(var b=new SolidBrush(Art.A(0,2+(54-i)/3)))g.FillPath(b,p);
            }
            Case(g,20,10,0x515558,0x070809);
            Case(g,20,1,0x858889,0x36383d);
            Case(g,19,1,0x393b3b,0x15161a);
            Case(g,16,1,0x050608,0x4e4f50);
            Case(g,15,1,0x131519,0x101113);
            Case(g,2,0,0x000000,0x272932);
            using(var st=new Stats())
            using(var render=new Renderer())
            {
                st.Values[0]=26;st.Values[1]=53;st.Values[3]=46;
                render.Render(Scene.Preset(0),st,new DateTime(2026,12,23,16,28,43));
                var crop=g.Save();
                using(var p=Studio.Round(-200,-150,400,300,6))g.SetClip(p);
                g.DrawImage(render.Image,-200,-150,400,300);
                g.Restore(crop);
            }
            Light(g,0,160,17,10,0xbfff75,75);
            Art.Dot(g,Art.C(0xc0ef85),0,160,1.9f);
            g.Restore(state);
        }

        static void Cable(Graphics g)
        {
            using(var wire=new GraphicsPath())
            {
                wire.AddBezier(1227,127,1441,140,1369,-40,1620,-20);
                var state=g.Save();
                g.TranslateTransform(0,10);
                for(int i=42;i>=14;i-=2)
                    using(var pen=new Pen(Art.A(0,2+(42-i)/2),i))g.DrawPath(pen,wire);
                g.TranslateTransform(0,-10);
                using(var p=new Pen(Art.C(0x08090a),17))g.DrawPath(p,wire);
                g.TranslateTransform(0,-1);
                using(var p=new Pen(Art.C(0x17181a),13))g.DrawPath(p,wire);
                g.TranslateTransform(0,-3);
                using(var p=new Pen(Art.C(0x303335),6))g.DrawPath(p,wire);
                g.TranslateTransform(0,-1);
                using(var p=new Pen(Art.C(0x494c4f),2))g.DrawPath(p,wire);
                g.Restore(state);
            }
        }

        static void Spark(Graphics g,int x,int y,float size,int color)
        {
            var state=g.Save();
            g.TranslateTransform(x,y);
            g.RotateTransform(10);
            g.ScaleTransform(size*.8f,size);
            using(var p=new GraphicsPath())
            using(var b=new SolidBrush(Art.C(color)))
            {
                p.AddBezier(0,-1,.16f,-.26f,.19f,-.22f,1,0);
                p.AddBezier(1,0,.19f,.22f,.16f,.26f,0,1);
                p.AddBezier(0,1,-.16f,.26f,-.19f,.22f,-1,0);
                p.AddBezier(-1,0,-.19f,-.22f,-.16f,-.26f,0,-1);
                g.FillPath(b,p);
            }
            g.Restore(state);
        }

        static void Companion(Graphics g)
        {
            Spark(g,1519,244,19,0xc0ef85);
            Spark(g,1540,219,9,0xfff8cb);
            Spark(g,1348,62,12,0xfff8cb);
            Light(g,1393,426,142,23,0,165);
            Light(g,1395,251,158,172,0xd4c4f6,48);
            g.TranslateTransform(1235,115);
            Anime.Draw(g,0,320,3,0,-1,-1,-1);
        }
    }
}
