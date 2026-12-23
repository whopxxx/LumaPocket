using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    // Full figures use a 256-unit stage, with the floor at y=248.
    internal static partial class Anime
    {
        public static readonly string[] Names={"星砂猫铃","棉花糖云","草莓汽泡","雪夜琉璃","青羽弓手","蔷薇茶会",
            "绯樱剑姬","墨蓝占星师","月桂女王","金盏少女","紫檀乐师","白潮船长"};
        public static readonly string[] FaceNames={"圆脸星眸","软萌垂眸","甜心杏眸","清冷凤眼","优雅猫眼","飒爽剑眉"};
        static readonly int[] OriginalFace={0,1,2,3,5,4,5,3,4,0,4,5};
        static readonly int[] Hair={0xc3a0f7,0xffd395,0xff81a9,0x434884,0x87a67a,0xc34162,
            0x963568,0x605498,0xe8dbfa,0xff9873,0xb06cca,0xa7c8ff};
        static readonly int[] Clothes={0x664498,0xf47891,0xd52e4b,0x84acf4,0x496d56,0x962342,
            0xd63e54,0x644191,0x3566a6,0x789551,0x834c9a,0x34447e};
        static readonly int[] Eyes={0x29bbef,0xa55540,0xd62c64,0x3680db,0xe59026,0x70ae51,
            0xd74675,0xa36fdf,0x3678db,0x429870,0xaf60ea,0x3986ea};

        public static void Draw(Graphics g,int id,int size,int frame,int mood,int hair,int clothes,int face,bool prop=true,BuddyPose pose=default(BuddyPose))
        {
            if(id<0 || id>=Names.Length || size<=0)return;
            if(face<0||face>=FaceNames.Length)face=OriginalFace[id];
            int hc=hair>=0 && hair<Chibi.HairColors.Length?Chibi.HairColors[hair]:Hair[id];
            int dc=clothes>=0 && clothes<Chibi.DressColors.Length?Chibi.DressColors[clothes]:Clothes[id];
            var state=g.Save();
            try{
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.TranslateTransform(size*.5f,0);
                g.ScaleTransform(size/256f,size/256f);
                var figure=new Portrait(g,id,frame,mood,face,C(hc),C(dc));
                figure.Paint(pose,prop);
            }finally{g.Restore(state);}
        }
        static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
        static Color Mix(Color a,Color b,int p)
        {
            return Color.FromArgb((a.R*(100-p)+b.R*p)/100,(a.G*(100-p)+b.G*p)/100,(a.B*(100-p)+b.B*p)/100);
        }
        static readonly Color Ink=C(0x462538),Night=C(0x211b35),Cream=C(0xfff5e6),White=C(0xfffeff);
        static readonly Color Gold=C(0xffc35e),PaleGold=C(0xffeba0),Ruby=C(0xcb365c),Pink=C(0xff94ad),Ice=C(0x9ffafa);
        internal sealed partial class Portrait
        {
            readonly Graphics g;
            readonly int id,mood,face,hat;
            readonly bool signature;
            readonly int expressionFrame;
            readonly Color outline;
            readonly float flow,breath,lift,tilt,gaze;
            readonly bool blink,adult;
            readonly Color h,hs,hd,hl,sheen,d,ds,dl,iris,skin,shadow,lip;
            const float Edge=1.65f;
            public Portrait(Graphics graphics,int id,int frame,int mood,int face,Color hair,Color dress,int hat=-1)
            {
                g=graphics;this.id=id;this.mood=mood;this.face=face;
                this.hat=hat;expressionFrame=frame%72;
                adult=face>=3 && face<6;
                signature=id<12 ? face==OriginalFace[id] : face==id-6;
                double time=frame%96*Math.PI/12;
                flow=(float)Math.Sin(time*(mood==3?2:1)+id*.38);
                breath=(float)Math.Cos(time*(mood==2?.5:1));
                gaze=(float)Math.Sin(time*.5)*1.45f;
                lift=mood==3?2.4f*(1-breath):mood==1?1.2f*(1-breath):0;
                tilt=(id==0?-6:id==1||id==5||id==10?-7:id==2?-8:id==6||id==9?6:(id%3-1)*3f)+(mood==2?3:mood==1?-2:0)+flow*(mood==3?2.7f:1.25f);
                blink=frame%27==17||frame%47==35;
                h=hair;
                Color tone=Mix(C(0x661944),h,22);
                hs=Mix(h,tone,34);hd=Mix(h,Night,67);hl=Mix(h,Cream,28);sheen=Mix(h,White,65);
                outline=Mix(hd,Ink,48);
                d=dress;ds=Mix(d,Night,47);dl=Mix(d,Cream,42);iris=C(id<12?Eyes[id]:Chibi.Irises[face-6]);
                skin=id==4||id==9?C(0xffd2b3):id==3||id==8?C(0xffe9e4):C(0xffe1d8);
                shadow=Mix(skin,C(0xad3d54),37);lip=Mix(C(0xab364e),skin,adult?12:24);
            }

            static Pen PenFor(Color c,float width)
            {
                return new Pen(c,width){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round};
            }
            void Line(Color c,float w,float x,float y,float ex,float ey)
            {
                using(var p=PenFor(c,w))g.DrawLine(p,x,y,ex,ey);
            }
            void Arc(Color c,float w,float x,float y,float x1,float y1,float x2,float y2,float ex,float ey)
            {
                using(var p=PenFor(c,w))g.DrawBezier(p,x,y,x1,y1,x2,y2,ex,ey);
            }
            void E(Color c,float x,float y,float rx,float ry,float line=0)
            {
                using(var b=new SolidBrush(c))g.FillEllipse(b,x-rx,y-ry,2*rx,2*ry);
                if(line>0)using(var p=PenFor(Ink,line))g.DrawEllipse(p,x-rx,y-ry,2*rx,2*ry);
            }
            static GraphicsPath Curve(float[] pts,bool polygon=false)
            {
                var a=new PointF[pts.Length/2];
                for(int i=0;i<a.Length;i++)a[i]=new PointF(pts[i*2],pts[2*i+1]);
                var path=new GraphicsPath();
                if(polygon)path.AddPolygon(a);else path.AddBeziers(a);
                path.CloseFigure();
                return path;
            }
            void Fill(GraphicsPath path,Color a,Color b,float line)
            {
                if(a==b){
                    using(var brush=new SolidBrush(a))g.FillPath(brush,path);
                }else{
                    var bounds=path.GetBounds();bounds.Inflate(1,1);
                    using(var brush=new LinearGradientBrush(bounds,a,b,90))g.FillPath(brush,path);
                }
                if(line>0)using(var p=PenFor(Ink,line))g.DrawPath(p,path);
            }
            void V(Color a,Color b,params float[] pts){using(var p=Curve(pts))Fill(p,a,b,Edge);}
            void B(Color a,params float[] pts){using(var p=Curve(pts))Fill(p,a,a,0);}
            void P(Color a,params float[] pts){using(var p=Curve(pts,true))Fill(p,a,a,Edge);}
            void F(Color a,params float[] pts){using(var p=Curve(pts,true))Fill(p,a,a,0);}
            void Pair(Action<int> action)
            {
                for(int s=-1;s<=1;s+=2){var state=g.Save();g.ScaleTransform(s,1);action(s);g.Restore(state);}
            }
            void Glint(float x,float y,float s,Color c)
            {
                F(c,x,y-s,x+s*.2f,y-s*.21f,x+s*.8f,y,x+s*.2f,y+s*.2f,x,y+s,x-s*.2f,y+s*.2f,x-s*.8f,y,x-s*.2f,y-s*.21f);
            }
            void Star(float x,float y,float r)
            {
                P(Gold,x,y-r,x+r*.28f,y-r*.33f,x+r*.97f,y-r*.25f,x+r*.49f,y+r*.17f,
                    x+r*.59f,y+r*.83f,x,y+r*.51f,x-r*.59f,y+r*.83f,x-r*.49f,y+r*.17f,x-r*.97f,y-r*.25f,x-r*.28f,y-r*.33f);
                Glint(x,y,r*.61f,PaleGold);
            }
            void Gem(float x,float y,float r,Color jewel)
            {
                P(Gold,x,y-r*1.35f,x+r,y,x,y+r*1.35f,x-r,y);
                F(jewel,x,y-r,x+r*.7f,y,x,y+r,x-r*.7f,y);
                F(Mix(jewel,White,49),x,y-r,x,y,x-r*.7f,y);
                E(White,x-r*.16f,y-r*.24f,r*.13f,r*.2f);
            }
            void Blossom(float x,float y,float size,Color c)
            {
                var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size/10,size/10);
                for(int i=0;i<5;i++){
                    V(c,Mix(c,Ink,28),0,1,-11,-4,-4,-13,0,-9,5,-13,9,-5,0,1);
                    Arc(White,1.1f,-3,-6,-2,-5,-1,-4,0,-2);g.RotateTransform(72);
                }
                E(Gold,0,0,3.5f,3.5f,1.3f);E(PaleGold,-1,-1,1.4f,1.4f);
                g.Restore(state);
            }
            void Ribbon(float x,float y,float scale,float angle,Color color)
            {
                var s=g.Save();g.TranslateTransform(x,y);g.RotateTransform(angle);g.ScaleTransform(scale,scale);
                Pair(sign=>{
                    P(Mix(color,Ink,20),3,0,20,1,24,26,16,22,9,29);
                    V(Mix(color,Cream,20),color,1,-5,28,-22,34,-19,32,5,31,21,16,11,1,6);
                    B(Mix(color,Ink,22),4,2,28,-5,32,9,25,9,19,9,12,5,4,2);
                    Arc(Mix(color,White,54),1.9f,11,-5,15,-8,22,-10,25,-10);
                });
                E(Gold,0,0,8,8,2);E(Mix(color,Ink,15),0,0,5,5);E(White,-1.5f,-2,2,2);
                g.Restore(s);
            }
        }
    }
}
