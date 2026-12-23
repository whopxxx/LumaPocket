using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    internal static partial class Anime
    {
        sealed partial class Portrait
        {
            // The two wardrobes share a 256-unit face rig. All anchors move with the
            // cheek plane, including blush, eye highlights, glasses and beauty marks.
            static readonly float[] Span={30,31,29,31,32,29, 30,31,30,32,30,29,31,30,29,31};
            static readonly float[] Aperture={1,.73f,.96f,.76f,.78f,.7f, 1.03f,.87f,.71f,.82f,.6f,.9f,1.03f,.76f,1.06f,.77f};
            static readonly float[] Angle={-2,7,2,-3,-6,-11, 3,5,-12,0,-1,-9,9,-9,4,-7};
            static readonly float[] Width={70,71,68,67,67,69, 70,71,66,73,67,70,71,67,72,69};
            static readonly float[] Jaw={37,43,36,30,29,40, 38,39,26,48,33,39,42,31,44,34};
            static readonly float[] Opening={.87f,.71f,1,.91f,.97f,.85f,.75f,.62f,.68f,1,1,1};
            // Signature poses can pose for a portrait, then naturally break eye contact.
            bool Posing { get{return signature && mood==0 && action==0 && expressionFrame<24;} }
            bool Grinning { get{return Posing&&(id==2||id==9)||mood==1&&(id==2||id==9||id==15);} }
            float Chin { get{return 145;} }
            void Face()
            {
                float w=Width[face],chin=Chin,r=Jaw[face];
                float turn=(id%2==0?-2.4f:2.4f)+gaze*.6f+move.Turn*.86f;
                float y=face==9?110:face==3||face==8?105:106;
                float cheek=face==9||signature&&id==6?141:face==8||face==4?126:133;
                Color milk=Mix(skin,White,46);
                Pair(side=>{
                    E(skin,w-3,108,10.6f,11.6f,1.35f);
                    Arc(shadow,2,w-1,105,w+5,98,w+7,113,w-1,112);
                });
                V(Mix(skin,shadow,22),milk,-w,93,-w,18,w,18,w,93,
                    w+2,cheek,r+turn,chin,turn,chin,turn-r,chin,-w-2,cheek,-w,93);
                var save=g.Save();g.TranslateTransform(turn,y);
                Pair(side=>{
                    float boost=mood==1?1.25f:1;
                    float x=43-turn*side*.6f;
                    // Warm, soft edged cheeks with a reflected dot of light.
                    for(int n=0;n<7;n++)E(Color.FromArgb((int)(boost*(n<3?18:22)),C(0xff657b)),x,13,21-n*2,12-n*1.22f);
                    if(face==7)for(int k=0;k<4;k++)E(C(0xbd7158),32+k*5,15+k%2*3,1.3f,1.2f);
                    else {
                        for(int k=-1;k<=1;k++)Line(Color.FromArgb(145,C(0xf27678)),1.35f,x+k*5-1.6f,15,x+k*5+.5f,10);
                        E(Color.FromArgb(207,White),x+5,10,2.3f,1.45f);
                    }
                    var eye=g.Save();
                    g.TranslateTransform(Span[face]-turn*side*.2f,0);
                    DrawEye(side,turn);
                    g.Restore(eye);
                });
                if(face==7)Pair(side=>{
                    using(var p=PenFor(Mix(Ink,hd,55),2.4f))g.DrawEllipse(p,10,-17,42,36);
                    Line(hd,2,51,-4,67,-9);Arc(hd,2,0,-2,3,-2,8,0,10,1);
                    Arc(White,2.2f,15,-6,15,-8,19,-12,21,-12);
                    E(Gold,52,-4,2.7f,2.7f);
                });
                if(id==5||id==10||face==8)E(Ink,31,14,1.45f,1.45f);
                if(face==10)Glint(-38,14,4.5f,iris);
                if(face==13){Line(Ice,2.6f,39,15,47,9);Line(d,2.4f,45,16,51,12);}
                g.TranslateTransform(gaze*.55f,124-y);
                Lips();
                g.Restore(save);
            }
            void Lips()
            {
                Color rim=Mix(Ink,lip,54);
                bool joyful=mood==3 || action==3 || mood==1;
                bool laugh=Grinning;
                if(mood==2 || action==6){
                    E(rim,0,2,3.2f,2.7f);E(Pink,0,2.4f,2.1f,1.5f);return;
                }
                if(!joyful&&signature&&(id==6||id==8||id==16)){
                    if(id==6){
                        Arc(rim,2,-4,0,0,-3,2,-2,4,1);Line(rim,2,4,1,6,-3);
                        Arc(Color.FromArgb(145,lip),1.5f,41,12,45,12,49,9,49,5);
                    }else Arc(rim,2.1f,-4,2,0,-1,1,-2,5,1);
                }else if(joyful||laugh||Posing&&(id==0||id==4||id==10||id==11||id==12||id==15||id==20)){
                    float a=laugh?13:id==4?6:id==0?10.5f:9;
                    float b=laugh?14:id==4?9:11+breath;
                    using(var p=Curve(new[]{-a,-4f,-a*.4f,-1,a*.4f,-1,a,-4,
                        a+1,b+4,-a-1,b+4,-a,-4})){
                        using(var brush=new SolidBrush(C(0xc64963)))g.FillPath(brush,p);
                        var mouth=g.Save();g.SetClip(p,CombineMode.Intersect);
                        E(C(0xff9499),0,b-2,a,b*.73f);
                        if(id==0||face==11||mood==3)Pair(s=>F(Cream,a*.46f,-2.3f,a*.7f,1.5f,a*.93f,-3.4f));
                        g.Restore(mouth);
                        using(var pen=PenFor(rim,1.5f))g.DrawPath(pen,p);
                    }
                }else if(face==9||face==11||id==13||face==15||id==0||id==20){
                    Pair(s=>Arc(rim,2,0,1,2,5,6,4,7,.4f));
                }else if(face==12||id==7||face==14||face==1){
                    E(rim,0,1,3.2f,4.4f);E(C(0xff9996),0,1.4f,2,3);
                }else Arc(rim,2,-6,0,-3,3,2,4,6,-.3f);
            }
            void DrawEye(int side,float turn)
            {
                bool grin=Grinning;
                bool wink=action==2 && side>0 || mood==1&&side<0 || Posing&&id==11&&side<0;
                bool relax=mood==2||action==6||blink;
                bool stern=face==5||face==13||signature&&(id==0||id==8);
                bool flat=face==10||signature&&(id==6||id==7||id==8||id==1);
                float open=Aperture[face]*(signature&&id<12?Opening[id]:1);
                if(action==5||action==4)open=Math.Min(1.1f,open+.24f);
                else if(Posing&&id==0)open*=.84f;
                else if(mood==0&&action==0&&expressionFrame>52)
                    open*=1-.19f*(float)Math.Sin((expressionFrame-52)*Math.PI/20);
                float look=(gaze*.8f+turn*.2f)*side-.8f;
                float a=Angle[face]+(stern?id==0?-11:-6:0);
                g.RotateTransform(a);
                Color liner=Mix(Ink,hd,18);
                float brow=stern?-14:face==1||face==12?-25:-21;
                Arc(Mix(hd,lip,24),2.5f,-14,brow,-7,brow-3,5,-26,13,-21);
                if(relax||wink||grin){
                    float e=relax?10:-13;
                    float dy=relax?0:4;
                    Arc(liner,4.9f,-16,dy,-8,e,9,e,18,dy);
                    F(liner,10,dy+(relax?3:-4),23,dy-3,17,dy+4);
                    return;
                }
                if(face==9){
                    E(Ink,look,0,8,10);E(C(0x9d5770),look,5,6,4);
                    E(White,look-side*3,-4,3.4f,3.4f);E(Cream,look+side*3,5,1.5f,1.5f);return;
                }
                float top=-16*open,corner=flat?top+2:top+7;
                float outer=flat?top+1:top+5;
                float low=14.6f*open;
                float high=flat?top:top-5;
                bool soft=face==0||face==6||face==12||face==14;
                if(soft){corner+=5;outer+=3;high-=2;}
                if(face==7)g.ScaleTransform(.87f,.93f);
                // A low upper lid and a much flatter lower edge produce a half-lidded
                // expression without shrinking the iris or the catchlights.
                using(var p=Curve(new[]{-18f,corner,-13,high,7,high,18,outer,
                                  18,low-2,12,low+1,0,low,-12,low,-18,low-2,-18,corner})){
                    var saved=g.Save();g.SetClip(p,CombineMode.Intersect);
                    E(White,0,0,26,26);
                    int core=face==11||face==15?3:6;
                    E(Mix(iris,Ink,61),look,-2,14.6f,18.8f);
                    E(iris,look,-.6f,13,16.8f);
                    E(Mix(iris,White,22),look,low-5,11.9f,7.1f);
                    E(Mix(iris,Cream,57),look,low-2.4f,9.6f,4.3f);
                    E(Mix(iris,Night,47),look,-8,13.5f,11.4f);
                    E(Night,look,-4,core,9.9f);
                    E(Color.FromArgb(99,Ink),0,top,24,7.2f);
                    E(White,look-side*6,top+6.2f,4.6f,4.3f);
                    E(White,look-side*9,top+12,1.4f,1.3f);
                    Glint(look+side*6,low-5,3.9f,White);
                    if(mood==3||face==6)Glint(look,1,5.9f,PaleGold);
                    if(face==12||face==14)E(White,11,low-2,5,2);
                    g.Restore(saved);
                }
                Arc(Color.FromArgb(128,Mix(lip,skin,45)),1.5f,-15,top-3,-7,high-5,8,high-4,15,top-4);
                B(liner,-18,corner+4,-19,high-3,7,high-3,19,outer-3,
                  20,outer+1,19,outer+5,17,outer+6,9,high+1,-9,high+1,-18,corner+4);
                F(liner,8,top,24,outer-4,18,outer+3,22,outer+2,17,outer+7);
                Arc(Color.FromArgb(135,lip),1.4f,10,low,14,low,16,low-2,17,low-4);
            }
        }
    }
}
