using System;
using System.Drawing;

namespace Luma
{
    internal static partial class Chibi
    {
        sealed partial class Painter
        {
            // The hip line stays above both feet. The neck follows the spine
            // and the head can turn without rotating the whole silhouette.
            float lean,neck,hip,dy;
            static readonly float[] Stance={-3,3,-2,1,-4,3,2,-3,-4,3};
            static readonly int[] Heel={1,0,0,-1,0,-1,1,0,1,0};
            public void Paint(){
                lean=Stance[dress]+move.Lean*.76f+sway*.75f;
                hip=move.Shift*.7f;
                dy=move.Bob*.74f;
                neck=hip+lean*.55f;
                var s=g.Save();
                HeadTilt();head.HairLayer(move,false);g.Restore(s);
                if(dress==9)CloudTail();
                Both(Leg);

                s=g.Save();
                g.TranslateTransform(hip,150+dy);
                g.RotateTransform(lean);
                g.ScaleTransform(1.09f,1.035f);
                g.TranslateTransform(0,-152);
                Shape(Peach,-5,110,-4,118,-6,121,-9,124,-6,131,6,131,9,124,6,121,4,118,5,110);
                Outfit();
                Both(side=>Arm(side,false));
                g.Restore(s);
                s=g.Save();HeadTilt();head.HairLayer(move,true);g.TranslateTransform(0,hat==2?4:hat==5||hat==7?-3:-16);g.ScaleTransform(1.32f,hat==2||hat==5||hat==7?1.17f:1.29f);Hat();g.Restore(s);
                s=g.Save();
                g.TranslateTransform(hip,150+dy);g.RotateTransform(lean);
                g.ScaleTransform(1.09f,1.035f);g.TranslateTransform(0,-152);
                Both(side=>Arm(side,true));g.Restore(s);
                Effects();
            }
            void HeadTilt(){
                g.TranslateTransform(neck+move.Turn*.4f,120+dy+breathe*.42f);
                g.RotateTransform((tilt+lean*.36f)*.77f);
                g.ScaleTransform(.78f,.78f);
                g.TranslateTransform(0,-145);
            }
            void Leg(int side){
                float dx,up,pitch;
                move.Foot(side,out dx,out up,out pitch);
                float toe=Heel[dress]==side?Math.Max(0,1-move.Walk*2-move.Dance-move.Hop):0;
                float x=12+move.Walk*1.8f+side*dx*.61f+toe*5;
                float y=185-up*.73f-toe*6;
                float ax=9+hip*side,ay=151+dy;
                float bend=side*move.Direction*up*.33f;
                float kx=Gesture.To(ax,x,.47f)+bend-toe*3-side*move.Beat*2;
                float ky=Gesture.To(ay,y,.51f)+1;
                Color sock=dress==4||dress==7?Mix(ds,Ink,.47f):Cream;
                Color shoe=dress==5||dress==7?d:Mix(d,Black,.60f);
                Line(Ink,14,ax,ay,kx,ky);Line(Ink,13,kx,ky,x,y);
                Line(Skin,10,ax,ay,kx,ky);Line(Skin,9,kx,ky,x,y);
                var s=g.Save();
                g.TranslateTransform(x,y);
                g.RotateTransform((float)(Math.Atan2(kx-x,y-ky)*180/Math.PI));
                float top=-(float)Math.Sqrt((kx-x)*(kx-x)+(ky-y)*(ky-y))+(dress==2||dress==7?1:5);
                Line(sock,9,0,top,0,-1);
                Stroke(d,2.6f,-4,top-2,-1,top,2,top,4,top-2);
                if(dress==7)Line(Ice,1.4f,-4,top+2,4,top+2);
                g.Restore(s);
                s=g.Save();g.TranslateTransform(x,y);
                g.RotateTransform(pitch+toe*16);
                Shape(shoe,-6,-3,-1,-1,2,-2,5,-4,8,0,12,0,11,5,9,9,-4,8,-6,6,-7,4,-7,0,-6,-3);
                Stroke(Ink,2,-5,6,-2,8,6,8,10,6);
                Stroke(dress==7?Ice:dh,1.9f,-3,-1,-1,1,4,0,5,-2);
                E(Cream,6,3,2,1);g.Restore(s);
            }
            // Sleeve and hand use the same wrist coordinates, even when
            // the hand is drawn in front of a braid or the side of the face.
            void Arm(int side,bool hand){
                bool right=side>0;
                float x=33,y=151,u=28,v=142;
                if(dress==0||dress==6||dress==3){
                    if(right){x=18;y=dress==0?143:140;u=34;v=148;}
                    else {x=34;y=153;}
                }else if(dress==1||dress==7){
                    if(!right){x=22;y=149;u=38;v=140;}
                    else {x=38;y=148;u=33;v=142;}
                }else if(dress==4||dress==2){
                    x=right?11:36;y=right?141:148;u=right?30:32;v=143;
                }else if(dress==5){x=22;y=right?134:141;u=34;v=148;}
                if(dress==8){x=right?22:41;y=right?130:121;u=32;v=142;}
                if(dress==9){x=right?12:10;y=right?134:139;u=34;v=148;}
                float beat=side*move.Beat;
                float wave=right?move.Hello:0;
                float reach=move.Chase*(.54f+.46f*side*move.Stretch);
                float rest=move.Rest;
                float chuckle=(mood==1&&move.Action==0&&right)?.8f:0;
                x=Gesture.To(x,31-side*move.Reach*9,move.Walk);
                y=Gesture.To(y,155-side*move.Reach*6,move.Walk);
                x=Gesture.To(x,39,move.Dance);y=Gesture.To(y,131,move.Dance)+beat*14;
                x=Gesture.To(x,38,move.Hop);y=Gesture.To(y,119,move.Hop);
                x=Gesture.To(x,45,reach);y=Gesture.To(y,119,reach);
                x=Gesture.To(x,40+move.Wave*8,wave+chuckle);y=Gesture.To(y,118+move.Wave*4,wave+chuckle);
                x=Gesture.To(x,7,rest);y=Gesture.To(y,138,rest);
                x+=side*sway*.9f;y+=breathe*.8f;
                float raised=Math.Max(0,Math.Min(1,(145-y)/19));
                var joint=Gesture.Elbow(18,131,x,y,Gesture.To(u,35,raised),Gesture.To(v,139,raised),16);
                u=joint.X;v=joint.Y;
                var s=g.Save();
                if(hand){
                    g.TranslateTransform(x,y);
                    g.RotateTransform(wave*move.Wrist*31+beat*24-move.Reach*12);
                    if(dress==5){
                        E(Cream,0,0,7,7,2);
                        E(Blush,0,1,3.7f,2.5f);
                        for(int k=-1;k<=1;k++)E(Rose,k*3,-3+Math.Abs(k),1.1f,1.35f);
                    }else{
                        if(wave>.5f||chuckle>.5f||reach>.45f){
                            for(int k=-1;k<=1;k++)Line(Ink,4.7f,k*2,0,k*3.4f,Math.Abs(k)-7);
                            for(int k=-1;k<=1;k++)Line(Skin,2.4f,k*2,0,k*3.4f,Math.Abs(k)-7);
                        }
                        E(Skin,0,0,6.5f,6.3f,1.65f);
                        E(Skin,-3.8f,-1,2.4f,2.7f);
                        Stroke(Peach,1.1f,0,3,2,4,4,2,4,1);
                    }
                }else{
                    Color sleeve=dress==0||dress==1||dress==6?Cream:d;
                    Color trim=dress==7?Ice:dress==3||dress==4?Gold:sleeve==d?dh:d;
                    float width=dress>=8?20:dress==5||dress==2?18:15;
                    Line(Ink,width+4,18,131,u,v);Line(Ink,width+3,u,v,x,y);
                    Line(Mix(sleeve,ds,.18f),width,18,131,u,v);Line(sleeve,width-1,u,v,x,y);
                    Stroke(Mix(sleeve,White,.5f),2.2f,20,128,23,128,u+3,v-5,u+2,v-2);
                    g.TranslateTransform(x,y);
                    g.RotateTransform((float)(Math.Atan2(y-v,x-u)*180/Math.PI)-90);
                    if(dress==2||dress==4||dress>=8){
                        Shape(sleeve,-6,-14,-7,-9,-9,-6,-11,-1,-2,2,8,1,11,-3,7,-8,6,-13,6,-14);
                        Stroke(trim,1.9f,-9,-4,-5,-2,6,-3,10,-6);
                        if(dress==2)Flower(1,-10,3.9f,Cream);
                    }else{
                        Line(sleeve,width-3,-1,-6,1,-6);
                        Line(trim,2.6f,-6,-7,6,-7);
                        if(dress==0||dress==7)Line(trim,1.3f,-5,-10,5,-10);
                    }
                }
                g.Restore(s);
            }
        }
    }
}
