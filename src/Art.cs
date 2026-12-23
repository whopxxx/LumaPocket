using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Luma
{
    internal static class Art
    {
        public static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
        public static Color A(int rgb,int alpha){return Color.FromArgb(alpha,C(rgb));}
        public static void Rect(Graphics g,Color c,float x,float y,float w,float h)
        {using(var b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);}
        public static void Line(Graphics g,Color c,float w,float x,float y,float x2,float y2)
        {using(var p=new Pen(c,w))g.DrawLine(p,x,y,x2,y2);}
        public static void Dot(Graphics g,Color c,float x,float y,float r)
        {using(var b=new SolidBrush(c))g.FillEllipse(b,x-r,y-r,2*r,2*r);}
        static void Poly(Graphics g,int rgb,params int[] coords)
        {
            Point[] pts=new Point[coords.Length/2];
            for(int i=0;i<pts.Length;i++)pts[i]=new Point(coords[i*2],coords[i*2+1]);
            using(var b=new SolidBrush(C(rgb)))g.FillPolygon(b,pts);
        }
        static void Ridge(Graphics g,Random rng,int rgb,float rough,params int[] v)
        {
            var pts=new PointF[323];
            int n=0;
            for(int x=0;x<=320;x++)
            {
                while(x>v[n+2])n+=2;
                float t=(float)(x-v[n])/(v[n+2]-v[n]);
                pts[x]=new PointF(x,v[n+1]*(1-t)+v[n+3]*t+(float)(rng.NextDouble()-.5)*rough);
            }
            pts[321]=new PointF(320,242);pts[322]=new PointF(0,242);
            using(var b=new SolidBrush(C(rgb)))g.FillPolygon(b,pts);
        }
        static void Pine(Graphics g,Random rnd,int c,float x,float y,float h)
        {
            Line(g,C(c),Math.Max(.6f,h/30),x,y,x,y-h);
            using(var b=new SolidBrush(C(c)))
            {
                for(int j=0;j<8;j++)
                {
                    float top=y-h+j*h*.095f;
                    float w=h*(.03f+j*.012f);
                    float t=top+h*.24f;
                    g.FillPolygon(b,new[]{new PointF(x,top),new PointF(x-w,t-(float)rnd.NextDouble()*h*.05f),
                        new PointF(x,t-h*.052f),new PointF(x+w,t)});
                }
            }
        }
        static void Alpine(Graphics g,int accent)
        {
            var rnd=new Random(134);
            using(var sky=new LinearGradientBrush(new Rectangle(0,0,320,145),C(0xf1e8cc),C(0xffc28c),90))
                g.FillRectangle(sky,0,0,320,144);
            Dot(g,C(accent),247,81,49);
            for(int i=0;i<26;i++)
            {
                int x=rnd.Next(156,325),y=rnd.Next(62,111);
                Rect(g,A(0xffe3b7,rnd.Next(40,160)),x,y,rnd.Next(4,45),rnd.Next(1,3));
            }
            Ridge(g,rnd,0xe89869,2,0,100,26,112,55,105,69,109,99,99,115,103,130,102,160,82,168,87,176,84,201,95,236,80,247,86,263,82,285,96,320,75);
            Ridge(g,rnd,0xb06c52,2,0,103,46,116,77,109,122,120,146,104,157,104,185,88,196,94,206,88,227,107,244,102,306,83,320,85);
            Ridge(g,rnd,0x39505a,2,0,126,72,135,105,122,126,118,139,111,151,113,180,96,190,93,212,73,218,77,224,70,235,81,241,83,267,104,285,93,320,99);
            Poly(g,0xffdeb1,154,112,179,96,190,92,212,72,217,77,223,69,231,77,224,75,227,86,221,81,219,84,215,80,206,89,207,84,197,97,198,90,185,101,189,95);
            Poly(g,0xfea660,208,79,195,99,197,93,183,108,189,98,173,107,181,98,191,92);
            Poly(g,0xfef1cf,222,70,238,82,242,83,253,94,241,87,244,91,235,86);
            Poly(g,0x253c46,212,80,215,87,221,92,215,89,219,96,207,107,210,98,199,104);
            Ridge(g,rnd,0x576166,2,0,94,14,99,28,100,51,114,64,114,81,123,107,121,138,131,152,136,194,121,213,110,256,115,294,91,320,85);
            Ridge(g,rnd,0x23414b,2,0,105,24,112,49,126,66,125,104,141,136,140,166,135,193,121,211,119,234,109,260,102,270,95,286,91,320,72);
            Ridge(g,rnd,0x13353c,2,0,119,39,125,86,144,166,144,233,131,270,112,312,106,320,104);
            using(var lake=new LinearGradientBrush(new Rectangle(0,142,320,55),C(0xffc07e),C(0x365857),90))
                g.FillRectangle(lake,0,143,320,53);
            for(int i=0;i<540;i++)
            {
                int x=rnd.Next(0,320),y=rnd.Next(144,193);
                Rect(g,A(Math.Abs(x-155)<rnd.Next(10,46)?0xffdda0:0x273f4b,rnd.Next(30,145)),x,y,rnd.Next(1,16),.8f);
            }
            for(int i=0;i<200;i++)
            {
                int x=rnd.Next(200,325);
                Pine(g,rnd,0x0b2b32,x,149-(x-200)*.24f,rnd.Next(5,12)+(x-200)*.27f);
            }
            Poly(g,0x0b2b32,320,112,222,145,171,152,320,154);
            for(int i=0;i<180;i++)
            {
                int x=rnd.Next(-5,93);
                Pine(g,rnd,0x0e3036,x,130+x*.29f,rnd.Next(6,15)+(92-x)*.21f);
            }
            Poly(g,0x0e3036,0,124,81,153,122,160,0,162);
            for(int i=0;i<62;i++){
                int x=rnd.Next(0,320);
                if(x<80||x>185)Pine(g,rnd,0x081f25,x,191,Math.Max(5,Math.Abs(x-135)*.42f-rnd.Next(2,42)));
            }
            Ridge(g,rnd,0x081f25,2,0,154,69,172,115,182,175,180,245,163,320,149);
            using(var shade=new LinearGradientBrush(new Rectangle(0,170,320,70),A(0x051417,0),C(0x051417),90))
                g.FillRectangle(shade,0,170,320,70);
            foreach(var bird in new[]{new Point(215,33),new Point(227,24),new Point(240,19),new Point(205,46)})
            {
                int x=bird.X,y=bird.Y;
                float k=x==186?1.2f:.76f;
                using(var p=new Pen(C(0x213333),1.25f)){
                    g.DrawBezier(p,x-5*k,y-2*k,x-2*k,y-2*k,x-k,y-k,x,y+k);
                    g.DrawBezier(p,x,y+k,x+k,y-2*k,x+3*k,y-3*k,x+5*k,y-3*k);
                }
            }
        }
        static void Grain(Bitmap b,int scale)
        {
            var data=b.LockBits(new Rectangle(0,0,320,240),ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
            var rng=new Random(31);
            byte[] row=new byte[1280];
            for(int y=0;y<240;y++){
                IntPtr ptr=IntPtr.Add(data.Scan0,y*data.Stride);
                Marshal.Copy(ptr,row,0,row.Length);
                for(int x=0;x<1280;x+=4)
                {
                    int z=rng.Next(-scale,scale+1);
                    for(int k=x;k<x+3;k++)row[k]=(byte)Math.Max(0,Math.Min(255,row[k]+z));
                }
                Marshal.Copy(row,0,ptr,row.Length);
            }
            b.UnlockBits(data);
        }
        public static Bitmap Background(Scene s)
        {
            if(!string.IsNullOrEmpty(s.Photo))return s.ReadPhoto();
            if(s.Wallpaper>=0)return Wallpapers.Paint(s.Wallpaper);
            if(s.Blank || s.Solid>=0){
                var plain=new Bitmap(320,240,PixelFormat.Format24bppRgb);
                using(var dc=Graphics.FromImage(plain))dc.Clear(C(Math.Max(0,s.Solid)));
                return plain;
            }
            if(s.Design==2)return Orbit.Paint();
            var b=new Bitmap(320,240);
            using(var g=Graphics.FromImage(b))
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                var ac=C(s.Accent);
                switch(s.Design)
                {
                    case 0: Alpine(g,s.Accent);break;
                    case 1:
                        g.Clear(C(0x0d1012));
                        foreach(int y in new[]{34,117,176})Line(g,C(0x36383b),1,16,y,304,y);
                        for(int i=0;i<7;i++)Rect(g,i<4?ac:C(0x373b40),130+i*6,15,3,8);
                        break;
                    case 3:
                        g.Clear(C(0xefece0));
                        Rect(g,ac,200,81,98,3);
                        Rect(g,C(0x152324),200,141,98,1);
                        break;
                    case 4:
                        g.Clear(C(0x0e2322));
                        for(int i=5;i<320;i+=10)for(int j=5;j<240;j+=10)Dot(g,A(s.Accent,38),i,j,.68f);
                        break;
                    case 5:
                        g.Clear(C(0x252540));
                        g.SmoothingMode=SmoothingMode.None;
                        string[] pixel={"..#...........#..","..##.........##..","..###.......###..","..#############..",
                            ".###############.",".###..#####..###.",".###..#####..###.","#######...#######",
                            ".#.#####.#####.#.",".####..#.#..####.","...####...####..."};
                        for(int i=0;i<pixel.Length;i++)for(int j=0;j<pixel[i].Length;j++)
                            if(pixel[i][j]=='#')Rect(g,ac,92+8*j,51+8*i,8,8);
                        var r=new Random(42);
                        for(int i=0;i<47;i++){
                            int x=r.Next(9,311),y=r.Next(11,152);
                            if(x<237 && x>79 || x<135 && y<35)continue;
                            Rect(g,A(0xf1eaf2,r.Next(50,230)),x,y,2,2);
                            if(i%5==0){Rect(g,ac,x-2,y,6,2);Rect(g,ac,x,y-2,2,6);}
                        }
                        Rect(g,C(0x151726),0,150,320,90);
                        break;
                }
            }
            if(s.Design==0 || s.Design==3)Grain(b,s.Design==0?10:4);
            return b;
        }
    }
}
