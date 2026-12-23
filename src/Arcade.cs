using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Linq;

namespace Luma
{
    // Independent temporary screens. Leaving the playground restores the active scene.
    internal sealed partial class Arcade : IDisposable
    {
        readonly Random random=new Random();
        public int Mode;
        public bool Playing,Started,Finished,Rolling;
        public int Lane=2,Points,Lives=3,Streak,Goal=30;
        public int Result=-1;
        public string[] Choices;
        public readonly List<string> Log=new List<string>();
        int ticks,spin,bonusTicks,hitTicks;
        float shipX=160,angle,spinFrom,spinTotal;
        public readonly BuddyLife Life=new BuddyLife();
        sealed class Drop {public int Lane; public float Height; public bool Danger;}
        readonly List<Drop> drops=new List<Drop>();
        public bool Fast {get{return Mode==1&&Playing||Mode==2&&Rolling;}}
        public void Pause(){
            Playing=false;
            if(Rolling){Rolling=false;Result=-1;angle=0;}
        }
        public void Open(int mode,Settings cfg)
        {
            Pause();Mode=mode;
            if(mode==2)Configure(cfg.Options);
        }
        public void Toggle()
        {
            if(Game!=0){
                if(!Started||Finished){ResetGame();Started=true;Finished=false;}
                Playing=!Playing;return;
            }
            if(!Started||Finished){
                Started=true;Finished=false;Points=Streak=ticks=bonusTicks=hitTicks=0;
                Lives=3;shipX=160;Lane=2;drops.Clear();
            }
            Playing=!Playing;
        }
        public void Move(int dir){Lane=Math.Max(0,Math.Min(4,Lane+dir));}
        public bool Step(Settings cfg)
        {
            if(Mode==2 && Rolling){
                float t=Math.Min(1,++spin/28f);
                angle=spinFrom+spinTotal*(1-(float)Math.Pow(1-t,3));
                if(spin>=28){
                    Rolling=false;angle=(angle%360+360)%360;
                    Log.Insert(0,Choices[Result]);if(Log.Count>4)Log.RemoveAt(4);
                    cfg.Spins++;return true;
                }
            }
            if(Mode!=1||!Playing)return false;
            if(Game!=0)return AdvanceGame(cfg);
            if(hitTicks>0)hitTicks--;
            if(bonusTicks>0)bonusTicks--;
            if(ticks%Math.Max(5,9-ticks/120)==0)
                drops.Add(new Drop{Lane=random.Next(5),Height=22,Danger=ticks>35 && random.Next(4)==0});
            ticks++;
            float speed=5.2f+Math.Min(7,ticks*.016f);
            float delta=(Lane*60+40)-shipX;
            shipX+=Math.Sign(delta)*Math.Min(Math.Abs(delta),32f);
            for(int i=drops.Count-1;i>=0;i--)
            {
                var d=drops[i];d.Height+=speed;
                if(d.Height>=187 && d.Height<=215 && Math.Abs(40+d.Lane*60-shipX)<=22){
                    if(d.Danger){Lives--;Streak=0;hitTicks=4;}
                    else{Streak++;Points+=Math.Min(4,1+Streak/5);bonusTicks=4;}
                    drops.RemoveAt(i);
                }else if(d.Height>222){
                    if(!d.Danger){Lives--;Streak=0;hitTicks=4;}
                    drops.RemoveAt(i);
                }
                if(Lives<=0 || Points>=Goal){
                    Finished=true;Playing=false;
                    cfg.Best=Math.Max(cfg.Best,Points);
                    cfg.Buddy.Records[0]=cfg.Best;
                    if(Points>=Goal)cfg.Buddy.Cleared|=1;
                    Life.Reward(cfg,Points/3); if(Points>0 && !cfg.Buddy.Found(10))Life.Discover(cfg,10);
                    return true;
                }
            }
            return false;
        }
        public static string[] Split(string options)
        {
            return (options??"").Split(new[]{'，',',','、','|','/'},StringSplitOptions.RemoveEmptyEntries)
                .Select(x=>x.Trim()).Where(x=>x.Length!=0).Distinct().ToArray();
        }
        public static bool ValidOptions(string options)
        {
            var a=Split(options);return a.Length>=2 && a.Length<=8 && a.All(x=>x.Length<=10);
        }
        public void Configure(string options)
        {
            Rolling=false;Result=-1;angle=0;Choices=Split(options);
        }
        public void Spin()
        {
            if(Rolling || Choices==null)return;
            Result=random.Next(Choices.Length);
            spinFrom=angle;
            float target=360-(Result+.5f)*360/Choices.Length;
            spinTotal=1080+(target-angle+360)%360;
            spin=0;Rolling=true;
        }
        static Color C(int rgb){return Art.C(rgb);}
        static void Type(Graphics g,string text,int x,int y,int w,int h,int c,bool cn=false,bool center=true)
        {
            Renderer.Label(g,text,x,y,w,h,C(c),cn?"Microsoft YaHei UI":"Consolas",center);
        }
        static void Spark(Graphics g,float x,float y,float radius,int color,int count)
        {
            var pts=new PointF[count*2];
            for(int i=0;i<count*2;i++){
                double a=i*Math.PI/count-Math.PI/2;
                float r=(i%2==0?1:.49f)*radius;
                pts[i]=new PointF(x+(float)Math.Cos(a)*r,y+(float)Math.Sin(a)*r);
            }
            using(var b=new SolidBrush(C(color)))g.FillPolygon(b,pts);
        }
        void Skyline(Graphics g,int f)
        {
            int mood=Life.Mood;
            using(var bg=new LinearGradientBrush(new Rectangle(0,0,320,240),C(mood==2?0x121733:0x192431),C(mood==2?0x403563:0x425569),90))
                g.FillRectangle(bg,0,0,320,240);
            Art.Dot(g,Art.A(0xf2ebbe,35),256,62,32);Art.Dot(g,C(0xffedc5),256,62,23);
            for(int i=0;i<38;i++){
                int x=i*121%320,y=i*23%122;
                if(x<150 && y<48)continue;
                Art.Dot(g,Art.A(0xfff8ca,130+(int)(90*Math.Sin(i+f*.4))),x,y,i%5==0?1.45f:.75f);
            }
            for(int row=0;row<2;row++)for(int j=0;j<23;j++){
                int x=j*15-6,ht=14+(j*47+row*29)%48,y=row==0?174:200;
                Art.Rect(g,C(row==0?0x2a384e:0x1b2536),x,y-ht,17,ht+20);
                for(int h=0;h<ht-8;h+=9)if((j+h)%3!=0)Art.Rect(g,Art.A(0xffd787,185),x+5,y-ht+h+5,4,4);
            }
            Art.Rect(g,C(0x111926),0,186,320,54);
            Art.Rect(g,C(0x60717a),0,182,320,4);
        }
        void Race(Graphics g,Settings cfg,int f)
        {
            g.Clear(C(0x0f1224));
            for(int i=0;i<80;i++)Art.Dot(g,Art.A(0xeaf8ff,45+9*(i%16)),(i*181)%320,30+(i*79+ticks*(i%4+1))%211,.6f+(i%3)*.27f);
            for(int i=0;i<5;i++)
            {
                int x=10+60*i;
                if(i==Lane)Art.Rect(g,Art.A(0x3fcdff,24),x,29,60,211);
                for(int k=0;k<14;k++)Art.Line(g,Art.A(0x7290bb,80),1,x,29+k*17,x,34+k*17);
            }
            Art.Line(g,C(0x6668a6),1,10,222,310,222);
            foreach(var d in drops){
                float x=40+60*d.Lane;
                Art.Dot(g,Art.A(d.Danger?0xff5b7a:0xffdd54,41),x,d.Height,15);
                Spark(g,x,d.Height,12,d.Danger?0xff557c:0xffdb57,d.Danger?8:5);
                if(d.Danger)Art.Dot(g,C(0x721631),x,d.Height,4);
            }
            var state=g.Save();
            g.TranslateTransform(shipX-22,178);
            DrawLook(g,cfg.Buddy.Look,44,f,0);g.Restore(state);
            Art.Line(g,C(0x76cfff),3,shipX-18,219,shipX+18,219);
            if(hitTicks>0||bonusTicks>0)using(var p=new Pen(Art.A(hitTicks>0?0xff5975:0xffdc71,172),2))g.DrawEllipse(p,shipX-25,175,50,50);
            Art.Rect(g,C(0x1e243d),0,0,320,30);
            Type(g,"STAR  "+Points.ToString("00")+" / "+Goal,12,7,120,15,0xffed98,false,false);
            Type(g,"COMBO "+Streak,140,8,87,14,0x89cff9);
            for(int i=0;i<3;i++)Art.Dot(g,C(i<Lives?0xff6981:0x515265),261+i*19,15,5);
            if(!Playing){
                Art.Rect(g,Art.A(0x0a1021,224),27,66,266,100);
                Spark(g,58,91,10,0xffdd58,5);Spark(g,262,91,10,0xffdd58,5);
                Type(g,Finished?(Points>=Goal?"挑战成功":"本轮结束"):Started?"已暂停":"星际快递",54,80,212,26,0xfff7ef,true);
                Type(g,Finished?"得分 "+Points+"   /   纪录 "+cfg.Best:Started?"按空格键继续":"接住金星，避开红色尖刺",37,127,246,15,0xffe386,true);
            }
        }
        static int[] wheel={0xffb45e,0xf18a95,0xbb9cff,0x6fcefc,0x67decb,0xc9e877,0xffdc70,0xacb4ff};
        void Wheel(Graphics g)
        {
            g.Clear(C(0x191924));
            float step=360f/Choices.Length;
            Art.Dot(g,C(0x353448),109,120,101);
            for(int i=0;i<Choices.Length;i++){
                float a=angle+i*step;
                using(var b=new SolidBrush(C(wheel[i])))g.FillPie(b,14,25,190,190,a+.6f,step-1.2f);
                var s=g.Save();
                g.TranslateTransform(109,120);g.RotateTransform(a+step/2);
                g.TranslateTransform(56,0);
                float t=(a+step/2)%360;
                if(t>90&&t<270)g.RotateTransform(180);
                string label=Choices[i];
                if(label.Length>5)label=label.Substring(0,4)+"…";
                Type(g,label,-30,-8,60,16,0x262134,true);
                g.Restore(s);
            }
            Art.Dot(g,C(0x2d2c40),109,120,17);
            Spark(g,109,120,11,0xfff1d5,5);
            using(var b=new SolidBrush(C(0xfffaf1)))g.FillPolygon(b,new[]{new Point(192,120),new Point(218,108),new Point(218,132)});
            Type(g,"LUCKY",222,54,89,14,0xffb75d);
            Type(g,"PICK",222,73,89,14,0xffb75d);
            if(Result<0||Rolling)Type(g,"?",222,103,89,43,0xffffff);
            else{
                string title=Choices[Result];
                Type(g,title.Length<=4?title:title.Substring(0,Math.Min(5,title.Length)),221,105,92,25,0xffffff,true);
                if(title.Length>5)Type(g,title.Substring(5),221,133,92,23,0xffffff,true);
            }
            Type(g,Rolling?"选择中":Result<0?"按空格开始":"就它了",222,174,89,14,0xcbc8da,true);
        }
        readonly internal Renderer Screen=new Renderer();
        public void Redraw(Settings cfg)
        {
            int f=Renderer.Frame(DateTime.Now);
            using(var g=Graphics.FromImage(Screen.Image)){
                g.SmoothingMode=SmoothingMode.AntiAlias;
                if(Mode==0)Pet(g,cfg,f);
                if(Mode==1){
                    if(Game==0)Race(g,cfg,f);
                    else DrawGame(g,cfg,f);
                }
                if(Mode==2)Wheel(g);
            }
        }
    }
}
