using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;

namespace Luma
{
    internal static class FullBodyCheck
    {
        // These names and indices are the serialized portrait choices from v3.1.
        static readonly string[] Legacy = {
            "星砂猫铃","棉花糖云","草莓汽泡","雪夜琉璃","青羽弓手","蔷薇茶会",
            "绯樱剑姬","墨蓝占星师","月桂女王","金盏少女","紫檀乐师","白潮船长"
        };
        static readonly int[] Tint = {
            0x9274cb,0xd7847c,0xe36280,0x5a86c5,0x389a92,0xb95172,
            0xcb576c,0x666cbc,0x548fac,0xd79242,0x985fae,0x538ec7
        };
        static readonly int[] ChibiTint={
            0xdf7290,0xc4824c,0xc75269,0xdb815c,0x7763b0,0x39a89c,0xe68f9c,0x549de0,0x597ff2,0x2fbfa2
        };
        static readonly int[] Room = {1,0,3,6,2,4,3,4,7,5,6,7};

        static void Require(bool ok,string message)
        {
            if(!ok)throw new InvalidDataException("Full body: "+message);
        }

        static void CheckSaves()
        {
            Require(Anime.Names.Length==Legacy.Length,"portrait count");
            var json=new JavaScriptSerializer();
            for(int i=0;i<Legacy.Length;i++){
                // Deliberately omit motion and any future fields. Do not read a live profile.
                var old=json.Deserialize<BuddyLook>("{\"Portrait\":"+i+",\"Face\":"+(i%6)+
                    ",\"Hair\":8,\"Clothes\":7,\"Scale\":162,\"Room\":"+Room[i]+
                    ",\"Girl\":-1,\"Pixel\":-1,\"Outfit\":[0,0,1,0,0]}");
                Require(old.Valid() && old.Title()==Legacy[i] && !old.NoProp,"legacy name or ID "+i);
                var book=new BuddyBook{Look=old};
                book.Slots[2]=old.Copy();
                var copy=json.Deserialize<BuddyBook>(json.Serialize(book));
                copy.Normalize(0);
                foreach(var look in new[]{copy.Look,copy.Slots[2]})
                    Require(look!=null && look.Valid() && look.Portrait==i && look.Face==i%6 &&
                        look.Hair==8 && look.Clothes==7 && look.Room==Room[i] && look.Scale==162,
                        "legacy outfit or slot "+i);
            }
            var plain=json.Deserialize<BuddyLook>("{\"Girl\":2,\"Room\":1,\"Scale\":162}");
            Require(plain.Valid() && plain.Portrait==-1 && plain.Girl==2,"pre-portrait save");
        }

        static GraphicsPath Card(int w,int h,int r)
        {
            var path=new GraphicsPath();
            int d=2*r;
            path.AddArc(0,0,d,d,180,90);path.AddArc(w-d,0,d,d,270,90);
            path.AddArc(w-d,h-d,d,d,0,90);path.AddArc(0,h-d,d,d,90,90);
            path.CloseFigure();
            return path;
        }

        static void Star(Graphics g,float x,float y,float r,Color c)
        {
            using(var path=new GraphicsPath())
            using(var brush=new SolidBrush(c)){
                for(int j=0;j<4;j++){
                    double a=j*Math.PI/2;
                    float u=(float)Math.Cos(a),v=(float)Math.Sin(a);
                    path.AddBezier(x+r*u,y+r*v,x+.2f*r*u,y+.2f*r*v,x-.2f*r*v,y+.2f*r*u,x-r*v,y+r*u);
                }
                g.FillPath(brush,path);
            }
        }

        static void DrawCard(Graphics g,int i,bool chibi)
        {
            int color=chibi?ChibiTint[i]:Tint[i];
            using(var card=Card(256,300,22))
            using(var colors=new LinearGradientBrush(new Rectangle(0,0,256,300),
                Art.A(color,64),Art.A(color,11),79f)){
                g.FillPath(Brushes.White,card);
                g.FillPath(colors,card);
            }
            using(var b=new SolidBrush(Color.FromArgb(91,Color.White)))g.FillEllipse(b,23,26,210,210);
            using(var p=new Pen(Color.FromArgb(163,Color.White),1.6f))g.DrawArc(p,17,20,222,222,199,133);
            using(var b=new SolidBrush(Art.A(color,40)))g.FillEllipse(b,68,237,120,13);
            using(var b=new SolidBrush(Art.A(color,39)))g.FillEllipse(b,92,240,72,7);
            Star(g,219,51,12,Color.White);
            Star(g,230,67,5,Art.A(color,150));
            Star(g,29,200,9,Color.White);
            Star(g,20,186,4,Art.A(color,147));
            Art.Dot(g,Color.White,36,179,2.4f);
            Art.Dot(g,Art.A(color,95),216,73,2);
            Renderer.Label(g,(i+1).ToString("00"),14,15,30,15,Art.A(color,228),"Consolas",true);
            var state=g.Save();
            g.TranslateTransform(5,5);
            var look=new BuddyLook();
            if(chibi)look.Dress(i);else look.DressAnime(i);
            new BuddyPose().Paint(g,look,246,6,true);
            g.Restore(state);
            Star(g,59,273,5,Art.A(color,185));
            Star(g,197,273,5,Art.A(color,185));
            Renderer.Label(g,chibi?Chibi.Names[i]:Anime.Names[i],67,261,122,24,Art.C(0x423753),"Microsoft YaHei UI",true);
        }

