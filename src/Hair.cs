using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    internal static partial class Anime
    {
        sealed partial class Portrait
        {
            // Back lengths are tied to the head above the temple. The curl tips
            // lag behind the neck independently of the facial expression.
            void Tress(Color a,Color b,params float[] pts)
            {
                using(var path=Curve(pts)){
                    Fill(path,a,b,0);
                    using(var p=PenFor(outline,1.65f))g.DrawPath(p,path);
                }
            }
            void Rear()
            {
                bool cascade=id==0||id==1||id==3||id==5||id==7||id==8||id==10||id==14||id==16||id>=20;
                if(cascade||id==4){
                    Tress(hs,hd,-68,71,-67,115,-91,154,-83,207,-63,238,51,240,84,209,
                        97,174,72,126,69,71);
                }
                Tress(hs,hd,-76,86,-77,6,77,6,76,86,83,132,45,153,0,148,-45,152,-85,135,-76,86);
                Pair(side=>{
                    float w=(flow*2.4f+move.Hair*.6f)*side;
                    if(id==1||id==9||id==15||id==10){
                        E(hs,64,49,30,30,Edge);E(h,65,46,27,25);
                        Arc(hl,8,51,33,66,19,83,34,83,45);
                        if(id==1){
                            E(hs,65,51,16,16);E(Mix(hd,h,30),66,54,13,12);
                        }else {
                            Arc(outline,1.3f,51,28,62,40,79,41,78,66);
                            Arc(hs,2,58,25,70,38,86,36,85,62);
                            Arc(hl,3,58,34,64,41,70,41,74,51);
                        }
                    }
                    if(id==9||id==18||id==4&&side<0||id==17&&side>0){
                        Plait(w,id==4?79:68,id==18?5:6);
                    }else if(id==3||id==14||id==21){
                        Tress(h,hd,54,61,94,86,64,118,100+w,179,110+w,204,97+w,224,79+w,226,
                            83+w,220,83+w,217,81+w,212,78+w,227,48,226,44,217,66,185,50,109,54,61);
                        B(hl,69,101,58,175,98+w,173,92+w,205,88+w,185,56,171,69,101);
                        Arc(outline,1,73,91,69,176,117+w,164,99+w,212);
                        Arc(hs,2,56,117,50,165,79+w,183,70+w,211);
                        Arc(sheen,2.5f,81,161,85,171,91,176,93,181);
                    }else if(cascade || (id==2||id==19)&&side>0||id==6&&side<0){
                        var st=g.Save();
                        bool high=id==2||id==6||id==19;
                        g.TranslateTransform(0,high?-11:0);
                        if(id==0||high) {
                            Tress(hl,hs,42,82,60,18,115,50,104,93,100,116,80,127,69,135,
                                83,112,56,106,42,82);
                            Arc(sheen,4,76,58,89,59,101,78,97,89);
                        }
                        Curl(w);
                        g.Restore(st);
                    }else if(id==12){
                        Tress(h,hs,46,68,77,24,111,63,103,105,98,142,111+w,169,93+w,196,
                            94+w,182,91+w,182,89+w,177,89+w,193,79+w,207,65+w,213,
                            79+w,177,49,164,65,115,70,93,58,76,46,68);
                        B(hl,68,71,96,70,97,111,85,147,89,110,70,95,68,71);
                        Arc(sheen,4,82,65,94,72,97,81,98,89);
                        Arc(hd,1.4f,74,130,68,159,95+w,164,79+w,191);
                        Ribbon(73,74,.57f,side*20,d);
                    }else if(id==11||id==13||id==19||id==2||id==17){
                        Tress(h,hs,54,74,89,72,77,113,98+w,120,92,127,85,125,82,123,
                            86,139,77,153,56,153,67,146,57,142,45,139,50,128,55,95,54,74);
                        Arc(hl,3.4f,72,105,78,119,78,130,72,137);
                    }
                });
            }
            void Plait(float w,float x,int count)
            {
                for(int i=0;i<count;i++){
                    float y=115+i*16,xx=x+i*1.35f+w*i*.18f;
                    var st=g.Save();g.TranslateTransform(xx,y);g.RotateTransform(i%2==0?-28:28);
                    Tress(hl,hs,-1,-17,-20,-11,-18,11,0,19,20,8,16,-7,-1,-17);
                    Arc(hs,1.2f,-10,-8,-4,-1,6,0,8,9);Arc(sheen,3,-8,-6,-7,-4,-3,-2,-2,-1);
                    g.Restore(st);
                }
                float end=109+count*16,u=x+8+w;
                Tress(h,hs,u,end-3,u+10,end,u+23,end+19,u+4,end+21,u+7,end+14,u-11,end+19,u,end-3);
                Ribbon(u,end,.48f,20,d);
                if(id==9)Blossom(u,end,9,White);
            }
            void Curl(float w)
            {
                // Alternate the fall of the ringlets, keeping the roots fixed.
                float t=flow*2.6f+w;
                Tress(h,hd,50,74,103,61,118,112,93,132,
                    73,149,119+t,155,106+t,188,102+t,199,100+t,197,96+t,203,
                    112+t,222,77+t,247,53+t,222,37,207,74,19,50,74);
                Tress(h,hs,71,88,106,74,115,118,85,141,
                    62,161,99+t,167,101+t,190,105+t,215,76+t,231,56+t,214,
                    41+t,201,57+t,187,69+t,194,54+t,194,67+t,218,80+t,201,
                    96+t,181,33,176,51,135,59,118,84,108,71,88);
                B(hl,96,103,107,130,60,135,70,160,48,139,89,127,96,103);
                B(Color.FromArgb(110,hl),99,111,93,145,58,136,63,160,53,135,91,134,99,111);
                B(Color.FromArgb(140,hl),80+t,174,110+t,183,103+t,224,65+t,222,94+t,215,104+t,198,80+t,174);
                Arc(Color.FromArgb(160,sheen),2,85+t,213,92+t,210,98+t,201,97+t,192);
                B(hl,57,148,50,176,101+t,187,75+t,205,91+t,184,36,178,57,148);
                Arc(hd,1.4f,80,129,19,170,112+t,174,80+t,203);
                Arc(sheen,3,67,142,60,150,64,155,65,157);
                Arc(sheen,3,84+t,178,91+t,183,93+t,188,92+t,192);
                Arc(outline,1.25f,94,87,132,133,64,132,97+t,164);
                Arc(hl,2.3f,100,141,94,153,110+t,159,105+t,178);
                Arc(hl,2.5f,94+t,209,93+t,219,86+t,223,75+t,224);
            }
            void Locks()
            {
                // A few locks wrap around the cheeks. Leave the entire mouth visible.
                Pair(s=>{
                    float w=s*(flow*1.7f+move.Hair*.23f);
                    if(id==14||id==3){
                        Tress(hl,hs,49,48,79,56,75,111,83+w,158,
                            78+w,161,66+w,162,58+w,160,64,130,60,94,49,48);
                        B(h,63,66,74,100,63,134,69+w,152,60+w,141,63,97,63,66);
                        Arc(hd,1.15f,66,91,75,119,69,137,76+w,155);
                        Arc(sheen,2.4f,67,110,70,121,69,128,69,130);
                    }else{
                        float tip=(id==11||id==5||id==10||id==13)?41:46;
                        Tress(hl,hs,41,52,66,40,83,76,78,100,
                            76,118,63+w,135,tip+w,130,57+w,129,61,122,61,117,
                            58,122,51,122,49,122,68,111,53,75,41,52);
                        B(h,56,62,81,73,72,109,56,118,70,97,55,87,56,62);
                        B(sheen,69,82,81,91,70,115,61,117,70,107,74,96,69,82);
                        Arc(hd,1.15f,66,59,87,82,89,121,66+w,125);
                        Arc(hs,1.4f,65,86,67,92,66,104,64,106);
                        if(id==4||id==6||id==15||id==17) {
                            Arc(hd,1.15f,60,99,57,114,73,125,50+w,141);
                        }
                    }
                });
                if(id==4){
                    V(skin,Cream,-61,113,-65,105,-73,102,-100,97,-90,112,-74,119,-61,113);
                    B(shadow,-68,112,-74,112,-85,107,-90,102,-82,105,-75,103,-68,112);
                    Gem(-77,116,4,Gold);
                }
            }
            void Fringe()
            {
                bool blunt=id==3||id==7||id==14||id==18;
                bool swept=id==5||id==8||id==13||id==15||id==19||id==21;
                bool heart=id==2||id==9||id==1||id==6||id==17||id==20;
                // One continuous crown edge. Hair groups taper at different lengths
                // below it so the eyes and eyebrows read clearly on a small screen.
                var flip=g.Save();
                if(id==4||id==8||id==12||id==15||id==17||id==19)g.ScaleTransform(-1,1);
                float[] edge;
                if(blunt)edge=new float[]{
                    -57,73,-54,85,-51,88,-43,90,-36,90,-29,89,
                    -30,86,-28,76,-26,73,-26,79,-26,86,-24,89,
                    -12,90,3,89,10,88,10,82,14,77,14,68,
                    16,77,13,82,14,88,32,87,41,88,51,85,54,77,57,65,59,78};
                else if(swept)edge=new float[]{
                    -63,72,-59,90,-50,89,-54,79,-39,64,-20,53,
                    -27,70,-27,75,-36,82,-20,79,-12,65,-13,53,
                    7,59,10,95,49,86,41,84,35,78,33,71,44,83,47,81,55,79};
                else if(heart)edge=new float[]{
                    -59,70,-55,73,-60,88,-54,86,-34,81,-32,66,-29,82,-11,92,9,88,
                    0,85,-1,80,-4,74,4,82,11,85,18,85,27,84,29,73,28,62,
                    37,81,47,84,57,83};
                else edge=new float[]{
                    -59,75,-58,86,-53,93,-53,79,-43,77,-39,65,
                    -34,81,-23,88,-8,88,-16,82,-14,78,-17,73,
                    -9,87,1,95,17,98,9,88,22,79,21,65,
                    32,85,45,88,54,88,49,84,46,80,45,73};
                var pts=new float[20+edge.Length];
                float[] shell={78,90,83,42,33,18,4,24,-25,16,-82,40,-78,90};
                Array.Copy(shell,pts,14);Array.Copy(edge,0,pts,14,edge.Length);
                float[] last={64,83,70,95,78,90};
                Array.Copy(last,0,pts,pts.Length-6,6);
                var shade=g.Save();g.TranslateTransform(.4f,4.4f);
                B(Color.FromArgb(60,C(0xc35163)),pts);g.Restore(shade);
                using(var path=Curve(pts)){
                    var keep=g.Save();g.SetClip(path,CombineMode.Intersect);
                    Fill(path,hl,h,0);
                    B(Color.FromArgb(148,hs),-80,91,-54,71,-31,76,-41,65,-18,84,42,55,72,71,
                      76,76,83,96,81,107,-18,112,-74,108,-80,91);
                    B(Color.FromArgb(190,h),-61,92,-46,68,-27,81,-37,60,-18,88,-3,65,22,69,
                      24,84,37,65,47,67,34,65,76,103,41,90,1,91,-1,95,-14,85);
                    Arc(Color.FromArgb(140,sheen),3,-60,55,-44,35,-23,28,-12,28);
                    Arc(hl,3,20,32,46,42,64,63,66,79);
                    if(blunt){
                        for(int i=-2;i<=2;i++){
                            float u=i*18;
                            Arc(Mix(hd,h,35),1.2f,u*.24f,28,u,43,u+4,75,u,92);
                            Arc(hl,2.4f,u*.24f+6,39,u+3,50,u+8,75,u+4,82);
                        }
                    }else if(swept){
                        Arc(outline,1.3f,-13,54,-1,20,44,52,56,81);
                        Arc(hs,1.6f,-12,53,15,35,25,78,45,83);
                        B(hl,-10,26,-35,40,-52,67,-55,80,-44,60,-21,58,-10,26);
                        Arc(hd,1.4f,-15,31,-27,42,-22,63,-40,83);
                    }else if(heart){
                        Arc(outline,1.2f,4,26,-25,38,-25,76,8,89);
                        Arc(hs,1.2f,6,28,22,37,22,52,28,65);
                        Arc(hd,1.25f,5,26,-30,34,-32,73,-52,82);
                        Arc(hl,3,-11,46,-14,54,-10,69,-4,72);
                        Arc(outline,1.3f,-40,51,-46,67,-38,83,-5,87);
                    }else{
                        Arc(hd,1.2f,0,26,-24,41,-24,77,12,95);
                        Arc(hs,1.35f,4,29,21,44,4,70,12,86);
                        Arc(hd,1.15f,13,30,16,42,31,75,50,86);
                        Arc(hd,1.15f,-9,29,-21,39,-41,60,-37,85);
                        Arc(hl,3,-26,43,-36,60,-29,74,-21,79);
                    }
                    // Curved and broken patches of reflected sky rather than hairline stripes.
                    Color gloss=Color.FromArgb(172,sheen);
                    B(gloss,-61,61,-57,54,-45,43,-31,42,-38,47,-40,52,-43,54,-51,56,-57,59,-61,61);
                    F(gloss,-38,53,-32,44,-26,43,-29,50);
                    B(gloss,-19,44,-11,46,-2,45,3,40,3,51,-11,55,-15,51,-18,49,-19,48,-19,44);
                    F(gloss,6,40,12,41,14,48,6,49);
                    B(gloss,26,45,32,44,49,51,53,60,45,56,36,55,32,55);
                    E(sheen,-61,66,2,3);E(sheen,54,61,2,2);
                    Arc(Color.FromArgb(100,White),1.55f,-61,60,-45,29,-29,36,-10,25);
                    Arc(Color.FromArgb(90,White),1.45f,15,28,38,36,45,62,68,68);
                    Arc(Color.FromArgb(127,hl),1.6f,-64,74,-53,57,-56,49,-28,32);
                    g.Restore(keep);
                    using(var p=PenFor(outline,1.45f))g.DrawPath(p,path);
                }
                Arc(outline,1.18f,1,24,16,22,43,18,65,54);
                Arc(hd,1.15f,-30,32,-60,37,-71,76,-81,87);
                if(!blunt && id!=5 && id!=13 && id!=11 && id!=8 && hat!=11 && hat!=2 && hat!=7 && hat!=8 && hat!=5){
                    float dx=flow*4+move.Hair*.64f;
                    Tress(hl,hs,2,27,-24,2,26+dx,-1,30+dx,21,19+dx,7,-6,13,2,27);
                    Arc(sheen,2,0,15,1,11,8,8,14,9);
                }
                g.Restore(flip);
            }
        }
    }
}
