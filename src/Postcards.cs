using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Luma
{
    internal static class Postcards
    {
        public static readonly string[] Names={
            "花见古塔","落霞公路","海岸灯塔","风车草场","云上气球","远航白帆",
            "月面飞船","星尘黑洞","双星凌日","珊瑚花园","潜艇奇遇","水墨锦鲤",
            "黑胶午后","掌机时光","夏日苏打","奶油松饼","雏菊花田","迷幻回廊"
        };
        public static Bitmap Paint(int n)
        {
            if(n<0 || n>=Names.Length) throw new ArgumentOutOfRangeException("n");
            var bmp=new Bitmap(320,240,PixelFormat.Format32bppArgb);
            using(var g=Graphics.FromImage(bmp))
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                var brush=new Studio(g,n);
                brush.Paint(n);
            }
            var bits=bmp.LockBits(new Rectangle(0,0,320,240),ImageLockMode.ReadWrite,bmp.PixelFormat);
            try
            {
                var px=new byte[320*240*4];
                Marshal.Copy(bits.Scan0,px,0,px.Length);
                var grain=new Random(105);
                for(int i=0;i<px.Length;i+=4)
                {
                    int k=grain.Next(-8,9);
                    for(int j=i;j<i+3;j++) px[j]=(byte)Math.Max(0,Math.Min(255,px[j]+k));
                }
                Marshal.Copy(px,0,bits.Scan0,px.Length);
            }
            finally {bmp.UnlockBits(bits);}
            return bmp;
        }

        sealed class Studio
        {
            const int Ink=0x18283a,Milk=0xffefd4,Orange=0xfa6241;
            readonly Graphics g;
            readonly Random rng;
            public Studio(Graphics graphics,int id) { g=graphics; rng=new Random(31+id); }
            public void Paint(int n)
            {
                switch(n)
                {
                    case 0: Pagoda();break;
                    case 1: Road();break;
                    case 2: Beacon();break;
                    case 3: Meadow();break;
                    case 4: Balloons();break;
                    case 5: Sail();break;
                    case 6: Rocket();break;
                    case 7: Eclipse();break;
                    case 8: Binary();break;
                    case 9: Reef();break;
                    case 10: Sub();break;
                    case 11: Koi();break;
                    case 12: Vinyl();break;
                    case 13: Console();break;
                    case 14: Soda();break;
                    case 15: Cakes();break;
                    case 16: Daisies();break;
                    case 17: Tunnel();break;
                }
            }

            int R(int a,int b) {return rng.Next(a,b);}
            void Box(int c,float x,float y,float w,float h,int alpha=255)
            { Art.Rect(g,Art.A(c,alpha),x,y,w,h); }
            void Line(int c,float w,float x,float y,float u,float v,int alpha=255)
            { Art.Line(g,Art.A(c,alpha),w,x,y,u,v); }
            void Dot(int c,float x,float y,float r,int a=255)
            { Art.Dot(g,Art.A(c,a),x,y,r); }
            void Oval(int c,float x,float y,float w,float h,int a=255)
            { using(var b=new SolidBrush(Art.A(c,a))) g.FillEllipse(b,x-w,y-h,2*w,2*h); }
            void Poly(int c,params float[] xy)
            {
                PointF[] p=new PointF[xy.Length/2];
                for(int i=0;i<p.Length;i++) p[i]=new PointF(xy[2*i],xy[2*i+1]);
                using(var b=new SolidBrush(Art.C(c))) g.FillPolygon(b,p);
            }
            void Sky(int top,int low,int y=0,int end=240)
            {
                using(var b=new LinearGradientBrush(new Point(0,y-1),new Point(0,end+1),Art.C(top),Art.C(low)))
                    g.FillRectangle(b,0,y,320,end-y);
            }
            void Hill(int c,int y,int amp,double phase)
            {
                var p=new PointF[83];
                for(int i=0;i<=80;i++) p[i]=new PointF(i*4,y+amp*(float)(Math.Sin(i*.093+phase)+.21*Math.Cos(i*.227+phase)));
                p[81]=new PointF(320,245); p[82]=new PointF(0,245);
                using(var b=new SolidBrush(Art.C(c))) g.FillPolygon(b,p);
            }
            void Clouds(int top,int end)
            {
                for(int i=0;i<14;i++)
                {
                    int x=R(-10,350),y=R(top,end);
                    for(int j=0;j<6;j++) Oval(0xfff4de,x+R(-21,22),y-R(1,8),R(5,21),R(3,8),R(130,240));
                }
            }
            void Birds(int x,int y)
            {
                for(int i=0;i<5;i++)
                {
                    int u=x+11*i,v=y-4*i+R(-3,3);
                    Line(Ink,1.3f,u-4,v-2,u,v+1); Line(Ink,1.3f,u,v+1,u+5,v-3);
                }
            }
            void Sea(int y,int light,int dark)
            {
                Sky(light,dark,y);
                for(int i=0;i<368;i++)
                    Box(i%2==0?Milk:Ink,R(-30,320),R(y,240),R(2,28),R(1,3),R(9,65));
            }
            void Pagoda()
            {
                Sky(0xf7dbdf,0xfff3ca);
                Dot(0xf66b63,192,79,51);
                Hill(0xe0a697,136,18,3);
                Hill(0xad727a,150,19,5);
                Hill(0x684356,178,26,4);
                Line(Ink,2,229,26,229,194);
                for(int i=0;i<5;i++)
                {
                    int y=52+24*i,w=29+i*5;
                    Box(0xb43b37,229-w+15,y+4,w*2-30,25);
                    for(int x=229-w+17;x<229+w-16;x+=7) Box(0xffce80,x,y+12,4,8);
                    Poly(Ink,229-w,y,229-w+8,y+3,229,y-11,229+w-8,y+3,229+w,y,229+w-7,y+10,229-w+7,y+10);
                    Line(0xe18059,2,229-w+6,y+7,229+w-6,y+7);
                    Dot(0xff965f,229-w+9,y+13,2);
                    Dot(0xff965f,229+w-9,y+13,2);
                }
                Hill(Ink,190,16,5);
                for(int j=0;j<2;j++)
                {
                    int x=10+j*300;
                    int sign=j==0?1:-1;
                    Line(Ink,11,x,223,x+sign*47,149);
                    Line(Ink,5,x+sign*33,169,x+sign*101,185);
                    for(int i=0;i<273;i++)
                    {
                        int u=x+R(-110,110),y=R(112,172)+(int)(.004*(x-u)*(x-u));
                        Dot(i<150?0xc65478:i%2==0?0xf589a2:0xffc6c5,u,y,R(2,9));
                    }
                }
                for(int i=0;i<57;i++) Oval(0xf997a4,R(2,320),R(31,208),2.6f,1.3f);
                Birds(116,83);
            }
            void Road()
            {
                Sky(0x6e4d7c,0xff9146,0,142);
                Dot(0xffde87,194,94,41);
                for(int i=0;i<27;i++) Box(0xffb671,R(0,320),R(58,120),R(7,54),1,108);
                Poly(0xb95751,0,105,58,108,63,76,98,76,104,107,119,120,220,125,251,91,320,96,320,150,0,150);
                Poly(0x70354a,0,93,32,99,49,124,85,130,130,139,244,120,269,105,280,62,298,62,302,95,320,96,320,160,0,160);
                Sky(0xe77940,0x8b383a,133);
                Poly(0xffc572,169,133,179,133,310,240,24,240);
                Poly(0x38314d,171,133,177,133,294,240,39,240);
                for(int i=0;i<7;i++)
                {
                    int y=134+i*i*3;
                    Poly(0xffc053,173-i,y,175+i,y,175+i,y+2+i*2,173-i,y+2+i*2);
                }
                foreach(int x in new[]{30,110,263,299})
                {
                    int h=x==30?87:x==299?65:26,y=135+h/2;
                    Line(Ink,h*.15f,x,y,x,y-h);
                    for(int k=-1;k<=1;k+=2)
                    {
                        int u=x+k*h/5,v=y-h/2+k*5;
                        Line(Ink,h*.11f,x,v,u,v);Line(Ink,h*.11f,u,v+2,u,v-h/4);
                    }
                }
            }
            void Beacon()
            {
                Sky(0x549eb8,0xfbd393);
                Clouds(38,100);
                Sea(121,0x4093a0,0x10374b);
                Poly(0x25495b,320,99,260,128,196,144,168,161,160,176,122,198,155,240,320,240);
                Poly(0x4f7e65,320,99,260,124,196,144,167,161,255,147,320,124);
                Poly(Milk,219,140,231,54,249,54,260,133);
                Poly(0xcb4143,227,78,252,78,255,98,224,99);
                Poly(0xcb4143,221,119,258,119,260,133,219,140);
                Box(Ink,224,42,32,17);
                Box(0xffce5d,230,44,20,12);
                Poly(0xc4463e,219,42,240,26,261,42);
                Line(Ink,3,240,20,240,30);
                Box(Ink,220,57,40,5);
                Box(Ink,236,105,7,10);
                Birds(104,74);
                for(int i=0;i<83;i++)
                {
                    int x=R(168,320),y=R(158,212)+(320-x)/3;
                    Line(0x589b78,1,x,y,x-3,y+10);
                    Dot(i%2==0?Milk:0xf3b14f,x,y,R(1,4));
                }
            }

            void Meadow()
            {
                Sky(0x65b9df,0xfff9cc);
                Clouds(37,126);
                Hill(0x99b55a,143,15,2);
                Hill(0x61934f,159,18,4);
                Poly(0xffecc2,206,165,218,81,244,81,255,166);
                Poly(0x903e38,201,86,231,53,261,86);
                Box(0x603440,225,129,12,30);
                for(int i=0;i<4;i++)
                {
                    var s=g.Save();g.TranslateTransform(231,82);g.RotateTransform(23+90*i);
                    Line(Ink,3,0,0,0,62); Poly(Milk,0,25,13,16,13,61,0,61);
                    for(int j=26;j<61;j+=7) Line(0xbd774d,1,0,j,13,j);
                    g.Restore(s);
                }
                Dot(0xd15236,231,82,6);
                Hill(0x3e7347,182,24,3.4);
                for(int i=0;i<289;i++) Dot(i%3==0?0xffe06b:Milk,R(0,320),R(181,240),R(1,4));
            }
            void Balloons()
            {
                Sky(0x6f86cf,0xffbaae);
                Clouds(121,192);
                Hill(0x9184b3,180,18,3);
                Hill(0x63568c,204,21,4.5);
                for(int i=0;i<4;i++)
                {
                    var state=g.Save();
                    g.TranslateTransform(new[]{42,134,299,215}[i],new[]{151,122,109,73}[i]);
                    float k=new[]{.38f,.57f,.31f,1.2f}[i];g.ScaleTransform(k,k);
                    int c=new[]{0xc8618c,0x147e96,0xe88545,0xdf4942}[i];
                    Poly(c,-33,17,33,17,8,50,-8,50);
                    Oval(c,0,0,38,40);
                    Oval(Milk,0,1,25,42);
                    Oval(c,0,3,14,43);
                    Line(Ink,1,-8,48,-5,58);Line(Ink,1,8,48,5,58);
                    Box(0x8d4a36,-7,56,14,10);
                    g.Restore(state);
                }
            }
            void Sail()
            {
                Sky(0xefd4a7,0xff9070);
                Dot(0xff7248,185,91,52);
                Hill(0x719499,140,9,.4);
                Sea(142,0x3f8989,0x10394c);
                for(int i=0;i<103;i++)
                    Box(0xffbc78,R(121,217),R(143,221),R(4,35),1,157);
                Line(Ink,3,233,37,233,164);
                Poly(Milk,229,44,229,147,158,148);
                Poly(0xffce8d,238,75,238,151,282,152);
                Poly(Orange,233,37,250,43,233,48);
                Poly(Ink,155,157,291,157,273,174,173,174);
                Line(Milk,2,173,166,280,166);
                Birds(88,95);
            }
            void Stars()
            {
                Sky(0x131329,0x45265e);
                for(int i=0;i<500;i++) Dot(0xe6edff,R(0,320),R(0,240),i%21==0?1.4f:.68f,R(55,230));
            }
            void Rocket()
            {
                Stars();
                Dot(0x7666aa,110,521,362);
                for(int i=0;i<37;i++) Oval(0x534889,R(0,260),R(207,239),R(4,19),R(2,5));
                g.TranslateTransform(211,91);g.RotateTransform(34);
                Poly(0xff643b,-17,34,0,115,17,34);
                Poly(0xffeb7a,-12,35,0,85,12,35);
                Poly(0xdd3357,0,-10,-37,29,-43,62,0,30,43,62,37,29);
                Oval(Milk,0,0,23,57);
                Poly(0xea4654,-19,-30,0,-66,19,-30);
                Dot(Ink,0,-6,16);Dot(0x3ac9ed,0,-6,12);Dot(Milk,-4,-10,4);
                Box(0x366396,-21,32,42,12);
            }
            void Eclipse()
            {
                Stars();g.TranslateTransform(210,108);g.RotateTransform(-16);
                for(int i=108;i>50;i--) Dot(0xff9256,0,0,i,i>74?4:18);
                Dot(0xffefd7,0,0,57);Dot(0x09091d,0,0,53);
                for(int i=0;i<154;i++)
                {
                    int h=R(1,21),w=R(78,250);
                    using(var p=new Pen(Art.A(i%3==0?0xff8141:0xffeed0,R(22,104)),R(1,3)))
                        g.DrawArc(p,-w,-h,w*2,h*2,0,180);
                }
                Oval(0xfff3bc,0,1,230,3,210);
            }
            void Binary()
            {
                Stars();
                for(int r=163;r>98;r--) Dot(0xfe6c3f,221,86,r,4);
                Dot(0xffad54,221,86,100);
                for(int i=0;i<14;i++) {
                    int y=R(0,159),w=(int)Math.Sqrt(9700-(86-y)*(86-y));
                    Box(0xffdc75,221-w,y,2*w,R(1,7),116);
                }
                Dot(0xf0604f,172,129,60);
                Dot(0x241736,168,131,60);
                Dot(0x241736,276,62,19);
                Hill(0x993451,173,16,1.2);
                Hill(0x432043,193,20,5);
                Hill(0x18152b,218,20,2);
            }
            void Ocean()
            {
                Sky(0x4accc8,0x14315c);
                for(int i=0;i<57;i++)
                {
                    int x=R(0,390);
                    Line(0xb9ffff,R(3,19),x,0,x-103,193,R(3,14));
                }
                for(int i=0;i<73;i++)
                {
                    int x=R(0,320),y=R(1,207),r=R(1,6);
                    using(var p=new Pen(Art.A(0xbaffff,131),.85f)) g.DrawEllipse(p,x-r,y-r,r*2,r*2);
                }
                Hill(0x1d597b,173,13,2); Hill(0x103953,202,21,4);
            }
            void Reef()
            {
                Ocean();
                for(int i=0;i<18;i++)
                {
                    int x=R(0,320),y=R(134,219),c=i%2==0?0xfc6f68:0xffb174;
                    Line(c,6,x,y,x,240);
                    for(int j=0;j<6;j++) {
                        int u=x+R(-18,18),v=y+R(0,42);
                        Line(c,4,x,v+9,u,v);Line(c,4,u,v,u,v-8);Dot(c,u,v-8,2);
                    }
                }
                Hill(0x173d58,221,11,3);
                for(int i=0;i<9;i++)
                {
                    int x=84+i%3*71+R(-19,19),y=42+i/3*33+R(-9,9);
                    Poly(0xffb936,x+6,y,x+20,y-8,x+20,y+8);
                    Oval(0xff9052,x,y,12,8);Line(Milk,3,x,y-7,x,y+7);Dot(Ink,x-6,y-2,1.7f);
                }
            }
            void Sub()
            {
                Ocean();
                Line(0xf9ae29,11,224,89,224,48);Line(0xf9ae29,11,219,48,243,48);
                Box(Ink,239,39,8,18);Box(Orange,194,68,47,24);
                Poly(0xf59938,165,111,119,77,119,149);
                Oval(0xf99622,207,112,75,46);
                Oval(0xffcf46,203,103,71,38);
                for(int x=164;x<261;x+=41)
                {
                    Dot(Ink,x,105,17);Dot(0x3589bc,x,105,13);Dot(0x8ce2e8,x-3,102,8);Dot(Milk,x-6,99,3);
                }
                for(int x=173;x<245;x+=13) Dot(0xdc611e,x,141,2.5f);
                Poly(Orange,183,126,214,128,175,155);
            }
            void Koi()
            {
                Sky(0xf5eaca,0x98c0bc);
                for(int i=0;i<17;i++)
                {
                    int x=R(24,300),y=R(10,236);
                    using(var p=new Pen(Art.A(Milk,169),1.1f))
                        for(int h=4;h<16;h+=4) g.DrawEllipse(p,x-2*h,y-h,h*4,h*2);
                }
                for(int i=0;i<2;i++)
                {
                    var state=g.Save();g.TranslateTransform(164+i*72,122-i*23);g.RotateTransform(i==0?31:211);
                    int c=i==0?0xfff6e6:Ink;
                    Poly(c,-14,14,14,14,3,62,17,86,0,77,-15,88,-3,62);
                    Poly(c,-13,-18,-31,16,0,5,31,16,13,-18);
                    Oval(c,0,0,18,47);Oval(0xe84c2e,1,-32,10,13);Oval(0xe04e2b,-7,-3,10,19);
                    Dot(Orange,6,16,9);Dot(Orange,0,38,5);
                    foreach(int x in new[]{-11,11}) {Dot(Milk,x,-25,3);Dot(Ink,x,-25,1.7f);}
                    g.Restore(state);
                }
                foreach(int x in new[]{17,57,286})
                    using(var b=new SolidBrush(Art.C(x==17?0x376a58:0x578c6e))) g.FillPie(b,x-33,171+x%31,66,49,4,320);
            }
            void Checks(int a,int b)
            {
                g.Clear(Art.C(a));
                for(int x=0;x<320;x+=29) Box(b,x,0,14,240,54);
                for(int y=0;y<240;y+=29) Box(b,0,y,320,14,54);
            }
            void Vinyl()
            {
                Sky(0xf0c183,0xe47350);
                Box(0xbc3731,95,22,192,191);
                Box(0xfe5842,90,17,192,191);
                Dot(Ink,208,116,96);
                using(var pen=new Pen(Art.C(0x364253),1))
                    for(int r=43;r<95;r+=4) g.DrawEllipse(pen,208-r,116-r,r*2,r*2);
                Dot(0xf9bb49,208,116,38);
                Dot(Orange,208,116,32);Dot(Milk,208,116,6);
                Dot(Ink,106,39,17);Dot(Milk,106,39,12);
                Line(Milk,6,106,38,99,133);Line(Milk,6,98,131,137,165);
                Line(0xf19c3c,13,127,157,147,175);
            }
            void Console()
            {
                Checks(0xbca8e7,0xf7dca9);
                g.TranslateTransform(208,117);g.RotateTransform(12);
                Box(0x533f79,-70,-86,140,192);Box(0xffe8c9,-70,-93,140,191);
                Box(0x372951,-60,-82,120,98);Box(0x60c5c5,-52,-74,104,76);
                Dot(0xffce50,17,-46,18);
                Poly(0x13786d,-52,2,-52,-26,-24,-48,9,-18,41,-36,52,-18,52,2);
                Box(Ink,-58,43,48,14);Box(Ink,-41,26,14,48);
                Dot(0xce2d61,27,56,12);Dot(0xce2d61,49,34,12);
                for(int j=0;j<6;j++) Box(0x8c7f96,26+j*6,76,3,12);
            }
            void Soda()
            {
                Sky(0x8fdfda,0xfff8c9);
                for(int i=0;i<94;i++) Dot(Milk,R(1,320),R(0,240),R(1,4),169);
                Box(0xf99775,0,179,320,61);Oval(0xce6961,200,200,81,13);
                Line(Orange,9,219,96,256,14);
                for(int y=20;y<75;y+=14) Line(Milk,6,247-(y-20)*.45f,y,258-(y-20)*.45f,y+4);
                Poly(Milk,144,71,278,71,254,199,166,199);
                Poly(0x0fbcbd,153,79,269,79,247,190,172,190);
                Oval(0x71e9e4,211,80,59,11);
                for(int i=0;i<42;i++) Dot(0xeaffec,R(175,246),R(97,186),R(1,4),175);
                Dot(0xffe693,163,72,30);Dot(0xffac35,163,72,24);
                for(int i=0;i<9;i++) Line(Milk,1.8f,163,72,163+(float)Math.Cos(i*.7)*25,72+(float)Math.Sin(i*.7)*25);
                Dot(Milk,218,64,30);Dot(0xe33d49,216,27,12);
                Line(0x42794e,3,216,20,233,1);
                Line(Milk,5,183,111,191,175,164);
            }
            void Cakes()
            {
                Checks(0xffcca2,0xd45356);
                Oval(0xaf5255,196,179,110,38);Oval(Milk,196,173,110,38);
                Oval(0xe38a6b,196,170,96,30);Oval(Milk,196,169,92,28);
                for(int i=0;i<4;i++)
                {
                    int x=199+R(-4,4),y=143-i*23;
                    Oval(0x9e4a29,x,y+8,75,25);
                    Oval(0xffbe52,x,y,75,23);
                    Oval(0xe38634,x,y-7,73,20);
                }
                Oval(0xb44f15,198,67,48,13);
                for(int i=0;i<4;i++)
                {
                    int x=160+i*24,h=R(25,72);
                    Box(0xb44f15,x,70,11,h);Dot(0xb44f15,x+5,70+h,6);
                }
                Poly(0xffda54,172,59,193,41,225,50,225,62,207,76,172,69);
                Poly(0xffef89,172,59,193,41,225,50,205,68);
                for(int i=0;i<6;i++) {int x=R(107,166),y=R(169,190);Dot(0x353169,x,y,8);Dot(0x9592ba,x-2,y-3,2);}
            }
            void Daisies()
            {
                Sky(0x1b684f,0x144442);
                for(int i=0;i<340;i++) Dot(i%2==0?0xffc862:0x71ab72,R(0,320),R(0,240),R(1,6),126);
                for(int i=0;i<16;i++)
                {
                    var state=g.Save();
                    int r=i==15?33:R(9,21);
                    g.TranslateTransform(i==15?214:R(0,320),i==15?119:R(0,240));
                    for(int j=0;j<12;j++)
                    {
                        g.RotateTransform(30);
                        Oval(i%6==0?0xfca6a0:Milk,r,0,r*.76f,r*.32f);
                    }
                    Dot(0xffad19,0,0,r*.61f);
                    for(int j=0;j<14;j++) Dot(0xc06414,R(-r/3,r/3+1),R(-r/3,r/3+1),1);
                    g.Restore(state);
                }
            }
            void Tunnel()
            {
                int[] c={0x162346,0xe95933,0xfcc65d,0xf8e8bd,0x3c98a1};
                g.Clear(Art.C(c[0]));
                for(int i=0;i<21;i++)
                {
                    int r=284-i*13;
                    int x=160+i*3+(int)(27*Math.Sin(i*.47));
                    int y=130+(int)(23*Math.Cos(i*.58));
                    Dot(c[i%5],x,y,r);
                }
                Dot(0xffda79,214,118,8);
            }
        }
    }
}
