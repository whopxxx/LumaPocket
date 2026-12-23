using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;

namespace Luma
{
    // A continuous path with short walks and stops. Layer positions always stay in scene coordinates.
    internal struct BuddyPose
    {
        static readonly Stopwatch watch=Stopwatch.StartNew();
        public static double Seconds {get{return watch.Elapsed.TotalSeconds;}}
        static readonly float[] stops={-.64f,.76f,.10f,-.86f,.47f,.91f,-.31f,.19f,-.96f,.53f,-.18f,.34f};
        static readonly int[] idle={1,5,2,3,4,0,2,1,3,6,5,0,4,1,2,6,3};
        public static readonly string[] Moves={"","挥挥手","歪歪头","跳个舞","蹦一下","追蝴蝶","打个盹"};
        public float X,Lift,Tilt,Stride,Phase,Direction,Pace,Cycle;
        public int Action,Mood;
        public bool Busy;
        public static BuddyPose At(BuddyLook look,double t,int mood,int command=0,float progress=0)
        {
            var result=new BuddyPose{Mood=mood};
            bool lively=look.Motion==1,fixedPoint=look.Motion==2;
            double cycle=lively?6.8:10.8;
            int n=(int)(t/cycle);
            float u=(float)(t/cycle-n),end=lively?.49f:.395f;
            float a=stops[n%stops.Length],b=stops[(n+1)%stops.Length];
            float p=Math.Min(1,u/end),weight=p*p*(3-2*p);
            float walk=p>=1?0:(float)Math.Sin(Math.PI*p);
            if(fixedPoint)walk=0;
            bool articulated=look.Girl>=0||look.Portrait>=0;
            // Fit complete strides to each crossing, easing in and out at the ends.
            float distance=Math.Abs(b-a)*look.Radius;
            float cycles=Math.Max(2,Math.Min(5,(float)Math.Round(distance/(look.Scale*.16f))));
            float time=p*(lively?cycles+1:cycles);
            result.Cycle=time-(int)time;
            float step=articulated?(float)Math.Sin(result.Cycle*Math.PI*2):(float)Math.Sin(t*(lively?11:8.5));
            if(articulated)walk*=Math.Min(1,distance/(look.Scale*.32f));
            result.X=fixedPoint?0:(a+(b-a)*weight)*look.Radius;
            result.Direction=Math.Sign(b-a);
            if(u>end+.055f && u<.977f && mood==0 && !fixedPoint){
                result.Action=idle[(n+(lively?3:0))%idle.Length];
                result.Phase=(u-end-.055f)/(.922f-end);
            }
            if(command!=0){result.Action=command;result.Phase=progress;walk=0;}
            if(mood==2&&command==0)walk=0;
            result.Pace=walk;
            result.Stride=step*walk*result.Direction;
            result.Tilt=walk*(result.Direction*2+step*2);
            result.Lift=walk*(float)Math.Abs(Math.Sin(t*(lively?11:8.5)))*(lively?6:4);
            if(articulated)result.Lift=0;
            float phase=result.Phase,env=(float)Math.Sin(Math.PI*phase);
            float swing=(float)Math.Sin(phase*Math.PI*6)*env;
            switch(result.Action){
                case 1:result.Tilt+=swing*4;result.Mood=1;break;
                case 2:result.Tilt+=env*10*(n%2==0?1:-1);break;
                case 3:result.Tilt+=swing*8;result.Stride=swing;
                    result.Lift+=Math.Abs(swing)*7;result.Mood=3;break;
                case 4:result.Lift+=Math.Abs((float)Math.Sin(phase*Math.PI*3))*env*22;
                    result.Mood=1;break;
                case 5:result.Tilt+=swing*4;result.Lift+=Math.Abs(swing)*4;break;
                case 6:result.Mood=2;result.Tilt+=env*5;break;
            }
            if(articulated && result.Action!=4)result.Lift=0;
            result.Busy=walk>.01f||result.Action>0&&result.Action!=6;
            return result;
        }
        public void Paint(Graphics g,BuddyLook look,int size,int frame,bool trim)
        {
            var state=g.Save();
            // The legs and hair move independently of the tilt of the torso.
            float turn=look.Portrait>=0||look.Girl>=0?0:Tilt;
            float space=trim?1-(Math.Abs(turn)*.009f+Math.Min(.09f,Lift/190)):1;
            g.TranslateTransform(size*.5f,size-Math.Min(Lift*size/160,trim?size*.08f:24));
            g.RotateTransform(turn);
            g.ScaleTransform(space,space);
            g.TranslateTransform(-size*.5f,-size);
            Arcade.DrawLook(g,look,size,frame,Mood,this);
            g.Restore(state);
        }
        public void Effects(Graphics g,float x,float y,int size)
        {
            if(Action!=3 && Action!=5)return;
            float pulse=(float)Math.Sin(Phase*Math.PI);
            float turn=(float)Math.Cos(Phase*Math.PI*2);
            float pos=Math.Max(14,Math.Min(305,x+size*.61f*turn));
            float h=Math.Max(17,y-size*(.6f+.38f*pulse)+9*(float)Math.Sin(Phase*Math.PI*4));
            var state=g.Save();
            g.TranslateTransform(pos,h);g.RotateTransform(-20*turn);
            float z=Math.Min(1,pulse*4);
            if(z<.01f){g.Restore(state);return;}
            g.ScaleTransform(z,z);
            if(Action==5){
                float wing=3+2.5f*(float)Math.Abs(Math.Cos(Phase*38));
                for(int sign=-1;sign<=1;sign+=2){
                    using(var b=new SolidBrush(Art.C(0x51336d)))g.FillEllipse(b,sign*wing-wing-1,-9,wing*2+2,12);
                    using(var b=new SolidBrush(Art.C(0xffb6e2)))g.FillEllipse(b,sign*wing-wing,-8,wing*2,10);
                    Art.Dot(g,Art.C(0x996bd4),sign*wing*.8f,4,4);
                    Art.Dot(g,Art.C(0xffedf6),sign*wing*.8f,4,1.7f);
                    Art.Line(g,Art.C(0x583276),1,0,-3,sign*3,-10);
                }
                Art.Line(g,Art.C(0x44284d),2.5f,0,-4,0,5);
            }else{
                for(int j=0;j<2;j++){
                    var c=Art.C(j==0?0x39244c:0xffdf60);
                    float w=j==0?5:2.6f;
                    Art.Line(g,c,w,-4,6,-4,-6);Art.Line(g,c,w,-4,-6,6,-8);Art.Line(g,c,w,6,-8,6,3);
                    Art.Dot(g,c,-6,6,w*.61f+1);Art.Dot(g,c,4,4,w*.61f+1);
                }
            }
            g.Restore(state);
        }
    }

