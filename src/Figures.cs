using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    internal static partial class Anime
    {
        sealed partial class Portrait
        {
            // All limb coordinates are relative to the chin. The hips and shoulders
            // share the same vertical axis, so a step can leave one shoe planted.
            float wrist;
            int action;
            bool props;
            static readonly int[] Hands={-1,1,1,-1,1,-1,1,-1,1,-1,-1,1};
            static readonly float[] HandX={53,49,45,54,54,48,52,54,54,43,48,51};
            static readonly float[] HandY={165,154,154,165,169,153,170,168,169,158,167,163};
            static readonly int[] HeadLevels={122,123,120,111,112,111};
            static readonly float[] IdleAngles={3,-2,-3,1,-4,2,-3.5f,2,0,-2,3,-3};
            static readonly int[] Kick={1,-1,-1,0,0,0,0,0,0,1,0,0};
            static readonly int[] Splay={10,14,7,-3,14,-1,16,6,4,12,2,15};
            float Facing {get{return Hands[id];}}
            float baseY,sx,sy;
            void Neck(){
                V(shadow,skin,-7,-10,-6,-2,-6,5,-11,8,-6,17,5,17,11,8,7,4,6,-2,7,-10);
            }
            Gesture move;
            float lean,neck,offset,hip;
            void HeadSpace(){
                float dy=breath*.55f-lift*.3f+offset;
                float angle=tilt+move.Nod+lean*.32f;
                float top=(id==7||id==10||id==11||id==6?20:16);
                float ht=(baseY-top)/(Chin-14);
                float wide=ht*(adult?1.025f:1.015f);
                g.TranslateTransform(neck+Facing*1.15f+flow*.55f,dy);
                g.RotateTransform(angle);
                g.ScaleTransform(wide,ht);
                g.TranslateTransform(0,-Chin);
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
                wrist=move.Wrist;
                baseY=HeadLevels[face]+(id==0?-2:id==2?1:0);
                sx=adult?1.00f:1.055f;sy=(247-baseY)/119;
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
                Neck();Dress();
                if(id!=9){Sleeve(-Hands[id],false);Sleeve(Hands[id],true);}
                g.Restore(saved);
                saved=g.Save();HeadSpace();
                Face();
                g.ScaleTransform(.944f,1);
                Locks();Fringe();Jewellery();g.Restore(saved);
                saved=g.Save();
                Upper();
                // The twin braids sit behind the raised arm and the basket.
                if(id==9){
                    var arms=g.Save();g.ScaleTransform(sx,sy);
                    Sleeve(-Hands[id],false);Sleeve(Hands[id],true);
                    g.Restore(arms);
                }
                Hand(-Hands[id],false);Hand(Hands[id],true);g.Restore(saved);
                if(mood==1 && action!=1){
                    float x=-Facing*70,yy=-65+flow*3;
                    V(Pink,Ruby,x,yy,x-16,yy-10,x-6,yy-18,x,yy-11,x+7,yy-19,x+14,yy-10,x,yy);
                    E(White,x-4,yy-10,1.6f,1.3f);
                }
                if(mood==3){Glint(-83,3+flow*11,6,PaleGold);Glint(80,-51-flow*4,7,White);}
            }
            void Leg(int side){
                bool boot=id==3||id==4||id==6||id==7||id==11;
                bool dark=id==0||id==3||id==4||id==5||id==7||id==10;
                Color hose=dark?Mix(ds,Ink,46):Mix(Cream,dl,20);
                Color leather=boot?(id==11?Night:ds):id==0?Night:Mix(d,Night,24);
                float dx,up,pitch;
                move.Foot(side,out dx,out up,out pitch);
                float kick=side==Kick[id]?Math.Max(0,1-2*move.Walk-move.Hop-move.Dance):0;
                float width=11+Splay[id]*.42f;
                float x=side*(width+Math.Max(0,15.8f-width)*move.Walk+kick*5)+dx*.65f;
                float y=108-up-kick*8;
                float ax=hip/sx+side*10,ay=44+offset/sy;
                float kx=Gesture.To(ax,x,.57f)-side*(1.9f+kick*4)+move.Direction*up*.49f;
                float ky=Gesture.To(ay,y,.57f)+1;
                // A continuous stocking bridges the knee and the shoe rotates at the ankle.
                Line(Ink,17,ax,ay,kx,ky);Line(Ink,15,kx,ky,x,y);
                Line(skin,13.2f,ax,ay,kx,ky);Line(skin,11,kx,ky,x,y);
                Line(Mix(shadow,skin,55),8,ax,ay,Gesture.To(ax,kx,.63f),Gesture.To(ay,ky,.63f));
                var s=g.Save();
                g.TranslateTransform(x,y);g.ScaleTransform(side,1);
                float angle=(float)(Math.Atan2((kx-x)*side,y-ky)*180/Math.PI);
                g.RotateTransform(angle);
                float length=(float)Math.Sqrt((kx-x)*(kx-x)+(ky-y)*(ky-y));
                float t=-length+(adult||id==0?-1:4);
                Line(hose,12.4f,0,t+2,0,0);
                if(t< -7){
                    Arc(boot?Gold:dl,2,-5.4f,t,-1,t+2,3,t+2,5.4f,t);
                    Line(Mix(hose,White,30),1.5f,3,t+4,3,-4);
                }
                if(boot){
                    V(leather,Night,-7,-12,-2,-10,4,-10,8,-13,6,-6,6,-2,7,2,3,4,-4,4,-7,3);
                    Line(Gold,1.8f,-6,-10,6,-11);
                }
                g.RotateTransform(-angle+kick*14+pitch);
                V(leather,ds,-7,-3,-3,-1,4,-1,7,-3,9,0,16,1,15,7,13,12,-4,11,-8,9,-9,6,-9,2,-7,-3);
                Arc(Ink,2.8f,-7,8,0,10,10,10,14,7);
                if(!boot)Arc(Cream,2,-5,-1,-1,2,3,3,6,0);
                E(boot?Gold:dl,4,2,2.3f,1.7f);
                Line(dl,1.6f,9,4,11,5);
                g.Restore(s);
            }

            // The near hand presents a prop. The other arm has its own elbow and wrist pose.
            void Points(int side,bool item,out float x,out float y,out float ex,out float ey)
            {
                float reach=side*move.Reach,beat=side*move.Beat;
                float sway=move.Wave;
                x=38;y=53;ex=32;ey=33;
                if(item&&props){
                    x=HandX[id]/sx+reach*3;
                    y=(HandY[id]-baseY)/sy+breath*1.2f-reach*3.2f;
                    ex=(x+20)*.5f-3;
                    ey=Math.Max(25,y*.76f+11);
                    if(id==5||id==2||id==1){ex=30;ey=y+10;}
                    if(id==10||id==9){ex=30;ey=y+4;}
                    y+=beat*8-5*move.Hop;
                }else{
                    if(!item&&id==3){
                        x=27;y=37;ex=44;ey=27;
                    }else if(!item&&(id==0||id==1||id==9)){
                        x=id==1?10:45;y=id==1?24:9+flow*3;ex=32;ey=32;
                    }else if(!item&&(id==2||id==4||id==6||id==11)){
                        x=22;y=40;ex=39;ey=32;
                    }else if(!item&&(id==5||id==8||id==10)){
                        x=7;y=25;ex=32;ey=37;
                    }
                    float u=move.Walk;
                    x=Gesture.To(x,37,u)-reach*11;y=Gesture.To(y,50,u)-reach*9;
                    float raised=move.Hello+move.Hop*.91f+move.Chase*(.65f+.35f*side*move.Stretch);
                    if(action==0&&mood==1&&id%2==0)raised=.85f;
                    x=Gesture.To(x,50,raised)+sway*10;
                    y=Gesture.To(y,-4,raised)+sway*4;
                    ex=Gesture.To(ex,41,raised);ey=Gesture.To(ey,22,raised);
                    float dance=action==0&&mood==3?.75f:move.Dance;
                    x=Gesture.To(x,55,dance)+beat*4;y=Gesture.To(y,21,dance)+beat*23;
                    x=Gesture.To(x,10,move.Rest);y=Gesture.To(y,24,move.Rest);
                    x+=flow*1.5f;y+=breath*1.7f;
                }
                PointF elbow=Gesture.Elbow(19,12,x,y,ex,ey,27);
                ex=elbow.X;ey=elbow.Y;
            }
            void Sleeve(int side,bool item)
            {
                var state=g.Save();g.ScaleTransform(side,1);
                float x,y,u,v;
                Points(side,item,out x,out y,out u,out v);
                bool puff=id==0||id==1||id==2||id==9;
                bool wide=id==3||id==6||id==7||id==8;
                Color cloth=id==1||id==9?Cream:d;
                Color wrist=wide?Mix(d,ds,48):puff?Mix(Cream,dl,18):ds;
                float thick=puff?14:wide?14.5f:12.5f;
                Line(Ink,thick+3.7f,19,12,u,v);Line(Ink,thick+2.7f,u,v,x,y);
                Line(Mix(cloth,ds,29),thick,19,12,u,v);
                Line(cloth,thick-3,19,10,u+1,v-2);
                Line(wrist,thick-1,u,v,x,y);
                Line(Mix(wrist,White,18),thick*.32f,u+2,v-2,x+1,y-2);
                if(puff){
                    V(Mix(cloth,White,29),Mix(d,cloth,47),16,9,22,0,36,13,33,21,
                        32,24,25,26,20,24,15,21,14,14,16,9);
                    Arc(dl,2,19,12,24,9,29,14,29,17);
                }else{
                    Arc(Gold,2.5f,17,9,19,4,26,7,29,13);
                    E(PaleGold,24,10,1.9f,1.5f);
                }
                var cuff=g.Save();g.TranslateTransform(x,y);
                g.RotateTransform((float)(Math.Atan2(y-v,x-u)*180/Math.PI)-90);
                if(wide){
                    V(d,ds,-7,-17,-10,-9,-12,-5,-13,-1,-8,2,7,2,13,-1,10,-9,9,-12,6,-17);
                    Arc(Gold,2,-11,-5,-4,-2,6,-2,10,-5);
                    E(PaleGold,0,-7,1.7f,1.7f);
                }else{
                    V(puff?Cream:ds,puff?Mix(Cream,dl,39):d,-8,-9,-5,-6,6,-6,8,-9,10,-5,9,-3,9,-1,5,1,-4,1,-9,-1);
                    Line(puff?d:Gold,2,-7,-5,7,-5);
                }
                g.Restore(cuff);g.Restore(state);
            }
            void Hand(int side,bool item)
            {
                float x,y,u,v;
                Points(side,item,out x,out y,out u,out v);
                var state=g.Save();
                g.ScaleTransform(side,1);g.TranslateTransform(x*sx,y*sy);
                if(item&&props){
                    if(id==5)g.RotateTransform(-lean*side);
                    else g.RotateTransform(move.Reach*6+move.Beat*9);
                    Charm();
                    if(id==5||id==10){
                        V(skin,shadow,-5,2,0,0,4,1,9,0,9,6,-2,7,-5,2);
                    }else{
                        E(skin,0,1,6.3f,5.6f,2);
                        E(Mix(skin,Cream,37),-2,-2,3.9f,3.3f);
                        Arc(shadow,1.1f,1,0,2,1,3,1,5,1);
                    }
                }else{
                    if(y<19){
                        g.RotateTransform(action==1?wrist*32:flow*13+move.Beat*18);
                        if(action==1){
                            for(int k=-1;k<=1;k++)Line(Ink,6,k*3,0,k*4.6f,Math.Abs(k)*2-10);
                            for(int k=-1;k<=1;k++)Line(skin,3.3f,k*3,0,k*4.6f,Math.Abs(k)*2-10);
                            Glint(14,-10,4+wrist*1.5f,PaleGold);
                            Glint(18,0,3-wrist*1.5f,White);
                        }else if(id==0||id==9||action==5){
                            Line(Ink,6,-2,0,-4,-7);Line(Ink,6,2,0,5,-7);
                            Line(skin,3,-2,0,-4,-7);Line(skin,3,2,0,5,-7);
                        }
                        E(skin,0,0,6.1f,6.6f,1.9f);E(skin,-5,-1,3.2f,3.2f,1.4f);
                    }else{
                        E(skin,-1,1,6.2f,6.9f,1.9f);E(skin,-5,-2,3.1f,3.1f);
                        Arc(shadow,1.2f,1,4,2,4,4,4,4,3);
                    }
                }
                g.Restore(state);
            }
        }
    }
}