        static void Portraits(bool chibi)
        {
            const int gap=12;
            int count=chibi?Chibi.Names.Length:Legacy.Length,cols=chibi?5:4;
            using(var sheet=new Bitmap(cols*(256+gap)+gap,(count/cols)*(300+gap)+gap))
            using(var g=Graphics.FromImage(sheet)){
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.Clear(Art.C(0xfffcf8));
                for(int i=0;i<count;i++){
                    var state=g.Save();
                    g.TranslateTransform(gap+i%cols*(256+gap),gap+i/cols*(300+gap));
                    DrawCard(g,i,chibi);
                    g.Restore(state);
                }
                sheet.Save(chibi?"assets/chibi.png":"assets/portraits.png",ImageFormat.Png);
            }
        }

        static void RoomSheet()
        {
            var settings=new Settings();
            var look=settings.Buddy.Look;
            look.Motion=2;look.Scale=162;
            const int gap=8;
            using(var arcade=new Arcade())
            using(var sheet=new Bitmap(4*(320+gap)+gap,3*(240+gap)+gap))
            using(var g=Graphics.FromImage(sheet)){
                g.Clear(Art.C(0xfffcf8));
                for(int i=0;i<Legacy.Length;i++){
                    look.DressAnime(i);look.Room=Room[i];
                    Require(look.Valid(),"room outfit "+i);
                    // Use the production room and visitor compositor without time-dependent HUDs.
                    using(var room=Rooms.Paint(look.Room))
                    using(var canvas=Graphics.FromImage(room)){
                        canvas.SmoothingMode=SmoothingMode.AntiAlias;
                        arcade.DrawVisitor(canvas,look,6,0,0);
                        Rectangle b=arcade.BuddyBounds;
                        Require(b.Width==162 && b.Height==162 && b.Left>=0 && b.Top>=0 &&
                            b.Right<=320 && b.Bottom<=187,"room bounds "+i);
                        g.DrawImageUnscaled(room,gap+i%4*(320+gap),gap+i/4*(240+gap));
                    }
                }
                sheet.Save("assets/fullbody-rooms.png",ImageFormat.Png);
            }
        }

        // Paint into a larger surface so that clipped ears, fingers and shoes are detectable.
        static int Sample(Bitmap tile,int[] pixels,BuddyLook look,int size,BuddyPose pose,int frame)
        {
            int pad=(tile.Width-size)/2;
            using(var g=Graphics.FromImage(tile)){
                g.Clear(Color.Transparent);
                g.TranslateTransform(pad,pad);
                pose.Paint(g,look,size,frame,true);
            }
            int w=tile.Width;
            var bits=tile.LockBits(new Rectangle(0,0,w,w),ImageLockMode.ReadOnly,tile.PixelFormat);
            try{Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);}
            finally{tile.UnlockBits(bits);}
            int x0=w,y0=w,x1=-1,y1=-1,hash=0;
            for(int y=0,k=0;y<w;y++)for(int x=0;x<w;x++,k++){
                int pixel=pixels[k];
                if((uint)pixel>>24<32)continue;
                if(x<x0)x0=x;if(x>x1)x1=x;if(y<y0)y0=y;if(y>y1)y1=y;
                hash=unchecked(hash*31+pixel+k);
            }
            if(x0<pad || y0<pad || x1>=pad+size || y1>=pad+size || y1-y0<size*.65 || x1-x0<size*.25)
                throw new InvalidDataException(string.Format("Full body: {0} size {1}, action {2}, stride {3}, frame {4}, cycle {9}, phase {10}, bounds ({5},{6})..({7},{8}), outfit [{11}]",
                    look.Title(),size,pose.Action,pose.Stride,frame,x0-pad,y0-pad,x1-pad,y1-pad,pose.Cycle,pose.Phase,string.Join(",",look.Outfit)));
            return hash;
        }

