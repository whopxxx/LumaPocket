using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Luma
{
    // Original 48-pixel drawings. All animation is driven by the caller's clock.
    internal static class Sprites
    {
        public static readonly string[] Names = {
            "海盐猫","栗子柴","草莓兔","小叶龙","糖果幽灵","彗星号","薄荷盆栽","暖手拿铁",
            "果冻心","蓝莓鲸","煎蛋吐司","南极企鹅","蜜糖蜂","荷叶蛙","日落云朵","星环水母"
        };

        const int Ink=0x32203e, Cocoa=0x5a344e, Paper=0xfffbf2, Light=0xffffff, Milk=0xffe5b0;
        const int Pink=0xff989f, Blush=0xffb9ae, Peach=0xffcc9e, Rose=0xe84869, Berry=0xa73959;
        const int Gold=0xffca4f, Sun=0xffeb8c, Mango=0xf58b36, Honey=0xc95d29;
        const int Leaf=0x399e72, Mint=0x78ebbf, Teal=0x317782, Lime=0xc2f77c;
        const int Sky=0x98e1fc, Ice=0xd5f6ff, Lilac=0xbdb2fc, Grape=0x735faa;
        const int Side=48;
        // No bitmap cache: a single small scratchpad per rendering thread.
        [ThreadStatic] static Artist brush;

        public static void Draw(Graphics g,int id,int size,int frame,int mood)
        {
            if(size<=0 || id<0 || id>=Names.Length)return;
            var painter=brush ?? (brush=new Artist());
            painter.Paint(id,frame,mood);
            using(var img=new Bitmap(Side,Side,PixelFormat.Format32bppArgb))
            {
                var bits=img.LockBits(new Rectangle(0,0,Side,Side),ImageLockMode.WriteOnly,img.PixelFormat);
                try{Marshal.Copy(painter.Argb,0,bits.Scan0,painter.Argb.Length);}
                finally{img.UnlockBits(bits);}
                var state=g.Save();
                try{
                    g.InterpolationMode=size<Side?InterpolationMode.HighQualityBilinear:InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode=PixelOffsetMode.Half;
                    g.DrawImage(img,new Rectangle(0,0,size,size),0,0,Side,Side,GraphicsUnit.Pixel);
                }
                finally{g.Restore(state);}
            }
        }

        sealed class Artist
        {
            public readonly int[] Argb=new int[Side*Side];
            readonly int[] pixels=new int[Side*Side];
            enum EyeShape { Shine, Lash, Button, Bean }
            EyeShape eyes;
            int mood,t,bob,wave,step,tilt,gaze;
            bool blink;
            static readonly int[] Steps={0,1,2,2,2,1,0,-1,-2,-2,-2,-1};
            static readonly int[] Hop={0,-1,-2,-2,-2,-1,0,0};

            public void Paint(int id,int frame,int expression)
            {
                Array.Clear(pixels,0,pixels.Length);
                mood=expression;
                eyes=EyeShape.Shine;
                t=frame&63;
                step=(frame&0x7fffffff)%12;
                wave=Steps[step];
                tilt=wave/2;
                gaze=mood==0?(t>=17&&t<23?1:t>=44&&t<50?-1:0):0;
                blink=t==14 || t==36 || t==39 || t==56;
                bob=mood==2?(t>>3)&1:mood==1||mood==3?Hop[t&7]:wave>0?-1:0;
                switch(id){
                    case 0: Cat();break;
                    case 1: Dog();break;
                    case 2: Rabbit();break;
                    case 3: Dino();break;
                    case 4: Ghost();break;
                    case 5: Ship();break;
                    case 6: Plant();break;
                    case 7: Latte();break;
                    case 8: Heart();break;
                    case 9: Whale();break;
                    case 10: Toast();break;
                    case 11: Penguin();break;
                    case 12: Bee();break;
                    case 13: Frog();break;
                    case 14: Sunset();break;
                    case 15: Jelly();break;
                }
                bob=0;
                // Leave expression badges in the outer corners, clear of the faces.
                if(mood==1){
                    Love(41,5+tilt,Rose);
                    Star(5,13+tilt,Gold,wave>0?2:1);
                }else if(mood==2){
                    int y=10-(t/3)%5;
                    Snore(39,y,6,Paper);
                    Snore(34,y-3,3,Lilac);
                }else if(mood==3){
                    Star(6,7,Gold,wave>0?3:2);
                    Star(41,10,Sun,wave>0?2:3);
                    R(2,29,5+wave,1,Gold);
                    R(3,32,5-wave,1,Pink);
                }
                // One continuous outline keeps the silhouette readable on photo backgrounds.
                for(int i=0;i<pixels.Length;i++){
                    int rgb=pixels[i];
                    if(rgb==0 && ((i>=Side&&pixels[i-Side]!=0) || (i<pixels.Length-Side&&pixels[i+Side]!=0) ||
                        (i%Side!=0&&pixels[i-1]!=0) || (i%Side!=Side-1&&pixels[i+1]!=0)))rgb=Ink;
                    Argb[i]=rgb==0?0:rgb|unchecked((int)0xff000000);
                }
            }

            void P(int x,int y,int c)
            {
                y+=bob;
                if((uint)x<Side && (uint)y<Side)pixels[x+y*Side]=c;
            }
            void R(int x,int y,int w,int h,int c)
            {
                for(int j=0;j<h;j++)for(int i=0;i<w;i++)P(x+i,y+j,c);
            }
            void L(int x,int y,int x1,int y1,int c)
            {
                int dx=Math.Abs(x1-x),sx=x<x1?1:-1,dy=-Math.Abs(y1-y),sy=y<y1?1:-1;
                int err=dx+dy;
                while(true){
                    P(x,y,c);
                    if(x==x1 && y==y1)break;
                    int twice=err*2;
                    if(twice>=dy){err+=dy;x+=sx;}
                    if(twice<=dx){err+=dx;y+=sy;}
                }
            }
            void E(int x,int y,int rx,int ry,int c)
            {
                for(int j=-ry;j<=ry;j++){
                    double f=j/(ry+.4);
                    int dx=(int)((rx+.4)*Math.Sqrt(1-f*f));
                    R(x-dx,y+j,2*dx+1,1,c);
                }
            }
            void B(int x,int y,int w,int h,int c)
            {
                R(x+2,y,w-4,h,c);R(x+1,y+1,w-2,h-2,c);R(x,y+2,w,h-4,c);
            }
            // A capsule stroke with rounded tips for soft paws, flippers and tails.
            void Stroke(int x,int y,int a,int b,int r,int c)
            {
                int n=Math.Max(Math.Abs(x-a),Math.Abs(y-b));
                for(int j=0;j<=n;j++)E(x+(a-x)*j/Math.Max(1,n),y+(b-y)*j/Math.Max(1,n),r,r,c);
            }
            void Star(int x,int y,int c,int r)
            {
                if(r>2)E(x,y,r-2,r-2,c);
                R(x-r,y,r*2+1,1,c);R(x,y-r,1,r*2+1,c);P(x,y,Paper);
            }
            void Love(int x,int y,int c)
            {
                for(int i=0;i<=4;i++)R(x-4+i,y+i,9-2*i,1,Ink);
                E(x-2,y,2,2,Ink);E(x+2,y,2,2,Ink);
                E(x-2,y,1,1,c);E(x+2,y,1,1,c);
                for(int i=0;i<=3;i++)R(x-3+i,y+i,7-2*i,1,c);
                P(x-2,y-1,Paper);P(x,y+2,Pink);
            }
            void Snore(int x,int y,int w,int c)
            {
                R(x-1,y-1,w+2,3,Ink);R(x-1,y+w-2,w+2,3,Ink);
                Stroke(x,y+w-1,x+w-1,y,1,Ink);
                R(x,y,w,1,c);L(x,y+w-1,x+w-1,y,c);R(x,y+w-1,w,1,c);
            }
            void Flower(int x,int y,int c)
            {
                E(x,y-2,1,2,c);E(x,y+2,1,2,c);E(x-2,y,2,1,c);E(x+2,y,2,1,c);
                E(x,y,1,1,Mango);P(x,y,Sun);
            }
            void Eyebrow(int x,int y,int c)
            {
                R(x-1,y-1,3,1,c);R(x-2,y,4,1,c);
            }
            void Eye(int x,int y,int iris)
            {
                int r=eyes==EyeShape.Bean&&mood!=3?1:2;
                if(mood==2 || blink && mood==0){
                    R(x-r,y+1,r*2+1,1,Ink);P(x-r-1,y,Ink);P(x+r+1,y,Ink);
                }else if(mood==1){
                    R(x-r+1,y-1,r*2-1,2,Ink);R(x-r-1,y,2,2,Ink);R(x+r,y,2,2,Ink);
                }else{
                    x+=gaze;
                    if(mood==0 && eyes==EyeShape.Button){
                        E(x,y,2,2,Ink);P(x-1,y-1,Paper);R(x-1,y+1,3,1,iris);return;
                    }
                    E(x,y,r,r+1,Ink);
                    R(x-r,y-1,r*2+1,3,Ink);
                    R(x-r+1,y+r,r*2-1,1,iris);
                    if(mood==3)Star(x,y,Sun,2);
                    else if(r==1)P(x-1,y-1,Light);
                    else{R(x-1,y-2,2,2,Light);P(x+1,y+1,Paper);}
                }
            }
            void Smile(int x,int y,bool cat=false)
            {
                if(mood==2){R(x-1,y+1,3,1,Cocoa);return;}
                if(mood==1||mood==3){
                    E(x,y+1,2,2,Ink);R(x-2,y,5,1,Ink);
                    R(x-1,y+2,3,1,Pink);P(x,y+1,Rose);
                }else if(cat){
                    P(x-3,y,Ink);R(x-2,y+1,2,1,Ink);P(x,y,Ink);R(x+1,y+1,2,1,Ink);P(x+3,y,Ink);
                }else{P(x-2,y,Ink);R(x-1,y+1,3,1,Ink);P(x+2,y,Ink);}
            }
            void Cheeks(int x,int y,int gap,int c=Pink)
            {
                for(int d=-1;d<=1;d+=2){
                    int a=x+d*gap;
                    E(a,y,2,1,c);P(a-1,y,Blush);P(a+1,y,Blush);
                }
            }
            void Face(int x,int y,int gap,int iris,bool cat=false)
            {
                Cheeks(x,y+4,gap+2);
                Eye(x-gap,y,iris);Eye(x+gap,y,iris);Smile(x,y+2,cat);
                if(eyes==EyeShape.Lash && mood==0 && !blink){
                    L(x-gap-2+gaze,y-1,x-gap-3+gaze,y-2,Ink);
                    L(x+gap+2+gaze,y-1,x+gap+3+gaze,y-2,Ink);
                }
            }
            void Paws(int x,int y,int gap,int c,int shade)
            {
                for(int d=-1;d<=1;d+=2){
                    int a=x+d*gap,b=y+(mood==3?d*tilt:0);
                    E(a,b,4,3,Cocoa);E(a,b,3,2,shade);E(a,b-1,3,1,c);
                    P(a-1,b+1,shade);P(a+1,b+1,shade);
                }
            }

            void Cat()
            {
                const int Blue=0x8ecbfa, Shade=0x5e8bcd, Stripe=0x4773b4;
                int tip=40+tilt;
                Stroke(32,37,39,35,4,Stripe);Stroke(39,34,tip,24+wave,4,Shade);
                Stroke(36,35,tip,26+wave,3,Blue);E(tip,24+wave,4,4,Ice);E(tip,23+wave,3,2,Paper);
                R(tip-3,29+wave,7,2,Shade);
                E(21,34,13,9,Shade);E(21,34,12,8,Blue);E(21,36,9,7,Paper);
                Paws(21,41,6,Light,Sky);
                // Pointed ears with the right tip twitching separately.
                for(int d=-1;d<=1;d+=2){
                    int a=21+14*d,h=d>0?tilt:0;
                    for(int i=0;i<=12;i++){
                        int w=Math.Min(13,i+2);
                        R(a-(d==1?w-1:0),5+i+h,w,1,Blue);
                        if(i>2)R(a-(d==1?w-2:2*d),5+i+h,w-4,1,Pink);
                    }
                    R(a-d,5+h,1,3,Ice);P(a-d*3,8+h,Milk);
                }
                E(21,20,17,12,Shade);E(21,19,17,12,Blue);
                E(21,22,17,9,Ice);E(21,22,16,8,Paper);
                E(21,13,13,5,Blue);E(21,18,4,3,Paper);
                R(20,7,3,5,Shade);P(21,12,Shade);
                R(15,8,2,3,Shade);R(25,8,2,3,Shade);
                R(5,18,4,1,Shade);R(33,18,4,1,Shade);
                for(int d=-1;d<=1;d+=2){
                    L(21+d*14,23,21+d*18,22,Stripe);
                    L(21+d*14,25,21+d*17,26,Stripe);
                }
                eyes=EyeShape.Lash;
                Face(21,21,7,0x30b6cc,true);R(20,20,3,1,Berry);P(21,21,Berry);
                // Coral collar and a swinging brass bell.
                R(12,30,19,3,Berry);R(13,30,17,2,Rose);R(15,30,6,1,Pink);
                E(21+tilt,34,3,3,Honey);E(21+tilt,33,2,2,Gold);
                R(19+tilt,33,5,1,Mango);P(20+tilt,32,Light);P(21+tilt,35,Cocoa);
                E(12,35,2,3,Shade);E(12,34,2,3,Ice);E(30,35,2,3,Shade);E(30,34,2,3,Ice);
                E(31,13,2,2,Mango);Star(31,13,Gold,3);Star(35,10,Light,1);
            }
            void Dog()
            {
                const int Fur=0xffb459, Shade=0xdc6c37, Chestnut=0x9b4738;
                int x=37+tilt,y=31+wave;
                E(x,y,7,8,Shade);E(x,y-1,7,7,Fur);E(x+1,y-2,5,5,Milk);
                E(x,y-1,4,4,Shade);E(x+1,y-2,3,3,Paper);E(x,y,2,3,Fur);
                E(21,34,13,9,Shade);E(21,33,12,8,Fur);E(21,36,9,7,Milk);
                Paws(21,41,7,Paper,Peach);
                for(int d=-1;d<=1;d+=2){
                    int a=21+d*11;
                    E(a,13,5,8,Shade);E(a,12,5,7,Fur);E(a,13,3,5,Chestnut);E(a,15,2,5,Pink);
                }
                E(21,21,17,12,Shade);E(21,20,17,12,Fur);
                E(21,22,17,9,Fur);E(21,13,9,4,0xffc574);R(18,10,4,1,Milk);P(16,11,Milk);
                E(21,26,15,6,Milk);E(21,25,15,5,Paper);E(21,22,7,4,Paper);
                Eyebrow(14,15,Paper);Eyebrow(28,15,Paper);
                eyes=EyeShape.Button;
                Cheeks(21,24,10);Eye(14,20,Honey);Eye(28,20,Honey);
                E(21,21,2,1,Ink);P(20,21,Paper);P(21,23,Ink);
                if(mood!=2 && (mood!=0||step<8)){
                    E(21,25,2,3,Cocoa);E(21,26,1,2,Rose);R(20,27+tilt,3,1,Pink);
                }
                P(18,23,Ink);P(24,23,Ink);R(19,24,2,1,Ink);R(22,24,2,1,Ink);
                R(11,31,20,3,Teal);
                for(int i=0;i<8;i++)R(12+i,31+i,19-2*i,1,i>4?Leaf:Mint);
                R(12,32,19,1,Leaf);Star(21,35,Milk,2);
                E(32,32,3,2,Leaf);E(33,31,2,1,Mint);
                E(13,36,2,3,Shade);E(13,35,2,3,Fur);E(29,36,2,3,Shade);E(29,35,2,3,Fur);
            }
            void Rabbit()
            {
                const int Shade=0xeea9b9, Cream=0xffebed;
                E(37,36,5,5,Shade);E(37,35,5,4,Paper);
                E(23,35,13,8,Shade);E(23,34,12,8,Cream);
                Paws(23,41,7,Paper,Shade);
                Stroke(15,16,13,8,4,Cream);Stroke(15,15,13,8,4,Paper);Stroke(15,15,13,8,2,Pink);
                E(31,15,5,9,Cream);E(31,15,2,6,Pink);
                E(35,10+tilt,5,4,Shade);E(35,9+tilt,5,4,Paper);
                E(23,25,17,9,Shade);E(23,24,17,9,Cream);E(23,23,16,8,Paper);
                eyes=EyeShape.Lash;
                Face(23,23,7,Rose,true);P(23,23,Berry);
                Flower(35,16,Rose);Flower(31,14,Pink);
                int y=35+tilt;
                E(23,y,7,5,Berry);E(23,y-1,7,5,Rose);
                for(int i=0;i<5;i++)R(18+i,y+2+i,11-2*i,1,i<2?Rose:Berry);
                E(20,y-1,3,2,0xff6987);R(19,y-2,2,1,Milk);P(22,y+1,Milk);P(24,y-2,Milk);P(26,y,Milk);P(24,y+3,Milk);
                R(18,y-5,11,2,Leaf);R(22,y-6,3,3,Leaf);P(23,y-3,Leaf);P(20,y-5,Mint);P(25,y-5,Mint);
                for(int d=-1;d<=1;d+=2){
                    E(23+d*8,y,4,3,Shade);E(23+d*8,y-1,4,3,Paper);
                }
            }
            void Dino()
            {
                const int Fern=0x5dce9c, Shade=0x329181, Dew=0x90ed9f;
                E(22,33,12,10,Shade);E(22,32,12,10,Fern);
                for(int i=0;i<4;i++){
                    int a=4+i*3,b=28+i*2+(3-i)*tilt;
                    E(a,b,2+i,2+i,Shade);E(a,b-1,2+i,2+i,Fern);
                }
                E(26,35,8,7,Milk);E(26,34,7,6,Sun);
                for(int i=0;i<4;i++){
                    int a=15-i*2,b=11+i*5;
                    E(a,b,4,4,Honey);E(a,b-1,4,4,Mango);E(a-1,b-2,2,2,Gold);
                }
                E(24,20,14,12,Shade);E(24,19,14,12,Fern);E(24,17,12,9,Dew);
                Eye(19,17,Leaf);Eye(32,17,Leaf);E(15,21,3,1,Pink);R(16,12,3,1,Lime);R(30,12,3,1,Lime);
                E(32,25,11,6,Shade);E(32,25,11,5,Milk);E(32,23,11,3,Fern);
                R(27,22,2,2,Shade);R(37,22,2,2,Shade);R(31,21,4,1,Dew);
                if(mood==1||mood==3){E(32,26,6,2,Cocoa);E(32,27,3,1,Pink);}
                L(22,24,25,26,Cocoa);R(25,26,16,1,Cocoa);
                R(26,26,3,1,Light);P(27,27,Light);R(36,26,3,1,Light);P(37,27,Light);
                Paws(23,41,7,Dew,Shade);
                Stroke(16,30,20,33+tilt,3,Shade);Stroke(16,29,20,32+tilt,2,Fern);
                R(12,34,2,2,Dew);P(14,32,Dew);
                E(21+tilt,7,4,2,Leaf);E(21+tilt,6,3,1,Lime);E(28+tilt,6,3,2,Leaf);
                L(24,9,24+tilt,6,Leaf);
            }
            void Ghost()
            {
                const int Mist=0xe7e0ff, Candy=0xffafcf;
                bob+=tilt;
                // Each scallop trails the preceding one as the ghost drifts.
                for(int i=0;i<4;i++){
                    int a=12+i*8,b=36+Steps[(step+3*i)%12];
                    E(a,b,4,4,Grape);E(a,b-1,4,4,Lilac);E(a,b-2,4,3,Mist);
                }
                R(8,23,33,12,Lilac);E(24,22,16,14,Lilac);E(24,21,16,14,Mist);
                R(9,22,30,12,Mist);E(23,19,14,11,Paper);E(23,23,14,10,Paper);
                for(int d=-1;d<=1;d+=2){
                    int x=24+d*17,y=27-d*wave;
                    E(x,y,4,4,Grape);E(x,y-1,4,4,Lilac);E(x,y-2,4,3,Paper);
                    E(x-2*d,y+1,2,2,Mist);
                }
                eyes=EyeShape.Button;
                Face(23,21,7,Grape);
                if(mood==0){R(20,22,7,4,Cocoa);R(21,26,5,1,Cocoa);P(21,22,Light);P(25,22,Light);R(22,25,3,1,Pink);}
                // The bow has a tiny golden candy bead in the knot.
                for(int d=-1;d<=1;d+=2){
                    E(23+4*d,32,3,3,Berry);E(23+4*d,31,3,2,Rose);P(23+5*d,31,Candy);
                }
                E(23,32,2,2,Mango);E(23,31,2,1,Gold);P(22,31,Paper);
                int a1=32+tilt;
                for(int i=0;i<4;i++){
                    R(a1-5-i,10-i,2,2,Pink);R(a1+4+i,10+i,2,2,Candy);
                    R(a1-5-i,11+i/2,2,2,Candy);R(a1+4+i,9-i/2,2,2,Pink);
                }
                E(a1,10,5,5,Grape);E(a1,10,4,4,Candy);E(a1,10,3,3,Rose);
                E(a1,10,2,2,Paper);P(a1,10,Rose);P(a1+1,10,Rose);P(a1+1,11,Rose);
                Star(13,16,Light,2);
                if(mood==0)Star(6,12+wave,Gold,2);
            }
            void Ship()
            {
                const int Steel=0x718abe, Shell=0xd5e8ff, Glass=0x243656;
                int jet=mood==2?0:step%3;
                // A three-stage exhaust and two swept fins.
                for(int i=-1;i<=1;i++){
                    int x=24+5*i,h=(i==0?7:4)+jet;
                    R(x-2,34,5,h,Mango);R(x-1,34,3,h+1,Gold);R(x,34,1,h-1,Paper);
                    if(mood!=2 && i!=0 && i*wave>0)P(x,35+h,Gold);
                }
                for(int i=0;i<2;i++){
                    int d=i==0?1:-1;
                    Stroke(24+12*d,26,24+17*d,34,3,Berry);
                    Stroke(24+12*d,25,24+17*d,33,3,Rose);
                    L(24+13*d,24,24+18*d,32,Pink);
                    R(24+17*d-2,34,5,2,Gold);
                }
                B(14,28,21,9,Glass);R(16,34,17,2,Steel);
                E(24,22,15,13,Steel);B(9,15,31,18,Steel);
                E(24,20,15,13,Shell);B(10,15,29,17,Shell);
                E(23,18,13,11,Paper);B(11,15,24,15,Paper);
                E(24,12,10,8,Berry);E(24,11,10,7,Rose);E(21,8,5,2,Pink);P(21,7,Paper);
                R(13,12,23,3,Light);
                B(11,14,27,16,Steel);B(12,15,25,14,Glass);B(12,17,25,11,0x30355a);
                R(14,16,7,1,0x486891);R(13,17,3,1,0x486891);
                for(int d=-1;d<=1;d+=2){
                    int a=24+d*6+gaze;
                    if(mood==2||blink)R(a-2,22,5,1,Mint);
                    else if(mood==1){R(a-1,19,3,2,Mint);R(a-2,20,1,2,Mint);R(a+2,20,1,2,Mint);}
                    else if(mood==3)Star(a,21,Gold,3);
                    else{E(a,21,1,3,Mint);R(a-1,19,3,2,Ice);}
                    R(24+d*8-1,24,3,1,Pink);
                }
                P(22,22,Mint);R(23,23,3,1,Mint);P(26,22,Mint);
                R(21,31,7,2,Mango);R(22,31,5,1,Sun);
                if(mood==0){Star(6,9+wave,Sun,2);Star(42,13-wave,Mint,2);}
            }
            void Plant()
            {
                const int Clay=0xf09868, PeachClay=0xffc398;
                int sw=wave;
                // Potted mint, with two broad leaves that swing past the rim.
                Stroke(23,25,23+sw,13,1,Teal);
                for(int d=-1;d<=1;d+=2){
                    int x=23+d*11+sw,y=17-d*tilt;
                    E(x,y,8,5,Teal);E(x,y-1,8,5,Leaf);E(x,y-2,7,4,d>0?Mint:0x8eea85);
                    L(x+4*d,y-2,x-10*d,y+2,Teal);L(x+2*d,y+1,x+d,y-1,Leaf);
                    R(x-4,y-4,3,1,Lime);
                }
                int a=21+sw;
                E(a,11,5,7,Leaf);E(a-1,10,4,6,0x96df72);E(a-2,8,3,3,Lime);L(a-2,8,a+2,16,Leaf);
                E(32+sw,10,6,4,Teal);Flower(33+sw,10,Paper);
                for(int j=0;j<=17;j++){
                    int inset=j/5;
                    R(8+inset,25+j,31-2*inset,1,Berry);
                    R(9+inset,25+j,29-2*inset,1,Clay);
                    if(j<=15)R(11+inset,25+j,23-2*inset,1,PeachClay);
                }
                R(14,42,19,2,Honey);R(13,42,21,1,Mango);
                B(6,21,35,7,0xbe5944);B(6,20,35,6,Clay);R(8,20,30,2,Milk);R(9,22,5,2,Peach);
                R(9,26,29,1,Honey);P(36,22,Milk);P(32,23,Milk);
                eyes=EyeShape.Bean;
                Face(23,33,6,Honey);
                R(19,39,9,1,Milk);P(18,38,Milk);P(28,38,Milk);
            }
            void Latte()
            {
                const int Cerulean=0x509ebd, Aqua=0x78dce3, Coffee=0x915239;
                E(24,40,19,4,Cerulean);E(24,39,19,3,Aqua);E(24,38,16,2,Ice);
                E(36,26,9,9,Cerulean);E(36,25,8,8,Aqua);E(37,25,5,5,0);
                E(20,29,15,12,Cerulean);E(20,28,15,11,Aqua);
                R(5,17,31,11,Aqua);E(18,28,12,9,0xa4eff1);R(6,20,24,10,0xa4eff1);
                R(7,23,2,6,Ice);P(8,30,Ice);R(12,37,5,1,Ice);
                E(20,17,15,6,Cerulean);E(20,16,15,6,Paper);
                E(20,16,13,4,Coffee);E(20,16,11,3,0xc27a45);
                // A tiny foam kitten poking its head through the crema.
                int k=14+tilt;
                for(int i=0;i<5;i++){
                    R(14,k-7+i,i+1,1,Milk);R(26-i,k-7+i,i+1,1,Milk);
                }
                E(20,k,7,4,Milk);E(20,k,6,3,Paper);
                if(mood==2||blink){R(16,k,2,1,Cocoa);R(23,k,2,1,Cocoa);}
                else{R(17,k-1,1,2,Cocoa);R(23,k-1,1,2,Cocoa);}
                P(20,k+1,Cocoa);P(16,k+1,Pink);P(24,k+1,Pink);P(15,k-4,Pink);P(25,k-4,Pink);
                eyes=EyeShape.Button;
                Face(20,28,6,Teal);
                for(int i=0;i<2;i++){
                    int x=9+22*i;
                    for(int j=0;j<7;j++)R(x+Steps[(step+j+i)%12]/2,11-j,1+(j+step)%3/2,1,Paper);
                }
            }
            void Heart()
            {
                const int Candy=0xff6688, Bubble=0xffaac6;
                int beat=step==1||step==2||step==5?1:0;
                // Tiny wings lift just before the pulse.
                for(int d=-1;d<=1;d+=2){
                    for(int j=2;j>=0;j--){
                        int a=24+11*d,b=25+j*3;
                        int x=24+(19-j)*d,y=b-4-wave+j;
                        Stroke(a,b,x,y,2,Grape);Stroke(a,b-1,x,y-1,2,Lilac);
                        Stroke(a,b-2,x,y-2,1,Light);
                    }
                }
                E(24,7+tilt,10,2,Gold);E(24,7+tilt,8,1,0);Star(18,6+tilt,Light,1);
                for(int k=0;k<3;k++){
                    int c=k==0?Berry:k==1?Rose:Candy;
                    int r=8+beat;
                    E(17,21-k,r,r,c);E(31,21-k,r,r,c);
                    for(int i=0;i<16+beat;i++)R(9+i-beat,24-k+i,31-2*i+2*beat,1,c);
                }
                E(17,18,7+beat,6+beat,Bubble);E(31,18,7+beat,6+beat,Bubble);
                R(14,18,21,6,Bubble);E(24,24,11,5,Bubble);
                E(16-beat,14-beat,2,1,Paper);R(13-beat,15-beat,2,2,Paper);P(12-beat,18-beat,Paper);
                R(28,13-beat,4,1,Paper);Star(34,16-beat,Light,2);
                eyes=EyeShape.Bean;
                Eye(18,23,Berry);Eye(30,23,Berry);Smile(24,24);
                E(15,27,2,1,Rose);E(33,27,2,1,Rose);P(14,27,Milk);P(32,27,Milk);
                L(24,35,27,32,Bubble);P(29,30,Bubble);
                if(mood==0){Star(9,35+wave,Gold,2);Star(39,9,Sun,1);}
            }
            void Whale()
            {
                const int BerryBlue=0x657ace, Blue=0x87aff9, Indigo=0x4b5792;
                int tip=wave;
                Stroke(31,30,39,25,4,Indigo);Stroke(31,29,39,24,4,BerryBlue);
                Stroke(39,26,39,20+tip,3,BerryBlue);
                Stroke(39,22+tip,34,17+tip,3,BerryBlue);Stroke(39,23+tip,42,15+tip,3,BerryBlue);
                E(35,17+tip,3,2,Blue);E(42,16+tip,2,3,Blue);P(42,15+tip,Ice);
                E(20,27,18,14,Indigo);E(19,26,17,14,BerryBlue);E(18,23,15,11,Blue);
                E(19,34,15,6,Ice);E(18,34,13,5,Paper);R(10,28,18,6,Paper);
                E(16,26,13,5,Blue);R(11,16,5,1,Paper);R(9,17,3,1,Paper);P(8,19,Ice);
                eyes=EyeShape.Button;
                Face(16,25,7,0x6365c4);
                int y=34+tilt;
                E(30,y,6,3,Indigo);E(30,y-1,6,3,BerryBlue);E(28,y-2,4,2,Blue);
                R(26,18,3,2,Ice);P(30,20,Ice);
                int h=7+tilt;
                R(16,h+2,3,13-h-2,0x55cfe1);
                for(int d=-1;d<=1;d+=2){
                    L(17,h+3,17+d*5,h,Sky);R(17+d*5-2,h,5,2,Sky);
                    int drop=h+1+(step+(d>0?4:0))%5;
                    E(17+d*9,drop,1,1,Sky);P(17+d*9,drop,Light);
                }
                Star(17,h-1,Paper,1);
            }
            void Toast()
            {
                const int Crust=0xbc653a, Dough=0xffdf95;
                int h=tilt;
                R(13,39,4,4,Crust);R(29,39,4,4,Crust);
                E(13,43,3,1,Honey);E(32,43,3,1,Honey);
                for(int k=0;k<3;k++){
                    int c=k==0?Crust:k==1?0xf7a549:Dough;
                    int shift=k*2;
                    B(6+shift,16,35-shift*2,26-shift,c);
                    E(23,13,19-shift,9-shift/2,c);B(4+shift,11,39-shift*2,10,c);
                }
                R(13,9,16,1,Milk);R(10,12,3,2,Milk);P(12,32,Milk);
                R(12,34,3,1,Mango);P(17,36,Mango);P(35,18,Mango);P(12,19,Mango);
                E(23,24,12,11,0xf8b967);E(17,29,6,6,0xf8b967);E(31,28,5,6,0xf8b967);
                E(23,23,12,11,Paper);E(17,28,6,6,Paper);E(31,27,5,6,Paper);
                E(23,22+h,9,9,Mango);E(23,21+h,9,8,Gold);E(22,18+h,7,4,Sun);
                R(19,16+h,4,1,Paper);P(18,17+h,Paper);
                eyes=EyeShape.Bean;
                Eye(18,22+h,Honey);Eye(28,22+h,Honey);Smile(23,24+h);
                R(15,25+h,3,1,Pink);R(29,25+h,3,1,Pink);
                if(mood==0)Star(37,9+h,Light,wave>0?3:2);
            }
            void Penguin()
            {
                const int Coat=0x3c446f, Blue=0x526193;
                E(16,42,5,2,Mango);E(30,42,5,2,Mango);E(16,41,4,1,Gold);E(30,41,4,1,Gold);
                E(23,25,15,18,Coat);E(23,22,15,15,Blue);
                E(23,32,11,10,Ice);E(23,31,10,10,Paper);
                for(int d=-1;d<=1;d+=2){
                    int x=23+d*18,y=33-d*wave;
                    Stroke(23+d*12,27,x,y,3,Coat);Stroke(23+d*12,26,x,y-2,2,Blue);
                }
                E(23,17,14,13,Berry);E(23,16,14,12,Rose);E(23,19,13,12,Blue);
                R(19,5,8,1,Pink);P(17,6,Pink);
                E(17,20,8,8,Paper);E(29,20,8,8,Paper);R(14,20,19,7,Paper);
                Eye(17,19,0x4c92db);Eye(29,19,0x4c92db);Cheeks(23,23,9);
                E(23,22,3,2,Honey);E(23,21,3,1,Gold);P(22,21,Paper);
                if(mood==1||mood==3)R(21,23,5,1,Berry);
                for(int d=-1;d<=1;d+=2){
                    E(23+15*d,19,4,6,Berry);E(23+15*d,18,4,6,Rose);E(23+16*d,17,3,4,Pink);
                    Star(23+16*d,17,Paper,2);
                }
                B(8,26,31,6,Berry);B(8,25,31,5,Rose);R(10,26,26,1,Pink);
                B(27,27,7,12,Berry);R(28,27,5,11,Rose);R(28,33,5,1,Paper);R(28,35,5,1,Paper);
                P(28,39,Berry);P(30,39,Berry);P(32,39,Berry);
            }
            void Bee()
            {
                const int Walnut=0x613e52, Chestnut=0x985953;
                int tip=wave;
                // Overlapping translucent-looking cells, two wing angles per stroke.
                E(28,13+tip,6,7,0x6dbbde);E(28,12+tip,5,6,Ice);
                E(36+tilt,15-tip,7,6,0x6dbbde);E(36+tilt,14-tip,6,5,Ice);
                E(37+tilt,13-tip,4,2,Paper);L(32,18,35+tilt,15-tip,Sky);
                for(int i=0;i<4;i++){
                    E(16+i*6,35+(i%2==0?0:tilt),2,3,Walnut);
                    P(15+i*6,36+(i%2==0?0:tilt),Chestnut);
                }
                L(40,26,45,26,Ink);
                E(28,27,14,10,Walnut);E(28,25,14,10,Chestnut);
                E(26,24,13,9,Gold);E(25,26,10,11,Walnut);
                E(25,24,10,9,Chestnut);E(24,24,7,9,Gold);
                E(16,26,13,12,Mango);E(16,25,13,11,Gold);E(15,23,11,9,Sun);
                eyes=EyeShape.Button;
                Eye(10,24,Honey);Eye(22,24,Honey);Cheeks(16,28,8);
                Smile(16,26);
                for(int d=-1;d<=1;d+=2){
                    int x=16+9*d+tilt;
                    L(16+4*d,15,x,9,Cocoa);L(17+4*d,15,x+1,9,Cocoa);
                    E(x,9,2,2,Walnut);R(x-1,8,2,1,Gold);
                }
                Flower(24,16,Paper);P(13,18,Paper);P(14,17,Paper);
            }
            void Frog()
            {
                const int Pond=0x449b6d, Apple=0x8cdc78, Pear=0xbbf486;
                E(23,40,20,4,Teal);E(23,39,20,4,Leaf);R(8,41,29,1,Mint);
                L(31,39,38,42,Pond);L(13,39,10,42,Pond);
                E(10,35,6,5,Pond);E(36,35,6,5,Pond);E(10,34,5,4,Apple);E(36,34,5,4,Apple);
                E(23,31,14,10,Pond);E(23,30,13,10,Apple);
                E(23,34,9,7,Milk);E(23,33,9,6,Paper);
                E(23,23,18,10,Pond);E(23,22,18,10,Apple);
                E(23,21,16,8,Pear);E(23,26,13,5,Milk);
                for(int d=-1;d<=1;d+=2){
                    int x=23+9*d;
                    E(x,16,7,8,Pond);E(x,15,7,7,Apple);E(x,15,5,5,Paper);
                    Eye(x,15,Pond);
                    E(23+d*13,23,3,1,Pink);P(23+d*12,23,Blush);
                    E(23+9*d,37+d*tilt,4,3,Pond);E(23+9*d,36+d*tilt,4,3,Apple);
                    P(23+9*d,38+d*tilt,Pear);
                }
                P(21,20,Pond);P(25,20,Pond);
                R(21,26,5,1,Ink);L(18,23,21,26,Ink);L(25,26,28,23,Ink);
                if(mood==1||mood==3||mood==0&&t>=26&&t<30){
                    E(23,26,4,2,Cocoa);E(23,27,3,1,Rose);
                    if(mood==0)Stroke(25,26,29+wave,24,1,Pink);
                }
                int x1=23+tilt;
                E(x1,11,7,2,Leaf);E(x1,10,6,1,Mint);L(x1,10,x1+5,9,Leaf);
                E(x1,7,2,3,Rose);E(x1+3,8,2,2,Pink);E(x1-3,8,2,2,Pink);
                E(x1,9,2,1,Gold);P(x1,7,Paper);
            }
            void Sunset()
            {
                int y=16+tilt;
                const int Apricot=0xffa363, SunsetRed=0xef6870, Lavender=0xaa97dc;
                // Bands of light on the water below the cloud drift in opposite directions.
                R(9+wave,40,16,2,0x78b5ef);R(29+wave,40,7,2,Sky);
                R(16-wave,43,16,1,Mint);R(12+wave,40,8,1,Ice);R(20-wave,43,7,1,Gold);
                E(27,y,11,11,SunsetRed);E(27,y-1,11,10,Apricot);E(27,y-3,10,8,Gold);
                E(27,y-6,8,5,Sun);R(24,y-10,6,1,Paper);R(21,y-8,4,1,Paper);
                R(16,y-1,23,2,Gold);R(17,y+3,21,2,SunsetRed);R(18,y+4,18,1,Apricot);
                L(12,y-4,14,y-3,Gold);L(16,y-10,18,y-8,Gold);R(40,y-3,4,1,Gold);R(40,y+1,2,1,Gold);
                for(int j=0;j<3;j++){
                    int c=j==0?Lavender:j==1?0xd9d4ff:Paper;
                    E(10,31-j,8,6,c);E(17,25-j,10,8,c);E(30,28-j,10,8,c);E(38,32-j,6,5,c);E(24,33-j,13,5,c);
                    R(10,29-j,29,7,c);
                }
                eyes=EyeShape.Bean;
                Face(23,28,7,Grape);
                Star(35,26,Gold,2);P(9,32,Ice);
                if(mood==0)Star(6,15+wave,Pink,2);
            }
            void Jelly()
            {
                const int Moon=0x8b7ed8, Violet=0xb396ed, Gummy=0xe5c5ff, Flamingo=0xffafd9;
                int phase=step;
                bob-=2;
                for(int i=0;i<5;i++){
                    int x=12+i*6,h=(i%2==0?11:14)+Steps[(phase+i*2)%12];
                    for(int j=0;j<h;j++){
                        int u=x+Steps[(phase+j+i*3)%12];
                        R(u-2,28+j,5,1,i%2==0?Moon:Teal);
                        R(u-1,28+j,3,1,i%2==0?Lilac:Mint);
                        if(j==h-1){E(u,28+j,2,2,i%2==0?Lilac:Mint);P(u-1,28+j,Paper);}
                    }
                }
                E(24,22,16,15,Grape);E(24,20,16,14,Violet);E(23,18,14,12,Gummy);
                E(21,15,10,8,0xf4d5ff);E(24,21,14,8,Gummy);
                R(15,12,6,2,Paper);R(13,14,3,2,Paper);P(12,17,Paper);
                for(int j=0;j<4;j++){
                    int x=12+8*j;
                    E(x,29,4,4,Grape);E(x,28,4,4,Violet);E(x,26,4,4,Gummy);
                }
                eyes=EyeShape.Lash;
                Face(24,21,7,Grape);
                Star(31,13,Paper,2);P(34,14,Paper);P(28,10,Flamingo);
                for(int x=3;x<=44;x++){
                    int q=(x-24)*(x-24);
                    int y=32-q/45+(x-24)*tilt/8;
                    R(x,y,1,2,Mango);P(x,y,Gold);
                    if(q>210)P(x,y-1,Sun);
                    if(q>324)R(x,y-2,1,2,Gold);
                }
                Star(38,29+tilt,Sun,3);
                if(mood==0)Star(8,9+wave,Paper,2);
            }
        }
    }
}
