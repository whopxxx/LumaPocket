using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    // All elements share a 200-unit stage, with the character's centre at x = 0.
    internal static partial class Chibi
    {
        public static readonly string[] Names={"蜜桃学妹","榛果画家","樱庭巫女","杏仁团子","月光魔女","薄荷猫咪","奶油兔兔","极光音律","潮汐泡芙","白露小龙"};
        public static readonly string[] Faces={"圆颊星瞳","圆框雀斑","桃花丹凤","团子豆眼","冷月紫瞳","猫咪金瞳","水润垂眸","凌厉剑眉","海盐泡泡眼","翡翠龙瞳"};
        internal static readonly int[] Irises={0xd95193,0x99643c,0xc83e58,0x442147,0x9651dc,0xffa612,0x5397f1,0x2ddac9,0x2674ea,0x0eb996};
        public static readonly string[] HairNames={"高双马尾","苹果短发","姬式长直","双丸子","云朵卷发","侧编发","低双辫","高马尾","海浪卷","流云长发"};
        public static readonly string[] DressNames={"水手裙","背带裤","和风浴衣","盘扣唐装","星月斗篷","猫爪卫衣","花边围裙","未来飞行服","泡泡雨衣","玉兰云衫"};
        public static readonly string[] HatNames={"无","缎带蝴蝶结","贝雷帽","樱花发簪","绒球铃铛","魔女帽","猫耳","兔耳","机械耳机","星星发卡","花冠","水母伞帽","碧玉龙角"};
        public static readonly int[] HairColors={0xe88a9b,0x9d5b43,0x45406a,0x49353c,0x995dd1,0x68cdb8,0xf3be72,0x638fee,0xebedf9,0xdf673f,0x5448a0,0xffe6c5};
        public static readonly int[] DressColors={0xe3587b,0xf7983c,0xd53d55,0xd83545,0x54449c,0x31b899,0xf388ad,0x2f89db,0x5c64a4,0x875dc9,0x353950,0x87c356};
        public static int[] Preset(int id)
        {
            id=Index(id,Names.Length);
            if(id==8)return new[]{8,8,11,7,8};
            if(id==9)return new[]{9,9,12,8,5};
            return new[]{id,id,id+1,id,id};
        }
        static int Index(int n,int length){return n>=0 && n<length?n:0;}
        public static void Draw(Graphics g,int size,int frame,int mood,int hair,int dress,int hat,int hairColor,int dressColor,int face=-1,BuddyPose pose=default(BuddyPose))
        {
            if(size<1)return;
            var state=g.Save();
            try{
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.TranslateTransform(size*.5f,0);
                g.ScaleTransform(size/200f,size/200f);
                var p=new Painter(g,frame,mood,Index(hair,HairNames.Length),Index(dress,DressNames.Length),
                    Index(hat,HatNames.Length),HairColors[Index(hairColor,HairColors.Length)],DressColors[Index(dressColor,DressColors.Length)],Index(face<0?hair:face,Faces.Length),pose);
                p.Paint();
            }finally{g.Restore(state);}
        }

        static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
        static Color Mix(Color a,Color b,float f)
        {
            return Color.FromArgb((int)(a.R+(b.R-a.R)*f),(int)(a.G+(b.G-a.G)*f),(int)(a.B+(b.B-a.B)*f));
        }
        static readonly Color Ink=C(0x462538),Black=C(0x211c35),Cream=C(0xfff7e9),White=C(0xfffdfa);
        static readonly Color Skin=C(0xffe3d5),Peach=C(0xfab798),Blush=C(0xff9d9d),Rose=C(0xeb5774);
        static readonly Color Gold=C(0xffc74c),Ice=C(0x83f5ed);

        sealed partial class Painter
        {
            readonly Graphics g;
            readonly int dress,hat,mood;
            readonly Anime.Portrait head;
            readonly float sway,breathe,tilt;
            readonly Gesture move;

            readonly Color h,hs,hh,d,ds,dh;
            const float Outline=1.62f;

            public Painter(Graphics canvas,int frame,int mood,int hair,int dress,int hat,int hc,int dc,int face,BuddyPose pose)
            {
                g=canvas;this.dress=dress;this.hat=hat;this.mood=mood;
                float phase=(float)((frame%48)*Math.PI/8);
                sway=(float)Math.Sin(phase*(mood==3?2:mood==2?.5:1));
                breathe=(float)Math.Cos(phase*(mood==3?2:1));
                move=new Gesture(pose,mood,breathe);
                tilt=(mood==1?2.4f:1.5f)*sway+move.Nod*.83f;
                head=new Anime.Portrait(g,hair+12,frame,mood,face+6,C(hc),C(dc),hat);
                h=C(hc);hs=Mix(h,Black,.31f);hh=Mix(h,Cream,.26f);
                d=C(dc);ds=Mix(d,Black,.33f);dh=Mix(d,Cream,.50f);
            }

            // Filled ellipses, polygons and cubic outlines. Thin details use colour alone.
            static Pen PenOf(Color c,float line)
            {
                return new Pen(c,line){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round};
            }
            void E(Color c,float x,float y,float rx,float ry,float line=0)
            {
                using(var b=new SolidBrush(c))g.FillEllipse(b,x-rx,y-ry,2*rx,2*ry);
                if(line>0)using(var p=PenOf(Ink,line))g.DrawEllipse(p,x-rx,y-ry,2*rx,2*ry);
            }
            void Stroke(Color c,float w,float x,float y,float a,float b,float u,float v,float tx,float ty)
            {
                using(var p=PenOf(c,w))g.DrawBezier(p,x,y,a,b,u,v,tx,ty);
            }
            void Line(Color c,float w,float x,float y,float tx,float ty)
            {
                using(var p=PenOf(c,w))g.DrawLine(p,x,y,tx,ty);
            }
            void Path(Color c,float line,bool polygon,float[] pts)
            {
                PointF[] points=new PointF[pts.Length/2];
                for(int i=0;i<points.Length;i++)points[i]=new PointF(pts[i*2],pts[i*2+1]);
                using(var path=new GraphicsPath()){
                    if(polygon)path.AddPolygon(points);else path.AddBeziers(points);
                    path.CloseFigure();
                    using(var b=new SolidBrush(c))g.FillPath(b,path);
                    if(line>0)using(var p=PenOf(Ink,line))g.DrawPath(p,path);
                }
            }
            void Shape(Color c,params float[] pts){Path(c,Outline,false,pts);}
            void Tint(Color c,params float[] pts){Path(c,0,false,pts);}
            void Poly(Color c,params float[] pts){Path(c,Outline,true,pts);}
            void Fill(Color c,params float[] pts){Path(c,0,true,pts);}
            void Spark(float x,float y,float r,Color c)
            {
                Fill(c,x,y-r,x+r*.29f,y-r*.27f,x+r*.78f,y,x+r*.29f,y+r*.27f,x,y+r,
                    x-r*.29f,y+r*.27f,x-r*.78f,y,x-r*.29f,y-r*.27f);
            }
            void Star(float x,float y,float r,Color c)
            {
                Poly(c,x,y-r,x+.29f*r,y-.33f*r,x+.98f*r,y-.25f*r,x+.48f*r,y+.19f*r,
                    x+.6f*r,y+.86f*r,x,y+.53f*r,x-.6f*r,y+.86f*r,x-.48f*r,y+.19f*r,
                    x-.98f*r,y-.25f*r,x-.29f*r,y-.33f*r);
            }
            void Both(Action<int> draw)
            {
                for(int s=-1;s<=1;s+=2){
                    var state=g.Save();
                    g.ScaleTransform(s,1);draw(s);g.Restore(state);
                }
            }
            void Bow(float x,float y,float scale,float angle,Color c)
            {
                var state=g.Save();g.TranslateTransform(x,y);g.RotateTransform(angle);g.ScaleTransform(scale,scale);
                Both(i=>{
                    Shape(c,1,-3, 17,-14,20,-10,18,3, 17,13,9,9,1,3);
                    Tint(Mix(c,Black,.23f),2,1, 16,0,18,7,13,7, 8,6,4,4,2,1);
                    Stroke(Mix(c,Cream,.55f),2.4f,6,-3,9,-5,12,-6,13,-6);
                });
                E(Gold,0,0,5,5,2.2f);E(Cream,-1,-1,1.6f,1.6f);
                g.Restore(state);
            }
            void Flower(float x,float y,float r,Color c)
            {
                var state=g.Save();g.TranslateTransform(x,y);
                for(int i=0;i<5;i++){E(Ink,0,-r*.57f,r*.47f+1,r*.51f+1);g.RotateTransform(72);}
                for(int i=0;i<5;i++){E(c,0,-r*.57f,r*.43f,r*.49f);g.RotateTransform(72);}
                E(Gold,0,0,r*.36f,r*.36f);E(White,-r*.1f,-r*.12f,r*.12f,r*.12f);
                g.Restore(state);
            }

            void Skirt(Color color)
            {
                var hem=g.Save();
                g.TranslateTransform(0,143);g.RotateTransform(move.Skirt);g.TranslateTransform(0,-143);
                Shape(color,-18,141,-24,145,-30,159,-33,165,-17,175,18,175,33,165,30,159,24,145,18,141);
                Both(i=>{
                    Fill(Mix(color,Black,.28f),10,146,22,168,15,169);
                    Fill(Mix(color,Black,.25f),4,147,9,170,4,171);
                });
                Stroke(Cream,2.2f,-29,162,-10,171,12,170,29,162);
                g.Restore(hem);
            }
            void Outfit()
            {
                if(dress==8||dress==9){FestivalCoat();return;}
                Color shirt=dress==0||dress==1||dress==6?Cream:d;
                Shape(shirt,-21,151,-20,123,-20,121,-7,119,-4,124,4,124,7,119,
                    20,121,20,123,21,151,10,155,-10,155,-21,151);
                if(dress==0){
                    Skirt(d);
                    Poly(d,-21,126,0,142,21,126,14,120,0,126,-14,120);
                    Stroke(Cream,1.6f,-15,124,-4,133,4,133,15,124);
                    Bow(0,139,.85f,0,Rose);
                }else if(dress==1){
                    Both(i=>{
                        E(ds,12,158,15,13,Outline);E(d,12,157,14,10);
                        Line(ds,8,14,127,10,150);Line(d,5,14,127,10,150);
                    });
                    Shape(d,-15,136,-16,142,-22,153,-18,160,-5,166,6,166,18,160,22,153,16,142,15,136);
                    E(Gold,-12,141,2.7f,2.7f,1.5f);E(Gold,12,141,2.7f,2.7f,1.5f);
                    Tint(ds,-9,149,-7,162,7,162,9,149);Line(Cream,2,-9,149,9,149);
                    E(Rose,3,153,2,2);E(Ice,-3,155,1.6f,1.6f);
                }else if(dress==2){
                    Skirt(d);
                    Line(Cream,6,-15,127,5,143);Line(dh,6,14,127,-5,144);
                    Poly(Gold,-22,141,22,141,23,151,-23,151);
                    Line(ds,2,-21,146,21,146);Flower(11,148,7,Cream);
                    Flower(-15,159,4,dh);Flower(21,160,3.6f,dh);
                }else if(dress==3){
                    Skirt(ds);
                    Shape(d,-20,127,-23,139,-25,148,-26,161,-10,167,9,167,26,161,25,148,23,139,20,127);
                    Stroke(Gold,2.1f,-10,123,-8,127,0,129,9,126);
                    Stroke(Gold,2.6f,7,127,0,137,-4,140,-4,163);
                    for(int i=0;i<3;i++){
                        Line(Gold,2,-8,141+i*8,3,141+i*8);
                        E(Gold,3,141+i*8,2,2);
                    }
                    Flower(12,155,5,Cream);
                }else if(dress==4){
                    Skirt(ds);
                    Shape(d,-20,124,-28,127,-33,148,-38,156,-25,167,-6,153,0,144,6,153,25,167,38,156,33,148,28,127,20,124);
                    Stroke(Gold,2.3f,-35,154,-23,160,-5,146,0,139);
                    Stroke(Gold,2.3f,35,154,23,160,5,146,0,139);
                    Star(0,137,8,Gold);Spark(22,144,4,Cream);Spark(-21,142,3,Cream);
                }else if(dress==5){
                    Shape(d,-18,122,-27,133,-25,144,-27,159,-21,171,21,171,27,159,25,144,27,133,18,122);
                    Stroke(Mix(d,ds,.64f),5,-15,124,-6,131,6,131,15,124);
                    Stroke(ds,4,-21,159,-4,164,5,164,21,159);
                    Line(Cream,2.6f,-7,130,-7,142);Line(Cream,2.6f,7,130,7,142);
                    E(Cream,0,152,5,4);E(Cream,-7,148,2,2);E(Cream,0,145,2,2);E(Cream,7,148,2,2);
                    E(Gold,0,133,5,5,1.8f);Line(Ink,1.7f,0,136,0,137);
                }else if(dress==6){
                    Skirt(d);
                    Shape(Cream,-10,137,-10,148,-20,154,-21,161,-17,168,-9,165,-7,164,-2,170,3,170,7,164,9,165,17,168,21,161,20,154,10,148,10,137);
                    Both(i=>{Line(d,4,12,128,8,141);});
                    Bow(0,141,.61f,0,d);Flower(0,157,5,dh);
                }else{
                    Skirt(Black);
                    Poly(d,-22,128,22,128,23,159,10,163,0,157,-10,163,-23,159);
                    Poly(Black,-12,126,12,126,5,141,4,160,-4,160,-5,141);
                    Line(Ice,3,0,135,0,157);Line(Ice,2,-18,150,-9,153);Line(Ice,2,18,150,9,153);
                    E(Gold,-14,142,3,3,1.6f);
                }
            }
            void Hat()
            {
                switch(hat){
                    case 11:JellyHat();break;
                    case 12:Antlers();break;
                    case 1:
                        Bow(-41,49,1.15f,-32,d);
                        Line(d,4,39,68,47,61);Line(Cream,3,43,72,50,66);break;
                    case 2:
                        Shape(d,-54,63,-81,37,-38,13,-6,14,21,10,46,24,47,45,4,30,-33,48,-54,63);
                        Tint(dh,-55,39,-46,19,-16,15,1,18,-27,21,-35,24,-55,39);
                        Stroke(Ink,8,-53,64,-34,44,8,30,46,45);
                        Stroke(ds,4,-53,64,-34,44,8,30,46,45);
                        Line(Ink,9,-21,16,-25,10);Line(d,5,-21,16,-25,10);
                        Star(-36,41,10,Gold);break;
                    case 3:
                        Line(Ink,5,30,69,56,32);Line(Gold,2.4f,30,69,56,32);
                        Line(Gold,2,59,63,60,88);Line(Gold,2,51,64,52,82);
                        E(Rose,60,89,3,5,1.6f);E(Gold,52,83,3,4,1.6f);
                        Flower(48,52,13,Blush);Flower(34,56,8,Cream);Flower(53,65,7,Rose);break;
                    case 4:
                        Both(i=>{
                            Bow(59,61,.7f,i*12,d);
                            E(White,65,54,9,9,2);E(Gold,64,69,6,6,2);
                            Line(Ink,1.8f,64,72,64,75);
                        });
                        Flower(-19,63,6,Gold);break;
                    case 5:
                        Shape(ds,-76,67,-77,55,-44,40,4,38,52,35,81,44,79,52,75,67,12,68,-21,71,-49,74,-70,76,-76,67);
                        Shape(d,-52,58,-40,37,-25,9,1,13,17,14,26,23,39,19,31,30,23,31,16,29,29,35,39,42,46,49,12,46,-17,54,-52,58);
                        Tint(dh,-33,39,-23,21,-6,12,9,19,-9,17,-20,36,-33,39);
                        Shape(Rose,-52,58,-50,55,-48,51,-44,47,-17,39,10,35,35,39,40,43,43,46,46,49,12,47,-24,54,-52,58);
                        Star(35,46,12,Gold);Spark(-15,32,5,Cream);break;
                    case 6:
                        Both(i=>{
                            Shape(hs,20,40,29,27,44,19,56,16,63,31,64,49,57,64,49,53,34,44,20,40);
                            Tint(Blush,31,39,35,33,45,26,52,24,56,33,57,43,55,54,49,48,38,42,31,39);
                            Stroke(hh,3,29,36,34,31,42,26,46,25);
                        });
                        Line(Cream,4,-49,69,-37,65);Line(d,4,-47,76,-36,70);break;
                    case 7:
                        Shape(Cream,-34,45,-60,40,-63,17,-51,14,-37,10,-28,22,-21,41);
                        Tint(Blush,-36,39,-48,33,-55,20,-49,19,-43,17,-34,24,-28,38);
                        Shape(Cream,13,38,26,9,42,7,57,21,71,34,75,60,62,63,47,67,49,38,38,34,35,39,34,41,32,43);
                        Tint(Blush,19,37,27,21,36,16,44,19,36,21,33,30,28,39);
                        Stroke(Blush,4,54,32,60,39,63,48,62,54);
                        Bow(35,41,.87f,17,d);break;
                    case 8:
                        Stroke(Ink,10,-58,86,-60,4,60,4,58,86);
                        Stroke(d,5,-58,85,-57,7,57,7,58,85);
                        Both(i=>{
                            Poly(Black,51,74,69,52,66,82);
                            Line(Ice,3,60,72,65,62);
                            E(Black,59,91,14,22,Outline);E(d,62,91,11,17,1.7f);
                            E(ds,63,91,8,12);Line(Ice,3,60,89,60,95);Line(Ice,3,65,84+sway*3,65,99-sway*3);
                        });
                        Stroke(Ink,3.5f,59,101,57,116,45,121,28,118);
                        E(Black,27,118,7,4,1);Line(Ice,2.1f,25,117,29,117);break;
                    case 9:
                        Star(-44,62,10,Gold);Star(-30,69,7,dh);Spark(-45,60,3,Cream);break;
                    case 10:
                        for(int i=-3;i<=3;i++)Flower(i*15,37+i*i*2,9,i%2==0?Cream:dh);
                        break;
                }
            }
            void Effects()
            {
                if(mood==1){
                    float y=40+sway*4;
                    Shape(Rose,71,y,61,y-6,55,y-13,62,y-17,66,y-20,71,y-18,72,y-14,
                        76,y-21,85,y-17,82,y-11,80,y-6,75,y-2,71,y);
                    E(Cream,64,y-14,2,1.7f);Spark(-78,88,8,Gold);
                }else if(mood==2){
                    float y=13+3*sway;
                    for(int i=0;i<2;i++){
                        Color c=i==0?Ink:White;
                        float n=i==0?7:3;
                        Line(c,n,67,y,80,y);Line(c,n,80,y,67,y+14);Line(c,n,67,y+14,80,y+14);
                        Line(c,n,57,y+20,63,y+20);Line(c,n,63,y+20,57,y+27);Line(c,n,57,y+27,63,y+27);
                    }
                }else if(mood==3){
                    Star(-76,37+3*sway,8,Gold);
                    Star(76,144-3*sway,9,Gold);Spark(81,44,9,White);Spark(-74,126,8,Ice);
                }
            }
        }
    }
}
