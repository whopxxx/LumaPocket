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
        static readonly int[] Eyes={0xd43879,0x00acdd,0x1ea477,0xf6751f,0xe49729,0xbb3671,0x956136,0x398bee,0x168c90,0x7758dc,0x25ccdb,0xde432d};
        const int Ink=0x2d1f3e,White=0xfff8ea,Snow=0xfffaff,Cloud=0xcecee5,Pink=0xff9baa,Gold=0xffbf4a,Lemon=0xffef98,
                  Ice=0x6bfbee,Red=0xe13158,Wine=0x8a274b,Navy=0x383461,Dusk=0x51446e;
        // One texel per pixel in the selection grid. The smaller game sprites
        // resample the entire drawing so thin lines and eye highlights survive.
        const int Side=56;
        [ThreadStatic] static Canvas canvas;
        public static void Draw(Graphics g,int id,int size,int frame,int mood,int hair,int clothes,float stride=0,int action=0)
        {
            if(size<=0 || id<0 || id>=Names.Length)return;
            if(hair<0 || hair>=Chibi.HairColors.Length)hair=Hair[id];
            if(clothes<0 || clothes>=Chibi.DressColors.Length)clothes=Clothes[id];
            var c=canvas??(canvas=new Canvas());
            c.Draw(id,frame,mood,Chibi.HairColors[hair],Chibi.DressColors[clothes],stride,action);
            using(var bitmap=new Bitmap(Side,Side,PixelFormat.Format32bppPArgb)){
                var data=bitmap.LockBits(new Rectangle(0,0,Side,Side),ImageLockMode.WriteOnly,bitmap.PixelFormat);
                try{Marshal.Copy(c.output,0,data.Scan0,c.output.Length);}
                finally{bitmap.UnlockBits(data);}
                var state=g.Save();
                try{
                    g.InterpolationMode=size<Side?InterpolationMode.HighQualityBilinear:InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode=PixelOffsetMode.Half;
                    g.DrawImage(bitmap,new Rectangle(0,0,size,size),0,0,Side,Side,GraphicsUnit.Pixel);
                }finally{g.Restore(state);}
            }
        }
        static int Mix(int a,int b,int percent)
        {
            int result=0;
            for(int shift=0;shift<24;shift+=8)
                result|=((((a>>shift)&255)*(100-percent)+((b>>shift)&255)*percent)/100)<<shift;
            return result;
        }
        sealed class Canvas
        {
            readonly int[] pixels=new int[Side*Side];
            public readonly int[] output=new int[Side*Side];
            readonly int[] left=new int[Side],right=new int[Side];
            static readonly int[] Wind={0,1,2,2,2,1,0,0,-1,-2,-2,-2,-1,0,0,0};
            int inset,yShift,frame,mood,id,wave,action,step,h,hl,hs,hd,hh,d,dl,ds,dd,skin,shade;
            bool mirror,boy;
            void P(int x,int y,int c)
            {
                y+=yShift;
                x+=inset;if(mirror)x=Side-1-x;
                if((uint)x<Side && (uint)y<Side)pixels[x+y*Side]=c;
            }
            void R(int x,int y,int w,int n,int c)
            {
                for(int i=0;i<n;i++)for(int j=0;j<w;j++)P(x+j,y+i,c);
            }
            void Dot(int x,int y,int rx,int ry,int c)
            {
                for(int j=-ry;j<=ry;j++){
                    double t=j/(ry+.25);
                    int r=(int)((rx+.45)*Math.Sqrt(1-t*t));
                    R(x-r,y+j,2*r+1,1,c);
                }
            }
            // Short integer paths. A filled path spans its left and right
            // boundary on each row. Concave shapes are split into two patches.
            void Edges(int c,int[] xy,bool fill)
            {
                int x=xy[0],y=xy[1],low=Side,high=-1;
                for(int k=2;k<xy.Length+(fill?2:0);k+=2){
                    int a=k==xy.Length?xy[0]:xy[k],b=k==xy.Length?xy[1]:xy[k+1];
                    int dx=Math.Abs(x-a),dy=-Math.Abs(y-b),u=x<a?1:-1,v=y<b?1:-1,e=dx+dy;
                    for(;;){
                        if(!fill)P(x,y,c);
                        else if((uint)y<Side){
                            if(y<low){low=y;left[y]=right[y]=x;}
                            else if(y>high)left[y]=right[y]=x;
                            else {if(x<left[y])left[y]=x;if(x>right[y])right[y]=x;}
                            if(y>high)high=y;
                        }
                        if(x==a&&y==b)break;
                        int e2=2*e;
                        if(e2>=dy){e+=dy;x+=u;}
                        if(e2<=dx){e+=dx;y+=v;}
                    }
                }
                if(fill)for(int y0=low;y0<=high;y0++)R(left[y0],y0,1+right[y0]-left[y0],1,c);
            }
            void Fill(int c,params int[] xy){Edges(c,xy,true);}
            void Line(int c,params int[] xy){Edges(c,xy,false);}
            void Star(int x,int y,int c)
            {
                R(x-2,y,5,1,c);R(x,y-3,1,7,c);R(x-1,y-1,3,3,c);
                P(x,y-1,White);P(x,y,Snow);
            }
            void Flower(int x,int y,int color)
            {
                int border=Mix(color,Wine,40);
                for(int k=0;k<2;k++){
                    int c=k==0?border:color,r=2-k;
                    Dot(x,y-2,r,r,c);Dot(x-2,y,r,r,c);Dot(x+2,y,r,r,c);
                    Dot(x-1,y+2,r,r,c);Dot(x+1,y+2,r,r,c);
                }
                Dot(x,y,1,1,Gold);P(x,y-1,Lemon);P(x-2,y-1,Snow);
            }
            void Bow(int x,int y,int color,int light)
            {
                int rim=Mix(color,Ink,50);
                for(int s=-1;s<2;s+=2){
                    Fill(rim,x+s,y-1,x+4*s,y-3,x+5*s,y-2,x+s*5,y+2,x+4*s,y+3,x+s,y+1);
                    Fill(color,x+s,y,x+4*s,y-2,x+s*4,y+2);
                    R(x+3*s,y-1,1,1,light);P(x+3*s,y+1,rim);
                }
                R(x-1,y-1,3,3,rim);R(x-1,y-1,2,2,light);P(x,y,color);
            }
            public void Draw(int character,int f,int expression,int hair,int cloth,float stride,int gesture)
            {
                Array.Clear(pixels,0,pixels.Length);id=character;frame=f&63;mood=expression;action=gesture;
                int phase=(frame*(mood==3?2:1))&15;
                step=(int)Math.Round(3*stride);
                wave=Wind[phase];
                h=Mix(hair,0xffeff4,9);hs=Mix(h,0x42305e,31);hd=Mix(h,Ink,63);
                hl=Mix(h,White,38);hh=Mix(hl,Snow,46);
                d=cloth;ds=Mix(d,0x3b254e,35);dd=Mix(d,Ink,63);dl=Mix(d,White,48);
                skin=id==1||id==8||id==11?0xffdfbd:0xffebd6;shade=Mix(skin,0xdf7880,43);
                boy=id==1||id==4||id==6||id==8||id==11;
                int lift=(mood==1||mood==3)&&wave>=1?-1:0;
                int bob=mood==2?(phase<7?1:0):wave<0?-1:0;
                int head=lift+bob;
                yShift=head;Back();
                yShift=lift;Body();
                yShift=head;Face();Haircut();Accessories();
                yShift=lift;Arms();
                yShift=0;Emotes();
                for(int i=0;i<output.Length;i++){
                    int c=pixels[i];
                    if(c==0 && ((i>=Side&&pixels[i-Side]!=0)||(i<pixels.Length-Side&&pixels[i+Side]!=0)||
                       (i%Side>0&&pixels[i-1]!=0)||(i%Side<Side-1&&pixels[i+1]!=0)))c=Ink;
                    output[i]=c==0?0:c|unchecked((int)0xff000000);
                }
            }
            void Emotes()
            {
                if(mood==1){
                    int y=3+frame/3%2;R(46,y,3,1,Red);R(50,y,3,1,Red);
                    R(46,y+1,7,2,Red);R(47,y+3,5,1,Red);R(48,y+4,3,1,Red);P(49,y+5,Red);
                    R(47,y+1,2,1,Pink);P(47,y+1,White);
                }else if(mood==2){
                    int y=6-frame/4%4;R(47,y,5,1,White);Line(White,47,y+4,51,y);R(47,y+4,5,1,White);
                    if((frame&8)==0){R(42,2,3,1,Ice);P(43,3,Ice);R(42,4,3,1,Ice);}
                }else if(mood==3){
                    Star(5,8+wave,Gold);Star(51,15-wave,Ice);
                    P(4,28+wave,Gold);Star(48,43+wave,Pink);P(45,48+wave,Lemon);
                }
            }
            void Back()
            {
                int w=wave-step/2;
                // Falling hair and ribbons sit behind the elbows and the coat.
                if(id==0||id==10){
                    for(int k=0;k<2;k++){
                        mirror=k!=0;
                        int t=mirror?-w:w;
                        int end=id==0?37:43;
                        Fill(hd,16,13,11,11,7,14,5,21,6,30,4+t,end-2,8+t,end,13+t,end-3,14,30,13,21);
                        Fill(h,13,12,9,13,6,18,6,24,8+t,end-8,6+t,end-2,10+t,end-6,12,26,11,18);
                        Fill(hl,9,15,7,18,7,21,9,19,11,19,11,15);
                        Line(hh,7,19,8,17,9,17);P(7,21,White);
                        Line(hs,8,22,10,28,9+t,end-6);
                        Line(h,13,28,12+t,end-3,8+t,end-1);
                        if(id==0)Line(h,6,24,4,27,5+t,33,4+t,36);
                        else Line(hl,6,28,4+t,40,6+t,44);
                    }mirror=false;
                }else if(id==5||id==8){
                    Fill(hd,31,10,36,5,43,6,48,13,49,22,52,26,47,23,49+w,34,45+w,38,42+w,35,38,21);
                    Fill(h,34,10,38,6,44,8,47,14,48,23,44,20,46+w,34,42,29);
                    Line(hl,36,9,40,7,44,9,46,13);P(46,15,hh);
                    Line(hs,44,12,45,18,44,19);
                    Fill(ds,39,8,43,4,46,4,43,10,45,12,40,14);
                    Line(dl,40,9,43,5,45,5);
                    Line(d,45,11,51,15,52,17);
                    Line(dl,45,10,52,12);
                }else if(!boy){
                    for(int k=0;k<2;k++){
                        mirror=k!=0;int t=mirror?-w:w;
                        int end=id==7?34:id==2?43:41;
                        Fill(hd,11,18,10,26,11,32,8+t,end-1,14+t,end+1,27,end-3,27,11);
                        Fill(hs,12,19,11,27,12,32,10+t,end-1,15+t,end-3,19,26);
                        Fill(h,12,21,13,32,12+t,end-3,15,33,15,25);
                        if(id==2||id==3)Line(hl,11,23,10,31,8+t,end-4,10+t,end);
                    }mirror=false;
                }
                if(id==4||id==11||id==3){
                    Fill(dd,18,33,38,33,43,41,48+w,46,38,49,16,49,9+w,47,13,43);
                    Line(ds,15,44,13+w,47,19,46);
                    Line(id==4?Cloud:Gold,38,47,44+w,46,39,40);
                    Fill(ds,38,37,46+w,45,42+w,44,39,42);
                }
                if(id==5||id==8){
                    Fill(dd,23,33,19,38,10+w,39,12+w,36,6+w,32,12+w,34,17,34);
                    Line(d,22,34,14+w,37,10+w,34);P(9+w,33,dl);
                }
            }
            void Body()
            {
                int jump=action==4?2:0;
                for(int k=0;k<2;k++){
                    mirror=k!=0;
                    int dx=step+jump+(boy?0:-1);
                    int x=23-dx,y=52-Math.Max(0,step+jump)+(action==3?(mirror?wave:-wave)/2:0);
                    y=Math.Min(y,52);
                    Fill(Ink,20,42,27,42,x+3,y+1,x-3,y+1);
                    Fill(boy?dd:Cloud,21,43,26,43,x+2,y,x-2,y);
                    Fill(boy?ds:White,21,44,24,44,x+1,y-2,x-1,y-2);
                    if(id==5||id==9||id==11||id==3)R(x-2,y-4,4,3,ds);
                    R(x-2,y-2,5,3,dd);R(x-2,y-2,4,1,dl);
                    Fill(Ink,x-3,y-1,x+3,y-1,x+3,y+1,x-4,y+1,x-4,y);
                    R(x-3,y,6,1,id==6?Dusk:d);R(x-2,y-1,4,1,ds);
                    R(x-3,y,2,1,dl);P(x-2,y,White);
                    if(id==4||id==11||id==2)R(x-2,y-3,5,1,Gold);
                }
                mirror=false;
                Fill(Ink,18,34,22,31,33,31,37,34,35,43,20,43);
                Fill(ds,19,34,21,32,34,32,36,34,34,42,21,42);
                R(22,33,11,9,d);
                if(!boy){
                    int w=wave/2-step/2;
                    Fill(Ink,20,39,35,39,40+w,44,35+w,46,21+w,46,15+w,44);
                    Fill(ds,21,39,34,39,38+w,44,34+w,45,21+w,45,17+w,44);
                    Fill(d,21,39,32,39,35+w,44,21+w,44,18+w,43);
                    for(int i=0;i<=3;i++){
                        int x=21+4*i;
                        Line(ds,x,41,x+w+i-1,44);
                        P(x+w+i-2,43,dl);
                    }
                    R(21+w,45,14,1,id==5?Gold:White);
                    R(18+w,44,3,1,dl);R(35+w,44,3,1,dl);
                }
                if(id==0||id==7){
                    Fill(White,20,33,35,33,32,37,28,40,23,37);
                    Line(ds,21,34,27,38,34,34);
                    R(26,38,3,4,Red);R(27,39,1,3,Pink);
                    Bow(28,37,Red,Pink);
                }else if(id==1||id==10){
                    R(25,33,6,10,Navy);
                    R(27,34,1,9,Ice);R(31,36,2,1,Gold);
                    Line(dl,20,35,24,37,24,40,20,41);
                    Line(dl,35,35,32,38,32,40,35,41);
                    if(id==1){R(20,42,5,2,d);R(31,42,5,2,d);}
                    else{R(18,44,20,1,Ice);P(26,39,Pink);}
                }else if(id==2||id==9||id==3){
                    Fill(White,20,33,35,33,34,36,28,39,21,36);
                    Line(ds,21,36,28,39,35,36);R(22,40,12,1,dd);
                    if(id==3)Bow(28,36,Navy,0x9182e3);
                    else {R(26,34,5,5,ds);Star(28,37,id==2?Gold:Ice);}
                }else if(id==6){
                    Fill(White,23,33,32,33,30,37,28,40,25,37);
                    Line(dl,21,35,24,37,23,38,27,41,32,38,31,37,34,35);
                    Bow(28,36,Wine,Red);
                    R(23,40,1,3,Gold);R(32,40,1,3,Gold);
                }else if(id==5||id==8){
                    Line(dd,23,35,30,40);Line(White,33,35,25,40);
                    R(20,39,16,3,Ink);R(26,39,4,3,Gold);R(27,40,2,1,dd);
                    R(18,33,20,3,ds);R(20,34,16,2,d);R(21,35,8,1,dl);
                }else{
                    Fill(id==4?Cloud:Gold,19,33,36,33,33,36,28,39,22,36);
                    Line(White,20,34,24,36,29,37,35,34);
                    R(20,40,16,2,Navy);R(26,40,4,2,Gold);
                    Dot(28,36,3,2,dd);Star(28,36,id==4?Ice:Gold);
                }
            }
            // Draw the sleeves in front of the cheeks for the big wave and
            // butterfly chase, well clear of the eyes even at full reach.
            void Arms()
            {
                for(int k=0;k<2;k++){
                    mirror=k!=0;
                    int x=16,y=40+wave/2;
                    if(id==0&&!mirror){x=21;y=36+wave/2;}
                    if(id==1&&mirror){x=21;y=40;}
                    if(id==2||id==9){x=24;y=38;}
                    if(id==3&&!mirror){x=13;y=36+wave/2;}
                    if(id==4||id==11){x=18;y=39;}
                    if(id==5){x=mirror?22:19;y=mirror?36:40;}
                    if(id==6||id==8){x=mirror?16:23;y=mirror?41:37;}
                    if(id==7||id==10){x=mirror?13:19;y=mirror?34+wave:41;}
                    x+=x>20?step/3:step/2;
                    y-=Math.Abs(step)/2;
                    if(mood==1){x=14;y=36-wave/2;}
                    if(action==1&&mirror){x=9+wave;y=29+wave/2;}
                    if(action==3||mood==3){x=12;y=34+(mirror?wave:-wave)*2;}
                    if(action==4){x=11;y=30;}
                    if(action==5&&mirror){x=10;y=31+wave;}
                    if(mood==2){x=23;y=38;}
                    int ex=Math.Min(17,x/2+8),ey=(35+y)/2+1;
                    int sx=20,sy=35;
                    int color=id==6||id==7?White:id==4?Cloud:id==11?Gold:d;
                    int shadow=Mix(color,Ink,36);
                    for(int pass=0;pass<=1;pass++){
                        int r=3-pass;
                        for(int j=0;j<=10;j++){
                            int a=j<=5?sx+(ex-sx)*j/5:ex+(x-ex)*(j-5)/6;
                            int b=j<=5?sy+(ey-sy)*j/5:ey+(y-ey)*(j-5)/6;
                            Dot(a,b,r,r,pass==0?Ink:shadow);
                            if(pass==1)Dot(a,b-1,1,1,color);
                        }
                    }
                    Dot(sx,sy,2,2,color);P(sx-1,sy-1,White);
                    int tx=x+Math.Sign(x-ex),ty=y+Math.Sign(y-ey);
                    if(mood==0&&action==0&&id!=11)Prop(tx,ty);
                    Dot(tx,ty,2,2,Ink);Dot(tx,ty,1,1,shade);
                    R(tx-1,ty-1,2,2,skin);P(tx,ty,White);
                    if(Math.Abs(y-ey)>=Math.Abs(x-ex))R(x-1,y-Math.Sign(y-ey),3,1,dl);
                    else R(x-Math.Sign(x-ex),y-1,1,3,dl);
                    if(id==11||id==4)R(sx-2,sy+1,4,1,ds);
                    if(mood==0&&action==0&&id==11)Prop(tx,ty);
                }mirror=false;
            }
            void Prop(int x,int y)
            {
                if(id==3&&!mirror){
                    Line(Navy,x+2,y+6,x-3,y-9);Line(Gold,x+1,y+6,x-4,y-9);
                    Dot(x-4,y-9,4,4,Navy);Dot(x-4,y-9,3,3,Gold);Dot(x-3,y-10,2,2,Navy);
                    P(x-3,y-10,White);P(x-6,y-8,Lemon);
                }else if(id==8&&mirror){
                    Line(Ink,x+6,y+5,x-11,y-12);Line(White,x-2,y-3,x-11,y-12);
                    Line(Cloud,x-3,y-3,x-11,y-11);
                    Line(Gold,x-5,y-1,x-1,y-5);Line(Gold,x-4,y,x,y-4);
                    R(x+3,y+3,2,2,Gold);
                }else if(id==10&&mirror){
                    Line(Ink,x+1,y+2,x-2,y-6);Line(Ice,x,y+2,x-3,y-6);
                    Dot(x-3,y-5,3,3,Ink);Dot(x-3,y-5,2,2,Navy);
                    R(x-5,y-5,5,1,Pink);R(x-4,y-7,2,1,White);
                }else if(id==11&&!mirror){
                    Fill(dd,x,y-4,x+5,y-2,x+4,y+3,x,y+7,x-4,y+3,x-5,y-2);
                    Fill(Gold,x,y-3,x+4,y-2,x+3,y+3,x,y+6,x-3,y+3,x-4,y-2);
                    Fill(d,x,y-2,x+3,y-1,x+2,y+2,x,y+5,x-2,y+2,x-3,y-1);
                    Star(x,y+1,Gold);
                }
            }
            void Face()
            {
                int[] jaw=boy||id==5?Taper:Round;
                for(int k=0;k<2;k++){
                    mirror=k>0;
                    Fill(hd,27,5,22,6,17,8,12,13,11,17,11,23,14,28,19,31,27,33);
                    Fill(h,27,6,23,6,17,9,13,13,12,17,12,22,15,27,20,29,27,30);
                    if(id==2){
                        Fill(0xb7665f,16,24,8,20,10,26,14,29,17,29);
                        Fill(skin,15,24,9,21,11,26,15,28);
                        Line(shade,11,24,14,27);P(12,24,shade);P(13,30,Lemon);
                    }else{
                        Dot(14,25,2,3,hd);Dot(14,25,1,2,shade);
                        P(13,24,skin);
                    }
                    for(int j=0;j<jaw.Length;j++){
                        int x=jaw[j],y=j+14;
                        R(x-1,y,29-x,1,y<31?hd:Ink);
                        if(y<33)R(x,y,28-x,1,shade);
                        int edge=x+(y<30?1:2);
                        if(y<32)R(edge,y,28-edge,1,skin);
                    }
                    inset=1;Eye();inset=0;
                }
                mirror=false;
                if(mood==1||mood==3){
                    R(25,28,6,2,Wine);R(26,30,4,1,Wine);
                    R(26,29,4,1,Red);R(27,30,2,1,Pink);
                }else if(mood==2||id==9){
                    R(27,29,2,1,Wine);P(27,30,shade);
                }else if(id==5||id==8||id==11||id==4){
                    R(26,29,4,1,Wine);if(id==8||id==5)P(30,28,Wine);
                }else{
                    R(27,29,2,1,Wine);P(26,28,Wine);P(29,28,Wine);
                }
                if(id==6){
                    for(int k=0;k<2;k++){
                        mirror=k!=0;
                        Line(0x804458,15,21,17,20,24,20,26,22,26,25,24,27,18,27,16,25,16,21);
                        R(18,20,6,1,Ink);R(18,27,6,1,Ink);R(16,21,3,1,Gold);
                        P(17,25,White);
                    }
                    mirror=false;R(26,22,4,1,Ink);R(27,22,2,1,Gold);
                }
            }
            static readonly int[] Round={18,16,15,15,14,14,14,14,14,14,14,14,14,15,16,17,19,21,23,26};
            static readonly int[] Taper={18,16,15,15,14,14,14,14,14,14,14,15,15,16,17,18,20,22,24,26};
            void Eye()
            {
                bool sharp=id==4||id==5||id==8||id==11;
                bool gentle=id==9||id==2||id==6;
                int iris=Eyes[id];
                if(id==10&&mirror)iris=0xf3449c;
                int accent=Mix(iris,id==4||id==3||id==11?Lemon:Snow,46);
                int dark=Mix(iris,Ink,52);
                int blush=Mix(skin,0xfc617b,boy?37:55);
                if(sharp)Line(hs,17,18,21,18,23,19);
                else Line(hs,18,19,20,18,23,18,24,19);
                R(16,27,5,1,blush);R(17,28,3,1,shade);
                if(!boy){P(17,27,0xf69192);P(19,27,0xf69192);}
                if(id==7){P(17,27,0xb26c65);P(20,27,0xb26c65);P(19,28,0xb26c65);}
                if(id==8&&mirror)Line(0xbd6d52,18,25,20,28);
                if(mood==2||action==6||frame%31==17||(action==2&&mirror)){
                    R(19,24,5,1,Ink);R(17,23,3,1,Ink);P(18,22,Ink);P(24,23,Ink);
                    R(20,25,3,1,shade);
                    return;
                }
                if(mood==1){
                    Line(Ink,18,24,20,22,22,22,24,24);
                    R(19,22,5,1,Ink);P(19,23,Ink);P(23,23,Ink);
                    return;
                }
                int top=sharp?21:20,end=26;
                R(18,top+1,7,end-top-1,Snow);
                R(19,end,5,1,White);
                R(19,top,5,end-top,Ink);R(20,end,3,1,dark);
                R(19,top+2,5,end-top-2,dark);
                R(19,end-2,5,2,iris);R(20,end,3,1,accent);
                R(20,top+1,3,end-top-3,Ink);P(21,end-2,dark);
                if(sharp){
                    Line(Ink,17,20,21,20,24,21);
                    R(18,21,7,1,Ink);R(20,22,5,1,Ink);
                    R(19,22,2,1,Snow);P(20,23,Snow);
                    P(23,24,Lemon);
                    if(id==5)P(17,19,Ink);
                }else{
                    R(19,top,5,1,Ink);R(18,top+1,7,1,Ink);
                    P(18,top+(gentle?2:0),Ink);P(17,top+(gentle?1:0),Ink);
                    if(!boy){P(18,top+(gentle?0:-1),Ink);P(20,top-1,dark);}
                    R(19,top+1,2,2,Snow);P(23,end-2,Snow);
                    if(id==0||id==9)P(22,top+3,iris);
                }
                P(21,end-1,accent);P(20,end-1,accent);P(21,end,White);
                if(mood==3){R(20,23,3,1,Lemon);R(21,22,1,3,Lemon);P(21,23,Snow);}
            }
            // Lower contour of the fringe, one row coordinate for each
            // column across the forehead (x=14..41).
            static readonly byte[][] Bangs={
                new byte[]{22,21,18,17,16,15,17,18,18,17,15,18,19,21,19,16,15,16,17,17,18,16,16,15,17,19,20,22},
                new byte[]{20,19,18,16,16,18,18,17,16,15,14,17,19,21,22,20,19,16,14,15,16,17,18,18,16,18,19,21},
                new byte[]{23,21,19,18,17,16,15,15,14,15,16,17,18,19,20,18,16,14,14,15,16,17,18,17,15,16,19,22},
                new byte[]{21,18,18,18,17,17,17,18,18,18,16,17,18,18,18,18,17,17,16,18,18,18,18,17,17,18,19,21},
                new byte[]{20,19,16,18,18,17,16,15,14,13,14,16,17,19,20,21,22,18,17,15,17,18,18,17,16,18,20,21},
                new byte[]{24,20,18,17,17,16,15,14,14,15,16,17,18,20,21,20,18,17,15,14,13,14,15,16,18,18,21,23},
                new byte[]{21,19,18,17,16,14,16,16,16,15,16,17,18,19,20,19,18,16,15,16,17,17,16,15,17,18,19,21},
                new byte[]{20,18,18,17,16,17,18,18,18,18,17,16,16,17,18,18,18,18,18,17,15,16,17,18,18,19,19,22},
                new byte[]{22,20,18,17,15,16,17,18,18,16,14,13,13,14,15,17,18,20,20,16,14,14,15,16,18,19,19,22},
                new byte[]{22,19,18,18,17,16,17,17,17,17,16,15,17,18,18,17,17,17,16,17,18,18,17,16,17,18,20,23},
                new byte[]{21,20,19,18,17,16,15,14,15,16,17,18,19,21,20,19,17,16,14,13,15,16,17,18,18,18,20,22},
                new byte[]{21,19,18,17,16,14,15,16,16,15,14,13,14,15,17,19,20,21,18,17,15,14,15,17,18,20,21,22}
            };
            void Haircut()
            {
                for(int j=0;j<28;j++){
                    int n=Bangs[id][j],x=j+14;
                    R(x,13,1,n-11,h);
                    R(x,n-1,1,2,hs);P(x,n,hd);
                    if(n<19)P(x,n+1,shade);
                    if(j>0&&Bangs[id][j-1]+1<n)R(x,n-4,1,4,hs);
                }
                for(int k=0;k<2;k++){
                    mirror=k!=0;
                    int end=boy?26:id==5?29:id==7?30:id==9?31:32;
                    int u=boy?0:wave/2;
                    Fill(hd,12,14,15,12,16,16,16,23,15,26,16+u,end,13+u,end-2,11,24,11,17);
                    Fill(hs,12,14,15,14,15,22,14,26,15+u,end-1,13+u,end-3,12,24);
                    Fill(h,13,13,16,12,15,17,14,21,14,26,12,22);
                    Line(hl,13,16,13,21);P(13,23,hh);
                    if(boy){
                        Fill(hd,12,18,10,23,8,24,12,25,11,28,15,25);
                        Line(h,12,21,10,24,13,23,12,26);
                    }
                }
                mirror=false;
                Line(hl,16,11,20,8,24,7);
                Line(hl,15,12,18,12,19,11,22,11,24,10,28,10);
                R(17,12,5,2,hl);R(18,12,3,1,hh);R(19,11,2,1,hh);
                P(15,14,hh);P(23,12,hh);P(26,11,hl);
                Line(hl,32,11,35,12,37,12,40,14);
                R(34,12,3,2,hl);R(36,12,2,1,hh);P(39,14,hh);
                if(id==0||id==2||id==4||id==10){
                    Line(hs,27,7,26,5,23,4,22,5);Line(hl,27,5,26,4,23,4);
                    Line(h,28,6,30,4,33,3,35,4);
                }
            }

            void Accessories()
            {
                switch(id){
                    case 0: // Ribbon, a pair of cherries, and enamel clips.
                        Bow(13,12,d,dl);
                        Line(0x6e934a,13,12,13,15,10,18);
                        Line(0x456039,13,14,15,17);
                        Dot(10,18,2,2,Wine);Dot(14,19,2,2,Wine);
                        R(9,17,3,2,Red);R(13,18,3,2,Red);
                        P(9,17,Snow);P(13,18,Snow);
                        Line(White,38,13,42,15);Line(Gold,38,15,41,17);
                        break;
                    case 1: // Asymmetrical brim and an illuminated earpiece.
                        Fill(Ink,10,15,10,11,15,6,23,4,35,5,41,8,43,12,42,17,36,16,26,14);
                        Fill(ds,11,14,11,11,15,7,23,5,35,6,40,9,42,13,42,16,33,13);
                        Fill(d,12,12,15,8,24,5,33,6,37,9,39,14,30,12);
                        Line(dl,14,10,17,8,23,6,27,6);
                        Line(White,17,8,20,7);
                        Line(ds,26,6,28,8,29,11);
                        Fill(Navy,8,15,16,11,28,11,38,14,28,14,13,17,8,17);
                        Line(Ice,9,16,18,13,26,13);
                        Line(dl,22,11,30,11,33,12);
                        Star(34,10,Lemon);P(38,10,White);
                        Dot(42,21,4,5,Navy);Dot(42,21,3,4,ds);R(42,18,2,7,d);
                        R(42,19,1,4,Ice);P(43,18,White);
                        break;
                    case 2: // Leaf crown and drop earrings.
                        for(int k=0;k<2;k++){
                            mirror=k!=0;
                            Line(0x44744c,10,16,15,11,21,10,25,9,28,9);
                            Fill(0x52844a,10,14,7,10,11,11,14,14);Line(0xabdf6a,8,10,12,13);
                            Fill(0x679948,13,11,12,6,15,8,16,11);P(13,8,Lemon);
                            Fill(0x75ae44,22,10,19,6,23,7,25,10);
                            Line(0xc7e97b,21,7,24,9);
                            Flower(17,11,mirror?Pink:White);R(23,9,2,2,White);
                            R(12,29,1,3,Gold);Dot(12,32,1,1,0x349372);P(12,31,Ice);
                        }
                        mirror=false;Flower(28,8,White);
                        break;
                    case 3: // Slouched witch hat with a little lantern.
                        Fill(Navy,9,14,15,9,18,5,26,3,34,4,39,7,40,9,33,8,39,15);
                        Fill(0x655280,13,13,19,6,25,4,34,5,37,7,30,6,33,12);
                        Line(0x9786c3,15,12,20,6,26,4,28,4);
                        Line(Navy,29,5,25,6,24,8,29,7,32,8);
                        Fill(ds,12,12,16,9,34,9,39,13,26,11);
                        Line(d,13,12,17,10,26,10,35,11);
                        Line(dl,16,10,21,10);
                        Fill(Ink,4,15,12,12,26,10,39,12,48,15,51,17,44,17,37,15,27,14,17,15,7,17);
                        Fill(Dusk,5,15,15,12,25,11,38,13,47,15,49,16,39,15,26,13,11,15,5,16);
                        Line(0x9986c5,7,15,17,12,27,11,38,13,44,15);
                        Fill(hs,10,16,21,14,32,14,44,17,39,18,13,18);
                        Line(h,14,16,21,15,33,15,41,17);
                        Line(hl,17,16,23,15,29,15);
                        P(21,17,h);P(24,16,h);P(29,16,h);P(36,16,h);
                        Dot(39,14,5,5,Ink);Dot(39,14,5,4,0xbd481d);Dot(39,13,4,3,0xff841c);
                        R(38,8,2,3,0x60964b);R(40,8,2,1,0x91bb4a);
                        P(37,12,Lemon);R(36,13,2,2,Ink);R(40,13,2,2,Ink);
                        R(38,16,2,1,Ink);P(37,15,Ink);P(40,15,Ink);
                        R(7,18,1,4,Gold);Star(7,23,Gold);
                        break;
                    case 4: // Silver ears and a double enamel insignia.
                        for(int k=0;k<2;k++){
                            mirror=k!=0;
                            Fill(hd,10,14,9,8,10,3,12,4,20,10,14,14);
                            Fill(h,11,14,10,8,10,4,13,6,18,10,15,12);
                            Fill(0xba819d,12,12,11,6,16,11);
                            Line(Pink,12,11,12,8,14,10);
                            Line(hh,11,4,13,6,16,8);P(10,6,White);
                            Line(hl,11,16,13,13,16,13);
                        }
                        mirror=false;Line(d,37,14,40,17);Line(White,38,13,41,16);
                        P(42,9,Gold);P(43,9,Gold);R(42,11,3,1,Gold);
                        R(41,26,1,3,Gold);Star(41,30,Ice);
                        break;
                    case 5: // Silk cord and hair ornament.
                        Line(ds,11,15,17,10,26,8,33,8,40,11);
                        Line(d,11,14,17,9,26,7,34,7,40,10);
                        Line(dl,15,11,20,8,25,7);
                        Line(Gold,34,15,44,6);Dot(44,6,1,1,Lemon);
                        Line(Gold,37,15,46,9);
                        R(42,13,1,7,Gold);R(44,13,1,5,Gold);
                        Dot(42,20,1,1,Red);P(44,18,Red);R(42,22,1,3,Pink);
                        Flower(39,13,0xffb5c8);Flower(35,9,White);
                        break;
                    case 6: // Swept cream curls with a satin bow.
                        Fill(hd,14,13,17,7,22,4,29,3,36,6,38,11,33,16,24,15);
                        Fill(h,14,13,18,8,22,5,29,4,35,7,37,11,31,16,23,13);
                        Line(hl,14,13,21,7,27,5,31,6);
                        Line(hh,18,11,22,8,27,7,30,8);
                        Line(hs,20,15,25,10,30,9,32,11,30,13,27,12);
                        Line(hl,17,16,22,12,24,12);
                        Bow(41,14,d,dl);Dot(41,14,1,1,Gold);P(41,13,White);
                        break;
                    case 7: // Sailor cap.
                        Fill(Navy,10,13,9,10,11,7,19,4,32,4,41,7,43,10,41,14);
                        Fill(Cloud,11,13,10,9,15,6,23,4,32,5,40,7,42,10,40,13);
                        Fill(White,12,10,13,7,22,4,31,5,37,7,40,11);
                        Fill(ds,12,14,13,11,21,9,34,10,41,12,41,15,34,13,22,12,14,15);
                        Line(d,13,13,21,10,33,11,40,13);
                        Line(dl,14,12,20,10,23,10);
                        Dot(28,10,4,4,Navy);
                        R(28,8,1,6,Gold);R(26,9,5,1,Gold);
                        Line(Gold,25,11,27,13,29,13,31,11);
                        P(28,7,White);
                        Bow(41,17,d,dl);
                        break;
                    case 8: // Knotted bandanna and maple leaf.
                        Fill(dd,11,15,13,11,23,9,35,10,42,13,42,17,35,14,23,13,13,16);
                        Line(d,12,13,21,10,34,11,42,14);
                        Line(d,12,14,21,11,34,12,41,15);
                        Line(dl,13,13,20,11,23,11);
                        Fill(Gold,33,11,31,8,35,10,36,7,38,11,41,9,40,13,42,14,37,15,36,17,35,14,31,14);
                        Line(0xb64826,34,11,37,13,39,11);
                        P(36,11,Lemon);
                        break;
                    case 9: // Asymmetric rabbit ears.
                        Fill(Cloud,12,12,10,6,11,3,15,3,19,7,21,10,16,13);
                        Fill(White,13,11,11,5,12,3,15,4,19,9,17,11);
                        Fill(Pink,14,10,13,5,16,7,18,10);
                        Fill(Cloud,31,9,35,4,39,3,44,6,46,12,45,15,41,14,39,10,36,12);
                        Fill(White,32,9,35,5,39,4,43,6,45,11,44,14,41,12,40,9,36,11);
                        Line(Pink,34,9,37,6,40,6,42,9);
                        Line(Pink,36,9,38,7,40,7);
                        Flower(39,13,Ice);Star(15,14,White);P(18,12,Ice);
                        break;
                    case 10: // Holographic headset.
                        for(int k=0;k<2;k++){
                            mirror=k!=0;
                            Line(Navy,9,18,11,11,17,6,23,4,27,4);
                            Line(Ice,10,19,12,11,18,6,24,5,27,5);
                            Line(Navy,11,19,13,11,19,6);
                            Dot(11,21,5,6,Ink);Dot(11,21,4,5,d);Dot(11,21,3,4,Navy);
                            Line(mirror?Pink:Ice,11,17,9,19,9,23,11,25);
                            R(12,19,1,5,mirror?Pink:Ice);P(12,19,Snow);
                        }mirror=false;
                        Line(Navy,45,24,42,28,35,29);
                        R(34,28,5,2,Ink);R(35,28,3,1,Ice);
                        Line(White,15,12,18,15);Line(Pink,18,12,15,15);
                        break;
                    case 11: // Crown set between two curved horns.
                        for(int k=0;k<2;k++){
                            mirror=k!=0;
                            Fill(0x9d422a,19,11,14,9,9,5,7,3,8,10,12,15,17,15);
                            Fill(Gold,18,11,13,10,8,5,9,10,12,13,17,14);
                            Line(Lemon,9,6,12,10,16,11);Line(0xb85034,11,13,13,10);
                            Line(dd,12,13,18,10,27,13);
                            Line(Gold,13,14,18,11,27,14);
                            Line(Lemon,14,14,19,12,26,14);
                            Line(ds,13,15,12,23,10,28);
                            R(12,16,2,7,Gold);R(12,17,1,4,Lemon);
                        }mirror=false;
                        Fill(Gold,24,12,28,8,32,12,28,17);
                        Fill(d,26,12,28,10,30,12,28,15);P(27,12,Snow);
                        break;
                }
            }
        }
    }
}
