using System.Drawing;

namespace Luma
{
    internal static partial class Anime
    {
        sealed partial class Portrait
        {
            // Each garment pivots at the waist, leaving room for the walking cycle.
            float Drape { get { return flow*1.95f+move.Skirt; } }
            Color Lace { get { return Mix(Cream,dl,26); } }
            Color Velvet { get { return Mix(ds,Night,38); } }

            void Cape()
            {
                float w=Drape*1.65f;
                switch(id)
                {
                    case 0:
                        Arc(Ink,9,15,55,57,115,83+w,62,61+w,54);
                        Arc(h,5,15,55,57,115,83+w,62,61+w,54);
                        E(hl,60+w,53,5.5f,5.5f,1.8f);
                        Star(63+w,52,6);
                        break;
                    case 1:
                    case 2:
                    case 9:
                        Ribbon(w,43,id==1?1.06f:.91f,flow*5,id==2?dl:id==9?Gold:Mix(dl,White,30));
                        break;
                    case 3:
                        Pair(side=>{
                            float u=w*side;
                            V(dl,ds,14,10,31,44,18,78,54+u,91,
                                36+u,92,31+u,85,32+u,79,26,86,24,95,21+u,102,
                                7,76,15,28,14,10);
                            Arc(Ice,2.1f,20,37,24,62,22,81,45+u,89);
                            Glint(27+u*.4f,73,5,Cream);
                        });
                        break;
                    case 8:
                        Pair(side=>{
                            float u=w*side;
                            V(dl,ds,9,6,39,20,14,67,59+u,91,
                                47+u,103,33,103,20,105,5,81,13,42,9,6);
                            B(Mix(Cream,dl,66),18,20,33,57,18,81,54+u,92,
                                37,96,15,76,18,20);
                            Arc(Gold,2.8f,36,93,44,95,51+u,92,56+u,91);
                        });
                        break;
                    case 4:
                        // Fletching peeks out behind the shoulder opposite the hand-held bow.
                        foreach(int x in new[]{-38,-51})
                        {
                            Line(Ink,4,x,2,3,46);
                            Line(Gold,1.8f,x,2,3,46);
                            P(Ice,x+9,13,x-6,8,x-11,-3,x-5,1,x-3,-6,x+5,2);
                            Line(d,1.6f,x+6,9,x-4,0);
                        }
                        V(ds,d,-17,10,-21,43,-48,65,-61+w,72,-45,80,-10,75,21,50,22,31,11,9,-17,10);
                        Arc(Gold,2.3f,-55+w,71,-40,72,-19,67,-7,61);
                        break;
                    case 5:
                        V(ds,Velvet,-18,43,-29,69,-52,68,-55+w,93,
                            -24,101,28,104,57+w,91,51,76,27,67,18,43);
                        Arc(Gold,2.5f,-49,91,-17,98,12,99,51,90);
                        break;
                    case 6:
                        Line(Ink,10,-26,38,63,88);Line(Night,6,-26,38,63,88);
                        Line(Gold,8,60,86,63,88);
                        Line(Ruby,7,48,80,56,84);
                        V(Ruby,ds,20,15,45,10,51,39,72+w,18,66+w,38,50,36,41,35,31,32,26,25,20,15);
                        break;
                    case 10:
                        V(d,Velvet,-20,40,-24,78,-56+w,70,-46+w,97,
                            -50+w,82,-13,106,22,95,37,91,45,84,49+w,69,
                            33,77,36,54,14,39);
                        Arc(Gold,2,-44+w,88,-28,84,15,110,44+w,78);
                        break;
                    case 7:
                        V(ds,Night,-13,6,-19,50,-32,75,-57+w,85,
                            -42,102,25,111,62+w,93,33,81,25,34,13,6);
                        Arc(Gold,2,-51+w,85,-25,99,26,103,55+w,92);
                        for(int i=0;i<5;i++) Glint(32+5*i+w,88+i%2*4,3,Gold);
                        break;
                    case 11:
                        Pair(side=>{
                            float u=side*w;
                            V(d,Velvet,16,36,35,46,23,68,43+u,84,
                                31+u,82,24,91,20,100,9,87,8,66,16,36);
                            Arc(Gold,2.3f,20,93,23,86,31,82,36+u,81);
                        });
                        break;
                }
            }

