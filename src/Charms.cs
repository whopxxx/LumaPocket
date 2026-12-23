using System;
using System.Drawing;

namespace Luma
{
    internal static partial class Anime
    {
        sealed partial class Portrait
        {
            // Local origin is the palm. Positive X points away from the torso.
            // The caller adds the gripping fingers after this pass.
            void Charm()
            {
                var state=g.Save();
                try{
                    switch(id){
                        case 0:FishBell();break;
                        case 1:CandyTwist();break;
                        case 2:BerryFloat();break;
                        case 3:SnowFan();break;
                        case 4:JadeBow();break;
                        case 5:RoseTea();break;
                        case 6:PetalBlade();break;
                        case 7:MoonWand();break;
                        case 8:RoyalStaff();break;
                        case 9:Marigolds();break;
                        case 10:Lyre();break;
                        case 11:HarbourAnchor();break;
                    }
                }finally{g.Restore(state);}
            }
            void Rod(Color c,float w,float x,float y,float u,float v)
            {
                Line(Ink,w+2.6f,x,y,u,v);Line(c,w,x,y,u,v);
            }
            void FishBell()
            {
                g.RotateTransform(19+flow*3);
                Rod(Gold,3,0,-26,0,15);
                E(PaleGold,0,14,3,3,1.4f);
                P(Gold,8,-30,18,-37,17,-31,19,-24);
                V(Cream,Gold,-16,-30,-12,-44,5,-43,12,-30,6,-18,-11,-17,-16,-30);
                B(PaleGold,-12,-28,-7,-23,5,-30,9,-30,3,-20,-8,-21,-12,-28);
                Arc(Mix(Gold,Ruby,37),1.4f,-3,-38,2,-36,1,-27,-2,-24);
                Arc(Mix(Gold,Ruby,37),1.4f,3,-36,6,-35,6,-30,4,-27);
                E(Ink,-9,-31,2,2);E(White,-9.5f,-32,1,1);
                E(Pink,-8,-27,2.5f,1.3f);
                Ribbon(0,-19,.34f,0,d);
                float swing=10+flow*3;
                Arc(ds,1.5f,3,-18,9,-20,9,-18,swing,-14);
                E(Gold,swing,-11,4,4,1.4f);Line(Ink,1.3f,swing,-9,swing,-7);
                Glint(5,-35,4,White);
            }
            void CandyTwist()
            {
                g.RotateTransform(-15+flow*2);g.ScaleTransform(1.14f,1.14f);
                Rod(Cream,3,0,-24,0,11);
                for(int k=-12;k<10;k+=6)Line(d,1.3f,-1,k+2,1,k);
                E(Pink,0,-25,14,14,Edge);
                var state=g.Save();
                g.TranslateTransform(0,-25);
                g.RotateTransform(flow*8);
                for(int i=0;i<6;i++){
                    B(i%2==0?White:Cream,0,0,0,-7,5,-12,10,-8,9,-7,8,-5,5,-5,3,-5,2,-2,0,0);
                    g.RotateTransform(60);
                }
                E(White,-6,-8,3,1.7f);E(White,-9,-4,1.3f,1.5f);
                g.Restore(state);
                Ribbon(0,-11,.32f,-7,d);
                Glint(14,-30,3.2f,Gold);
            }
            void BerryFloat()
            {
                g.RotateTransform(6+flow);g.ScaleTransform(1.26f,1.26f);
                Rod(Pink,2.7f,5,-12,8,-30);
                Rod(Pink,2.7f,8,-30,15,-33);
                V(White,Pink,-12,-14,-11,-12,-10,5,-9,8,-5,10,6,10,10,8,11,1,12,-10,13,-14);
                B(C(0xfa6378),-10,-8,-6,-7,4,-13,11,-9,10,-4,10,3,9,7,2,9,-5,8,-8,7);
                E(C(0xffabc1),0,-14,12,4,1.6f);
                E(White,0,-15,11,2.2f);
                V(Cream,White,-10,-16,-14,-22,-5,-21,-6,-24,0,-23,1,-28,2,-28,2,-24,11,-24,10,-17,5,-13,-4,-13,-10,-16);
                E(Ruby,-5,-23,5,5.5f,1.5f);
                F(C(0x47b984),-10,-29,-7,-28,-6,-31,-4,-28,-1,-29,-3,-25,-7,-26);
                E(Cream,-7,-23,1,1);E(Cream,-4,-21,.8f,.8f);
                Line(White,1.6f,-7,-8,-6,2);
                E(Pink,3,0,4.8f,4.8f);Glint(3,0,4,White);
                E(White,8,-6,1.4f,1.4f);E(White,7,5,1,1);
                E(Ice,16,-21+flow*2,1.9f,1.9f,1);
                E(Pink,20,-26+flow,1.2f,1.2f,.8f);
            }
            void SnowFan()
            {
                g.RotateTransform(6+flow*2);g.ScaleTransform(1.36f,1.26f);
                V(Ice,d,-29,-17,-30,-21,-26,-25,-23,-25,-22,-29,-18,-31,-14,-31,
                    -12,-35,-7,-36,-5,-34,-1,-38,5,-37,7,-34,12,-35,15,-33,16,-30,
                    21,-30,24,-26,24,-23,28,-22,30,-18,29,-16,
                    23,-11,8,-4,0,0,-6,-3,-24,-14,-29,-17);
                for(int i=-3;i<=3;i++){
                    double a=i*Math.PI/9;
                    float x=(float)Math.Sin(a),y=-(float)Math.Cos(a);
                    Line(Cream,1.2f,0,0,x*32,y*32);
                    Line(Gold,1.8f,0,0,x*13,y*13);
                }
                Rod(PaleGold,2,-29,-17,5,3);
                Rod(PaleGold,2,29,-16,-5,3);
                var state=g.Save();g.TranslateTransform(-3,-23);
                for(int i=0;i<6;i++){
                    Line(White,1.6f,0,0,0,-9);
                    Line(White,1.2f,0,-5,2,-7);Line(White,1.2f,0,-5,-2,-7);
                    g.RotateTransform(60);
                }
                g.Restore(state);
                Glint(14,-20,4,White);Glint(-17,-17,3,PaleGold);
                E(Gold,0,0,3.8f,3.8f,1.5f);
                float dx=8+flow*2;
                Arc(ds,1.4f,2,0,9,0,10,1,dx,9);
                Gem(dx,10,3,iris);F(dl,dx+1,12,dx+7,18,dx+2,20);
            }
            void JadeBow()
            {
                // A recurved bow with a silver arrow on the rest.
                Color jade=C(0x309f92);
                Line(Ink,2.2f,27,-44,-9,0);Line(Ink,2.2f,-9,0,24,41);
                Line(PaleGold,1.25f,27,-44,-9,0);Line(PaleGold,1.25f,-9,0,24,41);
                V(Ice,jade,0,-5,-3,-19,12,-19,13,-31,14,-42,20,-49,31,-47,
                    18,-41,26,-28,15,-20,9,-14,5,-15,3,-4);
                V(jade,d,0,4,-3,18,8,18,12,27,16,35,14,43,27,44,
                    19,38,26,31,17,22,10,17,6,14,3,5);
                P(Gold,15,-35,12,-45,18,-42,25,-51,23,-39);
                P(Gold,14,28,8,32,17,34,20,42,21,32);
                Line(PaleGold,1.6f,6,-17,15,-24);Line(PaleGold,1.5f,7,16,14,22);
                Rod(ds,4,0,-10,0,10);
                Gem(1,-12,5,Ice);Gem(1,12,4,Ice);
                Rod(Gold,2,-23,-1,28,-1);
                P(Cream,23,-7,38,-1,23,5,26,-1);
                F(jade,26,-1,36,-1,25,2);
                F(Ice,-14,-6,-6,-5,-2,-1,-11,-1);
            }
            void RoseTea()
            {
                Color tea=C(0xbc5e35);
                float drift=flow*3;
                Arc(Color.FromArgb(190,Cream),2.2f,9,-23,18,-28,3+drift,-30,11+drift,-35);
                Arc(Color.FromArgb(167,Cream),1.6f,17,-24,24,-27,14+drift,-30,19+drift,-33);
                V(Cream,dl,-13,-4,-12,4,29,6,30,-4,19,-7,-6,-7,-13,-4);
                E(White,8,-4,21,2.5f,1.35f);
                E(Gold,8,-6,9,2,1.1f);
                Arc(Ink,5.2f,21,-18,35,-24,32,-10,18,-10);
                Arc(Gold,2.8f,21,-18,35,-24,32,-10,18,-10);
                V(White,Mix(Cream,d,18),-6,-20,-5,0,22,-1,23,-20);
                E(PaleGold,8.5f,-20,14.5f,3.6f,1.5f);
                E(tea,8.5f,-20,12,2.2f);E(White,4,-20,3,.65f);
                Arc(Gold,1.6f,-5,-17,0,-14,17,-14,22,-17);
                Blossom(8,-12,4.5f,Ruby);E(d,15,-13,1.7f,1.3f);
            }
            void PetalBlade()
            {
                g.RotateTransform(23+flow*2);
                V(White,C(0x9bbddc),-3,-10,-2,-29,0,-50,9,-63,10,-59,9,-52,8,-47,
                    3,-34,4,-20,4,-10);
                B(Ice,0,-10,1,-29,3,-42,8,-56,5,-36,3,-29,3,-10);
                Arc(White,1.3f,-1,-16,-1,-33,4,-46,7,-54);
                Rod(ds,5,0,-9,0,14);
                for(int k=-6;k<14;k+=5){
                    Line(Pink,1.2f,-2.4f,k,2.4f,k+3);
                    Line(Pink,1.2f,2.4f,k,-2.4f,k+3);
                }
                E(Gold,0,-10,11,3.5f,1.8f);Blossom(0,-10,4.3f,Pink);
                E(Gold,0,15,4,2.6f,1.5f);
                float tip=11+flow*3;
                Arc(Ruby,1.6f,0,15,2,26,12,16,tip,23);
                E(Gold,tip,23,2,2);
                B(Ruby,tip,25,tip,31,tip+4,33,tip+8,34,tip+6,27,tip+2,25,tip,25);
                Glint(4,-41,4,White);
            }
            void MoonWand()
            {
                g.RotateTransform(16+flow*1.5f);
                Rod(Gold,3.4f,0,-37,0,37);
                Line(PaleGold,1,-.6f,-17,-.6f,34);
                Gem(0,38,4.2f,iris);
                V(PaleGold,Gold,7,-61,-8,-60,-21,-41,-5,-32,
                    5,-26,17,-35,17,-44,11,-36,4,-35,0,-40,-9,-48,0,-57,7,-61);
                Star(8,-48,7);
                E(White,-8,-44,1.3f,1.3f);Glint(-7,-53,4,Cream);
                Gem(0,-29,6.3f,d);
                P(Gold,-4,-24,0,-19,5,-24,0,-14);
                float w=12+flow*2;
                Arc(Gold,1.3f,14,-39,17,-39,w,-29,w,-22);Star(w,-19,3.8f);
                Glint(20,-52+flow,3.6f,PaleGold);
            }
            void RoyalStaff()
            {
                g.RotateTransform(15+flow);
                Rod(ds,4,0,-36,0,27);
                Line(Gold,1.6f,1,-35,1,26);Gem(0,28,4.6f,iris);
                for(int k=0;k<4;k++)Line(Gold,1.7f,-2,-13-k*4,2,-11-k*4);
                V(PaleGold,Gold,0,-29,-8,-30,-17,-35,-16,-48,
                    -11,-45,-4,-39,0,-39,7,-39,11,-45,16,-48,17,-35,8,-30,0,-29);
                P(Gold,-13,-42,-13,-55,-5,-48,0,-60,6,-48,13,-55,13,-41);
                Gem(0,-41,9,iris);E(White,-2,-43,1.8f,2.3f);
                Arc(Cream,1.8f,-12,-38,-4,-32,6,-32,12,-38);
                E(Gold,0,-28,5,2.4f,1.6f);Glint(8,-48,5,White);
            }
            void Marigolds()
            {
                g.RotateTransform(-flow*4);
                Color cane=C(0xc47a43),leaf=C(0x337852);
                Arc(Ink,5,-12,19,-11,-6,16,-7,20,18);
                Arc(Gold,2.5f,-12,19,-11,-6,16,-7,20,18);
                F(leaf,-8,22,-15,8,-1,13,2,22,13,14,26,7,19,23);
                F(C(0x8aca63),6,22,14,5,12,19,26,13,19,25);
                Blossom(5,15,7.5f,Gold);Blossom(-7,16,6.5f,Cream);
                Blossom(17,17,6.5f,C(0xff9654));Blossom(11,20,5.8f,White);
                V(Gold,cane,-15,21,-11,41,18,42,23,21);
                for(int i=0;i<5;i++)Line(cane,1.4f,-12+i*7,24,-6+i*5,31);
                Arc(PaleGold,1.5f,-10,29,-5,31,14,31,18,29);
                Rod(cane,3,-14,22,23,22);Line(Gold,1,-12,21,20,21);
                Ribbon(5,23,.29f,0,d);
            }
            void Lyre()
            {
                g.RotateTransform(12+flow*2);
                for(int k=0;k<5;k++){
                    float x=-5+4*k;
                    Line(PaleGold,1.15f,x,-33,x,-9);
                }
                Rod(Gold,3,-12,-33,18,-33);
                for(int k=0;k<5;k++)E(Cream,-5+4*k,-34,1.6f,1.6f,1);
                V(Gold,ds,-3,-5,-21,-19,-5,-31,-14,-39,-5,-43,1,-35,-6,-27,-12,-19,-2,-16,5,-13);
                V(PaleGold,ds,11,-5,30,-19,14,-31,23,-39,14,-43,8,-35,15,-27,21,-19,11,-16,4,-13);
                E(Gold,-11,-37,3,3,1.2f);E(Gold,20,-37,3,3,1.2f);
                V(dl,ds,-13,-13,-8,-18,14,-18,21,-13,20,5,-11,6,-13,-13);
                Arc(Gold,2,-12,-11,-4,-14,12,-14,20,-11);
                Gem(4,-9,5.5f,iris);
                float y=-31+flow*2;
                E(Gold,25,y,3.2f,2.3f,1);Line(Gold,2,28,y,28,y-10);
                Arc(Gold,2,28,y-10,30,y-9,32,y-9,32,y-6);
            }
            void HarbourAnchor()
            {
                g.RotateTransform(5+flow);
                Rod(ds,5,0,-13,0,25);
                Line(dl,1.4f,1,-13,1,20);
                using(var p=PenFor(Ink,6))g.DrawEllipse(p,-6,-24,12,12);
                using(var p=PenFor(Gold,3.5f))g.DrawEllipse(p,-6,-24,12,12);
                Rod(Gold,3,-11,-9,11,-9);
                E(Gold,-12,-9,2.2f,2.2f,1.4f);E(Gold,12,-9,2.2f,2.2f,1.4f);
                V(dl,ds,-12,13,-10,24,10,24,13,13,13,24,5,26,0,30,-4,26,-12,23,-12,13);
                P(Gold,-13,9,-6,15,-11,15,-15,19);
                P(Gold,15,8,8,15,13,15,17,19);
                Star(0,22,5.2f);
                Arc(Gold,1.7f,0,-16,14,-10,18,3,9,9);
                Arc(Gold,1.7f,9,9,1,14,-8,9,-8,15);
            }
        }
    }
}
