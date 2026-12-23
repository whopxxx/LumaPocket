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
        static readonly int[] Hair={0xaf96e6,0xf4c489,0xf58caa,0x303057,0x3c9a9d,0x994555,
            0x48324d,0x4654a0,0xe1daee,0xf18a48,0x683a82,0x7fb4d6};
        static readonly int[] Clothes={0x655594,0xe07c9c,0xda4658,0x437eba,0x298974,0x981b48,
            0xcc3651,0x453c81,0x246a8b,0x409f84,0x8c458f,0x28558d};
        static readonly int[] Eyes={0x37aabc,0xb76858,0xd34a82,0x569af0,0xdb963c,0x55a883,
            0xec6880,0xc99945,0x3291ac,0x52a47d,0x9c73ee,0x4253a0};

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
        static readonly Color Ink=C(0x342239),Night=C(0x211b35),Cream=C(0xfff5e6),White=C(0xfffeff);
        static readonly Color Gold=C(0xffc35e),PaleGold=C(0xffeba0),Ruby=C(0xcb365c),Pink=C(0xff94ad),Ice=C(0x9ffafa);
        sealed partial class Portrait
        {
            readonly Graphics g;
            readonly int id,mood,face;
            readonly float flow,breath,lift,tilt,gaze;
            readonly bool blink,adult;
            readonly Color h,hs,hd,hl,sheen,d,ds,dl,iris,skin,shadow,lip;
            const float Edge=2.15f;
            public Portrait(Graphics graphics,int id,int frame,int mood,int face,Color hair,Color dress)
            {
                g=graphics;this.id=id;this.mood=mood;this.face=face;
                adult=face>=3;
                double time=frame%96*Math.PI/12;
                flow=(float)Math.Sin(time*(mood==3?2:1)+id*.38);
                breath=(float)Math.Cos(time*(mood==2?.5:1));
                gaze=(float)Math.Sin(time*.5)*1.45f;
                lift=mood==3?2.4f*(1-breath):mood==1?1.2f*(1-breath):0;
                tilt=(id==1||id==5||id==10?-5:id==6||id==9?5:(id%3-1)*2.5f)+(mood==2?3:mood==1?-2:0)+flow*(mood==3?2.7f:1.25f);
                blink=frame%27==17||frame%47==35;
                h=hair;hs=Mix(h,Night,24);hd=Mix(h,Night,57);hl=Mix(h,Cream,26);sheen=Mix(h,White,61);
                d=dress;ds=Mix(d,Night,47);dl=Mix(d,Cream,42);iris=C(Eyes[id]);
                skin=id==4||id==9?C(0xffceaf):id==3||id==8?C(0xffe6df):C(0xffdec9);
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
            void Rear()
            {
                V(hs,hd,-69,90,-68,9,68,9,69,90,72,121,59,140,42,149,
                    30,141,16,131,0,134,-16,131,-30,141,-42,149,-59,140,-72,121,-69,90);
                if(id==3||id==4||id==5||id==6||id==7||id==8||id==10){
                    V(hs,hd,-70,84,-80,127,-62,156,-96,203,-71,222,-62,224,-42,224,-18,235,29,236,68,221,80,217,91,208,98,202,57,165,89,103,70,84);
                }
                Pair(side=>{
                    float w=(flow*3+move.Hair)*side;
                    if(id==0 || id==2&&side<0 || id==6&&side>0){
                        float bottom=id==6?226:201;
                        V(h,hd,45,71,77,23,113,61,103,111,97,144,119+w,155,108+w,bottom-24,
                            104+w,bottom-42,99,bottom-38,95,bottom-40,103,bottom-16,89+w,bottom-8,80+w,bottom,
                            85+w,bottom-27,56,173,68,118,76,89,59,76,45,71);
                        B(h,62,64,93,35,108,81,97,116,94,131,103,157,103+w,166,87,147,81,139,85,118,91,75,72,76,62,64);
                        Arc(hl,3,75,62,94,58,104,96,93,125);
                        Arc(hs,1.4f,86,115,78,148,101,158,87+w,bottom-16);
                        Arc(hd,1.6f,100,103,107,123,116+w,131,112+w,146);
                    }else if(id==1||id==9){
                        E(hs,62,60,31,32,Edge);E(h,63,60,23,22);
                        Arc(hl,6,59,42,79,43,83,59,81,66);
                        Arc(hd,1.6f,56,41,59,63,68,73,83,73);
                    }else if(id==5||id==8||id==10){
                        for(int k=0;k<3;k++){
                            float y=118+31*k,x=66+k*6+w*k/3;
                            V(h,hs,x-9,y-27,x+26,y-26,x+33,y+17,x+6,y+27,x+17,y+5,x-25,y+4,x-9,y-27);
                            Arc(hl,3,x+5,y-17,x+24,y-8,x+11,y+8,x+6,y+8);
                            Arc(hd,1.7f,x+2,y+4,x+20,y+8,x+23,y-9,x+13,y-18);
                        }
                    }else if(id==11||id==2){
                        V(h,hs,53,74,73,83,64,137,85+w,147,74,156,70,153,66,153,73,168,66,167,47,173,39,146,52,132,53,74);
                    }
                });
            }
            void Braid(int sign,float x,float top)
            {
                for(int i=0;i<6;i++){
                    float y=top+i*13,xx=x+(i%2==0?3:-2)+flow*i*.6f;
                    var state=g.Save();g.TranslateTransform(xx,y);g.RotateTransform(i%2==0?-26:26);
                    V(hl,hs,0,-13,-15,-8,-13,9,0,13,12,4,10,-5,0,-13);
                    Arc(hd,1.2f,-3,-8,4,-1,3,4,0,9);
                    Arc(sheen,1.8f,-3,-5,-2,-4,-1,-2,0,0);
                    g.Restore(state);
                }
                Ribbon(x+flow*3,top+76,.42f,sign*10,d);
            }
            void Locks()
            {
                Pair(s=>{
                    float w=s*(flow*3+move.Hair*.58f);
                    if(id==3 || id==8){
                        V(h,hs,47,68,79,86,62,184,79+w,218,63,219,53,215,47+w,211,54,181,53,112,47,68);
                        Arc(hl,2.5f,60,93,61,139,54,184,63+w,204);
                        Arc(hd,1.4f,63,110,65,157,61,176,69+w,196);
                    }else if(id==1||id==5||id==7||id==10){
                        V(h,hs,51,62,83,81,71,107,59,132,52,152,88+w,161,73+w,184,
                            64+w,198,47,190,50,180,55,191,76+w,177,62+w,165,
                            36,145,50,125,53,113,61,91,52,75,51,62);
                        Arc(hl,2.8f,62,83,71,113,45,126,54,142);
                        Arc(hd,1.4f,69,140,106+w,168,71+w,196,61+w,197);
                    }else if(id==11){
                        V(h,hs,42,60,82,75,72,128,60,139,72,136,80,145,79,148,64,161,48,151,47,140,58,115,51,83,42,60);
                        Arc(hl,3,59,87,65,107,54,126,57,139);
                    }else{
                        V(h,hs,47,66,74,78,65,133,46+w,154,54+w,135,38,101,47,66);
                        Arc(hl,2.4f,53,84,58,105,50,133,49+w,141);
                        Arc(hd,1.3f,44,88,40,117,56,145,40+w,165);
                    }
                    if(id==9 || id==4&&s>0)Braid(s,67,136);
                });
            }
            void Fringe()
            {
                bool swept=id==5||id==8||id==4||id==10;
                V(hl,h,-70,106,-86,54,-40,19,3,22,43,19,85,55,69,107,56,99,55,87,50,73,
                    34,swept?44:84,-32,swept?42:80,-48,73,-54,91,-60,101,-70,106);
                if(!swept)
                    B(hs,-56,67,-27,53,21,44,57,65,54,76,53,87,47,94,22,89,19,87,13,94,-16,100,-47,89,-53,83);
                if(id==3||id==7||id==9){
                    V(h,hs,-57,60,-58,71,-53,88,-53,94,-44,98,-31,99,-26,97,
                        -27,91,-26,87,-24,79,-23,85,-24,93,-22,98,
                        -6,100,10,99,18,97,18,88,20,83,23,72,
                        23,86,22,91,25,96,38,98,48,96,53,93,53,76,55,66,52,60);
                    B(h,-58,55,-31,37,41,38,55,56,55,62,51,70,49,76,28,81,-25,76,-53,81);
                    for(int i=-2;i<=2;i++){
                        float u=i*19;
                        Arc(hd,1.1f,u*.75f,57,u*.86f,63,u-2,80,u,94);
                        Arc(hl,2.1f,u*.75f+4,60,u*.86f+4,66,u+2,80,u+3,89);
                    }
                    if(id==7){
                        V(h,hs,-12,58,-11,86,2,95,18,106,9,91,15,74,10,59);
                        B(h,-14,49,-8,47,4,45,15,55,10,65,-1,72,-6,68);
                    }
                }else if(swept){
                    // Asymmetric swept section reveals the brow on the mature portraits.
                    int flip=id==4||id==10?-1:1;
                    var save=g.Save();g.ScaleTransform(flip,1);
                    V(h,hs,-56,59,-64,77,-58,93,-54,105,-54,87,-34,76,-18,61,
                        -5,80,14,100,48,97,41,94,29,86,27,78,
                        41,94,57,94,62,114,81,78,50,47,21,43);
                    B(h,-57,52,-47,35,3,30,34,46,47,51,49,60,52,68,23,58,9,73,-18,54,-32,69,-49,62,-57,66);
                    B(hd,-16,54,-4,37,17,40,35,54,10,45,-3,51,-16,54);
                    Arc(hd,1.8f,-13,57,14,49,33,73,54,86);
                    Arc(hl,3,-4,61,15,61,19,73,36,83);
                    Arc(hl,2,-39,54,-56,74,-45,72,-55,92);
                    Arc(hd,1.5f,-13,60,-30,84,-45,86,-43,103);
                    Arc(hd,1.15f,-16,64,3,95,25,94,29,104);
                    g.Restore(save);
                }else{
                    V(h,hs,-56,60,-61,75,-60,95,-46,101,-50,92,-33,84,-33,71,
                        -32,83,-23,98,-7,102,-14,92,-14,83,-10,78,
                        -5,94,9,98,24,100,18,92,11,78,14,70,24,91,40,96,52,98,48,86,57,62,42,52);
                    B(h,-56,56,-29,37,16,34,46,51,57,56,47,71,40,78,18,56,6,68,-5,69,-22,60,-40,74,-52,72);
                    Arc(hl,2.6f,-26,64,-26,81,-19,87,-15,93);
                    Arc(hd,1.35f,-6,52,-10,69,0,85,15,94);
                    Arc(hd,1.25f,24,58,24,78,42,84,46,94);
                    Arc(hd,1.4f,-41,71,-40,91,-51,90,-43,108);
                    if(id==0 || id==2||id==11){
                        Arc(Ink,5,-4,26,-15,10,-3,8,15+flow*4,13);
                        Arc(h,2.8f,-4,26,-15,10,-3,8,15+flow*4,13);
                    }
                }
                // Angular broken reflections on the crown, plus fine flyaway strands.
                B(Color.FromArgb(95,sheen),-52,51,-35,27,-4,23,15,29,-13,32,-22,38,-52,51);
                F(sheen,-53,68,-48,54,-46,59,-35,52,-39,63,-46,64,-47,61);
                F(sheen,-34,61,-32,53,-25,51,-28,59);
                F(hl,-17,56,-15,49,-5,48,-7,55);
                F(hl,29,60,39,57,49,63,51,70,44,66,38,67);
                E(sheen,53,74,2,3);E(White,-36,49,2,1.3f);
                Arc(hd,1.2f,-59,47,-32,17,-12,24,0,23);
                Arc(hd,1.25f,49,39,70,53,83,72,73,96);
            }
            void Jewellery()
            {
                switch(id){
                    case 0:
                        Pair(s=>{
                            V(h,hs,26,32,37,18,58,13,72,13,82,34,78,52,69,66,58,49,40,38,26,32);
                            B(Pink,38,31,48,22,59,21,67,20,72,26,72,39,69,54,62,46,54,37,38,31);
                            F(Cream,56,43,66,25,64,43,71,39,69,54);
                            Ribbon(70,62,.56f,s*30,d);
                        });
                        Star(-50,80,12);Star(-32,77,7);Line(White,3.2f,38,80,50,74);break;
                    case 1:
                        Pair(s=>{Ribbon(69,69,.63f,s*21,d);Blossom(70,66,7,Cream);});
                        for(int k=0;k<9;k++){
                            float x=(k-4)*13;
                            E(Cream,x,32+x*x*.008f,8,8,1.2f);
                        }
                        Blossom(-40,53,12,Pink);Blossom(-55,59,8,White);break;
                    case 2:
                        Ribbon(-68,55,1,-24,d);
                        Line(White,4,45,67,59,62);Line(Gold,4,46,74,61,69);
                        E(Ruby,51,82,5,5,1.4f);E(Ruby,62,81,5,5,1.4f);E(Pink,49,80,1.4f,1.4f);break;
                    case 3:
                        Line(Gold,3,47,68,83,35);Line(Gold,3,45,64,72,28);
                        Gem(80,37,6,iris);Gem(70,30,5,Ice);
                        for(int i=0;i<3;i++){
                            float x=59+i*7,y=107+i*9;
                            Line(Gold,1.7f,x,66,x+flow*2,y);Gem(x+flow*2,y,4,Ice);
                        }
                        Blossom(59,60,14,dl);Blossom(70,71,10,White);Blossom(48,70,8,White);
                        Gem(-61,147,6,iris);break;
                    case 4:
                        for(int i=0;i<3;i++){
                            float y=64+i*12;
                            V(Ice,d,-55,y,-72,y-1,-86,y-18,-91,y-37,-81,y-27,-61,y-26,-55,y);
                        }
                        Gem(-59,67,10,Gold);Line(Gold,2,-62,72,-80,96);Gem(-80,96,5,d);
                        break;
                    case 5:
                        V(ds,d,-85,63,-79,29,-24,7,3,26,-13,38,-40,53,-85,63);
                        P(Night,-80,65,-69,42,-28,30,-11,37);
                        Blossom(-63,62,18,Ruby);Blossom(-76,74,9,dl);
                        for(int i=0;i<8;i++)E(Cream,-50+i*7,61+i*2-i*i*.38f,2.65f,2.65f,1);
                        Gem(61,145,7,Gold);break;
                    case 6:
                        Ribbon(62,52,.92f,38,d);Blossom(64,55,13,Pink);Blossom(42,61,8,Cream);
                        Line(Gold,3,66,46,87,20);Gem(87,20,5,Gold);
                        Line(Gold,2,76,65,85+flow,91);Gem(85+flow,91,6,d);
                        Line(Ruby,2,-46,137,-41,142);break;
                    case 7:
                        V(ds,Night,-91,74,-99,50,-28,25,34,34,95,37,109,56,90,63,69,71,-59,79,-91,74);
                        V(d,ds,-63,59,-44,21,-15,9,28,12,45,12,49,18,60,8,53,23,37,27,21,24,35,31,42,34,62,48,17,42,-33,52,-63,59);
                        V(dl,d,-63,59,-60,56,-57,49,-53,44,-23,34,14,30,49,38,54,42,58,46,62,48,18,45,-33,53,-63,59);
                        Arc(hl,2.6f,-56,47,-35,18,-11,11,23,13);
                        Star(41,46,13);Glint(-19,32,6,Gold);Glint(-8,25,4,Cream);
                        Line(Gold,1.7f,81,65,81+flow*2,100);Star(81+flow*2,101,7);break;
                    case 8:
                        Pair(s=>{
                            Arc(Gold,3,0,71,20,55,50,65,62,44);
                            for(int i=0;i<5;i++){
                                float x=17+i*10,y=65-i*i*1.1f;
                                P(Gold,x,y,x+3,y-14,x+6,y-7,x+11,y-10,x+6,y+1);
                            }
                            Gem(60,144,7,iris);
                        });
                        P(Gold,-23,60,-15,39,-4,48,0,24,9,46,21,35,19,58,0,72);
                        Gem(0,55,11,iris);Gem(0,77,4,Gold);break;
                    case 9:
                        Blossom(-55,65,16,Gold);Blossom(-70,71,9,Cream);
                        Blossom(63,61,13,Gold);Blossom(50,71,8,White);
                        Arc(d,6,-56,52,-18,19,22,24,59,50);
                        for(int j=0;j<6;j++){float x=-37+j*15;E(Cream,x,34+x*x*.007f,3,3,1);}
                        break;
                    case 10:
                        V(ds,Night,63,74,72,33,84,22,94,12,103,49,96,60,63,74);
                        V(d,ds,65,74,82,46,100,43,109,46,103,74,84,85,65,74);
                        Arc(Gold,2,60,80,85,59,83,46,93,25);
                        Gem(65,71,11,iris);Gem(80,70,6,Gold);
                        for(int i=0;i<3;i++)Arc(Gold,1.7f,69,83,94+i*4,95,76,127+i*4,59,143);
                        E(White,-61,143,5,5,2);Gem(-61,156,6,d);break;
                    case 11:
                        V(Cream,C(0xdee5ff),-63,56,-101,24,-50,15,-16,11,30,6,89,22,75,50,34,65,-19,43,-63,56);
                        V(d,ds,-68,48,-24,28,28,30,75,45,74,50,68,53,66,58,26,47,-19,44,-65,63);
                        V(ds,Night,-64,60,-45,76,26,77,61,56,27,43,-24,41,-64,60);
                        Arc(Gold,3,-49,62,-20,72,24,70,50,58);
                        Star(0,40,15);Line(Gold,2,16,41,32,41);Line(Gold,2,-16,41,-32,41);
                        Gem(61,147,6,Gold);break;
                }
            }
        }
    }
}
