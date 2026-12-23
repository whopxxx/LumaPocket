using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Luma
{
    // Original 32-pixel drawings. All animation is driven by the caller's clock.
    internal static class Sprites
    {
        public static readonly string[] Names = {
            "海盐猫","栗子柴","草莓兔","小叶龙","糖果幽灵","彗星号","薄荷盆栽","暖手拿铁",
            "果冻心","蓝莓鲸","煎蛋吐司","南极企鹅","蜜糖蜂","荷叶蛙","日落云朵","星环水母"
        };

        const int Ink=0x262039, Paper=0xfffaec, Milk=0xffe7bb, Pink=0xff8c95;
        const int Gold=0xffce55, Mint=0x73edc6, Rose=0xe6517c, Lilac=0xc5b5ff;
        const int Side=32;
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
                    g.InterpolationMode=InterpolationMode.NearestNeighbor;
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
            int mood,t,bob,wave,step;
            bool blink;
            static readonly int[] Steps={0,1,2,1,0,-1,-2,-1};
            static readonly int[] Hop={0,0,-1,-2,-2,-1,0,0};

            public void Paint(int id,int frame,int expression)
            {
                Array.Clear(pixels,0,pixels.Length);
                mood=expression;
                t=frame&31;
                step=mood==3?(t*2)&7:t&7;
                wave=Steps[step];
                blink=t==13 || t==30;
                bob=mood==2?(t>>3)&1:mood==1||mood==3?Hop[step]:step>=4?-1:0;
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
                if(mood==1){
                    Love(24+(t/4)%2,3+(t/4)%2,0xff6a91);
                    if(step<4)Star(3,8,Gold,1);
                }else if(mood==2){
                    int y=7-(t/4)%4;
                    Snore(24,y,5,Paper);
                    if((t&8)==0)Snore(19,2,3,Lilac);
                }else if(mood==3){
                    Star(4,5,Gold,step<4?2:1);
                    Star(27,8,Paper,step<4?1:2);
                    R(1,18,step<4?3:5,1,Gold);
                    R(2,21,step<4?5:3,1,Pink);
                }
                // A shared 1px ink contour also surrounds detached glints and particles.
                for(int i=0;i<pixels.Length;i++){
                    int rgb=pixels[i];
                    if(rgb==0 && ((i>=Side&&pixels[i-Side]!=0) || (i<pixels.Length-Side&&pixels[i+Side]!=0) ||
                        (i%Side!=0&&pixels[i-1]!=0) || (i%Side!=31&&pixels[i+1]!=0)))rgb=Ink;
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
            void Star(int x,int y,int c,int r)
            {
                R(x-r,y,r*2+1,1,c);R(x,y-r,1,r*2+1,c);P(x,y,Paper);
            }
            void Love(int x,int y,int c)
            {
                Darken(x-2,y-1,5,5);Darken(x-3,y,7,2);Darken(x,y+4,1,1);
                R(x-2,y,2,1,c);R(x+1,y,2,1,c);R(x-2,y+1,5,1,c);
                R(x-1,y+2,3,1,c);P(x,y+3,c);P(x-1,y,Paper);
            }
            void Darken(int x,int y,int w,int h)
            {
                for(int j=y;j<y+h;j++)for(int i=x;i<x+w;i++)
                    if(pixels[j*Side+i]!=0)pixels[j*Side+i]=Ink;
            }
            void Snore(int x,int y,int w,int color)
            {
                for(int i=0;i<w;i++){
                    Darken(x+i-1,y-1,3,3);
                    Darken(x+i-1,y+w-i-2,3,3);
                    Darken(x+i-1,y+w-2,3,3);
                }
                R(x,y,w,1,color);L(x,y+w-1,x+w-1,y,color);R(x,y+w-1,w,1,color);
            }
            void Eye(int x,int y)
            {
                if(mood==2||blink){R(x-1,y+1,3,1,Ink);return;}
                if(mood==1){
                    P(x,y-1,Ink);P(x-1,y,Ink);P(x+1,y,Ink);
                }else if(mood==3){
                    R(x-1,y-1,3,3,Ink);P(x,y,Paper);P(x+1,y+1,Gold);
                }else{
                    R(x-1,y-1,2,3,Ink);P(x-1,y-1,Paper);
                }
            }
            void Face(int x,int y,int gap=4,bool cheeks=true)
            {
                if(cheeks){R(x-gap-2,y+2,3,1,Pink);R(x+gap-1,y+2,3,1,Pink);}
                Eye(x-gap,y);Eye(x+gap,y);
                if(mood==3||mood==1){
                    R(x-1,y+1,3,2,Ink);P(x,y+3,Ink);P(x,y+2,Rose);
                }else if(mood==2){
                    P(x,y+2,Ink);
                }else{
                    P(x-1,y+1,Ink);P(x+1,y+1,Ink);P(x,y+2,Ink);
                }
            }
            void Paws(int x,int y,int c,int shade)
            {
                for(int i=-1;i<=1;i+=2){
                    int px=x+i*5,py=y+(mood==3?i*wave:0);
                    E(px,py,3,2,Ink);E(px,py,2,1,shade);R(px-2,py-1,5,1,c);
                    P(px-1,py,Ink);P(px+1,py,Ink);
                }
            }
            void Cat()
            {
                const int Blue=0x91c9ef,Shadow=0x5981b3;
                int bend=wave/2;
                E(25,22,3,4,Shadow);E(27+bend,18,2,4,Blue);E(27+bend,16,2,2,Paper);
                R(25+bend,20,4,1,Shadow);
                E(14,22,9,6,Shadow);E(14,21,8,6,Blue);E(14,23,5,5,Paper);
                for(int i=0;i<8;i++){
                    R(5,5+i,2+i,1,Blue);R(22-i,5+i,2+i,1,Blue);
                    if(i>1){R(6,5+i,i-1,1,Pink);R(24-i,5+i,i-1,1,Pink);}
                }
                B(4,9,21,12,Shadow);B(4,8,21,12,Blue);
                B(4,12,21,8,Paper);R(12,11,5,3,Paper);R(13,10,3,2,Paper);
                R(10,8,2,3,Shadow);R(16,8,2,3,Shadow);R(13,8,2,2,Shadow);
                R(2,15,4,1,Ink);R(23,15,4,1,Ink);L(3,18,5,17,Ink);L(23,17,25,18,Ink);
                Face(14,14,5);P(14,14,Rose);R(8,20,13,2,Rose);
                E(14,22,2,2,Ink);E(14,22,1,1,Gold);P(14,21,Paper);
                Paws(14,27,Paper,Blue);
            }
            void Dog()
            {
                const int Fur=0xef9642, Honey=0xffb955, Shade=0xb55737;
                E(24,21,5,5,Fur);E(25,20+wave/2,4,4,Milk);E(24,21+wave/2,2,2,Shade);
                E(14,22,9,6,Shade);E(14,21,8,6,Fur);E(14,23,6,5,Milk);
                for(int i=0;i<7;i++){
                    R(5,5+i,3+i,1,Shade);R(20-i,5+i,3+i,1,Shade);
                    if(i>0){R(6,5+i,1+i,1,Honey);R(20-i,5+i,2+i,1,Honey);}
                    if(i>1){R(7,5+i,i-1,1,0xba5040);R(22-i,5+i,i-1,1,0xba5040);}
                }
                E(14,14,10,7,Fur);B(6,9,17,8,Honey);
                E(14,17,10,4,Milk);E(14,15,4,3,Paper);
                R(8,11,3,1,Paper);R(17,11,3,1,Paper);
                Face(14,14,5);
                R(13,14,3,1,Ink);P(14,15,Ink);
                if(mood==0&&step>2){R(13,16,3,2,Rose);P(14,18,Pink);}
                R(7,21,14,2,0x35bca6);
                for(int i=0;i<4;i++)R(10+i,22+i,9-2*i,1,Mint);
                P(14,23,Paper);
                Paws(14,27,Milk,Honey);
            }
            void Rabbit()
            {
                const int Shade=0xe3a9bc;
                E(23,24,3,3,Paper);E(15,23,8,5,Shade);E(15,22,7,5,Paper);
                E(10,9,3,6,Paper);E(10,8,1,4,Pink);
                E(20,9,3,6,Paper);E(20,8,1,4,Pink);
                if(step>=4 || mood==2){
                    E(21,5,4,2,Paper);R(22,7,3,1,Shade);
                }
                B(5,11,21,11,Shade);B(5,10,21,11,Paper);R(9,9,13,2,Paper);
                Face(15,15,5);P(15,15,Rose);
                R(8,21,14,2,Rose);
                E(15,24,4,3,0xc52c54);E(15,23,4,2,0xff5772);R(13,26,5,1,Rose);P(15,27,Rose);
                R(12,21,7,1,0x27a874);R(14,20,3,3,0x70d770);
                P(13,23,Milk);P(16,24,Milk);P(14,25,Milk);
                E(9,23+wave/2,2,2,Shade);E(9,22+wave/2,2,2,Paper);
                E(21,23+wave/2,2,2,Shade);E(21,22+wave/2,2,2,Paper);
                R(8,27,5,2,Paper);R(18,27,5,2,Paper);
            }
            void Dino()
            {
                const int Green=0x74d982,Shade=0x329b78;
                for(int i=0;i<4;i++){
                    E(14-i*2,7+i*4,3,3,0xff784b);E(14-i*2,6+i*4,2,2,Gold);
                }
                int tip=wave/2;
                L(3,19+tip,10,24,Shade);L(3,20+tip,10,25,Shade);
                L(4,19+tip,11,23,Green);L(4,20+tip,11,24,Green);
                E(15,21,8,6,Shade);E(15,20,8,6,Green);E(18,22,5,5,Milk);
                B(10,7,14,11,Shade);B(11,6,13,11,Green);B(17,10,12,9,Shade);
                B(17,10,12,8,Green);R(19,15,9,3,Milk);
                R(18,15,10,1,Ink);P(21,16,Paper);P(26,16,Paper);
                Eye(16,11);Eye(23,11);P(26,13,Shade);R(12,13,3,1,Pink);
                if(mood==1||mood==3){R(20,16,6,2,Ink);R(22,17,3,1,Pink);}
                E(13,20+tip,3,1,Shade);E(13,19+tip,2,1,Green);
                R(9,17,2,2,Shade);P(11,20,Shade);
                for(int i=0;i<2;i++){
                    int x=9+9*i,y=26+(mood==3?(i==0?wave:-wave):0);
                    R(x,y,6,3,Shade);R(x,y,6,2,Green);P(x+5,y+1,Milk);P(x+3,y+1,Milk);
                }
            }
            void Ghost()
            {
                const int Shade=0x947adf;
                int y=21+wave/2;
                E(15,14,10,9,Lilac);B(5,13,21,12,Shade);R(5,14,19,9,Lilac);
                for(int i=0;i<4;i++){
                    int x=7+i*5,k=24+(i%2==0?1:-1)*wave/2;
                    E(x,k,2,2,Shade);E(x,k-1,2,2,Lilac);
                }
                E(14,13,9,7,0xe8dcff);R(7,13,15,6,0xe8dcff);
                R(10,8,5,1,Paper);R(9,9,2,1,Paper);
                R(2,y-2,5,4,Lilac);R(24,y-3,5,4,Lilac);
                R(2,y-3,3,2,0xe8dcff);R(26,y-4,3,2,0xe8dcff);
                Face(15,14,5);
                R(10,20,4,3,Rose);R(17,20,4,3,Rose);R(13,21,5,1,Pink);
                E(15,21,1,1,Gold);
                if(mood==0)Star(26,6+wave,Gold,1);
            }
            void Ship()
            {
                int jet=wave>0?2:wave<0?0:1;
                B(10,20,12,5,0x545386);R(11,22,10,2,Ink);
                for(int i=0;i<3;i++){
                    int x=10+i*4,y=24+(i==1?2:0)+jet;
                    R(x,23,4,y-22,0xfc663e);R(x+1,23,2,y-21,Gold);R(x+1,23,2,2,Paper);
                }
                B(7,9,18,13,0x7578bb);B(8,7,16,14,0xb9daef);B(9,6,14,14,Paper);
                B(9,9,14,10,Ink);B(10,10,12,8,0x267f9d);
                R(12,10,8,1,Mint);Face(16,13,3,false);
                R(13,4,6,3,Rose);R(11,6,10,2,0xf56463);R(13,5,3,1,Pink);
                for(int i=0;i<6;i++){
                    R(8-i,15+i,1+i,1,Rose);R(23,15+i,1+i,1,Rose);
                }
                R(3,21,6,2,Rose);R(23,21,6,2,Rose);R(3,21,3,1,Pink);R(26,21,3,1,Pink);
                R(11,20,10,2,0x8ba8cf);R(14,20,4,1,Gold);
                if(mood==0){Star(4,7+step,Gold,1);Star(27,5+((step+4)%8),Mint,1);}
            }
            void Plant()
            {
                const int Leaf=0x2aaa70;
                int dx=wave/2;
                R(14,8,3,9,Leaf);L(14,14,7,10,Leaf);L(16,12,23,8,Leaf);
                E(8+dx,11,5,3,Leaf);E(7+dx,10,4,2,0x8deb85);
                L(5+dx,10,11+dx,12,Leaf);
                E(21+dx,9,5,3,Leaf);E(22+dx,8,4,2,Mint);L(19+dx,10,24+dx,8,Leaf);
                E(14+dx,7,3,4,Leaf);E(13+dx,6,2,3,0xb4ed6f);
                L(13+dx,6,15,11,Leaf);
                E(22+dx,13,3,2,Rose);E(22+dx,12,2,2,Pink);P(22+dx,12,Gold);
                B(6,16,19,13,0xa14d41);B(7,16,17,12,0xf68953);R(9,18,12,9,0xffb375);
                B(4,15,23,5,0xb85b4e);R(5,15,21,3,0xfe9856);R(6,15,15,1,Milk);
                Face(15,22,4);
                P(10,26,Milk);P(20,26,Milk);
            }
            void Latte()
            {
                const int Shade=0x488fb9;
                E(16,26,13,2,Shade);E(16,25,13,2,Mint);
                E(24,18,6,5,Shade);E(24,17,6,4,0x87e3ee);E(25,17,3,2,0);
                B(4,11,20,15,Shade);B(4,11,18,14,0x8fdfee);
                R(6,14,2,8,0xc0f8ee);
                E(14,12,10,3,Paper);E(14,12,8,2,0x9c5937);R(8,11,12,1,0xc98043);
                R(11,11,2,1,Milk);R(15,11,2,1,Milk);R(11,12,6,1,Milk);R(13,13,2,1,Milk);
                Face(14,18,5);
                for(int i=0;i<3;i++){
                    int x=8+6*i,y=9-((step+i*3)&3);
                    for(int j=0;j<4;j++)P(x+Steps[(step+j+i)&7]/2,y-j,Paper);
                }
            }
            void Heart()
            {
                int beat=step==1||step==2?1:0;
                for(int k=0;k<2;k++){
                    int c=k==0?0xb22d57:0xff526e;
                    E(10,13-k,7+beat,7+beat,c);E(21,13-k,7+beat,7+beat,c);
                    for(int i=0;i<14+beat;i++)
                        R(3+i-beat,15+i-k,26+2*beat-2*i,1,c);
                }
                E(10,11,6+beat,5+beat,0xff889c);E(21,11,6+beat,5+beat,0xff889c);
                R(10,11,12,5,0xff889c);
                R(7,8,5,2,Paper);R(6,10,2,2,Paper);R(20,8,3,1,Paper);
                L(18,24,24,18,0xf0416e);P(20,21,Milk);P(21,20,Milk);
                Face(16,15,5,false);R(7,17,3,1,Milk);R(22,17,3,1,Milk);
                if(mood==0){Star(4,23+wave,Gold,step<4?2:1);Star(27,5,Paper,1);}
            }
            void Whale()
            {
                const int Blue=0x5889db;
                int tip=wave;
                E(24,20,4,4,Blue);R(25,14+tip,3,7-tip,Blue);
                E(28,13+tip,2,3,Blue);E(24,13+tip,2,3,Blue);
                R(27,11+tip,2,2,0xa3e4ff);R(22,11+tip,2,2,0xa3e4ff);
                E(13,18,11,9,0x3c5498);E(13,17,11,8,Blue);E(11,15,8,5,0x7fb5fa);
                E(12,23,9,3,Paper);R(6,20,12,3,Paper);R(7,12,5,1,Paper);
                Face(12,17,5);E(20,22+tip/2,4,2,0x3c5498);E(20,21+tip/2,3,2,Blue);
                R(12,5,2,4,Mint);L(12,6,9,4,Mint);L(13,6,16,4,Mint);
                P(8,4,Mint);P(17,4,Mint);R(6,5+step%3,2,2,0x99e7ff);R(19,6+step%3,2,2,0x99e7ff);
            }
            void Toast()
            {
                B(5,12,21,16,0xb65735);B(3,7,25,12,0xb65735);
                B(6,12,19,15,0xf9a44a);B(4,6,23,11,0xf9a44a);
                B(7,10,17,16,Milk);B(5,8,21,9,Milk);
                R(6,9,2,2,Gold);P(9,22,Gold);R(22,20,2,2,Gold);P(12,24,Gold);
                E(15,15,8,6,Paper);E(10,18,3,4,Paper);E(19,18,4,4,Paper);
                E(15,16+wave/2,5,5,0xf78b25);E(15,15+wave/2,5,4,Gold);
                R(12,12+wave/2,3,1,Paper);Face(15,16+wave/2,3,false);
                R(7,18,3,1,Pink);R(21,18,3,1,Pink);
                R(8,27,4,2,0xa54f36);R(20,27,4,2,0xa54f36);
                if(mood==0)Star(25,5,Gold,step<4?1:2);
            }
            void Penguin()
            {
                const int Coat=0x37466d,Scarf=0xef4558;
                int flap=wave;
                E(15,17,10,11,Coat);
                E(5,20+flap,3,4,Coat);E(25,20-flap,3,4,Coat);
                E(15,21,7,6,0xaad7f4);E(15,20,7,6,Paper);
                E(11,14,5,5,Paper);E(19,14,5,5,Paper);
                R(8,17,15,2,Paper);
                Eye(11,14);Eye(19,14);R(7,16,3,1,Pink);R(21,16,3,1,Pink);
                R(13,15,5,1,Gold);R(14,16,3,1,0xf4862c);
                R(5,19,21,3,Scarf);R(6,19,19,1,Pink);R(19,20,4,6,Scarf);
                R(19,23,4,1,Milk);R(19,25,4,1,Milk);
                E(14,7,7,4,Scarf);B(5,6,20,5,Scarf);R(6,7,18,2,Pink);
                E(8+flap/2,5,2,2,Paper);
                E(10,28,3,1,Gold);E(20,28,3,1,Gold);
            }
            void Bee()
            {
                int flap=wave;
                E(18,10,4,5+flap,0x82daf2);E(18,9,3,3+flap,Paper);
                E(24,11+flap,4,4,0x82daf2);E(24,10+flap,3,2,Paper);
                E(19,18,9,7,0xe19931);E(19,17,9,6,Gold);
                R(19,12,3,13,Ink);R(24,14,2,9,Ink);R(27,18,3,1,Ink);
                E(10,17,8,8,0xf0a037);E(10,16,8,7,Gold);R(6,11,5,1,Milk);
                L(7,10,5,6,Ink);L(12,10,14,6,Ink);E(5,6,1,1,Gold);E(14,6,1,1,Gold);
                Face(10,16,4);
                R(13,23,2,4,Ink);R(19,24,2,3,Ink);
                E(14,26,1,1,0xb57549);E(20,26,1,1,0xb57549);
            }
            void Frog()
            {
                const int Green=0x8ed859, Shade=0x368b63;
                E(15,26,13,3,Shade);E(15,25,13,3,0x57b974);L(6,26,13,25,Shade);L(18,25,25,26,Shade);
                E(8,23,5,3,Shade);E(22,23,5,3,Shade);
                E(15,21,9,6,Green);E(15,22,6,5,Milk);
                B(4,11,23,9,Shade);B(4,10,23,9,Green);
                for(int x=9;x<=21;x+=12){
                    E(x,10,4,5,Green);E(x,10,3,3,Paper);Eye(x,10);
                    E(x+1,25+wave/2,2,1,0xb9e870);
                }
                R(6,14,4,1,Pink);R(21,14,4,1,Pink);
                L(11,14,13,16,Ink);R(13,16,5,1,Ink);L(17,16,19,14,Ink);
                if(mood==1||mood==3){R(13,15,5,3,Ink);R(14,17,3,1,Rose);}
                if(mood==0 && step>3){R(14,16,3,2,Rose);R(15,17,4,2,Pink);}
                P(14,13,Shade);P(16,13,Shade);
            }
            void Sunset()
            {
                int y=12+wave/2;
                E(18,y,8,8,0xfa6e55);E(18,y-1,7,7,Gold);
                R(13,y-6,5,1,Milk);R(10,y+2,17,2,0xff9546);R(12,y+5,13,1,0xff9546);
                R(6,9,2,1,Gold);R(27,6,2,1,Gold);R(28,11,2,1,Gold);
                E(10,17,6,6,Paper);E(22,18,5,4,Paper);
                B(2,18,27,8,0xa0a6ee);B(2,17,27,7,Paper);R(6,16,18,4,Paper);
                E(15,18,5,4,Paper);Face(15,19,5);
                R(5,24,6,1,Lilac);R(16,24,9,1,Lilac);
                R(8+wave,27,5,1,0x9de7ff);R(18+wave,27,6,1,Mint);
            }
            void Jelly()
            {
                const int Shade=0x755ec5, Body=0xc49af6;
                for(int i=0;i<5;i++){
                    int x=7+i*4,h=i%2==0?8:10;
                    for(int j=0;j<h;j++){
                        int u=x+Steps[(step+i+j)&7]/2;
                        R(u,18+j,2,1,i%2==0?Body:Mint);
                        if(j==h-1)R(u,18+j,2,1,Paper);
                    }
                }
                E(16,14,10,9,Shade);E(16,13,10,8,Body);
                E(15,10,7,5,0xeab3fc);R(11,7,6,1,Paper);R(10,8,2,2,Paper);
                R(6,12,21,6,Body);
                for(int i=0;i<4;i++){
                    E(8+i*5,18,3,2,Shade);E(8+i*5,17,3,2,Body);
                }
                Face(16,13,5);
                for(int x=2;x<=29;x++){
                    int q=(x-16)*(x-16);
                    int y=20-(q/45);
                    P(x,y,0xffb565);P(x,y-1,Gold);
                    if(q>100)P(x,y-2,Gold);
                }
                if(mood==0)Star(26,7+wave,Paper,1);
            }
        }
    }
}
