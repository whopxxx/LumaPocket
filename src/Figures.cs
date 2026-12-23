using System;
using System.Drawing;

namespace Luma
{
    internal static partial class Anime
    {
        sealed partial class Portrait
        {
            // Coordinates relative to the chin. The arms are posed in stage units,
            // independently of the wider, shorter proportions of the dresses.
            const float baseY=148, sx=1.28f, sy=(247-baseY)/119;
            int action;
            bool props;
            static readonly int[] Hands={-1,1,-1,-1,1,-1,1,1,1,1,-1,1};
            static readonly float[] HandX={52,9,58,7,67,29,53,56,56,46,9,53};
            static readonly float[] HandY={12,26,20,26,18,27,35,33,31,17,35,38};
            static readonly float[] OtherX={38,11,60,12,22,34,7,23,7,65,10,55};
            static readonly float[] OtherY={2,24,-4,22,19,-2,23,2,19,6,29,-8};
            static readonly float[] IdleAngles={-4,3,-6,-2,5,-3,4,4,-2,-5,-2,6};
            static readonly int[] Kick={1,0,-1,0,0,0,0,0,0,-1,-1,1};
            static readonly int[] Splay={12,10,8,6,17,10,15,9,7,12,11,16};
            float Facing {get{return Hands[id];}}
            Gesture move;
            float lean,neck,offset,hip;

            void HeadSpace(){
                float dy=breath*.55f-lift*.3f+offset;
                g.TranslateTransform(neck*.75f+flow*.5f,dy);
                g.RotateTransform((tilt+move.Nod+lean*.35f)*.72f);
                g.TranslateTransform(0,-145);
            }
            void Upper(){
                g.TranslateTransform(hip,offset+41*sy);
                g.RotateTransform(lean);
                g.TranslateTransform(0,-41*sy);
            }
            public void Paint(BuddyPose pose,bool prop)
            {
                move=new Gesture(pose,mood,breath);
                action=pose.Action;props=prop;
                lean=IdleAngles[id]*.65f+move.Lean+flow*.7f;
                hip=move.Shift;
                offset=move.Bob;
                neck=hip+41*sy*(float)Math.Sin(lean*Math.PI/180);
                g.TranslateTransform(0,baseY);
                var saved=g.Save();HeadSpace();Rear();g.Restore(saved);
                saved=g.Save();Upper();g.ScaleTransform(sx,sy);Cape();g.Restore(saved);
                saved=g.Save();g.ScaleTransform(sx,sy);
                if(move.Swing>0){Leg(-1);Leg(1);}else{Leg(1);Leg(-1);}
                g.Restore(saved);
                saved=g.Save();Upper();g.ScaleTransform(sx,sy);
                V(shadow,skin,-8,-11,-7,-2,-7,5,-12,8,-6,17,5,17,12,8,7,4,7,-2,8,-11);
                Dress();
                g.Restore(saved);
                saved=g.Save();HeadSpace();
                Face();Locks();Fringe();Jewellery();g.Restore(saved);
                saved=g.Save();Upper();
                // Draw each cuff, palm and prop in one space so they stay connected
                // in a wave, and always sit in front of the side locks.
                Arm(-Hands[id],false);
                Arm(Hands[id],true);
                g.Restore(saved);
                if(mood==1 && action!=1){
                    float x=-Facing*88,yy=-65+flow*3;
                    V(Pink,Ruby,x,yy,x-16,yy-10,x-6,yy-18,x,yy-11,x+7,yy-19,x+14,yy-10,x,yy);
                    E(White,x-4,yy-10,1.6f,1.3f);
                }
                if(mood==3){Glint(-95,3+flow*11,6,PaleGold);Glint(91,-51-flow*4,7,White);}
            }

