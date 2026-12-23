using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Luma
{
    internal static class Rooms
    {
        public static readonly string[] Names = {
            "草莓甜品屋", "猫耳游戏房", "森林书房", "樱花教室",
            "星月工坊", "霓虹便利店", "星空列车", "海盐水族馆"
        };

        public static Bitmap Paint(int id)
        {
            if (id < 0 || id >= Names.Length) throw new ArgumentOutOfRangeException("id");
            var bmp = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                new Interior(g, id).Draw(id);
            }
            return bmp;
        }

        sealed class Interior
        {
            readonly Graphics g;
            readonly Random rand;
            int ink;

            public Interior(Graphics graphics,int id)
            {
                g=graphics;
                rand=new Random(1564+id);
            }
            public void Draw(int id)
            {
                switch (id)
                {
                    case 0: Bakery(); break;
                    case 1: Arcade(); break;
                    case 2: Library(); break;
                    case 3: School(); break;
                    case 4: Alchemy(); break;
                    case 5: Store(); break;
                    case 6: Train(); break;
                    case 7: Aquarium(); break;
                }
            }

            static Color C(int c) { return Art.C(c); }
            static Color A(int c,int alpha) { return Art.A(c,alpha); }
            int Pick(params int[] colors) { return colors[rand.Next(colors.Length)]; }

            void Box(int c,float x,float y,float w,float h,int a=255)
            { Art.Rect(g,A(c,a),x,y,w,h); }
            void Line(int c,float w,float x,float y,float x2,float y2,int a=255)
            {
                using(var p=new Pen(A(c,a),w))
                {
                    p.StartCap=p.EndCap=LineCap.Round;
                    g.DrawLine(p,x,y,x2,y2);
                }
            }
            void Oval(int c,float x,float y,float rx,float ry,float border=0,int a=255)
            {
                using(var b=new SolidBrush(A(c,a))) g.FillEllipse(b,x-rx,y-ry,rx*2,ry*2);
                if (border>0) using(var p=new Pen(C(ink),border)) g.DrawEllipse(p,x-rx,y-ry,rx*2,ry*2);
            }
            void Dot(int c,float x,float y,float r,int a=255) { Art.Dot(g,A(c,a),x,y,r); }
            static GraphicsPath Frame(float x,float y,float w,float h,float r)
            {
                var path=new GraphicsPath();
                float d=Math.Min(2*r,Math.Min(w,h));
                path.AddArc(x,y,d,d,180,90);
                path.AddArc(x+w-d,y,d,d,270,90);
                path.AddArc(x+w-d,y+h-d,d,d,0,90);
                path.AddArc(x,y+h-d,d,d,90,90);
                path.CloseFigure();
                return path;
            }
            void Tile(int c,float x,float y,float w,float h,float r=3,float border=1.6f)
            {
                using(var path=Frame(x,y,w,h,r))
                {
                    using(var brush=new SolidBrush(C(c))) g.FillPath(brush,path);
                    if(border>0) using(var p=new Pen(C(ink),border)) g.DrawPath(p,path);
                }
            }
            void Shape(int c,params float[] xy)
            {
                PointF[] pts=new PointF[xy.Length/2];
                for(int i=0;i<pts.Length;i++) pts[i]=new PointF(xy[2*i],xy[2*i+1]);
                using(var b=new SolidBrush(C(c))) g.FillPolygon(b,pts);
            }
            void Fade(int from,int to,int top=0,int bottom=240)
            {
                using(var b=new LinearGradientBrush(new Point(0,top-1),new Point(0,bottom+1),C(from),C(to)))
                    g.FillRectangle(b,0,top,320,bottom-top);
            }
            void Glow(int c,int x,int y,int r,int a)
            {
                using(var path=new GraphicsPath())
                {
                    path.AddEllipse(x-r,y-r,r*2,r*2);
                    using(var b=new PathGradientBrush(path))
                    {
                        b.CenterColor=A(c,a);
                        b.SurroundColors=new[]{A(c,0)};
                        g.FillPath(b,path);
                    }
                }
            }
            void Star(int c,float x,float y,float r)
            {
                Shape(c,x,y-r,x+r*.24f,y-r*.26f,x+.82f*r,y,x+.24f*r,y+.26f*r,
                      x,y+r,x-.24f*r,y+.26f*r,x-.82f*r,y,x-.24f*r,y-.26f*r);
            }
            void Heart(int c,float x,float y,float r)
            {
                using(var p=new GraphicsPath())
                {
                    p.AddBezier(x,y+r,x-2*r,y-r*.4f,x-.65f,y-1.5f*r,x,y-r*.52f);
                    p.AddBezier(x,y-r*.52f,x+.65f,y-1.5f*r,x+2*r,y-r*.4f,x,y+r);
                    using(var b=new SolidBrush(C(c))) g.FillPath(b,p);
                }
            }
            void Lights(int top,int drop,params int[] colors)
            {
                for (int x=0;x<320;x++)
                {
                    float t=(x%160)/160f;
                    float y=top+4*t*(1-t)*drop;
                    Dot(ink,x,y,1.1f);
                    if(x%20==10)
                    {
                        int c=colors[(x/20)%colors.Length];
                        Line(ink,1.6f,x,y,x,y+5);
                        Glow(c,x,(int)y+6,11,105);
                        Oval(c,x,y+6,2.4f,3.3f);
                        Dot(0xfffee8,x-1,y+5,1);
                    }
                }
            }
            void Window(int x,int y,int w,int h,int trim,int sky,int haze,Action view)
            {
                Tile(trim,x-5,y-5,w+10,h+10,13,2.7f);
                Tile(ink,x-1,y-1,w+2,h+2,9,1);
                var state=g.Save();
                using(var p=Frame(x,y,w,h,8)) g.SetClip(p);
                Fade(sky,haze,y-1,y+h+1);
                view();
                ShapeReflection(x,y,w,h,22);
                g.Restore(state);
                Tile(trim,x-11,y+h+4,w+22,8,3,1.8f);
                Line(0xffffff,1.2f,x-8,y+h+6,x+w+7,y+h+6,143);
            }
            void ShapeReflection(int x,int y,int w,int h,int alpha)
            {
                using(var b=new SolidBrush(A(0xffffff,alpha)))
                    foreach(int dx in new[]{x+12,x+w-16})
                        g.FillPolygon(b,new[]{new Point(dx,y),new Point(dx+14,y),new Point(dx+14-h/3,y+h),new Point(dx-h/3,y+h)});
            }
            void Floor(int y,int c,int d,int baseboard)
            {
                Fade(c,d,y);
                for(int i=-7;i<=7;i++)
                    Line(ink,1.2f,160+i*27,y,160+i*49,240,70);
                for(int i=y+7,step=11;i<240;i+=step,step+=5)
                    Line(ink,1.1f,0,i,320,i,68);
                Tile(baseboard,-8,y-8,336,9,2,1.6f);
                Line(0xffefde,1,0,y-6,320,y-6,108);
            }
            void Rug(int c,int rim)
            {
                Oval(ink,160,187,106,21,0,65);
                Oval(rim,160,184,105,20,1.6f);
                Oval(c,160,184,94,16,1.1f);
            }
            void Plant(int x,int y,int pot,int dark,int light)
            {
                for(int j=-2;j<=2;j++)
                {
                    var state=g.Save();
                    g.TranslateTransform(x,y);g.RotateTransform(j*29);
                    float h=rand.Next(16,26);
                    Oval(j%2==0?light:dark,0,-h*.56f,4.7f,h*.55f,1.2f);
                    Line(dark,1,0,-3,0,-h*.84f);
                    g.Restore(state);
                }
                Tile(pot,x-10,y,20,16,5);
                Tile(pot,x-12,y-1,24,5,2);
                Line(0xfff2df,1.4f,x-6,y+7,x-6,y+11,152);
            }

            void Berry(int x,int y,float r)
            {
                Oval(0xfb5370,x,y,r,r*1.18f,1.4f);
                foreach(int u in new[]{-1,0,1})
                    Oval(0x8fbe6c,x+u*r*.54f,y-r,r*.47f,r*.32f,.74f);
                Dot(0xffead0,x-.35f*r,y-.28f*r,r*.18f);
                Dot(0xffed9b,x+.31f*r,y-.1f*r,r*.14f);
                Dot(0xffed9b,x,y+.48f*r,r*.14f);
            }
            void Bakery()
            {
                ink=0x914e59;
                Fade(0xef8e9e,0xffdeb4,0,166);
                for(int x=0;x<320;x+=16) Box(0xffefe6,x,0,8,159,65);
                for(int y=0;y<152;y+=16) Box(0xffede0,0,y,320,8,51);
                Window(84,24,152,107,0xfff0d3,0xa3e2ec,0xffedcf,delegate {
                    for(int i=0;i<26;i++)
                        Oval(0xfff9e8,rand.Next(79,251),rand.Next(62,82),rand.Next(6,27),rand.Next(4,12));
                    for(int j=0;j<2;j++)
                        for(int x=74;x<248;x+=10)
                            Dot(j==0?0xbcd98a:0x8cbd88,x,120+j*13,rand.Next(9,24));
                    for(int i=0;i<24;i++)
                        Dot(Pick(0xfff5d2,0xff9ea6),rand.Next(80,240),rand.Next(117,132),2);
                    Box(0xffebce,158,15,5,120);
                    Box(0xffebce,84,74,153,5);
                });
                for(int i=0;i<13;i++)
                {
                    int x=i*26-9;
                    Tile(0xfff4d7,x-1,-15,28,46,13,1.3f);
                    Tile(i%2==0?0xff8191:0xffeac4,x-1,-16,28,42,13,1.3f);
                    if(i%2==0) Heart(0xffe7c2,x+13,14,4);
                }
                foreach(int x in new[]{40,278})
                {
                    Line(ink,2,x,25,x,48);
                    Glow(0xffed8d,x,54,24,188);
                    Oval(0xfff6bc,x,57,7,9,1.5f);
                    Tile(0xc9715a,x-5,42,10,9);
                    Tile(0xff667f,x-16,46,32,11,6,1.8f);
                    Line(0xffb3b2,2,x-10,49,x-5,49);
                }
                Floor(161,0xffdcbe,0xde927f,0xd17672);
                Rug(0xff8998,0xffead0);
                for(int i=0;i<24;i++)
                {
                    double t=i*Math.PI/12;
                    Dot(0xffe0bb,160+(float)Math.Cos(t)*86,184+(float)Math.Sin(t)*13,1.5f);
                }
                // Glass-fronted dessert counter.
                Tile(0xf57689,-12,98,92,77,9,2.2f);
                Tile(0xffd2bd,-8,104,82,45,5,1.8f);
                Box(0xfff2d3,0,126,74,3);
                for(int x=10;x<74;x+=23)
                {
                    Tile(0xfff9dd,x-8,114,17,12,2,1.2f);
                    Box(0xff8994,x-7,119,15,2);
                    Berry(x,111,3.6f);
                    for(int j=0;j<3;j++)
                        Tile(new[]{0x9ed3ad,0xffd071,0xfc82a0}[j],x-8,142-5*j,17,5,2.5f,1);
                }
                ShapeReflection(5,105,58,41,70);
                Tile(0xffe5bd,-5,94,89,8,3,2);
                Heart(0xfff0cc,36,161,7);
                Line(0xffebc6,1.4f,0,161,20,161);
                Line(0xffebc6,1.4f,52,161,69,161);
                Tile(0xffeece,13,84,46,10,4);
                for(int i=0;i<4;i++) Berry(21+10*i,82,5);
                Tile(0xff9b9c,246,114,93,62,7,2);
                Tile(0xffe2c0,240,110,97,9,4,2);
                Tile(0xf57782,253,126,61,43,5);
                Tile(0xffcb9d,274,131,19,5);
                Plant(302,94,0xffcee0,0x66a373,0x9cce83);
                // A parfait with a striped straw, wafer and scoops.
                Line(ink,5,269,97,255,69);
                Line(0xffefcc,3,269,97,255,69);
                for(int i=0;i<4;i++) Line(0xe75268,1.8f,255+i*3,71+i*6,258+i*3,70+i*6);
                Oval(0xffcd74,274,81,8,9,1.5f);
                Oval(0xfff4d6,264,86,9,9,1.5f);
                Oval(0xff91a2,276,89,8,8,1.4f);
                Berry(270,74,4.7f);
                Tile(0xffebce,255,90,30,12,6);
                Tile(0xffcca5,267,101,6,8,2);
                Tile(0xffe8c0,261,106,18,4,2);
                Star(0xfff6b7,17,71,5);
                Star(0xfff6b7,295,45,6);
            }
            void City(bool pink)
            {
                for(int i=0;i<36;i++)
                {
                    int x=rand.Next(320), y=rand.Next(62,114);
                    int c=pink?Pick(0x413269,0x4b367f):Pick(0x183655,0x3d4676);
                    Box(c,x,y,19,100);Box(c,x+5,y-6,2,10);
                    for(int k=y+4;k<149;k+=7)
                        Box(Pick(0x73daff,0xeb9ec1,0x8a8fff),x+rand.Next(3,13),k,4,2,161);
                }
            }
            void Arcade()
            {
                ink=0x271f57;
                Fade(0x392769,0x9163bf,0,159);
                for(int i=0;i<161;i++)
                {
                    int x=rand.Next(320),y=rand.Next(156);
                    if(i%7==0) Star(0xfbb4d8,x,y,4);
                    else Dot(0xffddff,x,y,1,116);
                }
                Window(91,29,138,91,0x8e80cd,0x574aa8,0xff93b3,delegate{
                    Dot(0xffcbac,188,66,22);City(true);
                });
                Floor(160,0x7562ad,0x50356b,0x4e3988);
                Rug(0xb18bd4,0x603e8b);
                Lights(2,23,0xffc7f4,0x9cf4ff,0xffdf6f);
                Glow(0xff87ea,43,98,56,110);
                Tile(0x7863b5,-10,122,95,54,6,2.5f);
                Tile(0xc591df,-12,119,102,8,4);
                Tile(0x4b3775,5,131,70,36,4);
                for(int j=0;j<6;j++)
                {
                    int x=11+9*j,h=rand.Next(15,27);
                    Tile(Pick(0x8163c6,0xec8cce,0x65bace),x,163-h,8,h,1,1);
                    Box(0xebddff,x+2,166-h,4,3);
                }
                Tile(0xa68ae0,27,98,22,15,2);
                foreach(int x in new[]{8,53})
                {
                    Shape(ink,x-3,75,x+4,44,x+23,74);
                    Shape(0xff9edb,x+1,74,x+5,50,x+19,74);
                }
                Tile(0xc7a0f3,1,60,77,46,7,2.4f);
                Tile(0x443086,6,65,67,34,5);
                Glow(0x6b91ff,39,82,24,149);
                for(int i=0;i<45;i++) Dot(0xffd3fa,rand.Next(8,71),rand.Next(67,97),.67f);
                Heart(0xff87bd,39,82,11);
                Star(0xffefb6,55,79,5);
                Star(0x75fffc,23,90,3);
                Tile(0xffa5d7,8,111,60,8,3);
                for(int i=0;i<8;i++) Box(i==1?0x78f4fa:0xffdcf3,12+i*7,113,4,3);
                Tile(0xd5acfe,238,89,86,86,8,2.4f);
                Tile(0x554690,247,96,50,69,5);
                for(int y=114;y<159;y+=32)
                {
                    Oval(0x7dfbfe,272,y,15,15,2);
                    Oval(0xa05cd6,272,y,12,12);
                    Oval(0xe8c5ff,272,y,6,6);
                    for(int j=0;j<5;j++)
                    {
                        double t=j*1.2566;
                        Line(0xffa0f5,2,272+(float)Math.Sin(t)*4,y+(float)Math.Cos(t)*4,
                            272+(float)Math.Sin(t+.54)*10,y+(float)Math.Cos(t+.54)*10);
                    }
                }
                Line(0xf69dfc,3,306,99,306,164);
                Dot(0x74fafe,311,101,2);
                Star(0x7bf1fa,268,48,9);
                // Gamepad
                Oval(0xf7b5ea,261,78,10,12,2);
                Oval(0xf7b5ea,290,78,10,12,2);
                Tile(0xf7b5ea,255,65,41,18,8);
                Line(ink,3,260,74,269,74);Line(ink,3,264,70,264,78);
                Dot(0x8451d5,284,76,2.6f);Dot(0xe3519b,290,72,2.6f);
            }

            void Shelf(int x,int y,int c,bool bottles)
            {
                Tile(c,x,y,69,134,5,2.3f);
                for(int k=0;k<3;k++)
                {
                    int v=y+7+k*42;
                    Tile(ink,x+6,v,57,35,2);
                    if(bottles && k!=1)
                    {
                        for(int j=0;j<3;j++)
                        {
                            int u=x+17+j*17,h=rand.Next(15,24);
                            int glass=Pick(0x70dcce,0xffad6d,0xeda2e2,0xaf88f7);
                            Tile(0xa3b9de,u-3,v+30-h,6,h-5,2);
                            Tile(0xf6aa67,u-4,v+29-h,8,3,1);
                            Oval(0xb2c4f1,u,v+25,7,8,1);
                            Oval(glass,u,v+27,6,5);
                            Dot(0xfffdec,u-3,v+22,1.5f);
                        }
                    }
                    else for(int j=0;j<6;j++)
                    {
                        int u=x+9+j*9,h=rand.Next(16,32);
                        int color=bottles?Pick(0x895bbb,0xb95185,0x5265a2):Pick(0xc26e44,0x8cbea1,0x497575,0xdcae51,0xd19078);
                        Tile(color,u,v+34-h,8,h,1,.83f);
                        Box(0xffdfa3,u+1,v+37-h,6,1);
                        Box(0xffdfa3,u+1,v+29,6,2);
                    }
                }
            }
            void Library()
            {
                ink=0x532f28;
                Fade(0xb56638,0xe7a459,0,156);
                for(int x=0;x<320;x+=16)
                {
                    Line(0x994a29,1.4f,x,0,x,152);
                    Line(0xffddb2,1,x+2,0,x+2,152,117);
                }
                Window(87,13,146,117,0x94532e,0xffce6f,0xfff1ae,delegate{
                    for(int i=0;i<5;i++) Line(0x957640,6,88+30*i,0,98+30*i,147);
                    for(int j=0;j<3;j++) for(int i=0;i<66;i++) {
                        int x=rand.Next(84,244),y=rand.Next(76,122)+j*16;
                        Dot(new[]{0xc4b55c,0x829150,0x526c40}[j],x,y,rand.Next(4,17));
                    }
                    Line(ink,5,160,6,160,132);
                    Line(ink,4,80,58,238,58);
                });
                Floor(163,0xb9763e,0x7b4830,0x794327);
                Rug(0x567a57,0xead59e);
                Shelf(2,28,0x97552d,false);
                Shelf(253,28,0x97552d,false);
                Tile(0x9e6036,-8,133,87,43,6,2);
                Tile(0xd19552,-7,129,90,7);
                Plant(47,112,0xe8ad6c,0x547638,0x9ab54c);
                Glow(0xffcd53,277,110,48,120);
                Tile(0x945433,239,142,92,36,6);
                Tile(0xcf8950,235,138,94,8);
                Tile(0x905430,255,130,41,8);
                Line(0xf5ba57,5,275,128,275,93);
                Oval(0xffde8b,275,95,11,9);
                Tile(0x317265,250,79,50,17,8,2);
                Line(0xb5df9b,2,258,83,272,83);
                Line(0xf5cf79,1,292,96,292,112);
                Dot(0xf5cf79,292,114,2);
                Lights(1,10,0xffed97,0xfed9a4);
            }

            void Blossom(int x,int y,int c,int r)
            {
                for(int i=0;i<5;i++) Dot(c,x+(float)Math.Sin(1.257*i)*r,y+(float)Math.Cos(1.257*i)*r,r*.8f);
                Dot(0xffe5a3,x,y,r*.52f);
            }
            void School()
            {
                ink=0x544b61;
                Fade(0xc9e2e0,0xfef4ce,0,161);
                Window(10,7,300,114,0xffe8be,0x80d2eb,0xfff0dd,delegate{
                    for(int i=0;i<17;i++) Oval(0xfffcf1,rand.Next(310),rand.Next(55,92),rand.Next(7,33),7);
                    for(int i=0;i<23;i++) Box(0xabbbc9,rand.Next(310),rand.Next(85,111),24,40);
                    for(int i=0;i<2;i++)
                    {
                        int x=i==0?6:308,side=i==0?1:-1;
                        Line(0x7b5361,9,x,128,x+side*42,49);
                        Line(0x7b5361,5,x+side*25,80,x+side*91,33);
                        for(int j=0;j<136;j++)
                        {
                            int u=x+side*rand.Next(119),v=rand.Next(10,103)-Math.Abs(x-u)/3;
                            if(j<90) Dot(Pick(0xe999ad,0xffb5c0,0xffcdda),u,v,rand.Next(5,13));
                            else Blossom(u,v,Pick(0xffdedd,0xff9aad),3);
                        }
                    }
                    for(int x=44;x<307;x+=59) Tile(0xffebd1,x,0,6,133,1,1);
                    Tile(0xffe8ca,2,34,315,6,1,1);
                });
                Floor(162,0xffca8b,0xd98c68,0xbd7e64);
                for(int j=0;j<2;j++)
                {
                    var s=g.Save();
                    if(j==1) {g.TranslateTransform(320,0);g.ScaleTransform(-1,1);}
                    Shape(0x5a96bc,0,0,52,0,19,86,37,133,0,134);
                    Shape(0x76bdcc,0,0,40,0,13,86,27,130,0,130);
                    Line(0xc3eaed,3,30,0,8,77);
                    Tile(0xf6af6a,-3,82,24,7);
                    Tile(0xffca89,13,111,49,43,8,2.2f);
                    Tile(0x736879,16,129,6,51);
                    Tile(0x736879,65,129,6,51);
                    Tile(0xd79365,-8,143,86,17);
                    Tile(0xffc57b,-8,137,91,9,4,2);
                    for(int i=0;i<3;i++) Tile(new[]{0xff7e9a,0xf6db94,0x6bc2bd}[i],24+i*2,131-i*6,34,6,2);
                    g.Restore(s);
                }
                Tile(0x394b70,237,149,50,32,6,2.5f);
                Tile(0x637e9c,243,156,37,16,3);
                Heart(0xf8aa9f,275,168,4);
                for(int i=0;i<24;i++) Oval(0xffc1cb,rand.Next(320),rand.Next(29,195),2.2f,1.35f);
            }
            void Stars(int y,int h,int count)
            {
                for(int i=0;i<count;i++) {
                    int x=rand.Next(320), v=rand.Next(y,y+h);
                    if(i%12==0) Star(0xffeea7,x,v,rand.Next(2,6));
                    else Dot(0xfce9ff,x,v,rand.Next(1,3)*.5f,rand.Next(77,224));
                }
            }
            void Alchemy()
            {
                ink=0x271635;
                Fade(0x302349,0x7d5487,0,159);
                Stars(0,135,113);
                Window(87,13,146,122,0x986592,0x291767,0xb08de6,delegate{
                    Dot(0xffedaf,132,56,26);
                    Dot(0x4f3683,144,49,24);
                    Stars(0,138,210);
                    for(int x=92;x<240;x+=22)
                    {
                        int h=rand.Next(92,134);
                        Box(0x463067,x,h,21,51);
                        Shape(0x39236c,x-2,h,x+11,h-25,x+24,h);
                        Box(0xffb664,x+7,h+4,4,8);
                    }
                });
                Floor(164,0x805579,0x452b61,0x543451);
                Rug(0x653b82,0xd19761);
                Shelf(0,29,0x69436a,true);
                Shelf(251,29,0x69436a,true);
                Tile(0x915068,-7,141,83,35);
                Tile(0xcd876c,-9,137,90,7);
                Tile(0x915068,244,141,84,35);
                Tile(0xcd876c,239,137,93,7);
                Glow(0x7cf9ff,44,116,46,118);
                Oval(0x9962ee,43,116,19,19,2);
                Glow(0x81f5f4,40,110,21,212);
                Oval(0xeefbff,35,107,4,2);
                Star(0xffeda9,51,119,8);
                Tile(0xe89054,27,131,33,6);
                for(int i=0;i<3;i++)
                {
                    int x=260+i*17,h=rand.Next(13,36);
                    Tile(0xffdda2,x,136-h,11,h,2);
                    Glow(0xffba44,x+5,130-h,15,160);
                    Oval(0xffed8c,x+5,130-h,3,6);
                }
                for(int x=12;x<320;x+=32)
                {
                    int y=rand.Next(11,37);
                    Line(0xf2b968,1,x,0,x,y);
                    Star(0xffd377,x,y,6);
                }
            }
            void Store()
            {
                ink=0x202347;
                Fade(0x302d6c,0xd96f9c,0,186);
                City(true);
                Box(0x454774,0,40,320,123);
                Window(83,53,154,102,0x607bbe,0x718ade,0xf5c899,delegate{
                    for(int k=0;k<4;k++)
                    {
                        int y=93+k*13;
                        for(int x=86;x<246;x+=7) Box(Pick(0x92b4cd,0x8d88cf,0xffbaa5,0xf1bcb8),x,y-rand.Next(5),6,11);
                        Box(0x697fc2,83,y+10,160,3);
                    }
                    Box(0x9aefff,84,62,149,4);
                    Box(0x6288b2,154,44,10,111);
                    Tile(0xffe0ba,141,108,5,23,2);
                    Tile(0xffe0ba,172,108,5,23,2);
                });
                Floor(166,0x596da1,0x242858,0x929fc4);
                Tile(0x468fa7,-11,4,342,38,6,2.2f);
                Box(0x97efed,0,10,320,13);
                Box(0xff93b7,0,27,320,8);
                for(int i=0;i<17;i++) Tile(i%2==0?0xe86697:0xffcaa7,i*20-10,38,20,15,4,1);
                Glow(0xf78bb5,159,31,49,173);
                Oval(0xff86a4,160,25,18,18,2);
                Heart(0xfff0b6,160,25,10);
                Tile(0xcf577c,3,66,71,106,6,2);
                Tile(0x72d6e2,9,72,59,56,2);
                for(int j=0;j<3;j++)
                {
                    for(int i=0;i<5;i++) {
                        int x=13+i*11,y=77+17*j;
                        Tile(Pick(0xfaa3bc,0x7bc4ed,0xffb158,0x8eda9e),x,y,7,11,2,1);
                        Box(0xffeed7,x+1,y+3,5,4);
                    }
                    Box(0x415e91,10,89+17*j,57,3);
                }
                Tile(0x30365c,16,147,44,14,3);
                Box(0xffda83,48,132,16,5);
                Tile(0x5d65a3,251,92,62,82,7);
                Tile(0x263061,256,97,52,44,5);
                Glow(0x44edff,281,116,30,160);
                for(int i=0;i<14;i++) Oval(Pick(0x7af6fc,0xff91cc,0xffc572),rand.Next(261,303),rand.Next(115,135),5,5,1);
                Star(0xffe1ac,281,107,6);
                Tile(0x202549,265,149,30,14);
                Dot(0xffadbb,303,151,4);
                for(int i=0;i<77;i++)
                {
                    int x=rand.Next(320), y=rand.Next(177,238);
                    Line(x<160?0xff8abf:0x7decfa,1,x,y,x+rand.Next(5,17),y,99);
                }
            }
            void Train()
            {
                ink=0x1c233e;
                Fade(0x27385a,0x50718c,0,164);
                Window(8,14,304,114,0xc39974,0x11245b,0x885da0,delegate{
                    Glow(0x9966ff,91,69,88,128);
                    Stars(12,114,442);
                    Oval(0xefb393,211,72,23,23,1.5f);
                    Line(0xffdcb3,3,189,74,232,60);
                    var keep=g.Save();
                    g.TranslateTransform(211,72);g.RotateTransform(-19);
                    using(var p=new Pen(C(0xffdcad),3)) g.DrawArc(p,-38,-8,76,16,-17,199);
                    g.Restore(keep);
                    for(int i=0;i<3;i++)
                        Line(0xd0e7ff,1.5f,118+i*34,30+i*8,90+i*29,44+i*9,162);
                    for(int j=0;j<2;j++) for(int x=0;x<326;x+=5)
                        Dot(j==1?0x383471:0x865ba2,x,135+j*12,rand.Next(14,37));
                    foreach(int x in new[]{74,241}) Tile(0xc4a385,x,10,7,122,1);
                });
                Floor(164,0x6d586d,0x423b53,0xd49763);
                for(int i=0;i<2;i++)
                {
                    var keep=g.Save();
                    if(i==1) {g.TranslateTransform(320,0); g.ScaleTransform(-1,1);}
                    Tile(0x8c4f65,-16,84,62,91,14,2.6f);
                    Tile(0xc16b71,-9,89,50,55,11,1.6f);
                    Tile(0xf8cb9d,-6,88,40,22,6);
                    Tile(0x874361,-12,144,82,34,7);
                    Tile(0xbe6475,-12,139,80,16,7);
                    Line(0xffaf9c,2,2,142,60,142);
                    Tile(0xc69269,-10,121,67,6);
                    Line(0xfed47d,2,37,0,37,45);
                    Glow(0xffae4f,37,61,34,134);
                    Oval(0xffe9b8,37,62,9,10,1);
                    Tile(0xcb7648,23,49,28,10,5);
                    g.Restore(keep);
                }
                Tile(0x396b81,241,151,46,34,5,2);
                Tile(0xd89d6e,254,146,18,7);
                Box(0xe6af69,248,153,4,31);Box(0xe6af69,276,153,4,31);
                Star(0xffcb83,264,167,7);
            }
            void Aquarium()
            {
                ink=0x113e63;
                Fade(0x379aaf,0x226184,0,163);
                Window(-4,4,328,151,0x75d4cd,0x48c6da,0x255591,delegate{
                    for(int x=0;x<370;x+=24)
                    {
                        using(var b=new SolidBrush(A(0xaefffd,rand.Next(12,42))))
                            g.FillPolygon(b,new[]{new Point(x,0),new Point(x+13,0),new Point(x-33,155),new Point(x-79,155)});
                    }
                    for(int i=0;i<78;i++)
                    {
                        int x=rand.Next(320),y=rand.Next(149),r=rand.Next(1,6);
                        using(var p=new Pen(A(0xc6ffff,130),.8f)) g.DrawEllipse(p,x-r,y-r,r*2,r*2);
                        Dot(0xd9ffff,x-r/2,y-r/2,.8f);
                    }
                    for(int j=0;j<2;j++)
                    {
                        for(int x=0;x<330;x+=7)
                            Dot(j==0?0x256697:0x1b5380,x,166+j*11,rand.Next(19,45));
                    }
                    for(int j=0;j<14;j++)
                    {
                        int x=rand.Next(320),y=rand.Next(18,114);
                        int c=Pick(0x4e98b8,0x67b2cb);
                        Shape(c,x+4,y,x+11,y-4,x+11,y+4);
                        Oval(c,x,y,6,3);
                    }
                });
                Floor(168,0x5dafb6,0x205580,0x327b9d);
                Rug(0x8ed6d0,0x458cae);
                for(int j=0;j<2;j++)
                {
                    var keep=g.Save();
                    if(j==1) {g.TranslateTransform(320,0); g.ScaleTransform(-1,1);}
                    for(int i=0;i<10;i++)
                    {
                        int x=rand.Next(6,61),h=rand.Next(31,86);
                        using(var p=new Pen(C(Pick(0x29857f,0x3bc1b0,0x63caa0)),rand.Next(4,9)))
                            g.DrawBezier(p,x,155,x-14,136,x+10,139-h,x,155-h);
                    }
                    for(int k=0;k<9;k++)
                    {
                        int x=rand.Next(8,63),y=rand.Next(123,147);
                        Line(0xec7b89,6,x,166,x+5,y);
                        Line(0xff9890,4,x+4,y+7,x+12,y);
                    }
                    for(int k=0;k<19;k++) Oval(Pick(0x38688b,0x408ca5,0x547d9a),rand.Next(0,70),rand.Next(157,174),rand.Next(5,17),rand.Next(4,10),1);
                    Star(0xffcd75,43,162,11);
                    g.Restore(keep);
                }
            }
        }
    }
}
