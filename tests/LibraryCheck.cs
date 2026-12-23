using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using System.Diagnostics;
using System.IO;

namespace Luma
{
    internal partial class Studio
    {
        static void Require(bool ok,string message)
        {
            if(!ok)throw new Exception(message);
        }
        public void CheckLibrary()
        {
            SwitchScene(2);
            var stable=new JavaScriptSerializer().Serialize(S);
            var clock=new DateTime(2026,12,23,16,28,43);
            using(var sheet=new Bitmap(4*330+10,250*3+10))
            using(var dc=Graphics.FromImage(sheet))
            using(var r=new Renderer()){
                dc.Clear(Art.C(0x19191c));
                for(int shelfId=0;shelfId<Library.Shelves.Length;shelfId++)
                for(int i=0;i<Library.Count(shelfId);i++){
                    var s=Library.Apply(S,100*shelfId+i);
                    s.Validate();
                    r.Render(s,stats,clock);
                    if(shelfId==0&&i<12)dc.DrawImageUnscaled(r.Image,10+330*(i%4),10+250*(i/4));
                    if(shelfId==0&&i==11)sheet.Save("assets/art-series.png",ImageFormat.Png);
                    Require(r.Jpeg(false).Length>1000,"Invalid JPEG");
                }
                for(int i=0;i<100;i++){
                    var s=Library.Surprise(dice);s.Validate();
                    r.Render(s,stats,clock);
                }
            }
            using(var b=new Bitmap(W,H))
            using(var dc=Graphics.FromImage(b)){
                Action<string> shot=file=>{dc.ResetTransform();PaintStudio(dc);if(file!=null)b.Save(file+".png",ImageFormat.Png);};
                Action<int,int> click=(x,y)=>{var a=Target(new Point(x,y));Require(a!=null,"click "+x+" / "+y);a.Click();shot(null);};
                shot(null);
                click(465,36);
                Require(section==1 && candidate.Template==24,"library tab");
                shot("assets/gallery");
                click(402,305);
                Require(config.Favorites.Contains(24),"star");
                click(88,519);
                Require(picked==24 && shelf==5,"open favorites");
                click(402,305);
                Require(config.Favorites.Count==0 && candidate==null,"empty favorites");
                click(65,251);
                Require(shelf==2,"sticker shelf");
                shot("assets/stickers");
                click(801,108);
                Require(page==1 && picked==209,"gallery next");
                click(481,390);
                Require(picked==213,"pick page two");
                Require(new JavaScriptSerializer().Serialize(S)==stable,"preview changed source");
                click(953,648);
                Require(section==0 && selected!=null && selected.Kind=="sprite","apply sprite");
                shot("dist/sprite-test");
                History(true);
                Require(new JavaScriptSerializer().Serialize(S)==stable,"undo sticker");
                Navigate(1);
                VisitShelf(3);
                shot("dist/effects-test");
                Pick(305);
                ApplyPick(true);
                Require(S.Effect==5 && config.Scenes.Count==7,"effect save");
                Navigate(1);VisitShelf(4);
                shot("dist/palette-test");
                Pick(-1);ApplyPick(true);
                Require((S.Animated || S.Template>=24) && config.Scenes.Count==8,"surprise");
                Navigate(2);
                PetAction(1);
                shot("assets/buddy");
                Require(config.Hearts==2,"pet");
                click(56,277);
                Require(arcade.Mode==1,"race mode");
                PlayAction();
                GameInput(Keys.Left);
                Require(arcade.Lane==1 && arcade.Playing,"race move");
                for(int i=0;i<36;i++)arcade.Step(config);
                PlayRefresh();shot("assets/game");
                for(int i=0;i<3000 && !arcade.Finished;i++)arcade.Step(config);
                Require(arcade.Finished,"end of game");
                click(103,375);
                Require(arcade.Mode==2,"wheel mode");
                PlayAction();arcade.Step(config);Navigate(0);Navigate(2);
                Require(arcade.Result<0 && !arcade.Rolling,"interrupted wheel state");
                Options("烤肉,汉堡,轻食,牛排,沙拉,拉面");
                Require(arcade.Choices.Length==6,"wheel");
                for(int j=0;j<12;j++){
                    PlayAction();
                    for(int i=0;i<28;i++)arcade.Step(config);
                    Require(!arcade.Rolling && arcade.Log[0]==arcade.Choices[arcade.Result],"wheel result");
                }
                PlayRefresh();shot("assets/wheel");
                Navigate(0);
                Require((S.Animated || S.Template>=24) && section==0,"restore");
                while(S.Layers.Count<32)S.Add("text",0,0,16,0xffffff,0,0,"T");
                Navigate(1); VisitShelf(2);
                Require(candidate==null && !Previewing,"full scene must drop stale preview");
                Navigate(0);
            }
            var ser=new JavaScriptSerializer();
            var restored=ser.Deserialize<Settings>(ser.Serialize(config));
            foreach(var s in restored.Scenes)s.Validate();
            Console.WriteLine("OK - library, favorites, paging, undo, 100 random designs, pets, game, wheel, persistence");
        }
    }
}