        static void CheckPoses()
        {
            var look=new BuddyLook{Motion=2};
            foreach(int size in new[]{54,162,240}){
                var unique=new HashSet<int>();
                int w=size+56;
                int[] pixels=new int[w*w];
                using(var tile=new Bitmap(w,w,PixelFormat.Format32bppArgb)){
                    for(int i=0;i<Legacy.Length;i++){
                        look.DressAnime(i);
                        int idle=Sample(tile,pixels,look,size,new BuddyPose(),6);
                        Require(unique.Add(idle),"duplicate drawing "+i);
                        int left=Sample(tile,pixels,look,size,new BuddyPose{Stride=-1},6);
                        int right=Sample(tile,pixels,look,size,new BuddyPose{Stride=1},6);
                        Require(left!=right,"walk stride unchanged "+i+" at "+size);
                        for(int action=1;action<=6;action++){
                            var pose=BuddyPose.At(look,0,0,action,.42f);
                            Require(Sample(tile,pixels,look,size,pose,6)!=idle,"unchanged gesture "+action+" on "+i);
                        }
                        if(size==162){
                            var wave=new BuddyPose{Action=1,Mood=1,Phase=.0625f};
                            int start=Sample(tile,pixels,look,size,wave,8);
                            wave.Phase=.1875f;
                            Require(Sample(tile,pixels,look,size,wave,8)!=start,"wrist movement "+i);
                            look.Hair=8;look.Clothes=7;look.Face=i%6;
                            int styled=Sample(tile,pixels,look,size,new BuddyPose(),6);
                            Require(styled!=idle,"unchanged outfit "+i);
                            look.NoProp=true;
                            Require(Sample(tile,pixels,look,size,new BuddyPose(),6)!=styled,"unchanged prop "+i);
                            Sample(tile,pixels,look,size,new BuddyPose(),17);
                            look.NoProp=false;
                        }
                    }
                }
            }
        }

        static BuddyPose Walk(float cycle,int direction)
        {
            return new BuddyPose{Pace=1,Cycle=cycle,Direction=direction,
                Stride=(float)Math.Sin(cycle*Math.PI*2)*direction};
        }

        // Fixed frame, tilt and lift isolate the joints from head motion and idle bobbing.
        static int LimbHash(int[] pixels,int w,int size,bool shoes)
        {
            int pad=(w-size)/2,hash=0;
            int top=shoes?size*86/100:size*48/100,bottom=shoes?size:size*82/100;
            for(int y=top;y<bottom;y++)for(int x=0;x<size;x++){
                if(!shoes && Math.Abs(x-size/2)<size*13/100)continue;
                hash=unchecked(hash*31+pixels[(y+pad)*w+x+pad]);
            }
            return hash;
        }

        static void CheckParts(Bitmap tile,int[] pixels,BuddyLook look,int size,int idle)
        {
            string name=look.Title();
            int[] choices={Chibi.HairNames.Length,Chibi.DressNames.Length,Chibi.HatNames.Length,
                Chibi.HairColors.Length,Chibi.DressColors.Length};
            for(int slot=0;slot<choices.Length;slot++){
                var changed=look.Copy();
                changed.Outfit[slot]=(look.Outfit[slot]+(slot==2?3:1))%choices[slot];
                Require(changed.Valid() && Sample(tile,pixels,changed,size,new BuddyPose(),6)!=idle,
                    "unchanged outfit part "+slot+" on "+name);
            }
            var styled=look.Copy();
            var dice=new Random(32+look.Girl);
            int previous=idle;
            for(int i=0;i<6;i++){
                Styling.Shuffle(styled,dice);
                Require(styled.Valid() && styled.Girl==look.Girl,"shuffle changed character "+name);
                int hash=Sample(tile,pixels,styled,size,new BuddyPose(),6);
                Require(hash!=previous,"repeated shuffle "+name);
                previous=hash;
            }
            var mix=look.Copy();
            mix.Face=(look.Girl+2)%Chibi.Faces.Length;
            Require(Sample(tile,pixels,mix,size,new BuddyPose(),6)!=idle,"unchanged face on "+name);
            for(int hat=0;hat<Chibi.HatNames.Length;hat++){
                mix.Outfit[0]=(look.Girl+hat)%choices[0];
                mix.Outfit[1]=(look.Girl+3*hat+1)%choices[1];
                mix.Outfit[2]=hat;
                mix.Outfit[3]=(look.Girl+hat+3)%choices[3];
                mix.Outfit[4]=(look.Girl+hat+5)%choices[4];
                Require(mix.Valid(),"mixed outfit on "+name);
                Sample(tile,pixels,mix,size,Walk(.25f,hat%2==0?1:-1),hat*3);
            }
            Require(Sample(tile,pixels,look,size,new BuddyPose(),6)==idle,"outfit leaked into preset "+name);
        }

