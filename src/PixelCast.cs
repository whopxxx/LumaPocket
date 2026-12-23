using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Luma
{
    internal static class PixelCast
    {
        public static readonly string[] Names={"樱桃学妹","星港少年","森林精灵","南瓜巫师","银狼队长","桃花忍者","奶油管家","海盐水手","枫叶剑客","雪兔法师","霓虹唱将","龙角骑士"};
        static readonly int[] Hair={0,2,6,4,8,3,11,7,9,8,5,10};
        static readonly int[] Clothes={0,7,11,1,8,6,10,7,2,9,4,3};
        const int Ink=0x24182f,White=0xfffaeb,Pink=0xff8295,Gold=0xffbd42,Ice=0x72f6e9,Scarlet=0xe24460,Shadow=0x584761;
        const int Side=40;
        [ThreadStatic] static Canvas canvas;
        public static void Draw(Graphics g,int id,int size,int frame,int mood,int hair,int clothes,float stride=0,int action=0)
        {
            if(size<=0 || id<0 || id>=Names.Length)return;
            if(hair<0 || hair>=Chibi.HairColors.Length)hair=Hair[id];
            if(clothes<0 || clothes>=Chibi.DressColors.Length)clothes=Clothes[id];
            var c=canvas??(canvas=new Canvas());
            c.stride=stride;c.action=action;
            c.Draw(id,frame,mood,Chibi.HairColors[hair],Chibi.DressColors[clothes]);
            using(var bitmap=new Bitmap(Side,Side,PixelFormat.Format32bppArgb)){
                var data=bitmap.LockBits(new Rectangle(0,0,Side,Side),ImageLockMode.WriteOnly,bitmap.PixelFormat);
                try{Marshal.Copy(c.output,0,data.Scan0,c.output.Length);}
                finally{bitmap.UnlockBits(data);}
                var state=g.Save();
                try{
                    g.InterpolationMode=InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode=PixelOffsetMode.Half;
                    g.DrawImage(bitmap,new Rectangle(0,0,size,size),0,0,Side,Side,GraphicsUnit.Pixel);
                }finally{g.Restore(state);}
            }
        }
        static int Blend(int a,int b,int percent)
        {
            int result=0;
            for(int shift=0;shift<24;shift+=8)
                result|=((((a>>shift)&255)*(100-percent)+((b>>shift)&255)*percent)/100)<<shift;
            return result;
        }
        sealed class Canvas
        {
            readonly int[] pixels=new int[1600];
            public readonly int[] output=new int[1600];
            static readonly int[] Wind={0,1,2,1,0,-1,-2,-1};
            int yShift,frame,mood,id,wave,h,hl,hs,d,dl,ds,skin,shade;
            bool shortHair;
            public float stride;
            public int action;
            void P(int x,int y,int c)
            {
                y+=yShift;
                if((uint)x<40 && (uint)y<40)pixels[x+y*40]=c;
            }
            void R(int x,int y,int width,int height,int c)
            {
                for(int i=0;i<height;i++)for(int j=0;j<width;j++)P(x+j,y+i,c);
            }
            void B(int x,int y,int w,int n,int c)
            {
                R(x+2,y,w-4,n,c);R(x+1,y+1,w-2,n-2,c);R(x,y+2,w,n-4,c);
            }
            void L(int x,int y,int u,int v,int c)
            {
                int n=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
                for(int i=0;i<=n;i++)P(x+(u-x)*i/n,y+(v-y)*i/n,c);
            }
            void Glint(int x,int y,int c)
            {
                R(x-1,y,3,1,c);R(x,y-2,1,5,c);P(x,y,White);
            }
            void Bow(int x,int y,int color)
            {
                R(x-4,y-2,3,5,Ink);R(x+2,y-2,3,5,Ink);R(x-3,y-1,7,3,Ink);
                R(x-4,y-1,3,3,color);R(x+2,y-1,3,3,color);
                R(x-4,y-1,2,1,White);R(x+2,y-1,2,1,White);
                R(x-1,y,3,1,color);P(x,y,Gold);
            }
            void Flower(int x,int y,int color)
            {
                R(x-1,y-3,3,7,color);R(x-3,y-1,7,3,color);R(x-2,y-2,5,5,color);
                P(x-1,y-1,White);R(x-1,y,3,1,Gold);R(x,y-1,1,3,Gold);
            }
            public void Draw(int character,int f,int expression,int hair,int cloth)
            {
                Array.Clear(pixels,0,pixels.Length);id=character;frame=f&31;mood=expression;
                int step=mood==3?(frame*2)&7:frame&7;
                wave=Wind[step];
                h=hair;hs=Blend(h,Ink,35);hl=Blend(h,White,44);
                d=cloth;ds=Blend(d,Ink,35);dl=Blend(d,White,50);
                skin=id==1||id==8||id==11?0xf6bd8a:0xffdfbe;shade=Blend(skin,0xba485a,37);
                shortHair=id==1||id==4||id==6||id==8||id==11;
                yShift=mood==1||mood==3?(step>=2&&step<=4?-2:0):0;
                Back();Body();
                yShift+=(mood==2?(frame/5)%2:mood==0&&step>=4?-1:0);
                Face();Haircut();Accessories();
                yShift=0;
                if(mood==1){
                    int y=3+frame/3%2;R(32,y,2,1,Scarlet);R(35,y,2,1,Scarlet);
                    R(32,y+1,5,1,Scarlet);R(33,y+2,3,1,Scarlet);P(34,y+3,Scarlet);P(32,y,Pink);
                }else if(mood==2){
                    int y=6-frame/4%4;R(33,y,5,1,White);L(33,y+4,37,y,White);R(33,y+4,5,1,White);
                    if((frame&8)==0){R(29,2,3,1,Ice);P(30,3,Ice);R(29,4,3,1,Ice);}
                }else if(mood==3){
                    Glint(4,8+wave,Gold);Glint(36,14-wave,Ice);R(2,26,3+wave,1,Gold);R(3,29,4-wave,1,Pink);
                }
                for(int i=0;i<1600;i++){
                    int c=pixels[i];
                    if(c==0 && ((i>=40&&pixels[i-40]!=0)||(i<1560&&pixels[i+40]!=0)||
                       (i%40>0&&pixels[i-1]!=0)||(i%40<39&&pixels[i+1]!=0)))c=Ink;
                    output[i]=c==0?0:c|unchecked((int)0xff000000);
                }
            }
            void Back()
            {
                B(8,9,24,17,hs);
                if(id==0||id==10){
                    for(int s=-1;s<=1;s+=2){
                        int x=s<0?4:29;
                        B(x,10,7,18,hs);B(x,10,7,13,h);R(x+2,11,2,5,hl);
                        B(x+wave/2,18,6,13,hs);R(x+1+wave/2,18,3,10,h);
                        L(x+3,28,x+2+wave,32,hs);R(x+1,13,2,1,White);
                    }
                }else if(id==5||id==8){
                    B(25,5,8,13,hs);B(27,6,6,10,h);B(29+wave/2,12,6,13,hs);
                    R(31+wave/2,11,3,10,h);R(29,7,2,4,hl);
                    L(33,18,36+wave,23,h);
                    R(26,7,3,7,d);
                    L(30,25,36,20,Ink);L(30,24,36,19,White);
                    L(29,23,33,26,Gold);
                    L(11,33,5,36,Ink);L(11,32,5,35,ds);
                }else if(!shortHair){
                    B(8,11,24,22,hs);
                    R(9,20,2,11,h);R(29,21,2,10,h);
                    R(12,27,16,7,hs);
                    if(id==2||id==9){
                        R(5,17,3,17,0x935329);R(6,16,1,15,Gold);
                        Flower(6,16+wave/2,id==2?0xa5e75f:Ice);
                    }
                }
                if(id==4||id==11){
                    for(int i=0;i<8;i++)R(10-i,26+i,20+i*2,1,ds);
                    R(5,32,30,2,d);R(8,30,24,2,ds);
                }
            }
            void Body()
            {
                for(int s=-1;s<=1;s+=2){
                    int move=(int)Math.Round(s*stride*2);
                    int x=(s<0?14:21)+move,y=35+(move==0?(mood==3?s*wave/2:0):Math.Min(0,move));
                    if(move!=0)L(s<0?16:23,31,x+2,y,Ink);
                    R(x,30,5,7,Ink);R(x+1,31,3,5,shortHair?ds:White);
                    R(x+(s<0?-1:0),y,6,3,Ink);R(x+1,y,3,1,dl);
                    int hand=s<0?8:29,ay=30+(mood==1?-4:mood==3?-3+s*wave:wave/2);
                    if(action==1 && s==1){hand=31+wave/2;ay=22+wave;}
                    else if(action==3){hand+=s;ay=24+s*wave;}
                    else if(action==4){ay=20;hand+=s*2;}
                    else if(move!=0){hand-=move;ay-=Math.Abs(move);}
                    R(hand,ay,3,3,skin);
                    for(int j=0;j<6;j++){
                        int k=hand+(s<0?j:-j),v=ay-2+(27-ay)*j/4;
                        R(k,v,2,4,ds);R(k,v,2,2,id==6||id==0?White:d);
                    }
                }
                B(13,24,14,9,ds);R(15,24,10,8,d);
                if(!shortHair){
                    for(int i=0;i<5;i++)R(14-i,29+i,12+2*i,1,d);
                    R(10,33,20,1,ds);R(11,32,18,1,dl);
                    for(int i=0;i<4;i++)R(13+4*i,30,1,3,ds);
                }
                if(id==0||id==7){
                    L(13,25,19,29,White);L(26,25,20,29,White);Bow(20,28,id==0?Scarlet:Gold);
                }else if(id==1||id==10){
                    R(18,25,4,8,Ink);R(19,25,1,7,Ice);R(14,28,3,1,Ice);P(24,28,Gold);
                    R(12,31,5,1,dl);R(23,31,5,1,dl);
                }else if(id==2||id==9||id==3){
                    L(13,25,19,30,White);L(26,25,20,30,White);
                    Glint(20,28,Gold);R(16,32,8,1,White);
                }else if(id==6){
                    R(17,25,6,6,White);R(19,29,2,3,Gold);Bow(20,27,Scarlet);
                }else if(id==5||id==8){
                    L(15,25,22,29,dl);L(23,25,18,29,White);
                    R(13,29,14,3,Ink);R(18,29,4,3,Gold);R(19,30,2,1,ds);
                    R(9,25,21,2,d);R(5,24+wave/2,7,2,d);R(3,23+wave/2,4,1,dl);
                }else{
                    R(14,26,12,2,dl);R(13,30,14,2,Ink);R(18,30,4,2,Gold);
                    R(12,25,5,3,White);R(23,25,5,3,White);Glint(20,28,Gold);
                }
            }
            void Face()
            {
                bool sharp=id==4||id==5||id==8||id==11;
                bool soft=id==0||id==2||id==7||id==9;
                B(9,10,22,15,shade);B(10,11,20,14,skin);
                if(soft){B(9,15,22,10,skin);R(12,24,16,2,shade);R(13,24,14,1,skin);}
                else if(sharp){R(14,24,12,2,shade);R(15,24,10,1,skin);R(18,25,4,1,skin);}
                else{R(13,24,14,2,shade);R(14,24,12,1,skin);}
                if(id==2){
                    for(int j=0;j<6;j++){R(4+j,16+j,7,1,skin);R(29,16+j,7-j,1,skin);}
                    L(6,17,10,19,shade);L(34,17,30,19,shade);
                }
                for(int x=14;x<=25;x+=11){
                    R(x+(x==14?-3:0),21,3,1,Pink);
                    if(mood==2||frame==17||frame==29||(action==2&&x==25)){
                        R(x-2,19,5,1,Ink);P(x+(x==14?-2:2),18,Ink);
                    }else if(mood==1){
                        R(x-1,17,3,1,Ink);P(x-2,18,Ink);P(x+2,18,Ink);
                    }else{
                        if(sharp){
                            int edge=x<20?-1:1;
                            R(x-2,17,5,3,White);
                            R(x-2,16,5,1,Ink);P(x+edge*3,15,Ink);
                            R(x-1,17,3,3,Ink);R(x-1,19,3,1,id==4?Gold:id==5?Scarlet:Ice);
                            P(x+edge,17,White);
                            L(x-edge*2,15,x+edge*2,14,hs);
                            if(id==8 && x>20)L(27,19,25,22,0xbc6c5b);
                            continue;
                        }
                        R(x-2,16,5,5,White);
                        R(x-2,16,5,1,Ink);R(x-1,16,3,5,Ink);
                        R(x-1,19,3,1,Blend(d,h,20));R(x,20,1,1,dl);
                        P(x-1,17,White);P(x+1,19,White);
                        if(id==0||id==2){P(x,18,id==0?0xffd254:0x71fb96);P(x,17,White);}
                        if(id==7){P(x+1,22,0xcf744a);P(x-1,22,0xcf744a);}
                        if(id==9){P(x-2,20,Ice);P(x,19,White);}
                        if(id==10)R(x-1,19,3,1,x==14?0xff60ab:Ice);
                        if(id==6){
                            R(x-4,15,9,1,Ink);R(x-4,21,9,1,Ink);
                            R(x-4,16,1,5,Ink);R(x+4,16,1,5,Ink);
                            R(19,17,2,1,Ink);
                        }
                        if(!shortHair)P(x+(x==14?-3:3),15,Ink);
                        else L(x-2,15,x+1,15,hs);
                        if(mood==3){R(x-1,18,3,1,Gold);R(x,17,1,3,Gold);P(x,18,White);}
                    }
                }
                if(mood==1||mood==3){R(18,21,4,2,Ink);R(19,22,2,2,Scarlet);}
                else if(mood==2||id==9)R(19,22,2,1,Ink);
                else if(sharp){R(18,22,4,1,Ink);if(id==5)P(22,21,Scarlet);}
                else{R(19,22,2,1,Ink);P(18,21,Ink);P(21,21,Ink);}
            }
            void Haircut()
            {
                B(8,7,24,9,hs);B(9,6,22,10,h);R(13,5,14,2,h);
                R(8,12,3,9,h);R(29,12,3,9,h);
                R(8,17,2,5,hs);R(30,17,2,5,hs);
                for(int j=0;j<5;j++){
                    int x=11+4*j;
                    int n=shortHair?(j==1||j==3?2:0):id==7||id==9?1:j%2;
                    R(x,13,3,2+n,hs);R(x,12,2,2+n,h);
                }
                if(shortHair){
                    for(int j=0;j<6;j++){
                        R(12+j,11+j,7-j,1,h);R(19+j,11+j,5-j,1,h);
                    }
                    L(18,12,24,16,hs);R(9,11,5,2,h);
                    R(11,6,4,2,h);R(9,5,3,1,hs);R(25,5,3,2,h);
                    R(6,10,4,1,h);R(30,10,4,1,h);
                }else{
                    R(10,15,1,9,hs);R(29,16,1,8,hs);
                    if(id==7||id==9)R(12,12,16,3,h);
                    else{L(16,11,19,16,hs);L(17,11,21,15,h);L(22,10,27,14,hs);}
                }
                R(12,9,5,2,hl);R(10,10,2,2,hl);R(18,9,3,1,hl);R(25,10,4,1,hl);
                P(11,12,White);R(14,9,2,1,White);
            }
            void Accessories()
            {
                switch(id){
                    case 0:
                        Bow(9,10,d);R(26,12,4,1,White);P(26,11,Gold);
                        R(28,13,3,1,d);break;
                    case 1:
                        B(7,5,25,8,ds);B(8,4,23,8,d);R(11,4,6,1,dl);
                        R(8,10,18,2,Ink);R(4,11,20,2,ds);R(5,11,15,1,dl);
                        Glint(23,7,Gold);B(29,13,5,8,Ink);R(31,15,2,4,Ice);
                        break;
                    case 2:
                        for(int i=0;i<6;i++)R(7+i*4,9-i%2,5,2,0x519744);
                        Flower(11,10,White);Flower(27,10,Pink);Flower(19,8,White);
                        Glint(33,21,Gold);break;
                    case 3:
                        for(int j=0;j<9;j++){
                            R(21-j*2,4+j,6+j*3,1,Ink);
                            R(22-j*2,4+j,4+j*3,1,Shadow);
                        }
                        R(10,9,20,2,d);R(4,11,32,2,Ink);R(6,11,28,1,ds);
                        B(24,7,8,7,0xfe852b);R(27,6,2,2,0x58984f);
                        P(26,10,Ink);P(29,10,Ink);R(27,12,2,1,Ink);
                        Glint(29,5,Gold);break;
                    case 4:
                        for(int j=0;j<8;j++){
                            R(7,4+j,2+j,1,h);R(31-j,4+j,j+2,1,h);
                            if(j>2){R(9,4+j,j-2,1,Pink);R(32-j,4+j,j-2,1,Pink);}
                        }
                        R(8,13,5,1,dl);R(27,13,5,1,dl);Glint(31,21,Gold);
                        R(10,24,19,3,d);R(11,24,14,1,dl);R(19,25,3,2,Gold);break;
                    case 5:
                        R(8,10,24,3,ds);R(10,10,21,1,d);Flower(27,10,Pink);
                        R(31,11,1,6,Gold);R(30,17,3,3,Scarlet);break;
                    case 6:
                        for(int i=0;i<5;i++)B(7+i*5,8-Math.Min(i,4-i)*2,6,6,White);
                        Bow(29,12,d);R(9,14,3,2,Gold);R(27,14,3,2,Gold);
                        L(19,17,20,17,Ink);R(11,20,7,1,0x785040);R(22,20,7,1,0x785040);
                        R(17,17,1,3,0x785040);R(22,17,1,3,0x785040);break;
                    case 7:
                        B(8,4,24,7,White);R(9,9,22,3,ds);R(10,9,20,1,d);
                        R(16,4,8,1,dl);Glint(20,8,Gold);Bow(30,14,d);break;
                    case 8:
                        R(8,10,24,3,ds);R(9,10,21,2,Scarlet);
                        R(32,8,4,3,Scarlet);R(34,6,3,2,d);R(33,12,3,4,d);
                        R(17,9,6,5,Gold);R(18,10,4,3,Ink);P(19,11,Gold);
                        L(26,22,28,20,Scarlet);break;
                    case 9:
                        B(8,3,6,10,White);R(10,5,2,5,Pink);
                        B(24,3,7,8,White);B(27,5,7,7,White);R(26,5,3,4,Pink);
                        R(30,7,2,3,Pink);Flower(28,12,Ice);
                        Glint(12,12,White);break;
                    case 10:
                        R(11,5,18,2,Ink);R(13,5,14,1,Ice);
                        for(int x=6;x<=30;x+=24){
                            R(x+1,9,3,9,Ink);B(x-1,13,6,9,Ink);
                            R(x,15,4,5,d);R(x+1,15,1,5,Ice);R(x+3,16,1,3,Ice);
                        }
                        L(33,19,29,23,Ink);R(25,23,5,2,Ink);R(25,23,3,1,Ice);
                        R(11,12,4,1,White);R(13,11,4,1,Pink);break;
                    case 11:
                        for(int i=0;i<6;i++){
                            R(5+i/2,4+i,2+i,1,0xc4743d);R(33-i-i/2,4+i,2+i,1,0xc4743d);
                            R(6+i/2,4+i,1+i,1,Gold);R(33-i-i/2,4+i,1+i,1,Gold);
                        }
                        R(8,10,24,2,ds);L(10,10,20,13,Gold);L(29,10,20,13,Gold);
                        Glint(20,11,Gold);R(19,11,3,2,Scarlet);
                        R(8,15,3,7,Gold);R(29,15,3,7,Gold);break;
                }
            }
        }
    }
}
