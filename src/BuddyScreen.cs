using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace Luma
{
    internal sealed partial class Arcade
    {
        int roomId=-1;
        Bitmap room;
        int sceneBase,sceneAccent;
        string scenePhoto;
        public void Dispose(){
            Screen.Dispose();
            if(room!=null)room.Dispose();
        }
        static void Chip(Graphics g,RectangleF b,float r,Color c)
        {
            using(var path=new GraphicsPath())
            using(var brush=new SolidBrush(c)){
                path.AddArc(b.Left,b.Top,2*r,2*r,180,90);
                path.AddArc(b.Right-2*r,b.Top,2*r,2*r,270,90);
                path.AddArc(b.Right-2*r,b.Bottom-2*r,2*r,2*r,0,90);
                path.AddArc(b.Left,b.Bottom-2*r,2*r,2*r,90,90);
                path.CloseFigure();
                g.FillPath(brush,path);
            }
        }
        public static void DrawLook(Graphics g,BuddyLook look,int size,int frame,int mood,BuddyPose pose=default(BuddyPose))
        {
            if(look.Portrait>=0)Anime.Draw(g,look.Portrait,size,frame,mood,look.Hair,look.Clothes,look.Face,!look.NoProp,pose);
            else if(look.Sketch!=null)PixelPad.Draw(g,look.Sketch,size,frame,mood);
            else if(look.Pixel>=0)PixelCast.Draw(g,look.Pixel,size,frame,mood,look.Hair,look.Clothes,pose.Stride,pose.Action);
            else if(look.Girl<0)Sprites.Draw(g,look.Pet,size,frame,mood);
            else BuddyLook.PaintGirl(g,size,frame,mood,look.Outfit,look.Face<0?look.Girl:look.Face,pose);
        }
        static void Speech(Graphics g,string line,int color)
        {
            var info=new StringInfo(line);
            int len=info.LengthInTextElements;
            if(len<=17){
                Type(g,line,17,200,286,22,color,true);return;
            }
            int n=Math.Min(17,(len+1)/2);
            for(int j=n;j>=Math.Max(6,len-17);j--){
                if("，。！？、～…！".Contains(info.SubstringByTextElements(j-1,1))){n=j;break;}
            }
            if(n<len && "，。！？、～…".Contains(info.SubstringByTextElements(n,1)))n++;
            Type(g,info.SubstringByTextElements(0,n),17,192,286,18,color,true);
            Type(g,info.SubstringByTextElements(n),17,213,286,18,color,true);
        }
        void Pet(Graphics g,Settings cfg,int f)
        {
            BuddyLook look=cfg.Buddy.Look;
            string line=Life.VisibleLine(cfg);
            int m=Life.Mood;
            if(look.Room==Rooms.Names.Length)Skyline(g,f);
            else{
                bool useScene=look.Room==Rooms.Names.Length+1;
                Scene current=useScene?cfg.Current:null;
                int id=!useScene?0:current.Wallpaper>=0?-10-current.Wallpaper:current.Solid>=0?6+current.Solid:current.Blank?-2:current.Design;
                if(room==null || roomId!=look.Room || (useScene && (id!=sceneBase || current.Accent!=sceneAccent || current.Photo!=scenePhoto))){
                    if(room!=null)room.Dispose();
                    room=useScene?Art.Background(current):Rooms.Paint(look.Room);roomId=look.Room;
                    sceneBase=id;scenePhoto=useScene?current.Photo:null;sceneAccent=useScene?current.Accent:0;
                }
                g.DrawImageUnscaled(room,0,0);
                if(useScene && current.Shade>0)Art.Rect(g,Art.A(0,current.Shade*255/100),0,0,320,240);
            }
            if(look.Weather!=0)Effects.Draw(g,look.Weather,f,0xffc191,62);
            if(Life.Burst!=0)Effects.Draw(g,Life.Burst,f,0xffdd86,99);
            DrawVisitor(g,look,f,m,BuddyPose.Seconds);
            if(look.HideIdle && line.Length==0 && !Life.NewBadge)return;
            Color dark=Art.A(0x261c34,210);
            if(look.Scale>=140 || look.Feet>=0 && look.Feet-look.Scale<48){
                Chip(g,new RectangleF(7,6,112,21),8,dark);
                Type(g,cfg.FriendName,12,9,60,15,0xfff5f1,true);
                Type(g,"LV."+(1+cfg.Hearts/20).ToString("00"),74,10,40,13,0xffda8d);
            }else{
                Chip(g,new RectangleF(7,7,80,42),10,dark);
                Type(g,cfg.FriendName,11,10,72,18,0xfff5f1,true);
                Type(g,"LV."+(1+cfg.Hearts/20).ToString("00"),13,31,68,12,0xffda8d);
            }
            Chip(g,new RectangleF(248,7,65,25),10,dark);
            Type(g,DateTime.Now.ToString("HH:mm",CultureInfo.InvariantCulture),254,11,53,16,0xfff8ed);
            if(Life.NewBadge){
                Chip(g,new RectangleF(219,39,94,24),9,Art.A(0xffe195,248));
                Type(g,BuddyLife.Titles[Life.LastFind],225,43,82,15,0x422840,true);
            }
            Chip(g,new RectangleF(5,187,310,49),12,Art.A(0x211932,235));
            if(line.Length!=0)Speech(g,line,0xfff9f4);
            else{
                Type(g,cfg.Buddy.Quiet?"安静陪伴中":"今天也在这里",17,201,126,18,0xf4e5ef,true,false);
                for(int j=0;j<20;j++)Art.Rect(g,C(j<cfg.Hearts%20?0xffb5c9:0x625169),157+j*7,206,5,11);
            }
        }
    }
}
