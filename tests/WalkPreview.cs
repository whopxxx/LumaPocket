using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace Luma
{
    internal sealed partial class Arcade
    {
        public void WalkSample(Graphics g,BuddyLook look,int i){
            // Walk back to the initial mark to close the preview loop.
            walkTime=(i<84?i:120-i)/8d;lastTime=-1;
            DrawVisitor(g,look,i/2,0,0);
        }
    }

    internal static partial class WalkPreview
    {
        public static void Build(bool full=false){
            string path=full?"assets/fullbody.gif":"assets/walk.gif";
            var cfg=new Settings();
            var look=cfg.Buddy.Look;
            look.Room=1;
            if(full){look.DressAnime(0);look.Scale=176;}
            else{look.DressPixel(0);look.Hair=0;}
            using(var bg=Rooms.Paint(look.Room))
            using(var a=new Arcade())
            using(var indexed=new Bitmap(320,240,PixelFormat.Format8bppIndexed))
            using(var file=new BinaryWriter(File.Create(path))){
                for(int i=0;i<120;i++){
                    using(var g=Graphics.FromImage(a.Screen.Image)){
                        g.SmoothingMode=SmoothingMode.AntiAlias;
                        g.DrawImageUnscaled(bg,0,0);
                        a.WalkSample(g,look,i);
                        var bounds=a.BuddyBounds;
                        if(bounds.Left<0||bounds.Top<0||bounds.Right>320||bounds.Bottom>187)
                            throw new InvalidDataException("walk bounds");
                    }
                    Reduce(a.Screen.Image,indexed,i==0);Append(file,indexed,i==0,i%2==0?13:12);
                }
                file.Write((byte)59);
            }
            using(var gif=Image.FromFile(path)){
                if(gif.GetFrameCount(FrameDimension.Time)!=120)throw new InvalidDataException("bad frame count");
            }
        }
        // Sample the actual pose and figure renderers with matching clocks.
        public static void Duet(){
            var peach=new BuddyLook();
            var snow=new BuddyLook();
            peach.Dress(3);snow.DressAnime(3);
            using(var a=new Arcade())
            using(var indexed=new Bitmap(320,240,PixelFormat.Format8bppIndexed))
            using(var file=new BinaryWriter(File.Create("assets/duet.gif"))){
                for(int i=0;i<120;i++){
                    using(var g=Graphics.FromImage(a.Screen.Image)){
                        g.SmoothingMode=SmoothingMode.AntiAlias;
                        g.Clear(Art.C(0xfffbf7));
                        SamplePartner(g,peach,i,1);
                        SamplePartner(g,snow,i,-1);
                    }
                    Reduce(a.Screen.Image,indexed,i==0);Append(file,indexed,i==0,10);
                }
                file.Write((byte)59);
            }
            using(var gif=Image.FromFile("assets/duet.gif")){
                if(gif.GetFrameCount(FrameDimension.Time)!=120)throw new InvalidDataException("duet frame count");
            }
        }
        static void SamplePartner(Graphics g,BuddyLook look,int index,int sign){
            bool left=sign>0;
            int n=left?176:190,mid=left?82:238,tint=left?0xeea68a:0x7398d9;
            float phase=(index%30)/30f;
            int scene=index/30;
            float cx=mid+sign*13;
            BuddyPose pose;
            if(scene==0||scene==3){
                pose=BuddyPose.At(look,0,0);
                float t=phase*2;
                pose.Cycle=t-(int)t;
                pose.Pace=(float)Math.Sin(phase*Math.PI);
                pose.Direction=scene==0?sign:-sign;
                pose.Stride=pose.Pace*(float)Math.Sin(t*Math.PI*2)*pose.Direction;
                cx=mid-13*pose.Direction*(float)Math.Cos(phase*Math.PI);
            }else{
                int action=scene==1?(left?1:2):3;
                pose=BuddyPose.At(look,0,0,action,phase);
            }
            using(var b=new SolidBrush(Art.A(tint,30)))g.FillEllipse(b,mid-74,32,148,156);
            for(int i=0;i<5;i++){
                int x=i%2==0?mid-61:mid+61,y=41+i*33;
                float r=3.8f+1.8f*(float)Math.Cos(index*Math.PI/15+i);
                Art.Dot(g,Art.A(tint,117),x,y,r*.7f);
                Art.Line(g,Art.C(tint),1.2f,x-r,y,x+r,y);Art.Line(g,Art.C(tint),1.2f,x,y-r,x,y+r);
            }
            using(var b=new SolidBrush(Art.A(tint,58)))g.FillEllipse(b,cx-37,189,74,11);
            var s=g.Save();
            g.TranslateTransform(cx-n*.5f,201-n);
            pose.Paint(g,look,n,index*2/5,true);
            g.Restore(s);
            Renderer.Label(g,look.Title(),mid-60,207,120,16,Art.C(left?0x8b4548:0x3b4c73),"Microsoft YaHei UI",true);
        }
        static readonly Dictionary<int,byte> colors=new Dictionary<int,byte>();
        static readonly int[] palette=new int[256];
        static readonly byte[] bitmap=new byte[320*240],rgb=new byte[320*240*3];
        static readonly int[] pixels=new int[320*240];
        static void Reduce(Bitmap b,Bitmap dest,bool first)
        {
            var data=b.LockBits(new Rectangle(0,0,320,240),ImageLockMode.ReadOnly,b.PixelFormat);
            try{Marshal.Copy(data.Scan0,rgb,0,rgb.Length);}finally{b.UnlockBits(data);}
            for(int j=0;j<pixels.Length;j++)pixels[j]=rgb[j*3]+(rgb[j*3+1]<<8)+(rgb[j*3+2]<<16);
            if(first){
                colors.Clear();
                var top=pixels.GroupBy(c=>c).OrderByDescending(g=>g.Count()).Take(256).Select(g=>g.Key).ToArray();
                var p=dest.Palette;
                for(int j=0;j<top.Length;j++){
                    palette[j]=top[j];colors[top[j]]=(byte)j;
                    p.Entries[j]=Art.C(top[j]);
                }
                dest.Palette=p;
            }
            for(int j=0;j<pixels.Length;j++){
                byte index;int n=pixels[j];
                if(!colors.TryGetValue(n,out index)){
                    int best=int.MaxValue;
                    for(int k=0;k<256;k++){
                        int c=palette[k],x=(c&255)-(n&255),y=((c>>8)&255)-((n>>8)&255),z=(c>>16)-(n>>16);
                        int d=x*x+2*y*y+z*z;
                        if(d<best){index=(byte)k;best=d;}
                    }
                    colors[n]=index;
                }
                bitmap[j]=index;
            }
            data=dest.LockBits(new Rectangle(0,0,320,240),ImageLockMode.WriteOnly,dest.PixelFormat);
            try{Marshal.Copy(bitmap,0,data.Scan0,bitmap.Length);}finally{dest.UnlockBits(data);}
        }
        // Combine independent GDI+ GIF frames using a local palette on each frame.
        static void Append(BinaryWriter file,Bitmap b,bool first,int delay)
        {
            using(var frame=new MemoryStream()){
                b.Save(frame,ImageFormat.Gif);
                var bytes=frame.ToArray();
                int length=3*(2<<(bytes[10]&7)),p=13+length;
                if(first){
                    file.Write(Encoding.ASCII.GetBytes("GIF89a"));
                    file.Write(bytes,6,4);
                    file.Write(new byte[]{0x70,0,0,0x21,0xff,11});
                    file.Write(Encoding.ASCII.GetBytes("NETSCAPE2.0"));
                    file.Write(new byte[]{3,1,0,0,0});
                }
                while(bytes[p]==0x21){p+=2;while(bytes[p]!=0)p+=1+bytes[p];p++;}
                if(bytes[p]!=44)throw new InvalidDataException("GIF frame");
                file.Write(new byte[]{0x21,0xf9,4,4,(byte)delay,0,0,0});
                file.Write(bytes,p,9);
                file.Write((byte)(bytes[p+9]|128|(bytes[10]&7)));
                file.Write(bytes,13,length);
                file.Write(bytes,p+10,bytes.Length-p-11);
            }
        }
    }
}