            void Leg(int side){
                bool boot=id==4||id==6||id==7;
                Color shoe=boot?Mix(ds,C(0x763a2e),47):id==0||id==11?Night:Mix(d,Night,22);
                Color sock=id==10?Mix(ds,Night,25):Mix(White,dl,16);
                float dx,up,pitch;
                move.Foot(side,out dx,out up,out pitch);
                float kick=side==Kick[id]?Math.Max(0,1-2*move.Walk-move.Hop-move.Dance):0;
                float span=10+Splay[id]*.39f;
                float x=side*(span+Math.Max(0,16-span)*move.Walk+kick*4)+dx*.61f;
                float y=105-up-kick*7;
                float ax=hip/sx+side*11,ay=44+offset/sy;
                float kx=Gesture.To(ax,x,.57f)-side*(1.4f+kick*3)+move.Direction*up*.43f;
                float ky=Gesture.To(ay,y,.57f)+1;
                Line(Ink,19,ax,ay,kx,ky);Line(Ink,17,kx,ky,x,y);
                Line(Mix(shadow,skin,64),16.3f,ax,ay,kx,ky);Line(skin,14.2f,kx,ky,x,y);
                var s=g.Save();
                g.TranslateTransform(x,y);g.ScaleTransform(side,1);
                float angle=(float)(Math.Atan2((kx-x)*side,y-ky)*180/Math.PI);
                g.RotateTransform(angle);
                float t=-(float)Math.Sqrt((kx-x)*(kx-x)+(ky-y)*(ky-y))+6;
                Line(boot?shoe:sock,14.2f,0,t+5,0,0);
                Arc(boot?Gold:dl,2.4f,-6,t+1,-2,t+3,3,t+3,6,t+1);
                if(boot){
                    for(int k=0;k<2;k++){
                        Line(Gold,1.5f,-5,t+4+k*6,5,t+10+k*6);
                        Line(Gold,1.5f,5,t+4+k*6,-5,t+10+k*6);
                    }
                }else Line(White,2,3,t+6,3,-6);
                g.RotateTransform(-angle+kick*13+pitch);
                V(shoe,Mix(shoe,Night,40),-7,-5,-3,1,4,1,7,-5,10,-1,13,1,13,6,
                    13,15,-4,15,-8,10,-10,5,-9,-1,-7,-5);
                Arc(Ink,2.4f,-8,9,-3,14,10,14,12,9);
                if(!boot){
                    Arc(shoe,2.6f,-6,-5,-3,-3,3,-4,6,-6);
                    E(id==1?Pink:Gold,2,3,2.6f,2.2f,1);
                }
                E(Mix(shoe,White,65),8,4,2,1.5f);
                g.Restore(s);
            }

            // A set of two-handed idle poses. A free arm can wave while the
            // occupied hand keeps a teacup level or moves the fan with the gait.
            void Arm(int side,bool item)
            {
                var state=g.Save();g.ScaleTransform(side,1);
                float reach=side*move.Reach,beat=side*move.Beat;
                bool holding=item&&props;
                float x=item?HandX[id]:OtherX[id],y=item?HandY[id]:OtherY[id];
                float wave=move.Wave;
                if(holding){
                    x+=reach*2;y+=beat*6-move.Hop*4-reach*3;
                }else{
                    if(item){
                        if(id==0||id==3||id==8||id==6){x=OtherX[id];y=OtherY[id]+(id==8?6:0);}
                        else if(id==1){x=10;y=18;}
                        else {x=43;y=40;}
                    }
                    float u=move.Walk;
                    x=Gesture.To(x,42,u)-reach*10;y=Gesture.To(y,42,u)-reach*10;
                    float raised=move.Hello+move.Hop*.91f+move.Chase*(.65f+.35f*side*move.Stretch);
                    if(action==0&&mood==1&&id%2==0)raised=.85f;
                    x=Gesture.To(x,61,raised)+wave*9;y=Gesture.To(y,-6,raised)+wave*4;
                    float dance=action==0&&mood==3?.75f:move.Dance;
                    x=Gesture.To(x,61,dance)+beat*5;y=Gesture.To(y,17,dance)+beat*21;
                    x=Gesture.To(x,12,move.Rest);y=Gesture.To(y,23,move.Rest);
                    x+=flow*1.5f;
                }
                y+=breath*1.5f;
                PointF elbow=Gesture.Elbow(26,17,x,y,40,y<12?31:y+8,23);
                Sleeve(x,y,elbow.X,elbow.Y);
                g.TranslateTransform(x,y);
                if(holding){
                    if(id==5)g.RotateTransform(-lean*side);
                    else g.RotateTransform(move.Reach*5+move.Beat*7);
                    Charm();
                }
                Palm(holding,y);
                g.Restore(state);
            }

