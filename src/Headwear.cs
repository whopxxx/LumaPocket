using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    // Front and back passes share the same facial rig in both wardrobes.
    internal static partial class Anime
    {
        sealed partial class Portrait
        {
            public void HairLayer(Gesture value,bool front)
            {
                move=value;action=value.Action;
                if(front){Face();Locks();Fringe();}
                else Rear();
            }
            void Jewellery()
            {
                switch(id){
                    case 0:
                        Pair(s=>{
                            float twitch=(expressionFrame>28&&expressionFrame<37 ? (float)Math.Sin((expressionFrame-28)*Math.PI/4):0)*s;
                            float x=77+twitch*3,y=15+twitch*3+flow*1.4f;
                            Tress(hl,hs,26,32,46,20,66,14,x,y,83,33,81,58,70,68,59,44,40,36,26,32);
                            B(Mix(Pink,h,49),38,32,49,26,60,22,x-7,y+8,75,31,72,44,69,56,62,46,54,38,38,32);
                            B(Cream,49,37,55,38,58,34,64,30,63,35,62,35,62,38,65,37,68,36,70,35,68,45,65,48,66,53,58,42,54,41,49,37);
                            Arc(sheen,2,42,27,57,21,61,19,70,18+s*flow);
                            Ribbon(77,65,.72f,22,d);E(Gold,76,67,6,6,1.3f);E(PaleGold,74,65,2,2);
                        });
                        break;
                    case 1:
                        Pair(s=>{Ribbon(69,69,.63f,s*21,d);Blossom(70,66,7,Cream);});
                        for(int k=0;k<9;k++){
                            float x=(k-4)*13;
                            float y=31+x*x*.008f;
                            E(Cream,x,y,9,7.5f,1.2f);
                            Arc(Pink,1.5f,x-5,y+1,x-3,y-3,x+3,y-3,x+5,y+1);
                        }
                        Blossom(-40,53,12,Pink);Blossom(-55,59,8,White);break;
                    case 2:
                        Ribbon(63,45,1.23f,24,d);
                        Gem(63,45,9,Ruby);break;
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
                        Ribbon(-67,57,.86f,-22,d);Blossom(-70,55,17,Pink);Blossom(-50,44,11,Cream);Blossom(-78,76,9,Cream);
                        Line(Gold,2,-79,64,-85+flow,97);Gem(-85+flow,97,6,d);break;
                    case 7:
                        // The tip trails the brim. The pendant hangs on the outside of the hair.
                        float bend=flow*3+move.Hair*.6f;
                        V(d,ds,-68,55,-45,25,6,5,39,11,69,16,58,37,81+bend,27,
                            81+bend,40,62,46,52,40,53,53,62,57,68,69,36,55,-20,42,-68,55);
                        B(dl,-42,38,-28,19,23,7,42,16,18,16,-3,23,-42,38);
                        Arc(ds,2.1f,33,32,50,28,53,38,60,38);
                        V(d,ds,-101,77,-99,28,-38,33,-4,44,46,52,103,53,101,94,
                            99,118,78,122,75,106,87,71,16,65,-32,62,-92,58,-66,93,-92,92,-100,91,-101,83,-101,77);
                        Arc(dl,2.8f,-97,64,-72,24,20,64,62,66);
                        Arc(hl,2,-97,76,-102,103,-79,83,-81,73);
                        Ribbon(41,53,.91f,13,Mix(d,hs,41));Star(41,53,17);
                        Glint(-19,32,6,PaleGold);Glint(-8,25,3,Cream);
                        Line(Gold,2,80+bend,29,85+bend,61);Star(85+bend,62,8);break;
                    case 8:
                        var crown=g.Save();
                        g.TranslateTransform(-29,40);g.RotateTransform(-19);
                        V(PaleGold,Gold,-25,6,-33,-24,-33,-25,-19,-10,-12,-15,-5,-13,0,-23,6,-13,12,-12,17,-9,30,-29,30,-19,24,6,5,4,-11,4,-25,6);
                        Gem(0,-6,9,iris);
                        Pair(s=>{Gem(19,-5,4,d);E(Gold,29,-19,3.5f,3.5f,1.4f);});
                        Arc(hl,2,-23,2,-14,0,14,0,23,3);g.Restore(crown);
                        Pair(s=>{Ribbon(77,110,.67f,16,d);Gem(66,139,7,iris);});break;
                    case 9:
                        Blossom(-55,65,16,White);Blossom(-70,71,9,Cream);
                        Blossom(63,61,15,White);Blossom(50,71,8,White);
                        Arc(d,6,-56,52,-18,19,22,24,59,50);
                        for(int j=0;j<6;j++){float x=-37+j*15;E(Cream,x,34+x*x*.007f,3,3,1);}
                        break;
                    case 10:
                        V(ds,Night,63,74,72,33,84,29,91,25,99,49,96,60,63,74);
                        V(d,ds,65,74,82,46,100,43,109,46,103,74,84,85,65,74);
                        Arc(Gold,2,60,80,85,59,83,46,90,32);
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
