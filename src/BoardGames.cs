using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Luma
{
    internal sealed class BoardGames : MiniGame
    {
        const int Target=256, Chances=20;
        const int Left=0, Right=1, Up=2, Down=3;
        readonly Random random=new Random();
        readonly int[] cells=new int[16];
        readonly bool[] matched=new bool[12];
        readonly int[] icons={3,7,11,12,15};
        readonly int[] oldCells=new int[16], destination=new int[16];
        readonly bool[] flash=new bool[16];
        static readonly Rectangle[] Arrows={
            new Rectangle(218,166,32,32),new Rectangle(282,166,32,32),
            new Rectangle(250,134,32,32),new Rectangle(250,198,32,32)
        };
        int type,cursor,first,second,delay,pairs,attempts,combo;
        int motion,newTile,bonus,bonusTime;

        public override void Reset(int type)
        {
            if(type<0 || type>1) throw new ArgumentOutOfRangeException("type");
            this.type=type;
            Array.Clear(cells,0,cells.Length);
            Array.Clear(matched,0,matched.Length);
            Array.Clear(flash,0,flash.Length);
            Ended=Won=false;
            Score=cursor=delay=pairs=combo=motion=bonus=bonusTime=0;
            first=second=newTile=-1;
            attempts=Chances;
            if(type==0)
            {
                for(int i=0;i<12;i++) cells[i]=i/2;
                for(int i=11;i>0;i--)
                {
                    int j=random.Next(i+1), c=cells[i];
                    cells[i]=cells[j];cells[j]=c;
                }
            }
            else
            {
                Spawn(2); Spawn(2); Spawn(4);
            }
        }

        public override void Step()
        {
            if(Ended) return;
            if(bonusTime>0) bonusTime--;
            if(motion>0) motion--;
            if(type!=0 || delay==0 || --delay!=0) return;
            if(cells[first]==cells[second])
            {
                matched[first]=matched[second]=true;
                pairs++;
                Score+=10+2*combo;
                combo++;
            }
            else combo=0;
            first=second=-1;
            Won=pairs==6;
            if(Won) Score+=attempts;
            Ended=Won || attempts==0;
        }

        public override void Key(Keys k)
        {
            if(Ended) return;
            int dir;
            switch(k)
            {
                case Keys.Left: case Keys.A: dir=Left; break;
                case Keys.Right: case Keys.D: dir=Right; break;
                case Keys.Up: case Keys.W: dir=Up; break;
                case Keys.Down: case Keys.S: dir=Down; break;
                case Keys.Space: case Keys.Enter: if(type==0) Reveal(cursor); return;
                default: return;
            }
            if(type==1) Slide(dir);
            else
            {
                if(dir==Left) cursor=cursor/4*4+(cursor+3)%4;
                if(dir==Right) cursor=cursor/4*4+(cursor+1)%4;
                if(dir==Up) cursor=(cursor+8)%12;
                if(dir==Down) cursor=(cursor+4)%12;
            }
        }

        public override void Click(int x,int y)
        {
            if(Ended) return;
            if(type==0)
            {
                for(int i=0;i<12;i++) if(Card(i).Contains(x,y))
                {
                    cursor=i;
                    Reveal(i);
                    return;
                }
            }
            else for(int i=0;i<4;i++) if(Arrows[i].Contains(x,y)) {Slide(i); return;}
        }

        static Rectangle Card(int i)
        { return new Rectangle(10+i%4*76,39+i/4*65,71,59); }

        void Reveal(int i)
        {
            if(delay>0 || matched[i] || first==i) return;
            if(first<0) first=i;
            else
            {
                second=i;
                attempts--;
                delay=cells[first]==cells[second]?4:9;
            }
        }

        void Spawn(int value)
        {
            int count=0;
            for(int i=0;i<16;i++) if(cells[i]==0 && random.Next(++count)==0) newTile=i;
            if(count>0) cells[newTile]=value;
        }

        // Read each lane from its leading edge, so a merged tile cannot merge again in this move.
        static int Index(int dir,int lane,int slot)
        {
            switch(dir)
            {
                case Left: return lane*4+slot;
                case Right: return lane*4+3-slot;
                case Up: return lane+slot*4;
                default: return lane+12-slot*4;
            }
        }
        void Slide(int dir)
        {
            int gain=0;
            Array.Copy(cells,oldCells,16);
            Array.Clear(cells,0,16);
            Array.Clear(flash,0,16);
            bool moved=false;
            for(int row=0;row<4;row++)
            {
                int write=0,last=-1;
                for(int j=0;j<4;j++)
                {
                    int src=Index(dir,row,j);
                    int value=oldCells[src];
                    if(value==0) continue;
                    int dst;
                    if(last>=0 && cells[last]==value)
                    {
                        dst=last;
                        flash[dst]=true;
                        cells[dst]*=2;
                        gain+=cells[dst];
                        if(cells[dst]>=Target) Won=true;
                        last=-1;
                    }
                    else
                    {
                        dst=Index(dir,row,write++);
                        cells[dst]=value;
                        last=dst;
                    }
                    destination[src]=dst;
                    if(src!=dst) moved=true;
                }
            }
            motion=0;
            if(!moved) {Ended=!CanMove();return;}
            combo=gain>0?combo+1:0;
            bonus=gain+Math.Max(0,combo-1)*4;
            Score+=bonus;
            bonusTime=gain>0?6:0;
            // A three-move merging streak releases a guaranteed four.
            if(!Won) Spawn(combo>0 && combo%3==0 || random.Next(10)==0 ? 4:2);
            motion=3;
            Ended=Won || !CanMove();
        }
        bool CanMove()
        {
            for(int i=0;i<16;i++)
            {
                if(cells[i]==0 || i%4<3 && cells[i]==cells[i+1] ||
                   i<12 && cells[i]==cells[i+4]) return true;
            }
            return false;
        }

        public override void Draw(Graphics g,BuddyLook look,int frame)
        {
            var saved=g.Save();
            try
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                if(type==0) DrawPairs(g,look,frame);
                else DrawTiles(g,frame);
            }
            finally {g.Restore(saved);}
        }

        static void Label(Graphics g,string text,int x,int y,int w,int h,int c,bool cn=false)
        {
            Renderer.Label(g,text,x,y,w,h,Art.C(c),cn?"Microsoft YaHei UI":"Arial",true);
        }
        static void Round(Graphics g,int c,float x,float y,float w,float h,float r)
        {
            using(var path=new GraphicsPath())
            using(var brush=new SolidBrush(Art.C(c)))
            {
                float d=r*2;
                path.AddArc(x,y,d,d,180,90);
                path.AddArc(x+w-d,y,d,d,270,90);
                path.AddArc(x+w-d,y+h-d,d,d,0,90);
                path.AddArc(x,y+h-d,d,d,90,90);
                path.CloseFigure();
                g.FillPath(brush,path);
            }
        }
        static void Sky(Graphics g,int a,int b,int frame)
        {
            using(var brush=new LinearGradientBrush(new Point(0,-1),new Point(0,241),Art.C(a),Art.C(b)))
                g.FillRectangle(brush,0,0,320,240);
            for(int i=0;i<92;i++)
                Art.Dot(g,Art.A(0xfff8ee,45+(int)(30*Math.Sin(i+frame*.36))),i*73%320,i*i*31%239,i%3==0?1f:.65f);
        }
        static void Paw(Graphics g,int x,int y,int c)
        {
            Art.Dot(g,Art.C(c),x-4,y+6,6);
            Art.Dot(g,Art.C(c),x+4,y+6,6);
            Art.Dot(g,Art.C(c),x,y+2,6);
            for(int i=0;i<4;i++) Art.Dot(g,Art.C(c),x-12+i*8,y-(i==0||i==3?4:10),3.4f);
        }
        void DrawPairs(Graphics g,BuddyLook look,int frame)
        {
            Sky(g,0x322955,0x6e4578,frame);
            Label(g,"配对",10,11,33,16,0xfbd3e8,true);
            Label(g,pairs+"/6",47,9,37,20,0xfff9df);
            Label(g,"剩余",104,11,36,16,0xfbd3e8,true);
            Label(g,attempts.ToString(),145,9,27,20,attempts>4?0xfff9df:0xff8b85);
            Round(g,0x241f46,193,5,117,27,11);
            Label(g,"得分",201,11,35,15,0xf2c5df,true);
            Label(g,Score.ToString("000"),242,9,60,19,0xffdb7d);
            for(int i=0;i<12;i++)
            {
                var r=Card(i);
                int x=r.X,y=r.Y;
                bool up=matched[i] || i==first || i==second;
                int rim=i==cursor?0xffe48f:matched[i]?0x91f4c4:0x9b83ce;
                if(second>=0 && (i==first||i==second)) rim=cells[first]==cells[second]?0x71ffc8:0xff808d;
                Round(g,0x382845,x,y+3,r.Width,r.Height,10);
                Round(g,rim,x,y,r.Width,r.Height,10);
                int fill=up?(matched[i]?0xc8eddb:0xffefd6):i==cursor?0xb26890:0x67509d;
                Round(g,fill,x+3,y+3,65,53,8);
                if(!up)
                {
                    Paw(g,x+35,y+30,i==cursor?0xffeda5:0xd5baf8);
                    Art.Dot(g,Art.C(rim),x+10,y+10,2);
                    Art.Dot(g,Art.C(rim),x+61,y+49,2);
                    continue;
                }
                var state=g.Save();
                g.TranslateTransform(x+11,y+5);
                if(cells[i]==0) Arcade.DrawLook(g,look,49,frame,matched[i]?1:0);
                else
                {
                    int sprite=icons[cells[i]-1];
                    if(look.Sketch==null && look.Portrait<0 && look.Girl<0 && look.Pixel<0 && look.Pet==sprite) sprite=9;
                    Sprites.Draw(g,sprite,49,frame,0);
                }
                g.Restore(state);
                if(matched[i])
                {
                    Art.Dot(g,Art.C(0x1e886d),x+59,y+12,7);
                    Art.Line(g,Color.White,2,x+55,y+12,x+58,y+15);
                    Art.Line(g,Color.White,2,x+58,y+15,x+63,y+9);
                }
            }
        }

        static readonly int[] Colors={0x98e3ec,0x92e9bd,0xe6ec99,0xffcb79,0xff9288,0xff96c7,0xd8a6ff,0xffdc5a};
        static int X(int i) {return 11+i%4*50;}
        static int Y(int i) {return 22+i/4*50;}
        static void Tile(Graphics g,int value,float x,float y,int pop)
        {
            int power=0;
            for(int v=value;v>2;v/=2) power++;
            int color=Colors[Math.Min(power,Colors.Length-1)];
            x-=pop; y-=pop;
            int w=45+pop*2;
            Round(g,0x0d1d31,x,y+3,w,w,10);
            Round(g,color,x,y,w,w,10);
            Art.Line(g,Art.A(0xffffff,139),1.4f,x+7,y+4,x+w-7,y+4);
            Label(g,value.ToString(),(int)x+3,(int)y+4,w-6,w-8,0x222345);
        }
        void DrawTiles(Graphics g,int frame)
        {
            Sky(g,0x102538,0x233553,frame);
            Round(g,0x091a30,5,16,207,210,15);
            for(int i=0;i<16;i++)
                Round(g,0x23394f,X(i),Y(i),45,45,10);
            if(motion==3 && !Ended)
            {
                for(int i=0;i<16;i++)
                {
                    if(oldCells[i]==0) continue;
                    int j=destination[i];
                    Tile(g,oldCells[i],X(i)*.42f+X(j)*.58f,Y(i)*.42f+Y(j)*.58f,0);
                }
            }
            else for(int i=0;i<16;i++) if(cells[i]>0)
            {
                int pop=motion==2 && flash[i]?2:motion==2 && i==newTile?-4:0;
                Tile(g,cells[i],X(i),Y(i),pop);
            }
            Label(g,"合成目标",222,12,87,15,0xa4cedc,true);
            Label(g,Target.ToString(),224,31,84,30,0xffda74);
            Art.Line(g,Art.C(0x3a5068),1,223,67,308,67);
            Label(g,"得分",224,73,84,15,0x9dcce1,true);
            Label(g,Score.ToString(),221,91,90,24,0xfffaff);
            if(bonusTime>0) Label(g,"+"+bonus,224,115,84,15,0x8ff5bc);
            for(int i=0;i<4;i++)
            {
                Rectangle r=Arrows[i];
                Round(g,0x3c576f,r.X+1,r.Y+1,30,30,8);
                int x=r.X+16,y=r.Y+16;
                int vx=i==Left?-1:i==Right?1:0,vy=i==Up?-1:i==Down?1:0;
                for(int sign=-1;sign<2;sign+=2)
                    Art.Line(g,Art.C(0xcce4f1),3,x+vx*5,y+vy*5,x-vx*3+vy*sign*7,y-vy*3+vx*sign*7);
            }
            if(combo>1) Label(g,"x"+combo,251,175,30,15,0xffdc73);
            else Art.Dot(g,Art.C(0x4c819c),266,182,3);
        }
    }
}
