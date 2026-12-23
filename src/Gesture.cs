using System;
using System.Drawing;

namespace Luma
{
    // Pose channels for both figure styles. Motion is evaluated once per figure.
    internal struct Gesture
    {
        public float Walk,Direction,Swing,Reach,Shift,Bob,Lean,Nod,Turn,Hair,Skirt;
        float cycle;
        public float Wave,Wrist,Hello,Dance,Beat,Hop,Rest,Chase,Stretch;
        public int Action;
        const float Tau=(float)(Math.PI*2);
        static float Sin(float a){return (float)Math.Sin(a);}
        static float Cos(float a){return (float)Math.Cos(a);}
        static float Smooth(float p){p=Math.Max(0,Math.Min(1,p));return p*p*(3-2*p);}
        public static float To(float x,float target,float t){return x+(target-x)*t;}

        public Gesture(BuddyPose p,int mood,float idle):this(){
            Action=p.Action;
            Direction=p.Direction==0?1:p.Direction;
            Walk=p.Pace;
            float a=p.Cycle*Tau;
            if(Walk<=0 && p.Stride!=0 && Action==0){
                Walk=Math.Abs(p.Stride);
                a=(p.Stride>0?.25f:.75f)*Tau;
            }
            Swing=Sin(a)*Walk;
            // On the ground, the shoe travels backwards at constant speed.
            // In the air, it arcs forward and the toe uncurls just before contact.
            float t=cycle=a/Tau;
            Reach=(t<.5f?2*Smooth(t*2)-1:3-4*t)*Walk*Direction;
            float u=p.Phase;
            float env=Smooth(u*6)*Smooth((1-u)*6);
            float dance=u*Tau*3;
            Hello=Action==1?env:0;
            Wave=Hello*Sin(u*Tau*4);
            Wrist=Hello*Sin(u*Tau*4-.65f);
            Dance=Action==3?env:0;
            Beat=Dance*Sin(dance);
            Hop=Action==4?env*Math.Abs(Sin(u*Tau*1.5f)):0;
            Chase=Action==5?env:0;
            Stretch=Chase*Cos(u*Tau);
            Rest=Action==6?env:mood==2?1:0;
            float tilt=Action==2?Sin(u*Tau*.5f):0;
            Shift=-Swing*2.8f+Beat*4.4f+Stretch*3.8f;
            Bob=Walk*(1+1.6f*Cos(a*2))+Dance*(1.3f+2.3f*Cos(dance*2))+Rest*3.7f
                -Hop*2+idle*.65f;
            Lean=Direction*Walk*3+Swing*2.4f+Beat*8.4f+Stretch*8+Wave*2+tilt*3+Rest*3;
            Nod=Walk*Sin(a-.7f)*2.6f+Dance*Sin(dance-.55f)*7+tilt*12+Wave*3+Rest*6.5f+Stretch*6;
            Turn=Walk*Direction*3+Stretch*4+Beat*2;
            Hair=-Walk*Direction*3+Walk*Sin(a-1.2f)*3.8f-Dance*Sin(dance-.85f)*5-1.6f*Wave;
            Skirt=-Walk*Direction*2.3f+Walk*Sin(a-.9f)*4-Dance*Sin(dance-.65f)*6-2*Stretch;
        }
        // Local offsets for one foot in a front three-quarter view.
        public void Foot(int side,out float dx,out float up,out float pitch){
            float passing=Math.Max(0,side*Swing),tap=Math.Max(0,side*Beat);
            float t=side>0?cycle:(cycle+.5f)%1;
            float reach=(t<.5f?2*Smooth(t*2)-1:3-4*t)*Walk*Direction;
            dx=reach*10.3f+side*Dance*3+Beat*6+(side<0?-3:5)*Hop;
            up=passing*14.6f+tap*14+Hop*(side<0?9:17);
            pitch=passing*(14-Direction*reach*17)+tap*19+Hop*15;
        }
        // Project a two-link chain into the drawing plane. The bend hint picks
        // the elbow side, while the joint distance limits over-extension.
        public static PointF Elbow(float sx,float sy,float x,float y,float hintX,float hintY,float length){
            float u=x-sx,v=y-sy,dist=(float)Math.Sqrt(u*u+v*v);
            if(dist<.001f)return new PointF(hintX,hintY);
            float centerX=(x+sx)*.5f,centerY=(y+sy)*.5f;
            float nx=-v/dist,ny=u/dist;
            float preferred=(hintX-centerX)*nx+(hintY-centerY)*ny;
            float span=(float)Math.Sqrt(Math.Max(0,length*length-dist*dist*.25f));
            float bend=Math.Max(-span,Math.Min(span,preferred));
            return new PointF(centerX+bend*nx,centerY+bend*ny);
        }
    }
}
