using System;
using System.Drawing;

namespace Luma
{
    internal static partial class Chibi
    {
        sealed partial class Painter
        {
            // Each piece uses the wardrobe colours, so both sets can be mixed
            // with earlier haircuts and outfits. The tail belongs to the coat.
            void FestivalCoat()
            {
                if(dress==8){
                    Shape(ds,-17,117,-31,118,-33,129,-23,135,-32,148,-31,162,-32,166,
                        -17,173,18,173,32,166,31,156,30,146,22,132,31,122,27,116,17,117);
                    Shape(d,-16,117,-30,134,-23,145,-29,159,-20,167,18,167,29,159,
                        22,144,27,132,16,117,10,120,-10,120,-16,117);
                    Tint(Cream,-14,124,-18,139,-11,142,-17,159,-8,165,8,165,17,159,11,142,18,139,14,124);
                    Both(side=>{
                        Stroke(Ice,2,-18,148,-20,152,-21,156,-24,156);
                        E(White,21,154,1.9f,1.9f);E(Cream,23,149,1.1f,1.1f);
                        Shape(dh,0,128,5,131,15,127,21,121,22,130,16,137,7,135);
                    });
                    Bow(0,131,.78f,0,Gold);
                    Line(ds,1.7f,0,137,0,162);
                    E(d,0,145,2,2);E(d,0,153,2,2);
                    return;
                }
                Skirt(Mix(dh,Cream,.38f));
                Shape(Cream,-16,116,-23,127,-16,142,-28,155,-22,161,-6,158,1,152,
                    9,160,23,160,29,155,14,141,24,126,16,116);
                Both(side=>{
                    Stroke(d,5,side*14,124,side*10,131,-side*6,137,-side*12,141);
                    Stroke(Gold,1.8f,2,149,10,155,21,158,26,154);
                    Flower(22,164,3.2f,Cream);
                });
                Poly(ds,-19,136,19,136,20,146,-20,146);
                Line(Gold,2,-18,141,18,141);Flower(9,142,7,Cream);
                Stroke(d,2.6f,12,146,14,149,16,155,15,161);
                E(Gold,15,162,2.4f,2.7f);
            }
            void JellyHat()
            {
                float drift=Drift();
                Color jelly=Mix(h,Ice,.46f),rim=Mix(d,Black,.18f);
                Both(i=>{
                    float dx=i*drift;
                    Stroke(Ink,7,51,55,81,76,53+dx,89,71+dx,108);
                    Stroke(jelly,4,51,55,81,76,53+dx,89,71+dx,108);
                    E(Cream,71+dx,108,5,5,1.6f);E(Ice,71+dx,109,3,3);
                    Stroke(dh,2.7f,61,59,79,65,69+dx,81,78+dx,87);
                    Spark(78+dx,89,5,Cream);
                });
                Shape(jelly,-67,60,-66,30,-36,19,0,19,38,19,63,31,67,60,
                    64,74,50,74,42,56,23,39,-23,39,-42,56,-46,71,-65,74,-67,60);
                Tint(h,-65,59,-51,42,-34,30,0,36,26,39,55,37,65,60,56,73,49,68,39,53,22,43,-25,43,-44,59,-50,68,-60,68,-65,59);
                Stroke(Cream,5.8f,-47,39,-43,34,-34,31,-30,31);E(White,-22,29,3.2f,2.6f);
                Both(i=>{
                    E(rim,9,36,2.7f,3.8f);E(White,8,35,1,1);
                    E(Blush,15,39,3.3f,1.8f);
                    Stroke(rim,1.9f,0,38,1,40,3,40,4,38);
                });
                Star(49,55,11,Gold);Spark(50,53,5,Cream);
            }
            float Drift(){return sway*3+move.Hair*.5f;}
            void Antlers()
            {
                Color jade=Mix(d,Ice,.54f);
                Both(i=>{
                    var s=g.Save();
                    g.TranslateTransform(44,49);
                    g.RotateTransform(8+Drift()*i*.6f);
                    Shape(jade,-5,5,-10,-6,5,-10,1,-26,2,-33,8,-31,9,-25,
                          11,-19,9,-15,8,-13,14,-14,19,-19,23,-22,28,-22,28,-16,23,-12,
                          17,-5,7,-8,6,3);
                    Stroke(Cream,2,2,0,-1,-5,9,-12,5,-25);
                    Stroke(d,2,5,0,5,-8,17,-5,21,-14);
                    Line(Gold,3,-4,-1,6,2);g.Restore(s);
                    Shape(Cream,54,76,60,71,68,71,79,62,78,77,68,85,56,84);
                    Tint(Blush,57,78,65,73,69,76,74,69,71,80,64,81,57,78);
                    Line(Gold,1.6f,62,82,62+Drift()*.5f,98);E(d,62+Drift()*.5f,99,3,4,1.1f);
                });
                Flower(48,54,10,dh);Flower(37,49,6,Cream);Bow(-48,54,.52f,-30,d);
            }
            void CloudTail()
            {
                float s=Drift();
                Stroke(Ink,16,13,163,38,186,75+s,172,65+s,151);
                Stroke(d,12,13,163,38,186,75+s,172,65+s,151);
                Stroke(dh,4,19,168,34,180,64+s,169,62+s,154);
                var keep=g.Save();g.TranslateTransform(65+s,151);g.RotateTransform(s*3);
                Shape(Cream,0,6,-9,-2,-8,-6,-14,-13,-4,-13,0,-9,1,-4,2,-10,8,-12,12,-16,15,-3,10,2,0,6);
                Line(Gold,4,-4,4,6,2);g.Restore(keep);
            }
        }
    }
}
