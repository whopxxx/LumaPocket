using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Luma
{
    internal static class Showcase
    {
        public static readonly string[] Names={
            "漫格放课后","晨间小报","唱针慢转","潜水腕表","8 位冒险","航电座舱",
            "莓果手账","即刻成像","电子墨水","行情终端","山水留白","现代画廊",
            "橘猫番茄钟","午夜列车票","CRT 工作站","天文历","糖果抓抓机","霓虹赛车"
        };
        const int Ink=0x171823,Paper=0xfff7e7,White=0xfffff9;
        static readonly int[] Accents={
            0xffda39,0xa82628,0xff9664,0xf5703d,0x314936,0x91ffb1,
            0xc74468,0xffc79c,0x171819,0x6cf8ad,0xab3731,0x144f97,
            0x984a2f,0x932e36,0x8aff91,0xf6c37a,0x983c76,0xff4735
        };
        static void Word(Scene s,string text,int x,int y,int height,int color,int style=1)
        { s.Add("text",x,y,height,color,0,style,text); }

        public static Scene Create(int n)
        {
            var s=new Scene{Name=Names[n],Accent=Accents[n],Strength=34};
            switch(n)
            {
                case 0:
                    s.Add("chibi",2,31,165,-1,0,3).Outfit=Chibi.Preset(0);
                    Word(s,"放课后！",19,14,20,Ink,2);
                    s.Add("time",172,43,44,Ink);
                    s.Add("date",173,91,11,Ink,0,3);
                    s.Add("metric",174,149,22,White,0,1);
                    s.Add("metric",148,203,22,White,1);
                    Word(s,"GO!",32,192,31,White,0);
                    break;
                case 1:
                    s.Font=3;
                    Word(s,"Morning Post",11,5,36,Ink,0);
                    Word(s,"日报",261,15,16,Paper,2);
                    s.Add("date",13,50,12,Ink);
                    Word(s,"CITY EDITION",212,50,11,-1);
                    s.Add("time",149,76,60,Ink);
                    s.Add("metric",154,151,16,Ink,0,1);
                    s.Add("metric",235,151,16,Ink,1,1);
                    Word(s,"海风吹过灯塔",19,207,15,Ink,2);
                    s.Add("metric",154,207,16,Ink,8);
                    break;
                case 2:
                    s.Font=3;
                    s.Add("dial",17,46,153,Paper);
                    Word(s,"SIDE A",202,24,15,-1);
                    s.Add("time",200,53,41,Paper);
                    s.Add("date",202,110,15,Paper,0,2);
                    Word(s,"After Hours",199,197,17,Paper,0);
                    break;
                case 3:
                    s.Add("dial",62,22,196,White);
                    s.Add("date",8,96,9,Paper,0,2);
                    Word(s,"DIVE",266,97,12,0xaed7df);
                    Word(s,"60",272,114,15,-1);
                    break;
                case 4:
                    s.Font=2;
                    s.Add("time",35,44,57,0x253f34);
                    s.Add("date",36,105,13,0x253f34,0,3);
                    s.Add("pixel",134,104,59,-1,2,1);
                    Word(s,"1 UP",36,143,13,0x253f34);
                    Word(s,"POCKET",226,23,15,Ink);
                    Word(s,"A",288,160,12,Ink);
                    Word(s,"B",248,180,12,Ink);
                    break;
                case 5:
                    s.Font=1;
                    s.Add("time",104,11,28,0xd5ffcb,0,1);
                    s.Add("metric",9,64,28,0xe0fff0,0,3);
                    s.Add("metric",236,64,28,0xe0fff0,2,3);
                    s.Add("metric",15,181,19,White,1,1);
                    s.Add("metric",124,182,17,White,3,1);
                    s.Add("metric",224,181,19,White,4,1);
                    Word(s,"NAV",14,16,12,-1);
                    Word(s,"FCS",273,16,12,-1);
                    break;
                case 6:
                    s.Font=3;
                    Word(s,"Sweet day",32,44,20,0x743e4c,0);
                    s.Add("time",31,83,46,0x632e41);
                    s.Add("date",33,142,13,-1,0,1);
                    s.Add("decal",190,39,85,-1,1);
                    s.Add("decal",247,122,47,-1,23);
                    Word(s,"今天也要开心",183,177,15,0x813a51,2);
                    s.Add("decal",44,161,54,-1,19);
                    break;
                case 7:
                    s.Font=3;
                    s.Add("time",197,24,42,Paper);
                    s.Add("date",203,79,13,0xfeddae,0,2);
                    Word(s,"Summer",47,179,18,0x472b29,0);
                    Word(s,"FILM  35",214,199,13,Paper);
                    break;
                case 8:
                    s.Font=0;
                    s.Add("date",15,16,15,White);
                    s.Add("metric",226,14,17,White,8);
                    s.Add("time",23,47,107,Ink);
                    s.Add("metric",14,176,21,Ink,0,1);
                    s.Add("metric",119,176,21,Ink,1,1);
                    s.Add("metric",223,176,19,Ink,5,1);
                    break;
                case 9:
                    s.Font=1;
                    Word(s,"SYSTEM INDEX",13,10,15,Ink);
                    s.Add("time",224,7,20,Ink,0,1);
                    s.Add("metric",12,47,39,0xf1fff8,0,2);
                    s.Add("metric",12,109,39,0xf1fff8,2,2);
                    s.Add("metric",232,49,16,White,1,1);
                    s.Add("metric",232,107,16,White,3,1);
                    s.Add("metric",13,191,18,White,6);
                    s.Add("metric",117,191,18,White,7);
                    s.Add("metric",228,191,17,White,5);
                    break;
                case 10:
                    s.Font=3;
                    s.Add("time",23,27,56,0x292f2b);
                    s.Add("date",27,88,13,0x424f4d,0,1);
                    for(int i=0;i<4;i++) Word(s,"山水清音"[i].ToString(),272,21+i*25,21,0x273837,2);
                    Word(s,"静",275,129,12,White,2);
                    break;
                case 11:
                    s.Add("dial",18,21,140,Ink);
                    s.Add("date",189,19,18,Ink,0,2);
                    Word(s,"Form",187,75,27,White,0);
                    Word(s,"& Time",188,107,20,White,0);
                    s.Add("time",178,166,48,White);
                    Word(s,"No. 04",17,203,13,Ink);
                    break;
                case 12:
                    s.Font=1;
                    s.Add("focus",33,46,159,0x572d23);
                    s.Add("time",218,34,33,0x623626);
                    Word(s,"专注一刻",222,81,16,-1,2);
                    s.Add("sprite",216,122,83,-1,0);
                    break;
                case 13:
                    s.Font=2;
                    Word(s,"NIGHT EXPRESS",22,26,15,Paper);
                    s.Add("date",224,29,10,Paper,0,3);
                    s.Add("time",17,68,73,Ink);
                    Word(s,"深夜列车",25,149,16,-1,2);
                    s.Add("decal",117,136,70,-1,28);
                    Word(s,"A  /  08",236,75,11,Ink);
                    s.Add("metric",232,111,14,Ink,8,1);
                    break;
                case 14:
                    s.Font=2;
                    Word(s,"> STATUS",24,21,15,-1);
                    s.Add("date",170,24,12,0x91ca86,0,3);
                    s.Add("metric",25,66,19,0xc9ffc2,0);
                    s.Add("metric",25,97,19,0xc9ffc2,1);
                    s.Add("metric",25,128,19,0xc9ffc2,5);
                    s.Add("time",24,175,38,-1,0,1);
                    s.Add("decal",179,66,104,-1,8);
                    break;
                case 15:
                    s.Font=3;
                    s.Add("date",19,24,20,Paper,0,2);
                    Word(s,"LUNA",20,83,16,-1);
                    s.Add("time",16,167,50,White);
                    s.Effect=3;
                    break;
                case 16:
                    s.Font=1;
                    s.Add("time",106,10,42,0x5f2d59);
                    s.Add("sprite",25,118,71,-1,1,1);
                    s.Add("sprite",96,120,65,-1,2,1);
                    s.Add("sprite",233,128,59,-1,4,1);
                    s.Add("sprite",159,91,73,-1,8,3);
                    s.Add("metric",31,202,18,Ink,0);
                    s.Add("metric",142,202,18,Ink,1);
                    break;
                case 17:
                    s.Font=1;
                    s.Add("metric",17,28,55,White,2,3);
                    s.Add("metric",195,57,23,White,3,1);
                    s.Add("metric",195,116,23,White,9,1);
                    s.Add("time",18,193,31,White,0,1);
                    Word(s,"APEX",193,14,20,White);
                    s.Add("metric",194,197,21,White,0);
                    break;
            }
            return s;
        }

        public static Bitmap Paint(int n)
        {
            if(n<0 || n>=Names.Length) throw new ArgumentOutOfRangeException("n");
            var bmp=new Bitmap(320,240,PixelFormat.Format32bppArgb);
            using(var g=Graphics.FromImage(bmp))
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                new Canvas(g).Draw(n);
            }
            return bmp;
        }
        sealed class Canvas
        {
            readonly Graphics g;
            readonly Random rnd=new Random(268);
            public Canvas(Graphics g){this.g=g;}
            public void Draw(int n)
            {
                switch(n)
                {
                    case 0: Comic();break;
                    case 1: Press();break;
                    case 2: HiFi();break;
                    case 3: Diver();break;
                    case 4: Mini();break;
                    case 5: Pilot();break;
                    case 6: Diary();break;
                    case 7: Instant();break;
                    case 8: Reader();break;
                    case 9: Monitor();break;
                    case 10: Scroll();break;
                    case 11: Gallery();break;
                    case 12: Cat();break;
                    case 13: Train();break;
                    case 14: Terminal();break;
                    case 15: Moon();break;
                    case 16: Candy();break;
                    case 17: Race();break;
                }
            }
            void Box(int c,float x,float y,float w,float h,int a=255){Art.Rect(g,Art.A(c,a),x,y,w,h);}
            void Dot(int c,float x,float y,float r,int a=255){Art.Dot(g,Art.A(c,a),x,y,r);}
            void L(int c,float w,float x,float y,float u,float v,int a=255){Art.Line(g,Art.A(c,a),w,x,y,u,v);}
            void Oval(int c,float x,float y,float rx,float ry)
            {using(var b=new SolidBrush(Art.C(c))) g.FillEllipse(b,x-rx,y-ry,rx*2,ry*2);}
            void Ring(int c,float x,float y,float r,float w,int a=255)
            {using(var p=new Pen(Art.A(c,a),w)) g.DrawEllipse(p,x-r,y-r,2*r,2*r);}
            void Poly(int c,params float[] xy)
            {
                var p=new PointF[xy.Length/2];
                for(int i=0;i<p.Length;i++) p[i]=new PointF(xy[i*2],xy[i*2+1]);
                using(var b=new SolidBrush(Art.C(c))) g.FillPolygon(b,p);
            }
            void Tile(int c,float x,float y,float w,float h,float r)
            {
                using(var p=new GraphicsPath())
                using(var b=new SolidBrush(Art.C(c)))
                {
                    float d=Math.Min(Math.Min(w,h),r*2);
                    p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
                    p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);
                    p.CloseFigure();g.FillPath(b,p);
                }
            }
            void Fade(int top,int bottom)
            {
                using(var b=new LinearGradientBrush(new Point(0,-1),new Point(0,241),Art.C(top),Art.C(bottom)))
                    g.FillRectangle(b,0,0,320,240);
            }
            void Marks(int x,int y,int count,float radius,int c,float step)
            {
                var state=g.Save();g.TranslateTransform(x,y);
                for(int i=0;i<count;i++)
                {
                    L(c,i%5==0?2:1,0,-radius,0,-radius+(i%5==0?7:3));
                    g.RotateTransform(step);
                }
                g.Restore(state);
            }
            void Comic()
            {
                g.Clear(Art.C(0xfa6385));
                for(int x=0;x<200;x+=6) for(int y=0;y<240;y+=6)
                    Dot(0xb51d53,x+y%4,y,1.4f,115);
                for(int i=0;i<120;i++)
                {
                    float x=rnd.Next(-50,235),y=i%2==0?-10:250;
                    L(White,1,x,y,76+(x-76)*.63f,120+(y-120)*.63f,148);
                }
                Poly(Ink,161,0,320,0,320,240,108,240);
                Poly(0xffcd37,168,0,320,0,320,112,141,142);
                Poly(Ink,139,72,171,89,150,109);
                Oval(Ink,232,70,85,55);
                Oval(White,232,70,81,51);
                Poly(White,133,71,173,79,163,93);
                Poly(Ink,7,7,112,7,104,43,7,43);
                Poly(0xffe046,10,10,108,10,102,40,10,40);
                Poly(Ink,0,195,108,173,102,224,0,236);
                Poly(0xff3663,0,199,103,178,98,220,0,232);
                for(int i=0;i<5;i++) L(0xffce26,3,294+6*i,144,277+6*i,189);
                L(White,2,158,196,310,196);
            }
            void Press()
            {
                g.Clear(Art.C(0xf0ead7));
                Box(0xa82628,253,10,55,26);
                foreach(int y in new[]{44,67,70,198,231}) L(Ink,y==67?2:1,12,y,308,y);
                L(Ink,1,144,74,144,226); L(Ink,1,151,140,307,140);
                using(var img=Postcards.Paint(2))
                {
                    // Convert the coastal illustration into a two-ink newsprint engraving.
                    using(var attrs=new ImageAttributes())
                    {
                        attrs.SetColorMatrix(new ColorMatrix(new[]{
                            new[]{.35f,.35f,.31f,0,0},new[]{.51f,.51f,.47f,0,0},new[]{.13f,.13f,.13f,0,0},
                            new[]{0f,0,0,1,0},new[]{.01f,.02f,.02f,0,1}}));
                        g.DrawImage(img,new Rectangle(13,78,124,113),55,0,265,240,GraphicsUnit.Pixel,attrs);
                    }
                }
                for(int y=78;y<191;y+=3) L(Ink,.7f,13,y,137,y,85);
                for(int k=0;k<6;k++) L(Ink,.7f,241,206+k*3,306,206+k*3,175);
            }
            void HiFi()
            {
                Fade(0x602a29,0x361c24);
                for(int i=0;i<180;i++) Box(0xffbd61,rnd.Next(320),rnd.Next(240),rnd.Next(10,90),1,16);
                Dot(0x301720,95,127,96);
                Dot(0x171a22,93,122,95);
                for(int r=31;r<94;r+=3) Ring(0x44424b,93,122,r,1,151);
                Dot(0xd34932,93,122,28);Ring(0xffcc7c,93,122,25,1);
                Dot(0xffd58b,93,122,12);
                Tile(0x1e1c25,191,11,122,218,11);
                L(0xb77b58,1,201,46,302,46);
                L(0xb77b58,1,201,99,302,99);
                for(int i=0;i<20;i++) {
                    int h=3+(int)(Math.Abs(Math.Sin(i*.39))*21);
                    Box(i<14?0xff9966:0xc85a43,202+5*i,184-h,3,h);
                }
                Dot(0x171c26,17,19,13);Dot(0xb8a898,17,19,9);
                L(0xeedabb,4,18,19,95,13);
                L(0xeedabb,4,94,13,128,37);
                L(0xeaa76a,8,119,30,135,42);
            }
            void Diver()
            {
                Fade(0x0d2534,0x020f1b);
                for(int y=0;y<240;y+=18)
                {
                    Box(0x4b5e61,107,y,106,16);
                    Box(0x8da099,129,y,62,16);
                    Box(0x596863,129,y+9,62,7);
                }
                Dot(0xc9cdc0,160,120,118);
                Dot(0x3d525b,160,120,116);
                Dot(0x101c2b,160,120,113);
                Marks(160,120,60,111,0xe6c98a,6);
                Ring(0x8b9f9d,160,120,100,2);
                Dot(0x173445,160,120,98);
                Ring(0x365165,160,120,76,1);
                Ring(0x365165,160,120,65,1);
                for(int i=0;i<12;i++)
                {
                    var t=g.Save(); g.TranslateTransform(160,120);g.RotateTransform(i*30);
                    Box(0xffe3a7,-2,-78,4,11);g.Restore(t);
                }
                Poly(0xf96e37,154,10,166,10,160,17);
                Tile(0x102634,3,89,53,33,5);
                Tile(0x102634,260,88,58,50,5);
            }
            void Mini()
            {
                g.Clear(Art.C(0x292840));
                Tile(0xb4abc1,3,5,314,235,21);
                Tile(0xe4dce5,3,1,314,229,21);
                Tile(0x343346,11,14,202,177,15);
                Tile(0x637657,22,27,180,146,7);
                Tile(0xbfce8a,25,30,177,143,6);
                for(int y=32;y<173;y+=3) Box(0x416148,26,y,175,1,44);
                for(int x=33;x<196;x+=10) Box(0x475a3c,x,165,8,5);
                Tile(0x464259,251,49,22,62,3);
                Tile(0x333140,231,69,62,22,3);
                Dot(0x222437,262,80,9);
                foreach(int x in new[]{252,292})
                {
                    int y=x==252?160:140;
                    Dot(0x8c174b,x,y,15);Dot(0xe82e70,x,y-3,14);
                }
                for(int i=0;i<6;i++) L(0x6d607d,5,233+10*i,218,245+10*i,191);
                Tile(0x646272,81,202,39,8,4);Tile(0x646272,129,202,39,8,4);
                Dot(0xc23653,27,206,4);
            }
            void Pilot()
            {
                const int lime=0x9fffb2;
                Fade(0x0f2635,0x092329);
                for(int i=0;i<320;i+=16) L(lime,1,i,0,i,240,16);
                for(int i=0;i<240;i+=16) L(lime,1,0,i,320,i,16);
                Dot(0x1e5468,160,104,63);
                var keep=g.Save();
                g.TranslateTransform(160,104);g.RotateTransform(-17);
                using(var b=new SolidBrush(Art.C(0x684a38))) g.FillPie(b,-63,-63,126,126,0,180);
                L(White,1,-62,0,62,0);
                for(int j=-4;j<=4;j++)
                {
                    int dx=j%2==0?24:12;
                    if(j!=0)L(White,1,-dx,j*11,dx,j*11,153);
                }
                g.Restore(keep);
                Marks(160,104,60,63,lime,6);
                Ring(lime,160,104,64,1.3f);
                Ring(0xffca5c,160,104,7,2);
                L(0xffcc66,3,120,104,152,104);L(0xffcc66,3,168,104,200,104);
                for(int i=0;i<5;i++) {
                    L(lime,1,15,40+i*3,72-i*6,40+i*3,140);
                    L(lime,1,305,40+i*3,248+i*6,40+i*3,140);
                }
                L(lime,1,12,173,308,173,137);
                L(lime,1,12,227,308,227,137);
            }
            void Diary()
            {
                g.Clear(Art.C(0xffb6c3));
                for(int i=0;i<320;i+=16)Box(White,i,0,8,240,55);
                for(int i=0;i<240;i+=16)Box(White,0,i,320,8,58);
                Tile(0xc8717b,11,23,300,206,13);
                Tile(0xfffae7,11,17,298,205,13);
                for(int y=42;y<212;y+=17) L(0xf5c4bc,.7f,21,y,298,y);
                for(int y=32;y<212;y+=17)
                {
                    Dot(0xd5807c,157,y,3.8f);Dot(0xd5807c,171,y,3.8f);
                    Tile(0x794557,154,y-2,20,4,2);
                }
                L(0xffd187,5,31,69,132,69);
                var s=g.Save();g.TranslateTransform(244,105);g.RotateTransform(9);
                Box(0xfae1b8,-53,-58,102,119);
                Box(0xec9fa3,-23,-65,55,13);
                g.Restore(s);
                for(int i=0;i<4;i++) Dot(0xd98793,108+11*i,195,3);
            }
            void Instant()
            {
                Fade(0x634b3c,0x322a2c);
                for(int i=0;i<3300;i++)
                    Dot(i%2==0?0xf4c096:0x230f0e,rnd.Next(320),rnd.Next(240),rnd.Next(1,3)*.52f,65);
                var s=g.Save();
                g.TranslateTransform(104,108);g.RotateTransform(-7);
                Box(0x1c1515,-82,-87,169,196);Box(Paper,-86,-92,170,198);
                using(var image=Postcards.Paint(5))g.DrawImage(image,new Rectangle(-77,-83,151,148),61,0,246,240,GraphicsUnit.Pixel);
                Box(0xffdfb6,-34,-97,68,15,181);
                g.Restore(s);
                Box(0x1e1819,194,117,126,69);
                for(int i=0;i<11;i++) {
                    Box(Paper,198+i*12,121,7,5);Box(Paper,198+i*12,177,7,5);
                }
                using(var a=Postcards.Paint(4))g.DrawImage(a,198,130,57,43);
                using(var b=Postcards.Paint(3))g.DrawImage(b,259,130,57,43);
            }
            void Reader()
            {
                g.Clear(Art.C(0xe6e8df));Box(0x171819,0,0,320,46);
                L(Ink,3,12,159,308,159);
                for(int i=0;i<30;i++) Box(Ink,13+i*10,229,6,2);
                L(Ink,1,108,170,108,223);L(Ink,1,213,170,213,223);
            }
            void Monitor()
            {
                g.Clear(Art.C(0x0a1414));Box(0x6cf8ad,0,0,320,35);
                foreach(int y in new[]{98,166,220}) L(0x315044,1,10,y,310,y);
                L(0x315044,1,218,35,218,166);
                for(int i=0;i<3;i++)
                    L(0x6cf8ad,2,13+106*i,179,43+106*i,179);
                for(int i=0;i<48;i++)
                    Box(i%3==0?0xc87763:0x6cf8ad,14+i*6,228,3,4,130);
            }
            void Scroll()
            {
                g.Clear(Art.C(0xf7f3e5));
                for(int i=0;i<2400;i++) Dot(0xa29873,rnd.Next(320),rnd.Next(240),.6f,38);
                Dot(0xdf684c,207,80,28);
                for(int j=0;j<4;j++)
                {
                    int c=new[]{0xc5cbc0,0x98aaa3,0x5d7975,0x2f4f50}[j];
                    for(int x=0;x<320;x++)
                    {
                        int y=(int)(138+22*j+Math.Sin(x*.037+j*1.8)*12-58*Math.Exp(-Math.Pow((x-229+j*49)/28.0,2)))+rnd.Next(-3,4);
                        y=Math.Max(x<156?122:96,y);
                        if(x>232) y=Math.Max(y,96+Math.Min(60,(x-232)*2)+rnd.Next(-3,4));
                        float height=183+j*13-y;
                        if(height<=0) continue;
                        Box(c,x,y,1,height);
                        if(j>=2 && x%4==0) Poly(c,x-2,y+1,x,y-rnd.Next(3,11),x+2,y+1);
                    }
                    if(j<3) for(int k=0;k<36;k++) Box(0xf7f3e5,0,148+13*j+k,320,1,k*6);
                }
                Box(0xd7e0d7,0,185,320,55);
                for(int k=0;k<92;k++)Box(0x4a6665,rnd.Next(320),rnd.Next(187,239),rnd.Next(5,51),1,57);
                Poly(0x273635,139,210,173,210,167,214,144,214);
                L(0x273635,1,157,193,157,211);Poly(0x5d5144,155,193,145,208,155,208);
                Box(0xab3731,271,123,20,24);
            }
            void Gallery()
            {
                g.Clear(Art.C(0xfbf1d5));
                Box(0xe74a25,169,63,151,81); Box(0x1b429d,169,144,151,96);
                Box(0xffc835,0,175,90,65);Box(Ink,90,175,79,65);
                L(Ink,6,169,0,169,240);L(Ink,5,0,175,169,175);L(Ink,6,169,63,320,63);L(Ink,6,169,144,320,144);
                for(int x=103;x<165;x+=11) L(Paper,3,x,188,x,229);
            }
            void Cat()
            {
                Fade(0xffdfab,0xe7a572);
                for(int y=6;y<240;y+=13) for(int x=6;x<320;x+=13) Dot(White,x,y,1.2f,97);
                foreach(int x in new[]{48,177})
                {
                    Poly(0x823c29,x-24,83,x-18,10,x+41,53);
                    Poly(0xf08551,x-20,77,x-14,19,x+36,54);
                    Poly(0xfdb6a1,x-10,67,x-9,31,x+26,56);
                }
                Dot(0x8b4836,112,127,98);Dot(0xf1874e,112,125,94);Dot(0xffefd2,112,125,86);
                for(int i=0;i<3;i++) {
                    L(0x753e33,2,3,119+i*11,22,125+i*6);
                    L(0x753e33,2,202,125+i*6,220,119+i*11);
                }
                L(0x9e4633,2,225,107,291,107);
            }
            void Train()
            {
                g.Clear(Art.C(0x213345));Tile(0xf5dfad,10,14,300,211,12);
                Tile(0x963533,10,14,300,42,10);Box(0x963533,10,42,300,14);
                for(int y=21;y<219;y+=8) Box(Ink,217,y,2,4,119);
                Dot(0x213345,218,14,8);Dot(0x213345,218,225,8);
                for(int y=155;y<212;y+=4) Box(0x28232e,235,y,61,rnd.Next(1,4));
                L(0x8c5338,1,22,142,199,142);
                for(int i=0;i<4;i++) L(0x8c5338,1,25,178+i*6,99,178+i*6);
                for(int i=0;i<6;i++) L(0xffb168,2,177+i*6,27,167+i*6,43);
            }
            void Terminal()
            {
                g.Clear(Art.C(0x1c2825)); Tile(0x0b120e,7,6,306,228,25);
                Tile(0x11251c,11,11,298,218,22);
                for(int y=20;y<224;y+=4) Box(0x6dfa81,15,y,290,1,22);
                L(0x91ca86,1,24,48,294,48);L(0x91ca86,1,24,164,294,164);
                Box(0x8aff91,181,180,11,27);
                for(int y=68;y<146;y+=31) for(int i=0;i<9;i++) Box(0x3f7352,118+5*i,y+5,3,7);
            }
            void Moon()
            {
                Fade(0x101329,0x242244);
                for(int i=0;i<492;i++) Dot(White,rnd.Next(320),rnd.Next(240),rnd.Next(1,4)*.33f,rnd.Next(45,150));
                for(int r=81;r<140;r+=17) Ring(0xf4c78a,215,115,r,1,74);
                Marks(215,115,60,94,0xccaa88,6);
                Dot(0xddd6be,215,115,66);
                var s=g.Save();
                using(var p=new GraphicsPath()) {p.AddEllipse(149,49,132,132);g.SetClip(p);}
                for(int i=0;i<530;i++)
                {
                    int x=rnd.Next(149,281), y=rnd.Next(49,182),r=rnd.Next(1,10);
                    Dot(0x7a7069,x,y,r,32);
                    Ring(0xffefbb,x,y,r,.75f,93);
                }
                Dot(0x17182c,178,100,67,235);
                g.Restore(s);
                Dot(0xffbd5f,280,42,5);Dot(0xffe6c9,146,185,3);
            }
            void Candy()
            {
                g.Clear(Art.C(0xe06593));
                Tile(0xffa9c2,6,4,308,232,16);
                Tile(0xffe1aa,15,8,290,45,12);
                Tile(0x944c83,14,57,292,136,7);
                Tile(0x9ee3e0,20,62,280,123,6);
                for(int x=22;x<283;x+=18)Box(White,x,62,7,122,52);
                for(int i=0;i<39;i++) Dot(i%2==0?0xffdc78:0xff8f99,rnd.Next(32,287),rnd.Next(158,177),9);
                L(0x633e73,5,196,61,196,87);
                Tile(0x9e4687,180,80,32,13,5);
                foreach(int direction in new[]{-1,1})
                {
                    int x=196+direction*24;L(0x633e73,4,196+direction*12,89,x,109);
                    L(0x633e73,4,x,108,x-direction*9,116);
                }
                Tile(0xffe3c3,15,196,218,31,8);
                Dot(0xae3f68,267,215,15);Dot(0xfe5b6d,267,211,14);
                Dot(White,262,206,4);
                for(int x=33;x<=269;x+=236) {Dot(0xfd915f,x,30,13);Dot(0xffef97,x,30,8);}
            }
            void Race()
            {
                g.Clear(Art.C(0x10131a));
                for(int i=-240;i<320;i+=7)L(0x222735,2,i,0,i+240,240);
                Dot(0x121722,91,102,87);
                Marks(91,102,60,85,0x9fabb5,6);
                using(var p=new Pen(Art.C(0xff4735),4))g.DrawArc(p,5,16,172,172,-54,99);
                Poly(0xe83128,181,5,320,5,320,41,164,41);
                for(int x=266;x<320;x+=12)L(White,6,x,8,x-16,38);
                Box(0x141923,181,47,139,126);
                L(0x4b505c,1,193,108,309,108);
                Box(0x0b0b12,0,187,320,53);
                L(0xff4735,3,0,187,320,187);
                for(int i=0;i<8;i++) Box(0xe83128,12+i*18,231,14,3);
            }
        }
    }
}