        static void CheckMotionChannels()
        {
            for(int dir=-1;dir<=1;dir+=2){
                float first=0;
                for(int i=0;i<16;i++){
                    var step=new Gesture(Walk(i/16f,dir),0,0);
                    float left,right,x,pitch;
                    step.Foot(-1,out x,out left,out pitch);
                    step.Foot(1,out x,out right,out pitch);
                    Require(Math.Min(left,right)<.01f,"both shoes airborne "+i);
                    if(i==0 || i==8)Require(Math.Max(left,right)<.01f,"missing contact "+i);
                    if(i==4)first=right-left;
                    if(i==12)Require(first*(right-left)<-1,"shoes do not alternate");
                }
            }
            var pose=new BuddyPose{Action=1,Mood=1,Phase=.0625f};
            var wave=new Gesture(pose,1,0);
            pose.Phase=.1875f;
            var back=new Gesture(pose,1,0);
            Require(wave.Wave*back.Wave<0 && wave.Wrist*back.Wrist<0 && wave.Walk==0 && back.Walk==0,
                "wave and wrist phases");
        }

        static void CheckChibi()
        {
            var look=new BuddyLook{Motion=1};
            foreach(int size in new[]{54,162,240}){
                var unique=new HashSet<int>();
                int w=size+56;
                int[] pixels=new int[w*w];
                using(var tile=new Bitmap(w,w,PixelFormat.Format32bppArgb)){
                    for(int i=0;i<Chibi.Names.Length;i++){
                        look.Dress(i);
                        string name=look.Title();
                        int idle=Sample(tile,pixels,look,size,new BuddyPose(),6);
                        Require(look.Valid() && unique.Add(idle),"duplicate or invalid chibi "+name);
                        for(int dir=-1;dir<=1;dir+=2){
                            Sample(tile,pixels,look,size,Walk(.25f,dir),6);
                            int left=LimbHash(pixels,w,size,true);
                            Sample(tile,pixels,look,size,Walk(.75f,dir),6);
                            Require(left!=LimbHash(pixels,w,size,true),"feet unchanged "+name+" at "+size);
                        }
                        for(int a=1;a<=6;a++){
                            var pose=BuddyPose.At(look,1.5,0,a,.42f);
                            Require(pose.Action==a && pose.Pace==0,"walk during gesture "+name);
                            Require(Sample(tile,pixels,look,size,pose,6)!=idle,"chibi gesture "+a+" on "+name);
                        }
                        var wave=new BuddyPose{Action=1,Mood=1,Phase=.0625f};
                        Sample(tile,pixels,look,size,wave,8);
                        int arm=LimbHash(pixels,w,size,false);
                        wave.Phase=.1875f;
                        Sample(tile,pixels,look,size,wave,8);
                        Require(arm!=LimbHash(pixels,w,size,false),"wave phase unchanged "+name+" at "+size);
                        if(size==162){
                            Sample(tile,pixels,look,size,Walk(0,1),6);
                            Sample(tile,pixels,look,size,Walk(.5f,1),6);
                            var moving=BuddyPose.At(look,1.5,0);
                            Require(moving.Pace>0 && moving.Cycle>=0 && moving.Cycle<1,"walk phase "+name);
                            Sample(tile,pixels,look,size,moving,14);
                            Require(BuddyPose.At(look,1.5,2).Pace==0,"walk while asleep "+name);
                            // These two early jump frames previously clipped the beret.
                            Sample(tile,pixels,look,size,BuddyPose.At(look,1.5,0,4,.09375f),23);
                            Sample(tile,pixels,look,size,BuddyPose.At(look,1.5,0,4,.21875f),37);
                            CheckParts(tile,pixels,look,size,idle);
                        }
                    }
                }
            }
        }

        public static void Run()
        {
            var timer=Stopwatch.StartNew();
            CheckSaves();
            Directory.CreateDirectory("assets");
            Require(Chibi.Names.Length==10,"chibi count");
            Portraits(false);
            Portraits(true);
            RoomSheet();
            CheckPoses();
            CheckMotionChannels();
            CheckChibi();
            Console.WriteLine("OK - 12 full-body portraits, 10 customizable chibis, legacy saves, 54/162/240 px, walking and 6 actions in {0} ms",timer.ElapsedMilliseconds);
        }
    }
}