            // Curved skirt panels are drawn over the legs. The waist seam stays fixed.
            void Bell(float width,float hem,Color top,Color baseColor,Color trim,bool lace)
            {
                if(lace)
                {
                    for(int i=-4;i<=4;i++)
                    {
                        float u=i/4f;
                        E(Cream,u*(width-3),hem-u*u*8,width/7,5,1.5f);
                    }
                }
                V(top,baseColor,-16,36,-31,45,-width+5,hem-24,-width,hem-9,
                    -width*.66f,hem+3,width*.6f,hem+3,width,hem-9,
                    width-5,hem-24,31,45,16,36);
                Pair(side=>{
                    float mid=width*.5f;
                    B(Mix(baseColor,Night,26),11,41,11,hem-13,mid,hem-10,mid+4,hem-3,
                        mid+1,hem-4,mid-7,hem-4,mid-10,hem-1,mid-5,hem-22,10,hem-24,11,41);
                    B(Mix(top,Cream,35),16,44,23,48,width-5,hem-17,width-9,hem-12,
                        width-14,hem-14,21,54,16,44);
                });
                Arc(trim,2.6f,-width+3,hem-13,-width*.62f,hem-3,width*.62f,hem-3,width-3,hem-13);
            }

            void Pleats(float w,float y,Color cloth,Color trim)
            {
                P(cloth,-16,36,-w,y-7,-w*.52f,y-2,0,y,w*.52f,y-2,w,y-7,16,36);
                Pair(side=>{
                    for(int j=1;j<=2;j++)
                    {
                        float x=(j-.37f)*w*.44f;
                        F(Mix(cloth,Night,40),6*j,39,x-4,y-j*2,x+2,y-j*2);
                        Line(Mix(cloth,White,34),2,6*j+2,45,x+5,y-j*3-7);
                    }
                });
                Arc(trim,2.8f,-w+4,y-11,-w*.47f,y-4,w*.47f,y-4,w-4,y-11);
            }

            void Bodice(Color color)
            {
                V(Mix(color,Cream,23),color,-8,3,-15,4,-21,8,-22,14,
                    -21,26,-17,28,-16,41,-5,44,5,44,16,41,
                    17,28,21,26,22,14,21,8,15,4,8,3);
                Pair(side=>{
                    B(Mix(color,Night,25),19,11,23,20,14,29,15,38,7,33,15,20,19,11);
                    Arc(Mix(color,Cream,65),2.1f,12,10,13,12,15,16,14,21);
                });
            }

            void Sash(Color color,Color trim)
            {
                V(Mix(color,White,14),color,-18,34,-8,36,7,36,18,34,
                    20,37,19,41,19,44,6,47,-6,47,-19,44,-19,41,-20,37,-18,34);
                Arc(trim,1.9f,-17,41,-9,43,7,43,17,41);
            }

            void Dress()
            {
                var lower=g.Save();
                g.TranslateTransform(0,37);
                g.RotateTransform(-Drape*.87f);
                g.TranslateTransform(0,-37);
                Skirt();
                g.Restore(lower);
                Jacket();
            }

