using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Luma
{
    // World positions are in pixels. One simulation step is 100 ms.
    internal sealed class JumpGames : MiniGame
    {
        const int Track=3000,Ground=198,RunnerX=60,Stages=18,Rise=64;
        const int Plum=0x39234a,Ivory=0xfff8e7,Gold=0xffce47,Coral=0xff5872;
        readonly Random rng=new Random();
        readonly int[] spikes=new int[11];
        readonly int[] heights=new int[11];
        readonly bool[] collected=new bool[33];
        readonly int[] clouds=new int[Stages+1];
        int mode,tick,lives,jumps,hurt,bonus,layer,sweets;
        float x,target,y,vy,scroll,travel;

        public override void Reset(int type)
        {
            mode=type;
            Score=tick=jumps=hurt=bonus=layer=sweets=0;
            lives=3;Ended=Won=false;
            y=scroll=travel=vy=0;
            x=target=mode==0?RunnerX:160;
            if(mode==0){
                Array.Clear(collected,0,collected.Length);
                for(int i=0;i<spikes.Length;i++){
                    spikes[i]=206+i*253+(i==0?0:rng.Next(-18,19));
                    heights[i]=Tall(i)?77:i==0?23:rng.Next(22,42);
                }
            }else{
                // Neighbouring clouds stay within one jump even at opposite drift peaks.
                clouds[0]=160;
                int sign=rng.Next(2)==0?1:-1;
                for(int i=1;i<=Stages;i++){
                    int shift=i==1?72:rng.Next(65,103);
                    int last=clouds[i-1];
                    if(last+sign*shift>272||last+sign*shift<48)sign=-sign;
                    clouds[i]=last+sign*shift;
                    if(rng.Next(5)<2)sign=-sign;
                }
                vy=17;
            }
        }
        static bool Tall(int i){return i==4||i==8||i==10;}
        public override void Key(Keys key)
        {
            if(Ended)return;
            if(mode==0){
                if(key==Keys.Up||key==Keys.Space||key==Keys.W)Jump();
            }else if(key==Keys.Left||key==Keys.A)Aim(target-49);
            else if(key==Keys.Right||key==Keys.D)Aim(target+49);
        }
        public override void Click(int px,int py)
        {
            if(Ended)return;
            if(mode==0)Jump();else Aim(px);
        }
        void Aim(float goal){target=Math.Max(18,Math.Min(302,goal));}
        void Jump()
        {
            if(jumps>=2)return;
            vy=jumps==0?17.5f:16;
            jumps++;
        }
        public override void Step()
        {
            if(Ended)return;
            tick++;if(hurt>0)hurt--;if(bonus>0)bonus--;
            if(mode==0)Run();else Climb();
        }
        void SweetPoint(int n,out float sx,out float sy)
        {
            int i=n/3,k=n%3-1;
            sx=RunnerX+spikes[i]+k*48-travel;
            sy=Ground-(Tall(i)?132:86)+Math.Abs(k)*(Tall(i)?20:25);
        }
        void Run()
        {
            travel=Math.Min(Track,travel+8+4*travel/Track);
            y+=vy;vy-=2.7f;
            if(y>=119){y=119;vy=Math.Min(0,vy);}
            if(y<=0){y=vy=0;jumps=0;}
            for(int i=0;i<spikes.Length;i++){
                if(hurt==0 && Math.Abs(spikes[i]-travel)<19 && y<heights[i]-5){
                    hurt=13;
                    if(--lives==0){Ended=true;break;}
                }
            }
            for(int n=0;n<collected.Length;n++){
                if(collected[n])continue;
                float sx,sy;SweetPoint(n,out sx,out sy);
                if(Math.Abs(sx-RunnerX)<21 && Math.Abs(sy-(Ground-y-20))<25){
                    collected[n]=true;sweets++;bonus=4;
                }
            }
            Score=(int)(travel/100)+2*sweets;
            if(travel>=Track)Ended=Won=true;
        }

        float CloudX(int i)
        {
            float drift=i>=6 && i<Stages && i%3!=1?1:0;
            return clouds[i]+drift*(i<12?10:16)*(float)Math.Sin(tick*.14+i*1.4);
        }
        static int CloudWidth(int i){return i==0||i==Stages?88:84-i*2;}
        void Climb()
        {
            x+=Math.Max(-14,Math.Min(14,target-x));
            float old=y;
            y+=vy;vy-=1.8f;
            scroll=Math.Max(scroll,y-100);
            if(vy<0 && layer<Stages){
                float top=(layer+1)*Rise;
                if(old>=top && y<=top && Math.Abs(x-CloudX(layer+1))<=CloudWidth(layer+1)*.5f+6){
                    layer++;y=top;vy=17;bonus=4;
                    Score=layer*4;
                    if(layer==Stages){Ended=Won=true;Score+=lives*5;}
                    return;
                }
                // A cloud is consumed on take-off. A missed landing costs one heart.
                if(y<layer*Rise-12){
                    hurt=7;
                    if(--lives<=0){Ended=true;return;}
                    x=target=CloudX(layer);y=layer*Rise;vy=17;
                }
            }
        }

        static Color C(int rgb){return Art.C(rgb);}
        static void R(Graphics g,int rgb,float x,float y,float w,float h){Art.Rect(g,C(rgb),x,y,w,h);}
        static void Dot(Graphics g,int rgb,float x,float y,float r){Art.Dot(g,C(rgb),x,y,r);}
        static void Line(Graphics g,int rgb,float w,float x,float y,float x2,float y2){Art.Line(g,C(rgb),w,x,y,x2,y2);}
        static void Oval(Graphics g,Color color,float x,float y,float w,float h)
        {
            using(var b=new SolidBrush(color))g.FillEllipse(b,x-w/2,y-h/2,w,h);
        }
        static void Polygon(Graphics g,int rgb,params float[] coords)
        {
            var pts=new PointF[coords.Length/2];
            for(int i=0;i<pts.Length;i++)pts[i]=new PointF(coords[2*i],coords[2*i+1]);
            using(var b=new SolidBrush(C(rgb)))g.FillPolygon(b,pts);
        }
        static void Star(Graphics g,float x,float y,float r,int color)
        {
            Polygon(g,color,x,y-r,x+r*.29f,y-r*.33f,x+r*.98f,y-r*.25f,x+r*.48f,y+r*.19f,
                x+r*.6f,y+r*.86f,x,y+r*.52f,x-r*.6f,y+r*.86f,x-r*.48f,y+r*.19f,x-r*.98f,y-r*.25f,x-r*.29f,y-r*.33f);
        }
        static void Heart(Graphics g,float x,float y,int color)
        {
            Dot(g,color,x-3.4f,y-2,4.1f);Dot(g,color,x+3.4f,y-2,4.1f);
            Polygon(g,color,x-7.1f,y,x+7.1f,y,x,y+7);
        }
        static void Label(Graphics g,string s,float x,float y,float w,float h,int rgb)
        {
            Renderer.Label(g,s,x,y,w,h,C(rgb),"Consolas");
        }
        void Hud(Graphics g)
        {
            int bar=mode==0?0xff93ac:0x70f0ed;
            R(g,mode==0?0x432442:0x22214e,0,0,320,31);
            R(g,0x685276,0,29,320,2);
            R(g,bar,0,29,Math.Max(1,320*(mode==0?travel/Track:(float)layer/Stages)),2);
            Star(g,17,14,8.5f,Gold);
            Label(g,Score.ToString("000"),32,5,48,18,Ivory);
            for(int i=0;i<3;i++){
                Heart(g,93+i*18,14,lives>i?Coral:0x775369);
                if(lives>i)Dot(g,Ivory,89+i*18,11,1.4f);
            }
            Label(g,mode==0?"RUN":"UP",158,7,37,14,bar);
            Label(g,mode==0?((int)travel/10).ToString("000")+" / 300m":(layer*6).ToString("000")+" / 108m",204,6,110,16,Ivory);
        }
        void Actor(Graphics g,BuddyLook look,float cx,float feet,int frame)
        {
            const int size=48;
            if(bonus>0 || hurt>0){
                float r=27+(bonus>0?4-bonus:3);
                for(int i=0;i<6;i++){
                    double a=i*Math.PI/3+tick*.12;
                    Star(g,cx+(float)Math.Cos(a)*r,feet-22+(float)Math.Sin(a)*r,3.7f,hurt>0?Coral:Gold);
                }
            }
            if(hurt>0 && hurt%2!=0)cx+=2;
            var state=g.Save();
            g.TranslateTransform(cx,feet+2);
            g.RotateTransform(mode==0?(y==0?(tick%2==0?3:-3):vy*.34f):(target-x)*.06f);
            g.TranslateTransform(-size/2,-size);
            Arcade.DrawLook(g,look,size,frame,hurt>0?2:bonus>0||Won?1:mode==0&&y==0?0:3,
                new BuddyPose{Action=y>0?4:0,Phase=y>0?.5f:0,Direction=1,
                    Stride=mode==0&&y==0?(float)Math.Sin(tick*1.12):0,Cycle=(tick%6)/6f,Pace=mode==0&&y==0?1:0});
            g.Restore(state);
        }
        public override void Draw(Graphics g,BuddyLook look,int frame)
        {
            var state=g.Save();
            try{
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.SetClip(new Rectangle(0,0,320,240),CombineMode.Intersect);
                if(mode==0)Bakery(g,look,frame);else Sky(g,look,frame);
                Hud(g);
            }finally{g.Restore(state);}
        }
        static void Puff(Graphics g,float x,float y,float r,int color)
        {
            Dot(g,color,x-r*1.1f,y-r*.5f,r*.5f);Dot(g,color,x-r*.3f,y-r*.8f,r*.8f);
            Dot(g,color,x+r*.55f,y-r*.6f,r*.6f);Dot(g,color,x+r,y-r*.4f,r*.4f);
            R(g,color,x-r*1.1f,y-r*.5f,r*2.1f,r*.5f);
        }
        static void Lollipop(Graphics g,float x,float y,int color)
        {
            Line(g,0xfff7dd,5,x,y,x,198);
            Dot(g,color,x,y,20);
            using(var p=new Pen(C(0xfff6d9),5)){
                g.DrawArc(p,x-16,y-16,32,32,120,250);
                g.DrawArc(p,x-13,y-9,22,23,-45,272);
                g.DrawArc(p,x-6,y-6,12,12,195,260);
            }
            Dot(g,0xfff8e8,x-11,y-10,3);
        }
        static void Donut(Graphics g,float x,float y,int variant)
        {
            using(var p=new Pen(C(0x8d394f),8))g.DrawEllipse(p,x-6,y-5,12,12);
            using(var p=new Pen(C(0xffaf51),6))g.DrawEllipse(p,x-6,y-5,12,12);
            using(var p=new Pen(C(variant%2==0?0xff4887:0x9d61d6),6))g.DrawEllipse(p,x-6,y-7,12,12);
            Line(g,Ivory,2,x-6,y-3,x-4,y-5);Line(g,Gold,2,x,y-6,x+2,y-7);
            Line(g,0x8ef1e1,2,x+5,y-3,x+7,y-1);Line(g,Ivory,2,x,y+4,x+2,y+5);
        }
        void Hazard(Graphics g,float x,int i)
        {
            int h=heights[i];
            float y=Ground-h;
            if(Tall(i)){
                for(int j=0;j<2;j++){
                    int top=Ground-j*24-23;
                    R(g,Plum,x-13,top,26,23);R(g,0x8a475d,x-11,top+2,22,17);
                    Line(g,0xd58687,2,x-9,top+4,x+7,top+4);
                    R(g,0xb6626a,x-9,top+7,16,8);
                }
            }
            float b=Tall(i)?Ground-48:Ground;
            Polygon(g,Plum,x-19,b,x-16,y+6,x-7,y+15,x,y-2,x+8,y+15,x+16,y+6,x+19,b);
            Polygon(g,Coral,x-15,b-4,x-13,y+13,x-6,y+20,x,y+5,x+6,y+20,x+13,y+13,x+15,b-4);
            Oval(g,C(Plum),x,b-7,34,15);
            Line(g,Ivory,2.8f,x-9,b-10,x-4,b-7);Line(g,Ivory,2.8f,x+9,b-10,x+4,b-7);
            if(Tall(i)){
                Line(g,Gold,2.5f,x-7,b+17,x,b+10);Line(g,Gold,2.5f,x,b+10,x+7,b+17);
                Line(g,Gold,2.5f,x-7,b+38,x,b+31);Line(g,Gold,2.5f,x,b+31,x+7,b+38);
            }
        }
        void Bakery(Graphics g,BuddyLook look,int frame)
        {
            using(var bg=new LinearGradientBrush(new Rectangle(0,25,320,176),C(0xffafc5),C(0xffe4ac),90))
                g.FillRectangle(bg,0,26,320,174);
            Dot(g,0xffdf9a,252,74,32);Dot(g,0xfff9cd,252,74,26);
            for(int i=0;i<4;i++){
                float px=(i*129+630-travel*.1f)%510-60;
                Puff(g,px,79+i%3*17,15+i%2*6,0xffefd4);
            }
            for(int i=0;i<6;i++){
                float px=(i*120+1200-travel*.22f)%720-84;
                Dot(g,i%2==0?0xfaadac:0xf798a5,px,205,66+i%3*14);
                Oval(g,C(0xffd1bf),px,148-i%3*14,42,13);
            }
            for(int i=0;i<3;i++){
                float px=(i*191+1300-travel*.35f)%573-52;
                Lollipop(g,px,116+i*17,i%2==0?0xfb83a5:0x66d7c1);
            }
            for(int i=0;i<11;i++)Dot(g,i%2==0?0xf4819e:0xea7799,(i*57+1600-travel*.49f)%627-49,208,35+i%4*3);
            R(g,0xb95658,0,198,320,42);R(g,0xe08b51,0,206,320,34);
            for(int i=-2;i<16;i++){
                float px=i*26-travel%26;
                Line(g,0xc36945,3,px,202,px+33,240);Line(g,0xc36945,3,px,240,px+33,202);
            }
            R(g,0xff668a,0,199,320,9);
            for(int i=-1;i<15;i++){
                float px=i*24-travel%24;
                Dot(g,0xff668a,px,209,12);Dot(g,0xffd9c7,px,205,12);
                Line(g,i%2==0?0xff7895:0x4db6b6,2.4f,px-3,208,px+2,211);
            }
            R(g,0xfff4d9,0,198,320,8);
            if(Track-travel<282){
                float px=RunnerX+Track-travel;
                Line(g,Plum,4,px,93,px,Ground);
                for(int i=0;i<12;i++)R(g,(i+i/4)%2==0?Ivory:Plum,px+i%4*8,95+i/4*8,8,8);
                Star(g,px,88,9,Gold);
            }
            for(int i=0;i<spikes.Length;i++){
                float px=RunnerX+spikes[i]-travel;
                if(px>=-20&&px<=340)Hazard(g,px,i);
            }
            for(int i=0;i<collected.Length;i++){
                if(collected[i])continue;
                float px,py;SweetPoint(i,out px,out py);
                if(px>=-12&&px<=332)Donut(g,px,py+(float)Math.Sin(i+tick*.44)*2,i);
            }
            Oval(g,Art.A(Plum,95),RunnerX,200,33-y*.14f,6);
            Actor(g,look,RunnerX,Ground-y,frame);
            // Two action pips show when a mid-air jump is still available.
            for(int j=0;j<2;j++){
                Dot(g,Plum,15+j*13,229,5);
                Dot(g,j<2-jumps?0x8ff3e8:0x805474,15+j*13,229,3);
            }
        }
        static void Cloud(Graphics g,float cx,float top,int w,bool goal,bool active)
        {
            int outline=goal?0xd57646:0x51498e;
            int color=goal?0xffda6c:active?0xf5fcff:0x918ed9;
            for(int k=0;k<3;k++){
                int col=k==0?outline:k==1?(goal?0xff9d50:0x76c2e6):color;
                float width=w-4*k;
                float dy=top+8+(k==1?1:0);
                Oval(g,C(col),cx,dy,width,k==0?20:k==1?17:12);
                for(int i=-1;i<=1;i++){
                    float px=cx+i*width*.28f;
                    Oval(g,C(col),px,dy+4,width*.35f,k==0?19:k==1?17:12);
                }
            }
            Line(g,goal?Ivory:active?0x96f6ff:0x7778ba,3,cx-w*.28f,top+3,cx+w*.28f,top+3);
            if(active){Dot(g,outline,cx-4,top+10,1.5f);Dot(g,outline,cx+4,top+10,1.5f);}
        }
        void Sky(Graphics g,BuddyLook look,int frame)
        {
            using(var bg=new LinearGradientBrush(new Rectangle(0,26,320,215),C(layer<9?0x4b439d:0x262362),C(layer<9?0xff9eaf:0xaa74c7),90))
                g.FillRectangle(bg,0,27,320,213);
            using(var moon=new GraphicsPath())
            using(var light=new SolidBrush(C(0xffe9a6))){
                moon.AddBezier(257,47,225,51,226,97,258,99);
                moon.AddBezier(258,99,272,99,282,91,285,77);
                moon.AddBezier(285,77,264,94,238,68,257,47);
                g.FillPath(light,moon);
            }
            for(int i=0;i<49;i++){
                float px=(i*131)%320,py=(i*71+scroll*.25f)%228+21;
                if(i%7==0)Star(g,px,py,3.5f,Ivory);else Art.Dot(g,Art.A(0xfff2c0,147),px,py,.62f+i%3*.26f);
            }
            for(int i=0;i<7;i++){
                float px=(i*113+tick*.29f)%440-60,py=(i*39+scroll*.39f)%264+39;
                Puff(g,px,py,12+i%3*4,layer<9?0xaa7fc7:0x7857a9);
            }
            for(int i=layer;i<=Math.Min(Stages,layer+4);i++){
                float cx=CloudX(i),top=210+scroll-i*Rise;
                if(top<10||top>239)continue;
                if(i==layer && y>i*Rise+12)continue;
                Cloud(g,cx,top,CloudWidth(i),i==Stages,i>layer || i==Stages);
                if(i>layer){
                    float sy=top-16+(float)Math.Sin(i+tick*.42)*2;
                    Star(g,cx,sy,10,0x99547a);Star(g,cx,sy,7.5f,Gold);Dot(g,Ivory,cx-1,sy-2,1.5f);
                }
            }
            if(Math.Abs(x-target)>2){
                Line(g,0x86eff1,2,target-6,232,target,227);Line(g,0x86eff1,2,target,227,target+6,232);
            }
            Actor(g,look,x,210+scroll-y,frame);
        }
    }
}
