using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    internal static partial class Anime
    {
        sealed partial class Portrait
        {
            // Remaining face controls share the original six stable preset IDs.
            float Chin { get { return face==0?164:face==1?163:face==2?166:face==3?169:face==4?168:167; } }
            void Face()
            {
                float c=Chin,w=face==0?56:face==1?55:face==5?55:54;
                float turn=Facing*(adult?4.8f:3.6f)+gaze*.4f+move.Turn*.73f;
                float curve=face==0?20:face==1?18:face==2?15:face==3?12:face==4?14:16;
                float jaw=face==0?145:face==1?144:face==2?142:face==3?139:142;
                var warm=Mix(skin,White,28);
                Pair(side=>{
                    E(warm,w-1,118,7.5f,9.4f,1.8f);E(Mix(shadow,skin,25),w,118,4.3f,5.6f);
                });
                // The cheek tapers from just below the temple, with a smooth tangent
                // through the chin even as the eyes and face turn toward the hand.
                V(Mix(skin,Cream,57),warm,-w,100,-w,35,w,35,w,100,
                    w,jaw,turn+curve,c,turn,c,turn-curve,c,-w,jaw,-w,100);
                B(Mix(shadow,warm,61),-w+1,99,-51,57,51,54,w-1,99,
                    44,96,36,97,24,102,16,103,3,97,-12,102,-33,95,-47,102,-w+1,99);
                var state=g.Save();g.TranslateTransform(turn,0);
                Pair(s=>{
                    float cx=30-turn*s*.62f,cy=adult?130:134;
                    for(int k=0;k<5;k++)
                        E(Color.FromArgb(adult?17:27,C(0xff7596)),cx,cy,11.7f-1.4f*k,6.2f-k*.8f);
                    if(!adult || id==11)for(int i=-1;i<=1;i++)Line(C(0xef887d),1.45f,cx+i*4,cy+1,cx+i*4+1.2f,cy-2);
                    if(id==9)for(int j=0;j<4;j++)E(C(0xb96650),19+j*4,134+(j*3)%5,1.25f,1);
                    Eye(s,turn);
                });
                if(id==5||id==10)E(Ink,27,131,1.35f,1.35f);
                if(id==6)Arc(lip,1.6f,-31,127,-30,129,-29,131,-28,133);
                float y=adult?144:142;
                if(adult)Line(Mix(skin,shadow,43),1.3f,-.4f,134,1.5f,135);
                if(mood==2){
                    E(Mix(shadow,Ink,43),0,y,3.2f,2.4f);
                }else if(mood==3||mood==1||action==1||id==2||id==9){
                    float r=adult?6.4f:7.3f;
                    V(C(0x912e57),Pink,-r,y-3,-r*.4f,y-1,r*.7f,y-2,r,y-4,
                        r*.8f,y+9,-r*.72f,y+10,-r,y-3);
                    B(Pink,-r*.61f,y+2,-r*.32f,y,r*.3f,y,r*.65f,y+2,r*.3f,y+7,-r*.4f,y+7,-r*.61f,y+2);
                    if(face==0)F(White,-7,y-2,-4,y+1,-2,y-2);
                }else if(face==0){
                    Arc(Ink,2.6f,-7,y-1,-5,y+3,-2,y+3,0,y);
                    Arc(Ink,2.6f,0,y,2,y+3,5,y+2,7,y-2);
                }else{
                    float smile=(face==3?1.1f:face==1?2.7f:3.4f);
                    if(face==4)Arc(Color.FromArgb(110,lip),3.4f,-6,y+1,-2,y+4,1,y+4,5,y+1);
                    Arc(Mix(Ink,lip,22),2.3f,-7,y,-3,y+smile,4,y+smile,9,y-(face==5?3:1));
                }
                g.Restore(state);
            }

            void Eye(int s,float turn)
            {
                var state=g.Save();
                float center=face==0?22.5f:face==1?23:face==3?22:22.7f;
                float height=face==0?.96f:face==1?.94f:face==2?.86f:face==3?.72f:face==4?.77f:.79f;
                g.TranslateTransform(center-turn*s*.25f,adult?116:118);
                g.ScaleTransform((1-s*turn*.009f)*(adult?.905f:.88f),1);
                g.RotateTransform(face==1?9:face==3?-5:face==4?-3:face==5?-8:face==2?-3:1);
                float brow=face==5?-17:face==1?-25:-22;
                Arc(hd,2.1f,-13,brow,-7,-25,6,-25,13,face==1?-21:-23);
                if(mood==2||blink||action==2&&s>0||mood==1&&(s<0||face==1||face==2)){
                    float arch=mood==2||blink?10:-13;
                    Arc(Ink,4.5f,-14,1,-7,arch,7,arch,16,1);
                    F(Ink,12,0,22,-4,17,3,21,3,13,5);
                    g.Restore(state);return;
                }
                g.ScaleTransform(1,height);
                float x=(gaze*.84f+turn*.18f)*s-.5f;
                var dark=Mix(iris,Night,73);
                using(var p=Curve(new float[]{-17,4,-17,-17,6,-23,16,-10,21,9,11,17,-1,17,-10,17,-16,12,-17,4})){
                    var local=g.Save();
                    g.SetClip(p,CombineMode.Intersect);
                    E(White,1,0,23,24);
                    E(dark,x,-1,14.1f,18.1f);
                    E(iris,x,1,12.4f,14.7f);
                    E(Mix(iris,White,29),x,8,10.7f,7.5f);
                    E(Mix(iris,Night,43),x,-4,13,13);
                    E(Night,x,-4,8.3f,12.1f);
                    E(Color.FromArgb(122,Night),1,-13,25,10);
                    E(Mix(iris,Cream,62),x,12.5f,5.2f,1.8f);
                    E(White,x-s*5,-7,4.7f,4.6f);
                    E(White,x-s*9,-1,1.7f,1.7f);
                    Glint(x+s*6,6,3.7f,White);
                    if(face==0||mood==3)Glint(x,1,mood==3?8:4.4f,PaleGold);
                    g.Restore(local);
                }
                Arc(Mix(shadow,Ink,17),1.24f,-13,-14,-4,-23,10,-22,16,-15);
                B(Ink,-17,4,-17,-17,5,-24,17,-12,19,-9,19,-4,17,2,11,-17,-8,-19,-17,4);
                F(Ink,9,-15,23,-17,17,-9,24,-10,17,-2);
                if(adult){
                    B(Night,-15,-5,-8,-18,9,-13,23,-18,19,-14,18,-11,16,-8,8,-14,-6,-13,-15,-5);
                    Arc(Mix(Ink,lip,30),1.6f,-8,16,-3,18,11,18,15,10);
                    Line(Ink,1.6f,12,14,15,16);
                }
                g.Restore(state);
            }
        }
    }
}