            void Skirt()
            {
                switch(id)
                {
                    case 0:
                        Bell(45,83,d,ds,White,false);
                        Arc(dl,2,-42,75,-22,85,21,85,42,75);
                        Pair(side=>Glint(24,63,3.6f,Cream));
                        break;
                    case 1:
                        Bell(49,86,dl,d,White,true);
                        for(int i=-3;i<=3;i++)
                            E(Lace,i*11,73-i*i*.7f,8,6,1.4f);
                        Bell(39,73,White,dl,Cream,false);
                        Pair(side=>Glint(22,59,4,White));
                        E(Ruby,0,59,6,8,1);
                        F(C(0x43976a),-6,49,0,52,6,49,3,55,-3,55);
                        E(Cream,-2,58,1,1);
                        break;
                    case 2:
                        Bell(46,84,d,ds,Cream,true);
                        V(Cream,Lace,-14,40,-27,65,-13,67,0,66,14,67,23,62,14,40);
                        for(int i=-2;i<=2;i++)
                            E(Cream,i*6,65-i*i*.9f,3.9f,2.7f);
                        E(Ruby,0,55,5,5.8f,1.4f);
                        F(C(0x43976a),-6,48,0,50,6,48,3,53,-3,53);
                        E(Cream,-2,55,1,1);
                        break;
                    case 3:
                        Bell(45,97,White,dl,White,false);
                        Pair(side=>{
                            V(d,ds,2,39,23,48,14,71,38,88,35,55,23,47,18,38);
                            Arc(Ice,2.1f,9,44,20,60,17,68,34,82);
                            F(White,4,60,14,72,8,88,0,75);
                        });
                        Gem(0,58,5,iris);
                        Glint(0,76,5,Ice);
                        break;
                    case 4:
                        Pleats(35,74,Lace,Gold);
                        P(d,-20,41,-36,64,-18,59,-21,70,7,55,20,40);
                        Line(PaleGold,2.1f,-17,65,12,47);
                        P(dl,8,44,33,67,32,58,43,64,18,40);
                        Line(ds,1.7f,20,48,30,60);
                        break;
                    case 5:
                        Bell(54,99,d,Velvet,Gold,true);
                        for(int i=0;i<4;i++)
                        {
                            float y=62+9*i,w=11+4*i;
                            V(Cream,dl,-w+3,y-7,-w+1,y-4,-w,y-2,-w,y,
                              -w*.6f,y+5,w*.6f,y+5,w,y,w,y-2,w-1,y-4,w-3,y-7);
                        }
                        Pair(side=>{
                            V(d,ds,0,40,12,54,24,64,43,66,38,53,27,45,16,39);
                            Arc(PaleGold,2,5,42,16,55,23,58,38,62);
                            Blossom(29,62,7,side<0?Pink:Ruby);
                        });
                        break;
                    case 6:
                        Pleats(43,82,Velvet,PaleGold);
                        P(d,-18,40,-45,73,-28,80,-6,52);
                        P(d,7,42,28,80,45,73,18,39);
                        Blossom(-21,60,6,Pink);Blossom(-33,69,4,Cream);Blossom(29,67,5,Pink);
                        break;
                    case 7:
                        Bell(40,82,d,ds,dl,true);
                        V(ds,Velvet,-17,41,-28,59,14,69,44,83,34,56,24,47,17,40);
                        Arc(Gold,2.4f,-14,47,-8,60,19,66,39,78);
                        E(PaleGold,15,55,7,7);
                        E(ds,18,53,6,6);
                        Glint(-4,51,4,White);Glint(29,67,4,PaleGold);
                        break;
                    case 8:
                        Bell(42,94,Cream,Lace,Gold,false);
                        Pair(side=>{
                            V(d,ds,4,40,8,64,23,86,46,94,34,61,34,53,17,39);
                            Arc(Gold,2.7f,7,43,14,68,25,80,40,89);
                            Glint(26,69,5,PaleGold);
                        });
                        Line(Gold,2.4f,0,42,0,72);Gem(0,74,5,d);
                        break;
                    case 9:
                        Bell(44,84,dl,d,Gold,true);
                        Pair(side=>{
                            V(Cream,Lace,10,50,13,51,20,48,24,48,29,62,15,68,10,50);
                            Blossom(18,55,5,Gold);
                        });
                        Line(Cream,2,0,44,0,65);
                        break;
                    case 10:
                        Bell(49,89,White,Lace,ds,false);
                        for(int j=-5;j<=5;j++)
                        {
                            float x=j*7,y=84-j*j*.25f;
                            Line(Ink,1.3f,x*.62f,56,x,y);
                            if(j%3!=0)Line(Night,3.6f,x*.63f,59,x*.86f,y-5);
                        }
                        V(dl,d,-17,39,-37,54,-31,61,-45,76,-8,71,8,63,24,45,23,41,14,37,-17,39);
                        Arc(Gold,2.6f,-39,72,-13,68,5,62,21,45);
                        E(PaleGold,-18,59,4.3f,3.3f);
                        Line(PaleGold,2.1f,-14,58,-14,46);
                        F(PaleGold,-14,46,-7,48,-9,52,-14,49);
                        break;
                    case 11:
                        Pleats(42,81,Cream,d);
                        Pair(side=>{
                            P(ds,2,39,25,61,33,55,17,36);
                            Line(Gold,2.3f,7,43,25,58);
                        });
                        break;
                }
            }
            void Jacket()
            {
                Bodice(id==2||id==6||id==9?Cream:d);
                switch(id)
                {
                    case 0:
                        Pair(side=>{
                            P(Lace,5,3,22,9,17,21,0,15);
                            Line(ds,2,3,13,16,18);
                        });
                        Sash(Velvet,dl);
                        Ribbon(0,25,.74f,0,Mix(d,C(0xb15be7),54));
                        // Oversized gold jingle bell at the sailor collar.
                        E(Gold,0,28,9,13,Edge);
                        E(PaleGold,-1,25,7.5f,9);
                        E(Gold,0,30,7,8);
                        Arc(White,2.7f,-6,24,-6,20,0,17,4,22);
                        E(Ink,0,27,3,3.4f); Line(Ink,2.6f,0,27,0,40);
                        break;
                    case 1:
                        Pair(side=>{
                            E(Cream,13,11,10,8,1.7f);
                            E(White,8,14,7,5.5f);
                        });
                        Ribbon(0,15,.46f,0,d);
                        E(White,0,29,2.4f,2.4f,1.2f);
                        Sash(White,dl);
                        Ribbon(-11,41,.54f,-12,C(0x83c8dc));
                        Blossom(-10,40,5,White);
                        break;
                    case 2:
                        Pair(side=>{
                            P(d,8,2,22,8,20,16,1,22);
                            Line(White,2,3,18,18,13);
                        });
                        Ribbon(0,17,.69f,0,d);
                        Sash(ds,Gold);
                        E(Gold,0,40,5,4,2);
                        Blossom(13,40,6,Pink);
                        break;
                    case 3:
                        Pair(side=>{
                            P(Cream,0,20,9,2,22,10,16,20,12,15,9,25);
                            Line(Ice,2,4,18,12,6);
                            F(dl,3,37,10,26,16,21,11,37);
                        });
                        Gem(0,18,6,iris);
                        P(White,-18,32,0,38,18,32,17,41,0,48,-17,41);
                        Gem(0,41,5,d);
                        break;
                    case 4:
                        P(ds,-16,4,12,29,8,36,-21,12);
                        Line(Cream,2.5f,-14,8,9,30);
                        P(C(0x804a33),12,3,21,11,-11,39,-18,34);
                        Line(Gold,2,16,9,-13,35);
                        P(ds,-12,7,-21,3,-31,11,-23,23,-13,20,-5,14);
                        Line(Gold,2.5f,-27,12,-22,19);
                        Gem(-16,14,5,Gold);
                        Sash(C(0x8c5437),Gold);
                        Gem(5,40,6,Ice);
                        break;
                    case 5:
                        P(Velvet,-17,8,-6,5,0,11,7,5,18,8,10,39,0,47,-11,39);
                        Pair(side=>{
                            V(Cream,dl,0,12,12,0,17,3,23,11,15,10,12,21,0,12);
                            Line(Gold,1.8f,9,18,7,36);
                            Line(PaleGold,2,6,22,-6,28);
                            Line(PaleGold,2,6,28,-6,34);
                        });
                        Gem(0,13,4,Ruby);
                        Sash(Velvet,Gold);Blossom(0,42,8,Ruby);
                        break;
                    case 6:
                        P(d,-9,2,12,23,8,29,-17,6);
                        P(ds,8,2,17,7,-9,33,-16,27);
                        Line(Cream,2,11,6,-11,28);
                        Blossom(13,22,6,dl);
                        P(d,-19,28,18,27,19,44,-19,44);
                        Line(Gold,3,-17,35,17,35);
                        Ribbon(-12,39,.58f,-20,ds);
                        Blossom(-12,39,7,Pink);
                        break;
                    case 7:
                        V(d,Velvet,-11,2,-13,13,-27,9,-29,23,-14,24,-7,21,0,18,
                            7,21,14,24,29,23,27,9,13,13,11,2);
                        Pair(side=>{
                            Arc(Gold,2,0,16,8,19,15,22,25,20);
                            Glint(15,14,4,White);
                            Line(dl,2,8,23,2,36);
                        });
                        Star(0,17,7);
                        Sash(Velvet,Gold);
                        Gem(-7,40,5,iris);
                        break;
                    case 8:
                        Pair(side=>{
                            P(Cream,0,12,14,3,26,13,14,13,6,25);
                            Arc(Gold,2,0,15,8,13,15,10,18,10);
                            F(Gold,4,36,11,29,15,20,14,34);
                        });
                        Gem(0,15,6,iris);
                        P(Gold,-19,32,-6,36,0,31,6,36,19,32,15,41,0,47,-15,41);
                        Gem(0,39,5,d);
                        break;
                    case 9:
                        Pair(side=>{
                            Line(Ink,9,15,7,10,25);
                            Line(d,6,15,7,10,25);
                        });
                        P(d,-16,21,16,21,17,41,-17,41);
                        Pair(side=>E(Gold,10,25,2.6f,2.6f,1.2f));
                        Blossom(0,13,8,Gold);
                        Sash(ds,Gold);
                        Ribbon(12,41,.48f,10,Gold);
                        break;
                    case 10:
                        Pair(side=>{
                            P(Velvet,0,15,17,4,20,11,13,12,16,17,3,27);
                            Line(Gold,1.8f,1,21,17,6);
                        });
                        Arc(Cream,2,-12,5,-10,13,8,15,12,5);
                        Gem(0,13,4,iris);
                        Line(Gold,2.5f,0,22,0,36);
                        Sash(Night,Gold);
                        Ribbon(12,40,.54f,24,d);
                        Gem(12,41,4,Gold);
                        break;
                    case 11:
                        Pair(side=>{
                            P(Cream,0,21,11,3,22,10,13,12,16,16,2,25);
                            P(Gold,15,8,22,5,28,9,27,14,15,12);
                            Line(PaleGold,2,18,8,23,8);
                            E(Gold,8,25,2.1f,2.1f,1);
                            E(Gold,8,31,2.1f,2.1f,1);
                        });
                        Ribbon(0,21,.65f,0,ds);
                        Sash(Velvet,PaleGold);
                        P(Gold,-6,36,6,36,6,43,-6,43);
                        F(Velvet,-2,38,3,38,3,41,-2,41);
                        break;
                }
            }
        }
    }
}
