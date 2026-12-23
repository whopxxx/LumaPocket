using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    // A little illustrated sticker sheet. Each design uses a 100-unit square.
    internal static class Decals
    {
        public static readonly string[] Names = {
            "莓莓甜筒","樱桃切糕","黑糖珍奶","星糖甜甜圈","焦糖布丁","西瓜冰棒",
            "云朵耳机","软糖手柄","像素电脑","存档软盘","薄荷相机","螺丝仔",
            "柠檬吉他","黑胶唱片","街角音箱","彩虹琴键","游行小鼓","邮差小号",
            "仙人球","粉郁金香","红帽菇","破土新芽","太阳花","初夏草莓",
            "流火火箭","彩球旅行","芒果小车","白帆出海","蒸汽火车","夜航飞碟",
            "冰晶矿簇","睡帽月亮","星星尖帽","爱心药水","藏宝箱","飞页魔典"
        };

        public static void Draw(Graphics g,int id,int size,int frame,int mood)
        {
            if(size<1 || id<0 || id>=Names.Length)return;
            var state=g.Save();
            try{
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.ScaleTransform(size/100f,size/100f);
                double t=((frame+id*3)&31)*Math.PI/16;
                g.TranslateTransform(50,50+(float)Math.Sin(t)*(mood==3?3f:1.6f));
                g.RotateTransform((float)Math.Cos(t)*(mood==1?4f:2f));
                g.TranslateTransform(-50,-50);
                new Painter(g,frame,id,mood).Paint(id);
            }finally{g.Restore(state);}
        }

        sealed class Painter
        {
            const int Ink=0x312947,Plum=0x57456f,White=0xfffcf2,Cream=0xffedbd,Gold=0xffcf53,
                Ochre=0xed9444,Peach=0xffad83,Pink=0xff9fbf,Rose=0xef5883,Red=0xeb4b55,
                Sky=0x8fdaff,Blue=0x508be2,Mint=0x79e9c7,Teal=0x2cb4a0,Lime=0xb9e875,
                Leaf=0x70bd65,Lilac=0xc4acff,Purple=0x8a6ada,Cocoa=0x9e5c4b;
            readonly Graphics g;
            readonly int mood;
            readonly bool blink;
            readonly int pulse;
            public Painter(Graphics g,int frame,int id,int mood)
            {
                this.g=g;this.mood=mood;
                blink=((frame+id*3)&31)==6 || mood==2;
                pulse=(frame+id*2)&7;
            }
            static Color C(int c){return Color.FromArgb(c>>16,c>>8&255,c&255);}
            static Pen PenOf(int c,float w)
            {
                return new Pen(C(c),w){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round};
            }
            void L(int c,float w,params int[] v)
            {
                using(var p=PenOf(c,w))g.DrawLines(p,Points(v));
            }
            static Point[] Points(int[] v)
            {
                var a=new Point[v.Length/2];
                for(int i=0;i<a.Length;i++)a[i]=new Point(v[2*i],v[2*i+1]);
                return a;
            }
            void A(int c,float w,int x,int y,int width,int h,int start,int sweep)
            {
                using(var p=PenOf(c,w))g.DrawArc(p,x,y,width,h,start,sweep);
            }
            void P(int fill,params int[] v)
            {
                var pts=Points(v);
                using(var b=new SolidBrush(C(fill)))g.FillPolygon(b,pts);
                using(var p=PenOf(Ink,3.5f))g.DrawPolygon(p,pts);
            }
            void R(int c,int x,int y,int w,int h,int r)
            {
                using(var path=new GraphicsPath()){
                    int d=r*2;
                    path.AddArc(x,y,d,d,180,90);
                    path.AddArc(x+w-d,y,d,d,270,90);
                    path.AddArc(x+w-d,y+h-d,d,d,0,90);
                    path.AddArc(x,y+h-d,d,d,90,90);
                    path.CloseFigure();
                    using(var b=new SolidBrush(C(c)))g.FillPath(b,path);
                    using(var p=PenOf(Ink,3.5f))g.DrawPath(p,path);
                }
            }
            void E(int c,int x,int y,int rx,int ry,bool edge=true)
            {
                using(var b=new SolidBrush(C(c)))g.FillEllipse(b,x-rx,y-ry,rx*2,ry*2);
                if(edge)using(var p=PenOf(Ink,3.5f))g.DrawEllipse(p,x-rx,y-ry,rx*2,ry*2);
            }
            void D(int c,int x,int y,int r){E(c,x,y,r,r,false);}
            void Face(int x,int y,int d=12)
            {
                for(int a=-1;a<=1;a+=2){
                    int cx=x+a*d;
                    if(blink)L(Ink,3,cx-2,y,cx+2,y);
                    else if(mood==1)A(Ink,3,cx-3,y-2,6,6,200,140);
                    else E(Ink,cx,y,2,3,false);
                    E(Pink,cx+a*3,y+5,4,2,false);
                }
                A(Ink,2.6f,x-3,y,6,6,5,170);
            }
            void Spark(int x,int y,int s=6)
            {
                s+=pulse<3?1:0;
                P(Gold,x,y-s-1,x+2,y-2,x+s,y,x+2,y+2,x,y+s+1,x-2,y+2,x-s,y,x-2,y-2);
                D(Gold,x,y,2);
            }
            void Heart(int x,int y)
            {
                P(Rose,x,y+11,x-12,y,x-12,y-6,x-7,y-10,x-2,y-9,x,y-6,x+4,y-10,
                    x+9,y-10,x+13,y-6,x+13,y,x,y+11);
                L(White,2.5f,x-8,y-4,x-6,y-6);
            }
            public void Paint(int id)
            {
                switch(id){
                    case 0:
                        P(Gold,24,48,76,48,50,91);
                        L(Ochre,3,36,56,55,75);L(Ochre,3,43,69,56,56);L(Ochre,3,49,56,61,68);
                        E(Pink,50,35,29,24);
                        R(Pink,17,38,66,16,8);L(Pink,8,26,38,74,38);
                        L(Rose,4,33,23,37,26);L(White,4,47,20,53,19);L(Mint,4,63,26,67,23);
                        Face(50,34,13);Spark(81,16,5);break;
                    case 1:
                        P(Cream,13,46,66,26,86,43,86,81,13,81);
                        L(Pink,8,17,65,82,65);L(Rose,3,17,68,82,68);
                        P(White,13,46,65,24,86,42,86,52,73,54,66,61,59,53,13,54);
                        L(Ink,3,16,46,84,43);L(Ink,6,57,30,59,19,67,11);L(Leaf,2,57,30,59,19,67,11);
                        E(Red,54,30,10,10);D(White,51,27,3);Spark(25,24);break;
                    case 2:
                        P(Mint,49,38,64,8,73,12,59,39);
                        P(Cream,20,32,80,32,71,89,29,89);
                        P(Peach,24,54,43,57,62,52,76,53,71,89,29,89);
                        R(Pink,15,23,70,12,6);
                        for(int i=0;i<4;i++)D(Plum,35+i*10,81-i%2*5,4);
                        D(Cocoa,41,72,3);D(Cocoa,62,69,3);Face(50,46);Spark(85,16,4);break;
                    case 3:
                        E(Ochre,50,53,38,34);E(Pink,50,47,38,33);
                        E(Cocoa,50,47,14,13);E(White,50,50,11,9);
                        L(White,5,24,40,29,32);L(Mint,5,40,25,46,28);L(Rose,5,60,26,65,23);
                        L(Gold,5,72,36,77,41);L(White,5,73,55,70,60);L(Blue,5,54,69,60,66);
                        L(Gold,5,34,65,40,69);L(Purple,5,22,55,27,54);Spark(82,16,5);break;
                    case 4:
                        E(Sky,50,74,42,13);E(White,50,71,40,11);
                        P(Gold,16,68,28,28,72,28,84,68,77,73,50,76,23,73);
                        P(Cocoa,24,40,28,28,72,28,76,41,65,40,60,47,53,40,39,43,34,38);
                        E(Ochre,50,28,22,7);E(White,49,24,12,6);E(Red,52,16,7,7);
                        Face(50,56,15);Spark(83,25);break;
                    case 5:
                        R(Peach,43,58,14,33,7);R(Teal,25,12,50,61,14);
                        R(Rose,25,11,50,52,12);L(White,4,34,24,34,33);
                        D(Ink,46,24,2);D(Ink,61,29,2);D(Ink,55,35,2);
                        Face(50,45);Spark(83,23);break;
                    case 6:
                        A(Ink,15,15,15,70,78,175,190);A(Lilac,8,15,15,70,78,175,190);
                        A(White,3,16,14,68,76,218,38);
                        E(Sky,20,61,13,17);E(Sky,80,61,13,17);
                        R(Pink,20,40,15,43,7);R(Pink,65,40,15,43,7);
                        L(Ink,7,53,63,53,42,60,44);L(Gold,3,53,63,53,42,60,44);E(Purple,47,64,7,6);
                        Spark(79,15);break;
                    case 7:
                        P(Lilac,9,70,16,37,25,26,75,26,84,37,91,70,85,79,75,78,61,62,39,62,25,78,15,79);
                        L(White,4,24,34,39,34);L(Ink,7,23,47,39,47);L(Ink,7,31,39,31,55);
                        E(Mint,64,50,5,5);E(Rose,75,41,5,5);L(Plum,3,46,56,54,56);Spark(62,14);break;
                    case 8:
                        R(Lilac,15,15,70,57,9);R(Mint,22,22,56,37,7);
                        Face(50,39,14);L(White,3,28,34,34,28);
                        D(Rose,70,65,3);P(Cream,20,72,80,72,88,87,12,87);
                        L(Plum,3,28,78,72,78);L(Plum,3,44,83,56,83);Spark(86,12,4);break;
                    case 9:
                        P(Blue,17,12,72,12,84,24,84,87,17,87);
                        R(Sky,29,12,36,28,3);L(Plum,8,54,20,54,32);
                        R(White,26,48,48,39,4);Heart(50,68);D(White,78,36,2);break;
                    case 10:
                        R(Rose,21,21,16,13,4);R(Mint,10,28,80,53,9);
                        P(Cream,40,28,46,17,67,17,74,28);
                        L(Teal,6,15,59,85,59);E(White,52,54,22,22);E(Plum,52,54,16,16);
                        A(Blue,5,42,44,20,20,12,90);D(White,46,48,5);D(Gold,79,40,4);
                        L(White,3,18,37,27,37);Spark(85,15,5);break;
                    case 11:
                        L(Ink,7,50,32,50,17);L(White,2,50,32,50,17);E(Rose,50,14,6,6);
                        R(Gold,8,40,84,19,7);R(Sky,18,25,64,47,12);
                        R(Plum,25,33,50,29,8);
                        for(int i=0;i<2;i++)L(Mint,6,38+i*24,44,38+i*24,blink?44:51);
                        R(Gold,32,72,36,13,5);L(Ink,3,45,78,55,78);Spark(80,15,4);break;
                    case 12:
                        E(Gold,33,66,21,21);E(Gold,47,52,17,17);L(Gold,25,33,66,47,52);
                        A(White,3,18,51,30,30,127,62);
                        P(Cocoa,43,47,73,16,81,24,51,54);
                        P(Gold,65,19,79,9,90,20,79,32);
                        E(Plum,44,55,8,8);L(Cocoa,5,24,65,34,75);L(Cream,2,29,70,79,20);
                        Spark(23,29);break;
                    case 13:
                        E(Plum,49,51,38,38);E(Ink,49,51,30,30);
                        A(Plum,3,25,27,48,48,10,100);A(Lilac,3,18,20,62,62,188,66);
                        A(Blue,3,24,26,50,50,188,33);
                        E(Rose,49,51,17,17);D(Cream,49,51,5);Spark(83,18);break;
                    case 14:
                        L(Ink,11,27,33,27,18,73,18,73,33);L(Sky,5,27,33,27,18,73,18,73,33);
                        R(Pink,9,32,82,48,7);R(Cream,37,38,26,12,4);
                        for(int i=0;i<2;i++){int x=28+i*44;E(Plum,x,59,14,14);D(Sky,x,59,7);}
                        L(Ink,3,47,63,53,63);L(Ink,3,47,69,53,69);Spark(84,19);break;
                    case 15:
                        R(Purple,9,24,82,52,7);R(White,15,41,70,29,3);
                        for(int i=0;i<4;i++){
                            int x=29+14*i;
                            L(Ink,2,x,43,x,69);
                            if(i!=2)L(Ink,8,x,45,x,55);
                        }
                        D(Pink,20,33,4);D(Gold,31,33,4);D(Mint,42,33,4);
                        L(White,3,64,33,80,33);Spark(76,13,4);break;
                    case 16:
                        E(Sky,50,74,34,11);R(Rose,16,39,68,35,4);
                        L(Cream,4,19,54,29,70,40,53,50,70,60,53,71,70,81,54);
                        E(Gold,50,41,34,12);E(Cream,50,39,32,9);
                        L(Ink,8,13,15,40,38);L(Ink,8,87,15,60,38);
                        L(Peach,3,13,15,40,38);L(Peach,3,87,15,60,38);
                        E(Mint,39,37,6,6);E(Mint,61,37,6,6);Spark(49,17);break;
                    case 17:
                        R(Gold,21,42,48,30,12);R(White,28,48,34,17,7);
                        for(int i=0;i<3;i++){int x=35+i*10;L(Ink,4,x,33,x,51);L(Ink,5,x-2,33,x+2,33);}
                        R(Gold,10,40,64,11,4);
                        for(int i=0;i<3;i++)L(White,2,33+i*10,33,37+i*10,33);
                        P(Gold,59,40,85,24,85,66,59,51);E(Ochre,85,45,6,21);Spark(68,18);break;
                    case 18:
                        L(Ink,17,47,50,25,50,25,35);L(Leaf,10,47,50,25,50,25,35);
                        L(Ink,17,60,44,75,44,75,29);L(Lime,10,60,44,75,44,75,29);
                        R(Leaf,34,14,32,56,16);L(Lime,4,43,28,43,37);Face(50,43,9);
                        E(Pink,58,17,9,8);D(Gold,58,17,4);
                        P(Peach,26,63,74,63,66,87,34,87);R(Cream,22,57,56,12,5);
                        L(Rose,4,42,77,58,77);break;
                    case 19:
                        L(Ink,8,50,52,50,84);L(Leaf,3,50,52,50,84);P(Lime,48,85,30,77,18,55,39,63);
                        P(Leaf,52,85,64,63,83,53,73,76);
                        P(Pink,24,18,39,29,50,11,61,29,76,18,75,42,65,55,50,59,35,55,25,42);
                        Face(50,40);L(White,3,30,30,31,39);Spark(82,12,4);break;
                    case 20:
                        R(Cream,28,43,44,43,16);
                        P(Red,10,47,15,33,29,19,47,12,60,14,79,26,90,45,85,55,16,55);
                        E(White,34,30,8,7,false);D(White,60,29,6);D(White,74,43,6);
                        D(White,21,45,4);Face(50,68);Spark(80,16,5);break;
                    case 21:
                        L(Ink,8,50,72,50,40);L(Leaf,3,50,72,50,40);P(Lime,50,48,32,47,19,35,14,17,31,17,46,28);
                        P(Mint,50,42,56,25,70,17,86,18,81,35,68,44);
                        L(Leaf,3,28,29,43,42);L(Teal,3,60,37,73,27);
                        E(Cocoa,50,70,32,17);Face(50,67);D(Peach,29,68,3);Spark(50,14,4);break;
                    case 22:
                        for(int i=0;i<8;i++){
                            double t=i*Math.PI/4;
                            E(Cream,50+(int)(26*Math.Sin(t)),50+(int)(26*Math.Cos(t)),13,13);
                        }
                        E(Gold,50,50,23,23);Face(50,48);L(White,4,39,35,46,32);break;
                    case 23:
                        P(Red,17,45,24,31,40,24,61,24,78,32,84,47,76,65,57,85,46,87,24,65);
                        P(Lime,50,23,45,12,55,12,56,22,73,17,65,27,75,36,56,33,50,41,43,32,26,36,35,26,27,18);
                        Face(50,51,15);
                        for(int i=0;i<3;i++)L(Cream,3,38+i*12,65,38+i*12,68);
                        L(Cream,3,50,76,50,78);L(White,4,25,44,29,39);break;
                    case 24:
                        P(Ochre,23,61,40,76,14,88);L(Gold,4,23,78,30,70);
                        P(Rose,30,40,14,43,9,61,31,56);P(Rose,60,64,52,86,39,89,45,67);
                        P(White,23,54,38,32,58,17,87,11,84,35,73,53,46,73);
                        P(Rose,58,17,87,11,84,35,77,41);
                        E(Sky,54,42,11,11);D(White,50,38,4);L(Blue,5,30,65,44,51);Spark(24,18);break;
                    case 25:
                        L(Ink,6,35,57,42,79);L(Ink,6,65,57,58,79);
                        L(Cream,2,35,57,42,79);L(Cream,2,65,57,58,79);R(Ochre,38,73,24,15,4);
                        E(Pink,50,36,32,28);E(Gold,50,36,17,28);
                        L(Cream,4,45,19,42,26);Face(50,41,9);R(Pink,39,60,22,7,3);Spark(83,61,5);break;
                    case 26:
                        P(Gold,20,51,34,28,60,28,76,49);P(Sky,30,47,39,34,57,34,67,47);
                        L(Ink,3,48,35,48,47);R(Gold,10,47,80,25,10);D(White,79,57,5);
                        L(Ochre,3,38,54,47,54);D(Rose,17,57,3);
                        for(int i=0;i<2;i++){int x=29+42*i;E(Plum,x,71,11,11);D(White,x,71,5);}
                        Spark(78,23);break;
                    case 27:
                        L(Ink,6,49,14,49,71);L(Peach,2,49,14,49,71);
                        P(White,44,21,15,59,44,59);P(Gold,54,28,80,59,54,59);
                        P(Rose,49,11,67,17,49,24);P(Rose,11,64,89,64,75,82,26,82);
                        L(Cream,3,33,71,63,71);L(Blue,4,15,84,30,81,46,86,63,81,81,85);Spark(23,23);break;
                    case 28:
                        R(Rose,13,24,35,46,4);R(Sky,20,32,20,18,4);R(Gold,9,18,42,9,4);
                        R(Plum,61,31,13,24,4);R(Blue,45,46,39,25,6);R(Gold,56,28,23,8,3);
                        R(Rose,10,63,80,10,4);E(White,30,72,13,13);D(Rose,30,72,6);
                        E(White,66,73,10,10);D(Blue,66,73,5);
                        E(White,63,16,6,5);D(Cream,78+pulse/3,14-pulse/2,4);break;
                    case 29:
                        E(Plum,50,62,33,16);E(Sky,50,46,27,28);E(Mint,50,46,18,15);
                        Face(50,41,9);A(White,4,30,24,40,41,210,32);E(Lilac,50,58,42,11);
                        for(int i=0;i<5;i++)D((i+pulse/2)%2==0?Gold:White,19+15*i,58,3);
                        Spark(79,18);Spark(27,82,4);break;
                    case 30:
                        P(Mint,28,81,11,51,19,32,34,43,49,76);P(Blue,51,77,68,44,85,37,88,56,72,81);
                        P(Lilac,31,35,50,9,69,35,62,84,39,84);
                        P(Purple,31,35,50,9,42,37,47,84,39,84);L(Ink,3,42,37,56,41,69,35);
                        L(White,4,53,46,51,66);Spark(81,18);Spark(18,74,4);break;
                    case 31:
                        using(var path=new GraphicsPath()){
                            path.AddArc(13,16,70,70,18,242);
                            path.AddArc(39,4,57,57,215,-157);
                            path.CloseFigure();
                            using(var b=new SolidBrush(C(Gold)))g.FillPath(b,path);
                            using(var p=PenOf(Ink,3.5f))g.DrawPath(p,path);
                        }
                        A(Ink,3,26,48,11,10,10,155);E(Pink,28,60,5,3,false);
                        P(Lilac,18,30,23,15,48,11,61,26,48,21,44,29);
                        R(White,15,26,33,10,5);E(Cream,61,27,6,6);Spark(76,39,8);break;
                    case 32:
                        E(Purple,49,72,41,12);
                        P(Plum,20,70,39,28,65,12,84,21,66,24,62,41,77,70);
                        P(Lilac,27,54,71,54,76,65,22,65);
                        R(Gold,42,52,17,15,3);L(Plum,4,48,59,53,59);Spark(49,38,5);Spark(20,26);break;
                    case 33:
                        R(Ochre,39,11,22,18,4);
                        P(Sky,38,26,62,26,62,36,76,45,83,62,79,77,67,87,33,87,21,77,17,62,24,45,38,36);
                        P(Pink,24,57,37,54,65,58,76,54,77,66,72,77,65,81,34,81,26,74,23,66);
                        R(Cream,33,22,34,9,4);Heart(50,66);L(White,4,28,48,35,43);Spark(79,29);
                        D(White,57,45,3);break;
                    case 34:
                        R(Cocoa,14,23,72,57,11);L(Ochre,7,22,40,78,40);
                        R(Gold,22,23,10,57,5);R(Gold,68,23,10,57,5);R(Gold,12,45,76,10,4);
                        R(Cream,39,43,22,21,5);D(Ink,50,51,4);L(Ink,4,50,52,50,58);
                        Spark(22,15,4);Spark(82,16,5);break;
                    case 35:
                        P(Purple,10,29,50,35,90,29,90,79,58,81,50,87,42,81,10,79);
                        P(Cream,15,20,39,23,50,29,61,23,85,20,85,72,61,74,50,80,39,74,15,72);
                        L(Cocoa,3,50,30,50,78);L(Ochre,3,23,40,41,43);L(Ochre,3,23,50,41,53);
                        L(Ochre,3,23,60,37,62);Spark(68,44,10);
                        P(Rose,59,63,70,62,70,88,65,83,59,88);Spark(43,14,4);break;
                }
            }
        }
    }
}
