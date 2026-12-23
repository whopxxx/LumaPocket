using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Luma
{
    internal partial class Studio
    {
        void CheckVariety(Action<string> shot,Action<int,int> click)
        {
            Require(Library.Count(0)==42 && Library.Count(8)==22,"v3.4 shelves");
            // Favorites use stable keys, independent of the order on screen.
            for(int n=0;n<22;n++){
                int key=800+n;
                bool full=n>=8&&n<20;
                int id=n<8?n:n<20?n-8:n-12;
                var demo=Library.Apply(new Scene(),key);
                var layer=demo.Layers.Last();
                Require(layer.Kind==(full?"anime":"chibi")&&layer.Source==id&&
                    Library.Title(key)==(full?Anime.Names[id]:Chibi.Names[id]),"saved figure key "+key);
                if(!full)Require(Chibi.Preset(id).SequenceEqual(layer.Outfit),"saved outfit "+key);
            }
            var stable=new JavaScriptSerializer();
            var original=stable.Serialize(config);
            var before=Book.Look;
            var listen=new BuddyLife(new Random(0));
            var test=new Settings();
            for(int v=0;v<4;v++){
                var answers=new HashSet<string>();
                test.Buddy.Voice=v;
                for(int i=0;i<37;i++){
                    listen.Chat(test,"zQW902!");
                    Require(answers.Add(listen.Line),"fallback repeated "+i);
                }
            }
            for(int path=0;path<4;path++){
                for(int n=0;n<4;n++){
                    listen.Chat(test,"小剧场");Require(listen.Paths.Length==2,"story start");
                    listen.Chat(test,listen.Paths[path/2]);Require(listen.Branch>=5 && listen.Paths.Length==2,"story step");
                    listen.Adventure(path%2,test);
                    Require(listen.Branch==0 && listen.Line.Length>0,"story ending");
                }
            }
            var check=new BuddyLook();
            for(int mode=0;mode<=2;mode++){
                check.Motion=mode;
                float min=1000,max=-1000,previous=0;
                var actions=new HashSet<int>();
                for(int f=0;f<1600;f++){
                    var p=BuddyPose.At(check,f/8d,0);
                    if(f>0)Require(Math.Abs(p.X-previous)<10,"walk jump");
                    previous=p.X;
                    min=Math.Min(min,p.X);max=Math.Max(max,p.X);actions.Add(p.Action);
                }
                Require(mode==2?max==min:max-min>90 && actions.Count==7,"range or action count");
            }
            using(var sheet=new Bitmap(1330,1260))
            using(var dc=Graphics.FromImage(sheet))
            using(var r=new Renderer()){
                dc.Clear(Art.C(0x17181a));
                for(int i=0;i<18;i++){
                    var s=Library.Decorated(24+i);
                    s.Validate();
                    Require(Wallpapers.Valid(s.Wallpaper)&&s.Template==24+i,"new scene");
                    r.Render(s,stats,new DateTime(2026,12,23,16,39,04));
                    dc.DrawImageUnscaled(r.Image,10+330*(i%4),10+250*(i/4));
                }
                Studio.Mark(dc,823,1080,86);
                Renderer.Label(dc,"Luma",948,1094,200,53,Color.White,"Arial",true);
                Renderer.Label(dc,"18  /  SELECTED SCENES",813,1180,340,19,Art.C(0xbaff67),"Consolas",true);
                sheet.Save("assets/showcase.png",ImageFormat.Png);
            }
            Book.Look=Look.Copy();
            click(1100,340);
            Require(Look.Portrait==7&&Look.Valid(),"select portrait");
            Look.Room=4;Life.Say("今天想听个故事，还是来点魔法？",0);PlayRefresh();
            shot("portrait-room");click(936,94);Require(buddyTab==1,"customize");
            click(1116,607);Require(Look.NoProp,"hide accessory");
            Require(stable.Deserialize<BuddyLook>(stable.Serialize(Look)).NoProp,"remember accessory");
            click(1116,607);Require(!Look.NoProp,"show accessory");
            Look.Face=4;SetPart(3,8);SetPart(4,7);shot("portrait-edit");
            Require(Look.Valid() && Look.Hair==8 && Look.Clothes==7 && Look.Face==4,"portrait style");
            var skin=stable.Deserialize<BuddyLook>(stable.Serialize(Look));
            Require(skin.Valid() && skin.Portrait==7 && skin.Face==4,"serialize look");
            click(1110,680);
            Require(Look.Portrait==7 && Look.Valid() && (Look.Hair!=8||Look.Clothes!=7),"matched full-body shuffle");
            skin.Girl=1;Require(!skin.Valid(),"mutually exclusive");
            skin.Girl=-1;skin.Face=7;Require(!skin.Valid(),"bad face");
            click(1030,91);Require(buddyTab==5,"action tab");
            ChoosePixel(0);Look.Room=1;Chat("追蝴蝶");Require(Life.Motion==5,"chase");
            System.Threading.Thread.Sleep(460);PlayRefresh();
            shot("actions");click(1000,198);Require(Look.Motion==1,"active motion");
            int middle=arcade.BuddyBounds.Left+Look.Scale/2;
            int pressX=X+(int)(middle*Zoom),pressY=Y+160;
            int drop=pressX+(middle<160?68:-68);
            OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,pressX,pressY,0));
            OnMouseMove(new MouseEventArgs(MouseButtons.Left,1,drop,pressY-8,0));
            OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,drop,pressY-8,0));
            Require(!OnDesk && Look.Motion==2 && Look.Valid() && Math.Abs(Look.Anchor-middle)>20,"place in pocket");
            click(997,699);Require(Look.Anchor<0&&Look.Motion==0,"walk again");
            click(1081,92);Require(buddyTab==3,"chat tab");
            click(1130,92);Require(buddyTab==4,"badge tab");
            Navigate(1);VisitShelf(8);Require(picked==808,"featured portraits");
            click(972,515);Require(Look.Portrait==0 && Look.Valid(),"adopt portrait");
            Book.Look=before;Life.Begin(config);toast="";
            Require(stable.Serialize(config)==original,"preview persistence");
            Console.WriteLine("OK - 18 scene themes, 12 portraits, 148 default replies, 16 stories, walk paths and room drag");
        }
    }
}