    internal sealed partial class BuddyLife
    {
        double moveStart;
        int move;
        public float Progress {get{return (float)Math.Min(1,(BuddyPose.Seconds-moveStart)/4.4);}}
        public int Motion {get{return Progress<1?move:0;}}
        public void Perform(int id)
        {
            Branch=0;Rps=false;
            moveStart=BuddyPose.Seconds;move=id;
            Say(new[]{"","嗨！这只手在跟你打招呼。","咦？换个角度看你，好像更可爱了。","跟我来，两步向左，转身，定格！",
                "地板是棉花糖做的，真的！","慢一点呀，我就想看一眼你的翅膀。","借我四秒钟，我要做个超短的梦。"}[id],id==6?2:0,4);
        }
        bool Choreography(string s){
            if(s=="打招呼"||s=="挥手"||s=="挥挥手")Perform(1);
            else if(s=="歪歪头"||s=="歪头")Perform(2);
            else if(s.Contains("跳个舞")||s=="跳舞"||s=="来段舞")Perform(3);
            else if(s=="蹦一下"||s=="跳一下")Perform(4);
            else if(s.Contains("追蝴蝶"))Perform(5);
            else if(s=="打个盹")Perform(6);
            else return false;
            return true;
        }
    }

    internal sealed partial class Arcade
    {
        public Rectangle BuddyBounds {get;private set;}
        public bool Gesturing {get;private set;}
        double lastTime=-1,walkTime;
        public bool Holding;
        public Point DragAt;
        internal void DrawVisitor(Graphics g,BuddyLook look,int frame,int mood,double now)
        {
            if(lastTime>=0 && mood!=2 && !Holding && Life.Motion==0 && !Life.Rps && Life.Branch==0)
                walkTime+=Math.Max(0,Math.Min(now-lastTime,1));
            lastTime=now;
            var pose=BuddyPose.At(look,walkTime,mood,Life.Motion,Life.Progress);
            Gesturing=pose.Busy;
            int size=look.Scale;
            int pad=size/2+5;
            int cx=Holding?DragAt.X:(look.Anchor<0?160:look.Anchor)+(int)Math.Round(pose.X);
            cx=Math.Max(pad,Math.Min(320-pad,cx));
            int floor=Holding?DragAt.Y:look.Feet<0?187:look.Feet;
            floor=Math.Max(size+4,Math.Min(187,floor));
            if(Holding)pose=new BuddyPose{Mood=1};
            pose.Lift=Math.Min(pose.Lift,Math.Max(0,floor-size-3)*160f/size);
            if(look.Sidekick>=0&&!Holding&&look.Motion!=2){
                int limit=50+size/2;
                if(look.Anchor<=160)cx=Math.Min(cx,320-limit);
                else cx=Math.Max(cx,limit);
            }
            float y=floor-size;
            BuddyBounds=new Rectangle(cx-size/2,(int)y-(int)pose.Lift,size,size+(int)pose.Lift);
            float r=size*((look.Portrait>=0||look.Girl>=0?.19f:.33f)-pose.Lift*.003f);
            using(var shadow=new SolidBrush(Art.A(0x302140,72)))g.FillEllipse(shadow,cx-r,floor-12,r*2,12);
            var s=g.Save();
            g.TranslateTransform(cx-size/2,(int)y);
            pose.Paint(g,look,size,frame,y<12);g.Restore(s);
            pose.Effects(g,cx,floor,size);
            if(look.Sidekick>=0){
                int side=look.Anchor<0||look.Anchor<=160?1:-1;
                int mini=Math.Min(64,Math.Max(38,size*38/100));
                float mate=Math.Max(3,Math.Min(317-mini,cx+side*(size*.46f+mini*.48f)-mini*.5f-pose.Stride*3));
                s=g.Save();g.TranslateTransform(mate,Math.Min(184,floor+1)-mini-2*Math.Abs(pose.Stride));
                Sprites.Draw(g,look.Sidekick,mini,frame,mood);g.Restore(s);
            }
            if(mood>0 && Life.Motion==0 && look.Sidekick<0){
                s=g.Save();g.TranslateTransform(cx>160?20:258,72+3*(float)Math.Sin(frame*.7f));
                Sprites.Draw(g,mood==2?14:mood==3?10:8,42,frame,0);g.Restore(s);
            }
        }
    }
}
