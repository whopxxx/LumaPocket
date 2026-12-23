using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Luma
{
    internal static class Wallpapers
    {
        static readonly string[] Classic = {
            "霓虹落日", "雨巷灯市", "森间流萤", "雪峰晨曦", "靛海白浪", "荧光水母",
            "深蓝鲸影", "极光之境", "包豪斯", "赤沙风谷", "星环漫游", "竹影月窗"
        };
        public static readonly string[] Names = Classic.Concat(Postcards.Names).Concat(Rooms.Names).ToArray();
        public static readonly int[] Accents = {
            0xff82c5, 0xffb073, 0xc7f794, 0xffcba4, 0xff987d, 0xed9eff,
            0x79e6ee, 0x86ffcf, 0xffbb49, 0xffc484, 0xe8bbff, 0xeada9c
        };

        public const int CoverStart=64;
        public static bool Valid(int id){return id>=-1 && (id<Names.Length || id>=CoverStart && id<CoverStart+Showcase.Names.Length);}
        public static Bitmap Paint(int id)
        {
            if(id>=CoverStart)return Showcase.Paint(id-CoverStart);
            if (id < 0 || id >= Names.Length) throw new ArgumentOutOfRangeException("id");
            int index=id-Classic.Length;
            if(index>=Postcards.Names.Length)return Rooms.Paint(index-Postcards.Names.Length);
            if(index>=0)return Postcards.Paint(index);
            var bmp = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
            var rnd = new Random(155 + id);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                switch (id)
                {
                    case 0: Neon(g, rnd); break;
                    case 1: Night(g, rnd); break;
                    case 2: Grove(g, rnd); break;
                    case 3: Summit(g, rnd); break;
                    case 4: Sea(g, rnd); break;
                    case 5: Medusa(g, rnd); break;
                    case 6: Whale(g, rnd); break;
                    case 7: Aurora(g, rnd); break;
                    case 8: Bauhaus(g); break;
                    case 9: Dunes(g, rnd); break;
                    case 10: Saturn(g, rnd); break;
                    case 11: Bamboo(g, rnd); break;
                }
            }
            if (id != 1) Grain(bmp, rnd, id == 4 || id == 8 || id == 9 || id == 11 ? 10 : 4);
            return bmp;
        }

        static void Grain(Bitmap bmp, Random rnd, int strength)
        {
            var data = bmp.LockBits(new Rectangle(0, 0, 320, 240), ImageLockMode.ReadWrite, bmp.PixelFormat);
            try
            {
                var px = new byte[320 * 240 * 4];
                Marshal.Copy(data.Scan0, px, 0, px.Length);
                for (int i = 0; i < px.Length; i += 4)
                {
                    int n = rnd.Next(-strength, strength + 1);
                    for (int k = i; k < i + 3; k++)
                        px[k] = (byte)Math.Max(0, Math.Min(255, px[k] + n));
                }
                Marshal.Copy(px, 0, data.Scan0, px.Length);
            }
            finally { bmp.UnlockBits(data); }
        }

        static Color C(int color) { return Art.C(color); }
        static Color A(int color, int a) { return Art.A(color, a); }
        static void Box(Graphics g, int c, float x, float y, float w, float h)
        { Art.Rect(g, C(c), x, y, w, h); }
        static void Dot(Graphics g, int c, float x, float y, float r)
        { Art.Dot(g, C(c), x, y, r); }
        static void Line(Graphics g, int c, float w, float x, float y, float xx, float yy)
        { Art.Line(g, C(c), w, x, y, xx, yy); }
        static void Poly(Graphics g, int c, params float[] xy)
        {
            var p = new PointF[xy.Length / 2];
            for (int i = 0; i < p.Length; i++) p[i] = new PointF(xy[i*2], xy[i*2+1]);
            using (var b = new SolidBrush(C(c))) g.FillPolygon(b, p);
        }
        static void Shade(Graphics g, int y1, int y2, int c1, int c2, int alpha = 255)
        {
            using (var b = new LinearGradientBrush(new Point(0,y1-1), new Point(0,y2+1), A(c1,alpha), C(c2)))
            {
                b.WrapMode=WrapMode.TileFlipY;
                g.FillRectangle(b, 0, y1, 320, y2-y1);
            }
        }
        static void Halo(Graphics g, int c, int a, float x, float y, float w, float h)
        {
            using (var p = new GraphicsPath())
            {
                p.AddEllipse(x-w,y-h,2*w,2*h);
                using (var b = new PathGradientBrush(p))
                {
                    b.CenterColor = A(c,a);
                    b.SurroundColors = new[]{ A(c,0) };
                    b.Blend = new Blend { Positions = new[]{0f,.45f,.8f,1f}, Factors = new[]{0f,.16f,.54f,1f} };
                    g.FillPath(b,p);
                }
            }
        }
        static void Stars(Graphics g, Random rnd, int count, int height)
        {
            for (int i=0; i<count; i++)
            {
                int x=rnd.Next(320), y=rnd.Next(height);
                Art.Dot(g,A(0xe5f7ff,rnd.Next(60,197)),x,y,(float)rnd.NextDouble()*.65f+.22f);
                if (i%54==0 && x>178)
                {
                    Line(g,0xffffff,.65f,x-2,y,x+2,y);
                    Line(g,0xffffff,.65f,x,y-3,x,y+3);
                }
            }
        }
        static void Birds(Graphics g,int x,int y,int c)
        {
            using (var p = new Pen(C(c),1.2f))
                for (int j=0;j<5;j++)
                {
                    float u=x+j*11, v=y+(j==2?4:0)-j*4, s=j%2==0?4:6;
                    g.DrawBezier(p,u-s,v-2,u-2,v-1,u-1,v-1,u,v+1);
                    g.DrawBezier(p,u,v+1,u+2,v-1,u+4,v-2,u+s,v-2);
                }
        }

        static void Neon(Graphics g, Random rnd)
        {
            Shade(g,0,93,0x090728,0x552080);
            Shade(g,93,148,0x552080,0xff537d);
            Halo(g,0xef269e,188,235,98,139,95);
            Stars(g,rnd,197,105);
            Halo(g,0xff7535,236,237,92,89,104);
            // Parallel cuts widen toward the bottom of the solar disc.
            using (var sun = new LinearGradientBrush(new Point(0,36),new Point(0,144),C(0xffef79),C(0xff167e)))
            {
                var keep=g.Save();
                using (var disc=new GraphicsPath())
                {
                    disc.AddEllipse(184,36,106,106);
                    g.SetClip(disc);
                    g.FillRectangle(sun,180,35,114,39);
                    for (int j=0;j<9;j++) g.FillRectangle(sun,180,75+j*8,114,6.9f-.73f*j);
                }
                g.Restore(keep);
            }
            for (int j=0;j<3;j++)
            {
                int color=new[]{0x742579,0x371453,0x1c0e40}[j];
                float y=119+j*11;
                for (int x=-12;x<350;)
                {
                    int z=x+rnd.Next(7,33);
                    float h=121+j*10+(float)Math.Sin(x*.047+j)*5-
                            (float)Math.Abs(x-228)*.06f+rnd.Next(-9,10);
                    Poly(g,color,x,y,z,h,z,150,x,150);
                    Art.Line(g,A(0xff51cf,137),.8f,x,y,z,h);
                    if (y>h) Poly(g,new[]{0xa23584,0x5d1f72,0x311458}[j],z,h,x,y,x+9,y+5);
                    x=z; y=h;
                }
            }
            Shade(g,148,240,0x3b1174,0x070821);
            Halo(g,0xfe2ec0,200,230,148,102,28);
            for (int j=-22;j<24;j++)
                Art.Line(g,A(0xdf43fd,152),.76f,212+j*7,149,212+j*57,239);
            foreach (int y in new[]{149,151,154,158,164,173,187,210})
                Art.Line(g,A(0xf348e5,175),.85f,0,y,320,y);
            for (int j=0;j<125;j++)
            {
                int y=rnd.Next(149,175), x=236+rnd.Next(-36,36);
                Art.Rect(g,A(0xff9b8a,rnd.Next(30,160)),x,y,rnd.Next(2,17),.65f);
            }
            // Two windblown palm silhouettes frame the shoreline.
            Palm(g,rnd,27,169,47,111,32);
            Palm(g,rnd,294,168,303,116,23);
            Shade(g,160,227,0x0b0827,0x0b0827,0);
            Box(g,0x0b0827,0,227,320,13);
        }

        static void Palm(Graphics g, Random rnd,int x,int y,int a,int b,int size)
        {
            const int c=0x100a2b;
            Poly(g,c,x-4,y,x+3,y,x+(a-x)*.35f,y-(y-b)*.51f,a+1,b,a-1,b,x+(a-x)*.24f,y-(y-b)*.52f);
            for (int j=0;j<10;j++)
            {
                float dx=(j%2==0?-1:1)*size*(.32f+(float)rnd.NextDouble()*.78f);
                float dy=size*(-.69f+j*.135f);
                for (int k=0;k<31;k++)
                {
                    float t=k/30f, u=a+t*dx, v=b+dy*t-size*t*(1-t);
                    float h=size*(.1f+(float)rnd.NextDouble()*.24f)*(1-t);
                    Line(g,c,1.36f,u,v,u+dx*.13f,v+h);
                }
            }
        }

        static void Night(Graphics g,Random rnd)
        {
            g.SmoothingMode=SmoothingMode.None;
            Shade(g,0,154,0x100f39,0x903678);
            Halo(g,0xff5d90,155,213,118,116,90);
            Stars(g,rnd,95,104);
            Dot(g,0xffcdad,234,57,20);
            for (int k=0;k<5;k++) Box(g,0x9f5486,235+rnd.Next(-24,23),66+k*2,rnd.Next(8,31),1);
            for (int i=0;i<40;i++)
            {
                int x=rnd.Next(320), top=rnd.Next(99,140);
                Box(g,0x37225f,x,top,19,156-top);
                Box(g,0x37225f,x+5,top-7,2,9);
                for (int j=top+3;j<148;j+=5)
                    Box(g,rnd.Next(2)==1?0x9765ab:0xff956e,x+4,j,3,2);
            }
            Shade(g,151,240,0x74356b,0x100e2d);
            for (int i=0;i<500;i++)
            {
                int x=rnd.Next(320), y=rnd.Next(152,225);
                Art.Rect(g,A(x>215?0xff8466:x<105?0x4ac6ff:0xf292ce,rnd.Next(13,125)),x,y,rnd.Next(1,15),1);
            }
            for (int j=0;j<2;j++)
            {
                var state=g.Save();
                if (j==1) { g.TranslateTransform(320,0); g.ScaleTransform(-1,1); }
                for (int i=3;i>=0;i--)
                {
                    int x=i*36, top=(j==1?61:105)+i*(j==1?19:9), floor=190-i*11;
                    Box(g,0x161236,x,top,48,floor-top);
                    Box(g,0x0d0b24,x,top-3,53,7);
                    Box(g,0x7e508b,x,top-3,55,2);
                    Box(g,0x4b204c,x+3,top+7,40,11);
                    Box(g,0xff7f61,x+6,top+9,34,6);
                    for (int k=10;k<42;k+=6) Box(g,0x782446,x+k,top+9,2,6);
                    int glow=j==0?0x3baaff:0xff462c;
                    Box(g,glow,x+5,top+24,35,3);
                    for (int k=6;k<38;k+=8)
                        if (floor-top>39) Box(g,j==0?0x344577:0x7a2948,x+k,top+33,5,floor-top-38);
                    if (i<2 && !(i==1 && j==1))
                    {
                        if(j==0 && i==0) top+=10;
                        Box(g,0x0b0a27,x+46,top-23,13,33);
                        Box(g,glow,x+47,top-22,11,31);
                        for (int k=0;k<3;k++) Box(g,0xffdfb8,x+50,top-18+k*9,5,5);
                        Halo(g,glow,149,x+52,top-5,20,34);
                    }
                }
                g.Restore(state);
            }
            for (int i=0;i<2;i++)
            {
                int y=93+i*14;
                using (var p=new Pen(C(0x120c28),1.4f)) g.DrawBezier(p,0,y,107,y+55,213,y+23,320,y-18);
                for (int x=32+i*14;x<320;x+=34)
                {
                    double t=x/320.0;
                    int v=y+8+(int)(165*t*(1-t)*(1-t)+69*t*t*(1-t)-18*t*t*t);
                    Line(g,0x170e2d,1,x,v-4,x,v-8);
                    Halo(g,0xff4c25,235,x,v,17,18);
                    Box(g,0xff5730,x-4,v-4,9,10);
                    Box(g,0xffcf70,x-2,v-4,4,9);
                    Box(g,0x250c23,x-2,v+6,5,2);
                }
            }
            for (int i=0;i<130;i++)
            {
                int x=rnd.Next(320), y=rnd.Next(210);
                Art.Line(g,A(0xe2e0ff,39),1,x,y,x-2,y+5);
            }
            Shade(g,173,240,0x100c29,0x100c29,0);
        }
        static void Grove(Graphics g,Random rnd)
        {
            Shade(g,0,240,0x081726,0x25795e);
            Halo(g,0xaafaa7,192,207,141,138,130);
            for(int j=0;j<4;j++)
            {
                int c=new[]{0x204745,0x183837,0x102b2c,0x091e26}[j];
                for(int i=0;i<11;i++)
                {
                    int x=rnd.Next(-10,318);
                    if(Math.Abs(x-206)<24+j*18) continue;
                    int y=145+j*14+rnd.Next(-7,9), d=rnd.Next(-24,23), w=rnd.Next(2,6)+2*j;
                    Poly(g,c,x-w,y,x+w,y,x+d+w*.32f,-8,x+d-w*.32f,-8);
                    for(int k=0;k<3;k++)
                    {
                        int v=rnd.Next(24,111), u=x+d*(y-v)/y;
                        int a=u+rnd.Next(-36,36);
                        Line(g,c,w*.45f,u,v,a,v-29);
                        for(int p=0;p<12;p++) Dot(g,c,a+rnd.Next(-22,22),v+rnd.Next(-55,-24),rnd.Next(3,13));
                    }
                }
                Poly(g,c,0,127+j*9,80,136+j*8,201,147+j*11,320,132+j*10,320,240,0,240);
            }
            for(int j=0;j<17;j++)
            {
                int x=rnd.Next(203,293);
                using(var b=new SolidBrush(A(0xdafbaa,rnd.Next(3,11))))
                    g.FillPolygon(b,new[]{new Point(x,0),new Point(x+6,0),new Point(x-74,182),new Point(x-109,186)});
            }
            for (int i=0;i<189;i++)
            {
                int u=rnd.Next(320), v=178-Math.Abs(185-u)/6+rnd.Next(-4,11);
                Poly(g,0x0a1e25,u-3,v+6,u+rnd.Next(-8,9),v-rnd.Next(3,14),u+2,v+7);
            }
            for(int i=0;i<100;i++)
            {
                int x=rnd.Next(320),y=rnd.Next(33,214);
                if(x<164&&y<105) continue;
                float k=(float)rnd.NextDouble();
                Halo(g,0xc3fb44,174,x,y,3+10*k,3+10*k);
                Art.Dot(g,A(0xf5ffad,134+(int)(121*k)),x,y,.4f+1.34f*k);
            }
            Shade(g,165,240,0x07191c,0x07191c,0);
        }

        static void Summit(Graphics g, Random rnd)
        {
            Shade(g,0,185,0xc2dcee,0xffefd7);
            Dot(g,0xff9376,249,59,38);
            for(int i=0;i<46;i++)
                Art.Rect(g,A(0xfff7e6,104),rnd.Next(100,320),rnd.Next(45,113),rnd.Next(8,73),rnd.Next(1,4));
            Poly(g,0x829cbb,0,91,60,123,97,108,122,126,167,80,195,109,251,89,320,114,320,196,0,196);
            Poly(g,0xfbf9f1,44,159,129,114,153,116,185,89,197,94,229,50,250,82,261,80,320,132,320,190,0,190);
            Poly(g,0x4d6890,229,50,219,82,222,75,207,110,199,102,188,112,200,96,178,114);
            Poly(g,0x6786ad,229,50,250,82,262,80,320,132,320,179,199,169,239,126,222,125,240,102,231,100,234,79,229,85);
            Poly(g,0xb1c4db,262,80,270,100,278,102,306,140,272,114,251,93,242,84);
            Poly(g,0xffd1af,229,50,202,90,205,81,177,110,184,97,147,130,159,113,185,89,197,94);
            for(int i=0;i<135;i++)
            {
                int x=rnd.Next(111,318),y=(int)(72+Math.Abs(x-228)*.7)+rnd.Next(0,58);
                Art.Line(g,A(i%2==0?0xfffcf6:0x375c83,rnd.Next(33,114)),rnd.Next(1,4),x,y,x+(x-228)*.16f-6,y+rnd.Next(4,19));
            }
            for(int j=0;j<3;j++)
            {
                int c=new[]{0x425e80,0x243e59,0x10283b}[j];
                for(int x=0;x<329;x+=2)
                {
                    int y=(int)(136+j*23-20*Math.Cos(x*.018+j*1.7)),h=rnd.Next(4,9+j*8);
                    Box(g,c,x,y,3,240-y);
                    Poly(g,c,x-h*.2f,y+4,x,y-h,x+h*.2f,y+4);
                }
            }
            Birds(g,183,39,0x32415a);
            Shade(g,169,240,0x10283b,0x10283b,0);
        }

        static void Sea(Graphics g,Random rnd)
        {
            Shade(g,0,240,0xf9e7bd,0xc6cfbd);
            Dot(g,0xe4583f,203,69,41);
            Birds(g,182,32,0x1c3750);
            Poly(g,0x6b8192,0,150,104,126,125,105,139,105,173,131,230,153,0,179);
            Poly(g,0xfff3d4,104,126,125,105,139,105,162,123,138,112,143,120,127,112,117,123,120,116);
            Shade(g,143,240,0x458c9f,0x102844);
            Wave(g,rnd,285,119,1.24f,0x176989,0xfaf0cf);
            Wave(g,rnd,49,163,.68f,0x205377,0xf5e8c8);
            Wave(g,rnd,196,177,.42f,0x1a4469,0xede6cb);
            Shade(g,168,220,0x102743,0x102743,0);
            Box(g,0x102743,0,220,320,20);
        }

        static void Wave(Graphics g,Random rnd,int x,int y,float scale,int c,int foam)
        {
            var state=g.Save();
            g.TranslateTransform(x,y); g.ScaleTransform(scale,scale);
            for(int j=0;j<19;j++)
            {
                using(var path=new GraphicsPath())
                {
                    int t=j*2;
                    path.AddBezier(-250,68+t,-77,53+t,-88,-61+t,-30,-53+t);
                    path.AddBezier(-30,-53+t,12,-55+t,55,21+t,164,72+t);
                    path.AddLine(164,72+t,164,157);path.AddLine(164,157,-250,157);path.CloseFigure();
                    using(var b=new SolidBrush(C(j==0?foam:j%5==0?0x6eafaf:j%3==0?0x245076:c))) g.FillPath(b,path);
                }
            }
            for(int i=0;i<12;i++)
            {
                float t=i*.8f, z=(float)Math.Sin(i*.6)*5;
                using(var p=new Pen(C(i%3==0?0x8dc1bc:foam),2.6f))
                    g.DrawBezier(p,-25+i,-44+t,-55,-79+t,-89,-53+t,-78+z,-26+t);
            }
            for(int i=0;i<108;i++)
            {
                int u=rnd.Next(-93,-9),v=(int)(-56+Math.Pow((u+49)/9.5,2))+rnd.Next(-13,7);
                Dot(g,foam,u,v,rnd.Next(1,3));
            }
            for(int i=0;i<14;i++)
            {
                float k=i/14f;
                using(var p=new Pen(C(i%3==0?0x62adaf:foam),1.78f))
                    g.DrawBezier(p,-41+k*12,-48+k*6,-74+k*20,-72+k*17,-101+k*37,-39+k*11,-83+k*23,-26+k*9);
            }
            g.Restore(state);
        }

        static void Medusa(Graphics g,Random rnd)
        {
            Shade(g,0,240,0x0d1939,0x100928);
            Halo(g,0x145f89,199,242,46,166,163);
            Stars(g,rnd,162,231);
            Jelly(g,rnd,91,135,.44f,0x46e8ff);
            Jelly(g,rnd,165,115,.27f,0xffb177);
            Jelly(g,rnd,244,86,1f,0xff75cb);
            Shade(g,165,240,0x0d0b28,0x0d0b28,0);
        }
        static void Jelly(Graphics g,Random rnd,int x,int y,float size,int c)
        {
            var state=g.Save();
            g.TranslateTransform(x,y); g.ScaleTransform(size,size); g.RotateTransform(17);
            Halo(g,c,146,0,0,93,88);
            for(int i=0;i<21;i++)
            {
                int u=rnd.Next(-42,41), h=rnd.Next(62,146);
                float w=i%5==0?4:1;
                using(var p=new Pen(A(i%2==0?c:0xbfa2ff,rnd.Next(70,170)),w))
                    g.DrawBezier(p,u,-4,u+44,63,u-52,62,u+22,h);
            }
            using(var dome=new GraphicsPath())
            {
                dome.AddBezier(-51,0,-53,-67,51,-63,51,0);
                for(int i=51;i>-50;i-=17) dome.AddBezier(i,0,i-3,9,i-14,9,i-17,0);
                using(var b=new LinearGradientBrush(new Point(0,-50),new Point(0,10),C(c),A(0x6229c5,112)))
                    g.FillPath(b,dome);
                using(var p=new Pen(C(0xffdfed),1.2f)) g.DrawPath(p,dome);
            }
            for(int i=-5;i<=5;i++)
            {
                using(var p=new Pen(A(0xffdee9,152),.8f))
                    g.DrawBezier(p,0,-48,i*7,-40,i*10,-21,i*9,0);
            }
            Halo(g,0xffc7bb,172,0,-6,38,25);
            for(int i=0;i<74;i++)
            {
                int u=rnd.Next(-39,40),v=rnd.Next(-29,-4);
                Art.Dot(g,A(0xffefec,rnd.Next(69,212)),u,v,(float)rnd.NextDouble()*1.64f);
            }
            g.Restore(state);
        }
        static void Whale(Graphics g,Random rnd)
        {
            Shade(g,0,240,0x07567b,0x06152a);
            Halo(g,0x4ef6ed,235,249,-5,126,166);
            for(int i=0;i<37;i++)
            {
                int u=rnd.Next(172,349), k=rnd.Next(-211,-72);
                using(var b=new SolidBrush(A(0x99fafa,rnd.Next(4,19))))
                    g.FillPolygon(b,new[]{new Point(u,0),new Point(u+11,0),new Point(u+k+21,192),new Point(u+k,192)});
            }
            for(int i=0;i<161;i++)
                Art.Rect(g,A(0x73dfdf,98),rnd.Next(95,320),rnd.Next(19),rnd.Next(2,32),.6f);
            Stars(g,rnd,181,203);
            const int color=0x08233c;
            using(var body=new GraphicsPath())
            {
                body.AddBezier(112,139,184,139,190,67,274,69);
                body.AddBezier(274,69,296,69,278,124,213,126);
                body.AddBezier(213,126,179,131,130,152,112,139);
                using(var b=new SolidBrush(C(color))) g.FillPath(b,body);
            }
            Poly(g,color,122,144,85,147,68,141,93,135,77,119,94,123,111,136);
            Poly(g,color,225,116,200,148,163,164,187,138,192,119);
            Poly(g,color,198,106,193,85,209,97);
            for(int i=0;i<5;i++)
            {
                using(var p=new Pen(A(0x30818f,161),1f))
                    g.DrawBezier(p,282,78+i*2,261,107+i*3,241,112+i*3,219,115+i*2);
            }
            Dot(g,0x4abac4,241,99,1.3f);
            for(int i=0;i<27;i++)
            {
                int u=rnd.Next(38,306),v=rnd.Next(150,187);
                Poly(g,0x09263d,u,v,u+5,v-2,u+10,v,u+5,v+2);
                Poly(g,0x09263d,u+8,v,u+12,v-2,u+12,v+2);
            }
            Shade(g,168,240,0x05162c,0x05162c,0);
        }

        static void Aurora(Graphics g,Random rnd)
        {
            Shade(g,0,161,0x0a1336,0x236384);
            for(int j=0;j<3;j++)
            {
                int c=j==1?0x8466ff:0x37f8ae;
                for(int x=0;x<321;x++)
                {
                    int y=98+(int)(17*Math.Sin((x+j*15)*.041)+11*Math.Sin(x*.078))+(j-1)*22-(int)(.0015*(x-50)*(x-50));
                    int h=rnd.Next(61,101);
                    int a=(int)((.17+.83*Math.Min(1,Math.Max(0,x-50)/173.0))*rnd.Next(99,210));
                    using(var b=new LinearGradientBrush(new Point(x,y-h),new Point(x,y+1),A(c,0),A(c,a)))
                        g.FillRectangle(b,x,y-h,1,h);
                    using(var b=new LinearGradientBrush(new Point(x,y),new Point(x,y+10),A(c,a),A(c,0)))
                        g.FillRectangle(b,x,y,1,9);
                }
            }
            Stars(g,rnd,340,149);
            Poly(g,0x162742,0,114,52,142,96,115,125,140,151,131,194,144,241,105,264,125,320,94,320,172,0,172);
            Poly(g,0x7db8cd,190,146,241,105,264,125,244,117,245,125,234,118);
            Poly(g,0x6695b2,51,143,96,115,78,133,81,127);
            Shade(g,156,240,0x268a89,0x061229);
            Halo(g,0x59faca,158,202,167,75,24);
            for(int k=0;k<243;k++)
                Art.Rect(g,A(0x0b2342,105),rnd.Next(320),rnd.Next(156,204),rnd.Next(2,32),.7f);
            for(int x=0;x<320;x+=2)
            {
                if(x>88 && x<232) continue;
                int y=(int)(198-(Math.Abs(160-x)-72)*.45), h=rnd.Next(3,9)+(int)((Math.Abs(160-x)-66)*rnd.NextDouble()*.52);
                Poly(g,0x071529,x-h*.18f,y,x,y-h,x+h*.18f,y);
                Box(g,0x071529,x-1,y-1,3,80);
            }
            Shade(g,168,240,0x08132b,0x08132b,0);
        }

        static void Bauhaus(Graphics g)
        {
            const int dark=0x172536, orange=0xf35430, paper=0xf4e8ca, yellow=0xffbb27;
            g.Clear(C(paper));
            Dot(g,orange,252,62,50);
            Dot(g,yellow,168,145,38);
            Box(g,dark,0,183,320,57);
            for(int i=0;i<13;i++)
                using(var p=new Pen(C(dark),3f)) g.DrawArc(p,183+i*4,75+i*4,138-8*i,138-8*i,180,180);
            Box(g,0x3e6ca5,0,162,113,21);
            Poly(g,orange,77,162,112,162,132,183,77,183);
            Poly(g,paper,0,162,23,162,0,185);
            for(int i=0;i<9;i++) Line(g,dark,2.4f,99+i*7,180,144+i*7,110);
            Box(g,dark,182,144,138,39);
            Box(g,yellow,229,144,45,39);
            Dot(g,orange,298,164,14);
        }

        static void Dunes(Graphics g,Random rnd)
        {
            Shade(g,0,240,0xf4e7c0,0xf9965e);
            Dot(g,0xff5938,248,69,44);
            Birds(g,181,52,0x633c38);
            for(int i=0;i<5;i++)
            {
                int c=new[]{0xe48352,0xdb5d32,0xb94529,0x803037,0x3f2230}[i];
                int k=new[]{0xffbd69,0xffa85e,0xef7543,0xca4933,0x86293c}[i];
                int x=new[]{198,54,262,97,311}[i], y=85+i*19;
                for(int u=0;u<321;u++)
                {
                    double d=(u-x)*.013;
                    int v=y+(int)(32*(1-Math.Exp(-d*d)))+(int)(5*Math.Sin(u*.04+i));
                    Box(g,c,u,v,1,240-v);
                    if(u>=x) Box(g,k,u,v,1,(int)(21*(1-Math.Exp(-d*8))));
                }
            }
            for(int i=0;i<200;i++)
                Art.Rect(g,A(0xffd389,rnd.Next(14,56)),rnd.Next(320),rnd.Next(102,187),rnd.Next(1,9),.6f);
            Shade(g,165,240,0x301c2a,0x301c2a,0);
        }

        static void Saturn(Graphics g,Random rnd)
        {
            Shade(g,0,240,0x0e0c23,0x332450);
            Halo(g,0xad56b1,144,259,82,167,152);
            Stars(g,rnd,451,225);
            var keep=g.Save();
            g.TranslateTransform(240,96);g.RotateTransform(-22);
            for(int j=0;j<2;j++)
            {
                for(int i=0;i<48;i++)
                {
                    float r=73+i*.8f;
                    if(i>26&&i<31 || i==11) continue;
                    using(var p=new Pen(A(i>31?0xa3b1ff:0xffdcb8,rnd.Next(60,210)),.92f))
                        g.DrawArc(p,-r,-r*.22f,2*r,.44f*r,180-j*180,180);
                }
                if(j==1) break;
                using(var d=new GraphicsPath())
                {
                    d.AddEllipse(-61,-61,122,122);
                    g.SetClip(d);
                    using(var b=new LinearGradientBrush(new Point(-45,-43),new Point(42,42),C(0xfbdcac),C(0x34184e)))
                        g.FillPath(b,d);
                    for(int i=0;i<57;i++)
                    {
                        int y=rnd.Next(-67,63);
                        using(var p=new Pen(A(i%3==0?0xffc2c6:0x924c9d,rnd.Next(12,96)),rnd.Next(1,5)))
                            g.DrawBezier(p,-64,y,0,y+18,31,y+8,64,y);
                    }
                    Halo(g,0x221531,227,41,26,97,91);
                    g.ResetClip();
                    using(var p=new Pen(A(0xffedb7,203),1.22f)) g.DrawArc(p,-61,-61,122,122,145,150);
                }
            }
            g.Restore(keep);
            Dot(g,0xffccaf,138,112,9);
            Dot(g,0x2e2041,142,115,9);
            Shade(g,165,240,0x110f27,0x110f27,0);
        }

        static void Bamboo(Graphics g,Random rnd)
        {
            Shade(g,0,240,0x132d32,0x386768);
            Halo(g,0xe8e7ae,116,231,85,116,124);
            Dot(g,0xefe1ac,230,89,62);
            for(int j=0;j<4;j++)
            {
                int c=new[]{0x617e70,0x396160,0x264c4f,0x153235}[j];
                for(int x=0;x<321;x++)
                {
                    int v=140+j*16+(int)(11*Math.Sin(x*.04+j))+(int)(10*Math.Sin(x*.014+2*j));
                    Box(g,c,x,v,1,240-v);
                }
            }
            for(int j=0;j<6;j++)
            {
                var keep=g.Save();
                g.TranslateTransform(new[]{153,318,36,89,297,18}[j],209);g.RotateTransform(new[]{18,-6,14,-19,-13,-13}[j]);
                int c=j<2?0x254743:0x0b2728;
                for(int i=0;i<6;i++)
                {
                    int y=-i*46;
                    Box(g,c,-3,y-45,6,44);
                    Box(g,c,-4,y-3,8,2);
                    int u=rnd.Next(2)==1?1:-1;
                    Line(g,c,1.5f,0,y,u*41,y-27);
                    for(int k=0;k<8;k++)
                    {
                        int x=u*rnd.Next(12,47),v=y-2*x*u/3;
                        Poly(g,c,x,v,x+u*8,v-4,x+u*rnd.Next(8,30),v+rnd.Next(-26,25),x+u*5,v+3);
                    }
                }
                g.Restore(keep);
            }
            Shade(g,161,240,0x0a2528,0x0a2528,0);
        }
    }
}