            void Sleeve(float x,float y,float u,float v)
            {
                bool linen=id==1||id==2||id==9||id==11;
                bool wide=id==3||id==6||id==7||id==8;
                Color fabric=linen?White:id==3?Mix(dl,White,58):d;
                Color shade=Mix(fabric,linen?C(0xbc797e):ds,linen?30:63);
                Color cuff=id==0||id==1||id==5||id==9||id==10?White:id==11?ds:fabric;
                float thick=wide?26:linen?23:21;
                float angle=(float)(Math.Atan2(y-v,x-u)*180/Math.PI)-90;
                Line(Ink,thick+2.9f,26,17,u,v);
                // Stop the outer stroke a little short of the palm. A full
                // round line cap would poke out past the fingers on a wave.
                float ax=Gesture.To(x,u,.28f),ay=Gesture.To(y,v,.28f);
                Line(Ink,thick+3,u,v,ax,ay);
                Line(shade,thick,26,17,u,v);
                Line(fabric,thick-4,26,15,u,v-2);
                Line(shade,thick,u,v,ax,ay);
                Line(fabric,thick-4,u,v-2,ax,ay-1);
                if(linen||id==0||id==5){
                    V(Mix(fabric,White,24),shade,17,21,12,9,22,3,29,5,36,5,43,17,37,22,
                        33,28,26,30,17,21);
                    B(fabric,17,17,16,7,26,4,30,7,31,10,32,14,36,18,31,15,25,23,17,17);
                }
                Arc(Mix(fabric,White,49),2,22,13,24,9,30,10,33,14);
                Arc(Mix(shade,fabric,32),2.7f,20,19,24,19,25,22,26,25);
                var state=g.Save();
                g.TranslateTransform(x,y);
                g.RotateTransform(angle);
                // Rotate the band around the wrist. Padding beyond the cuff
                // contracts as the hand folds back towards the elbow.
                float cuffDepth=(float)Math.Sqrt((x-u)*(x-u)+(y-v)*(y-v));
                g.ScaleTransform(1,Math.Min(1,Math.Max(.6f,cuffDepth/18f)));
                if(wide){
                    V(fabric,shade,-10,-20,-14,-16,-17,-7,-18,-2,-13,4,9,4,18,0,15,-9,14,-14,10,-20);
                    Arc(id==3?White:Gold,2,-16,-5,-11,-1,8,-1,16,-5);
                    if(id==3||id==6) Blossom(-8,-10,6,id==3?dl:Pink);
                    else Glint(-8,-9,4,PaleGold);
                }else{
                    V(fabric,shade,-8,-18,-17,-15,-14,-4,-9,-3,-4,0,6,-1,9,-4,17,-10,13,-16,9,-18);
                    B(Mix(fabric,White,47),-11,-14,-13,-10,-9,-6,-7,-7,-9,-9,-10,-11,-11,-14);
                    V(cuff,Mix(cuff,shade,35),-10,-9,-5,-6,6,-6,10,-9,12,-6,12,-2,10,0,4,3,-7,3,-10,0);
                    Arc(id==11?White:linen?dl:Gold,1.8f,-10,-5,-5,-2,6,-2,10,-5);
                }
                g.Restore(state);
            }
            void Palm(bool holding,float y)
            {
                Color light=Mix(skin,Cream,46);
                if(holding&&(id==5||id==10)){
                    V(light,skin,-8,-1,-2,-3,5,0,12,-2,11,7,-1,9,-8,5);
                    Arc(shadow,1.1f,4,3,7,3,8,2,9,1);
                }else if(!holding && (action==1||action==5||id==2||id==9||id==11) && y<20){
                    g.RotateTransform(action==1?move.Wrist*31:flow*9+(id==11?28:42));
                    V(light,skin,-8,-1,-16,-9,-13,-12,-8,-8,-8,-16,-3,-17,-2,-11,
                        1,-20,5,-17,4,-11,10,-17,11,-13,8,-8,15,-11,13,-5,7,2,
                        3,7,-6,6,-8,-1);
                    Arc(shadow,1.1f,-7,-7,-4,-6,-3,-4,-3,-3);
                    if(action==1){
                        Glint(14,-12,4+move.Wrist*1.5f,PaleGold);
                        Glint(19,-3,3-move.Wrist*1.5f,White);
                    }
                }else if(id==0&&!holding){
                    V(light,skin,-11,0,-11,-13,12,-13,11,1,10,5,6,6,4,5,1,8,-3,7,-5,5,-9,6,-11,4,-11,0);
                    Arc(shadow,1.3f,-5,5,-6,3,-5,2,-5,0);
                    Arc(shadow,1.3f,4,5,5,3,5,2,4,0);
                }else{
                    E(light,0,0,8.3f,8.5f,Edge);
                    Arc(shadow,1.3f,1,2,4,3,6,1,7,0);
                    Arc(shadow,1.3f,-1,5,1,6,4,5,5,4);
                    E(light,-6,-2,4,3.4f);
                }
            }
        }
    }
}
