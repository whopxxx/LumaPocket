using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    internal static partial class Chibi
    {
        sealed partial class Painter
        {
            // The lower curves share a horizontal tangent at the chin.
            static readonly float[] CheekRadius={45,45,44,46,44,44,45,44};
            static readonly float[] ChinDepth={129,129,130,128,130,129,129,129};
            static readonly float[] ChinRound={16,15,10,18,9,13,15,11};
            static readonly float[] EyeGap={18,18,18,19,18,17,18,18};
            static readonly float[] EyeWidth={1,.86f,1.04f,.76f,1.05f,1.02f,1,1.06f};
            static readonly float[] EyeHeight={1,.84f,.73f,.76f,.72f,.94f,1.01f,.79f};
            static readonly float[] Canthus={0,3,-11,0,-6,-9,10,-8};

            void Face()
            {
                float w=CheekRadius[face],y=ChinDepth[face],r=ChinRound[face];
                float cheek=y-(face==3?11:face==2||face==4||face==7?17:14);
                Both(s=>{
                    E(Skin,w-2,94,5.5f,6.4f,2f);
                    E(Mix(Peach,Blush,.32f),w-1,95,3,3.4f);
                });
                Color milk=Mix(Skin,White,.36f);
                Shape(milk,0,42,-30,42,-w,55,-w,81,-w,cheek,-r,y,0,y,
                    r,y,w,cheek,w,81,w,55,30,42,0,42);
                // A narrow band of bounce light and the soft shadow from the bangs.
                Tint(Mix(milk,Peach,.39f),-44,79,-44,51,-23,43,0,43,23,43,44,51,44,79,
                     43,89,42,92,40,95,37,78,23,86,10,83,-5,84,-30,78,-39,93,-41,92,-43,86,-44,79);
                Both(side=>{
                    Cheek();
                    var keep=g.Save();
                    g.TranslateTransform(EyeGap[face],face==3?97:face==1?96:95.5f);
                    g.RotateTransform(Canthus[face]);
                    g.ScaleTransform(EyeWidth[face],EyeHeight[face]);
                    Eye(side);
                    g.Restore(keep);
                });
                if(face==1) Spectacles();
                if(face==2) E(Ink,23,107,1.1f,1.1f);
                if(face==4) Spark(-27,107,3.6f,C(0xa052ab));
                if(face==7) {
                    Line(Ice,2.4f,22,109,27,105);
                    Line(d,1.8f,27,110,31,107);
                }
                E(Color.FromArgb(109,Peach),-.1f,106.4f,1.45f,.95f);
                E(White,-.5f,105.3f,.95f,.68f);
                Smile();
            }

            void Cheek()
            {
                float x=face==1?24:25.5f;
                float y=face==3?105:107.5f;
                int a=mood==1?38:face==4||face==7?15:26;
                for(int k=0;k<5;k++)
                    E(Color.FromArgb(a,C(0xff6980)),x,y,10-k*1.24f,5.4f-k*.77f);
                if(face==1)
                {
                    for(int j=0;j<4;j++) E(C(0xc77355),15+j*3.4f,109+j%2*2,1,1);
                }
                else if(face==0||face==3||face==5||face==6)
                {
                    for(int j=0;j<3;j++)
                        Line(Color.FromArgb(144,Rose),1.15f,x-4+j*3.7f,y+1,x-3+j*3.7f,y-1.8f);
                }
                E(Color.FromArgb(174,White),x+4,y-1.5f,1.5f,.8f);
            }

            void Spectacles()
            {
                Both(i=>{
                    using(var p=PenOf(Mix(Ink,hs,.28f),2.1f)) g.DrawEllipse(p,5,84,26.5f,23.4f);
                    Line(Ink,2.1f,31.5f,94,44,91);
                    Stroke(White,1.5f,8,92,9,89,12,87,15,87);
                    E(Gold,32,94,1.6f,1.6f);
                });
                Stroke(Ink,2,-5,96,-3,93,3,93,5,96);
            }

            void Smile()
            {
                float y=face==3?112:113.5f;
                Color lip=Mix(Ink,Rose,.3f);
                if(mood==2) E(Blush,0,y,1.9f,1.7f,1.2f);
                else if(mood==1||mood==3||action==3)
                {
                    float w=mood==3?5.8f:5, bottom=y+(mood==3?9:7);
                    Path(Mix(Rose,Ink,.37f),1.55f,false,new float[]{
                        -w,y-1,-3,y+.2f,3,y+.2f,w,y-1,w-1,bottom,-w+1,bottom,-w,y-1});
                    E(Blush,0,y+(mood==3?4.5f:3.4f),2.7f,1.1f);
                }
                else if(face==5||face==3)
                {
                    Stroke(lip,1.8f,-4.8f,y,-4,y+2.5f,-1.5f,y+3,0,y+.4f);
                    Stroke(lip,1.8f,0,y+.4f,1.5f,y+3,4,y+2.5f,4.8f,y);
                    if(face==5) Path(White,1.1f,true,new[]{1f,y+2,3.4f,y+4.4f,4.8f,y+.5f});
                }
                else if(face==6) E(Blush,0,y,2,2,1.3f);
                else if(face==4) Stroke(lip,1.7f,-3.8f,y,-1,y+1,1,y+1,4,y-.8f);
                else Stroke(face==2?Mix(lip,Rose,.58f):lip,1.9f,-4.3f,y-.4f,-2,y+2.8f,2.4f,y+2.8f,4.7f,y-1);
            }

            void Eye(int side)
            {
                bool sharp=face==2||face==4||face==7;
                bool happy=mood==1||action==2;
                bool wink=action==2&&side>0 || mood==1&&(side>0||face==3||face==6);
                float look=(sway*.75f+stride*.9f)*side-.65f;
                Color brow=Mix(hs,Ink,.29f);
                if(face==7) Stroke(brow,2.7f,-10,-14,-3,-14,3,-19,10,-17);
                else if(face==3) Stroke(brow,2.3f,-7,-15,-4,-18,4,-18,8,-15);
                else Stroke(brow,2,-8,-14,-4,-17,4,-17,9,-14);
                if(closed||wink)
                {
                    float y=happy?-5:6;
                    Stroke(Ink,3.3f,-8,1,-4,y,5,y,9,1);
                    Line(Ink,2.1f,7,1,12,-1.6f);
                    return;
                }
                if(face==3)
                {
                    E(Ink,look,0,7.1f,9.7f);
                    E(C(0x955477),look,4,5.3f,3.7f);
                    E(White,look-side*2.2f,-4,2.7f,2.9f);
                    E(Gold,look+side*1.7f,5,1.6f,1.4f);
                    return;
                }

                // Clip the iris to the eyelids so the eyes track without drifting outside the face.
                using(var lids=new GraphicsPath())
                {
                    lids.AddBezier(-10.5f,-.3f,-10,-14,6,-16,10.5f,-5);
                    lids.AddBezier(10.5f,-5,13,13,-7,17,-10.5f,-.3f);
                    lids.CloseFigure();
                    var keep=g.Save();
                    g.SetClip(lids,CombineMode.Intersect);
                    E(White,0,0,17,17);
                    float rx=sharp?8.5f:9;
                    E(Black,look,-1,rx,12.6f);
                    E(eye,look,.2f,rx-1,10.4f);
                    E(Mix(eye,Cream,.36f),look,6,rx-1.9f,4.4f);
                    E(Mix(eye,Black,.57f),look,-3,rx-1.1f,8);
                    E(Black,look,-1,face==5?2.3f:4.75f,face==5?9.5f:7.6f);
                    E(Color.FromArgb(88,Ink),0,-9,15,7.2f);
                    if(face==0||mood==3) Spark(look,1,face==0?4.1f:5.4f,Gold);
                    E(White,look-3.4f*side,-5,3.1f,3.15f);
                    E(White,look-5.4f*side,-.6f,1.1f,1.15f);
                    E(White,look+4.2f*side,3,1.6f,1.7f);
                    Spark(look-.5f,6.3f,1.65f,White);
                    if(face==6) E(White,look+6,7.2f,2.8f,1.9f);
                    g.Restore(keep);
                }
                Stroke(Color.FromArgb(137,Mix(eye,Ink,.38f)),1.15f,10.5f,-5,13,13,-7,17,-10.5f,-.3f);
                // A single tapered lash sweeps towards the temple.
                Tint(Ink,-10.7f,2,-13,-11,4,-18,11,-7,
                     11,-6,10,-4,10.3f,-2,6,-13,-8,-13,-10.7f,2);
                if(sharp) Fill(Ink,3,-10,16,-12,10,-4,8,-5);
                else Fill(Ink,4,-10,12.4f,-10.8f,10,-7,14.4f,-7.4f,10.5f,-3.2f);
                Stroke(Mix(Ink,eye,.24f),1.5f,10,-3,11,4,8,7.3f,6,8.3f);
                if(face==6)
                {
                    E(White,6.5f,7.5f,2.4f,1.6f);
                    E(White,-5.5f,8,1.4f,1.2f);
                }
            }
        }
    }
}
