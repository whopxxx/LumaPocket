using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Web.Script.Serialization;

namespace Luma
{
    internal sealed partial class DesktopPet
    {
        public bool CheckSurface()
        {
            var img=surface.Image;
            if(img.GetPixel(0,0).A!=0)return false;
            int pixels=0;
            for(int y=78;y<img.Height;y+=3)for(int x=0;x<img.Width;x+=3)
                if(img.GetPixel(x,y).A>128)pixels++;
            return pixels>100;
        }
    }
    internal partial class Studio
    {
        internal void CheckStartup()
        {
            Require(!Visible && IsHandleCreated && registered && !config.Output,"Tray startup / hotkey");
            Require(!dirty,"cold start should preserve config");
            Console.WriteLine("OK - hidden startup and shortcut registered: "+Shortcuts[Book.Shortcut]);
        }
        internal void CheckBuddies()
        {
            int total=Enumerable.Range(0,Library.Shelves.Length).Sum(i=>Library.Count(i));
            Require(total>=150,"shelf inventory");
            var ser=new JavaScriptSerializer();
            var old=ser.Deserialize<Settings>("{\"Friend\":4,\"Hearts\":28}");
            old.Buddy.Normalize(old.Friend);
            Require(old.Buddy.Look.Pet==4 && old.Buddy.Look.Valid() && old.Hearts==28,"migration");
            ShowBuddy();
            using(var b=new Bitmap(W,H))
            using(var dc=Graphics.FromImage(b)){
                Action<string> shot=file=>{dc.ResetTransform();PaintStudio(dc);if(file!=null)b.Save("assets/"+file+".png",ImageFormat.Png);};
                Action<int,int> click=(x,y)=>{shot(null);var a=Target(new Point(x,y));Require(a!=null,"buddy hit "+x+","+y);a.Click();};
                CheckVariety(shot,click);
                ShowBuddy();click(968,160);click(904,449);Require(Look.Girl==8 && Look.Valid(),"choose jelly");click(974,449);Require(Look.Girl==9 && Look.Valid(),"choose dragon");click(976,350);Require(Look.Girl==5,"choose chibi");
                Look.Room=4;Look.Sidekick=0;
                click(937,91);Require(buddyTab==1,"dress up");
                click(1113,679);Require(Look.Valid() && Look.Girl==5 && Look.Room==4 && Look.Sidekick==0,"chibi coordinated shuffle");
                click(933,677);Require(Look.Girl==5 && Look.Face==-1,"reset appearance");
                SetPart(0,4);SetPart(3,5);
                Life.Chat(config,"摘星星");PlayRefresh();shot("wardrobe");
                SaveSlot(0);SetPart(3,7);
                Require(Book.Slots[0].Outfit[3]==5 && Book.Found(1),"slot clone");
                toast="";
                for(int i=0;i<Rooms.Names.Length;i++){Look.Room=i;PlayRefresh();}
                ShowBuddyTab(2);shot("rooms");
                click(998,152);Require(Look.Room==Rooms.Names.Length+1,"scene backdrop");
                Look.Room=7;PlayRefresh();
                ShowBuddyTab(0);click(1041,163);click(1027,430);
                Require(Look.Pixel==10 && Look.Girl<0,"choose pixel");
                SetPart(3,7);SetPart(4,7);PlayRefresh();shot("companions");
                Require(Look.Valid() && Look.Hair==7 && Look.Clothes==7,"recolor");
                Book.Rule(2,"早安列车","今天的位置在靠窗这边。");
                Chat("早安列车");Require(Book.Found(4) && Life.Line==Book.Answers[2],"custom reply");
                ShowBuddyTab(3);shot("dialogues");
                Chat("晚安");Chat("上上下下左右左右");Chat("今日签");
                int after=config.Hearts;Chat("今日签");Require(config.Hearts==after,"daily");
                for(int i=0;i<3;i++)PetAction(1);
                PetAction(3);PetAction(2);Chat("猜拳");Require(Life.Rps,"rock paper scissors");
                for(int i=0;i<100 && !Book.Found(6);i++){Life.StartRps();Life.Throw(config,i%3);}
                Chat("冒险");Require(Life.Branch==1,"adventure");
                Life.Adventure(0,config);Life.Adventure(0,config);
                for(int j=0;j<8;j++)Require(Book.Found(j),"badge "+j);
                Require(Book.Found(11),"adventure medal");
                ShowBuddyTab(4);shot("album");
                TakeLook(Book.Slots[0]);Require(Look.Outfit[3]==5,"restore look");
                Look.Sketch=new string('3',256);Require(!Look.Valid(),"invalid double look");
                Look.Girl=-1;Require(Look.Valid(),"sketch");
                Look.Sketch=new string('0',256);Require(!Look.Valid(),"blank sketch");
                ChoosePixel(5);
                ShowBuddyTab(0);click(90,579);
                Require(section==0 && selected!=null && selected.Kind=="buddy","linked buddy");
                selected.X=174;selected.Y=64;S.Wallpaper=13;
                S.Validate();toast="";DrawFrame(false);shot("overlay");
                string original=ser.Serialize(S);
                CheckBridge();
                Require(original==ser.Serialize(S),"transfer must preserve scene");
                Navigate(1);VisitShelf(6);shot("decals");
                VisitShelf(7);click(979,520);Require(section==2 && Look.Pixel==0,"adopt gallery companion");
                ChooseLook(1,true);Look.Sidekick=-1;Look.Room=1;
                arcade.Open(1,config);arcade.SelectGame(1);PlayRefresh();shot("gamehall");
                CheckGames();
                var state=ser.Deserialize<Settings>(ser.Serialize(config));
                state.Buddy.Normalize(state.Friend);state.Current.Validate();
                Require(state.Buddy.Look.Valid() && state.Buddy.Found(11) && state.Buddy.Slots[0].Valid(),"save progress");
            }
            MakeCollection();
            Console.WriteLine("OK - "+total+" library entries, outfit slots, chat, badges, linked layer, seven games and desktop bridge");
        }

        void CheckBridge()
        {
            var handle=Handle;
            for(int k=0;k<binds.Length;k++){
                if(RegisterShortcut(k)){
                    Require(UnregisterHotKey(handle,HotkeyId),"unregister shortcut");
                    Console.WriteLine("OK - "+Shortcuts[k]+" available");
                }else Console.WriteLine("Unavailable - "+Shortcuts[k]+" win32="+System.Runtime.InteropServices.Marshal.GetLastWin32Error());
            }
            var key=Message.Create(handle,0x312,(IntPtr)HotkeyId,IntPtr.Zero);
            WndProc(ref key);
            Require(OnDesk && render.Away && pet.CheckSurface(),"alpha desktop window");
            WndProc(ref key);
            Require(!OnDesk && section==0 && !render.Away,"restore linked scene");
            ShowBuddy();
            using(var capture=new Bitmap(W,H))
            using(var dc=Graphics.FromImage(capture))PaintStudio(dc);
            int x=X+PW/2,y=Y+PH/2;
            OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,x,y,0));
            Require(draggingPet,"start drag");
            OnMouseMove(new MouseEventArgs(MouseButtons.Left,1,870,y,0));
            OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,870,y,0));
            Require(OnDesk && !draggingPet,"drag to desktop");
            for(int i=0;i<3;i++){
                ChooseLook(i,true);
                Require(OnDesk && pet.CheckSurface(),"live costume update");
                ReturnPet();Require(!OnDesk && section==2,"return to house");
                if(i<2)TogglePet();
            }
            Console.WriteLine("OK - WM_HOTKEY dispatch, drag, live layered window alpha and restore");
        }

        void CheckGames()
        {
            using(var sheet=new Bitmap(1330,510))
            using(var canvas=Graphics.FromImage(sheet)){
                canvas.Clear(Art.C(0x19191c));
                arcade.Open(0,config);PetAction(1);arcade.Redraw(config);canvas.DrawImageUnscaled(arcade.Screen.Image,10,10);
                arcade.Open(1,config);
                for(int i=0;i<7;i++){
                    arcade.SelectGame(i);PlayAction();
                    Require(arcade.Playing && arcade.Game==i,"start game");
                    if(i==1)GameInput(Keys.Space);
                    if(i==2)GameInput(Keys.A);
                    if(i==3){arcade.PlayClick(22,65);GameInput(Keys.Right);GameInput(Keys.Enter);}
                    var keys=new[]{Keys.Left,Keys.Up,Keys.Right,Keys.Down};
                    for(int t=0;t<(i==3?1:i==1?4:i==4?16:i==0?21:13);t++){
                        if(i==4)GameInput(keys[t%4]);
                        arcade.Step(config);
                    }
                    arcade.Redraw(config);
                    canvas.DrawImageUnscaled(arcade.Screen.Image,10+(i+1)%4*330,10+(i+1)/4*250);
                    GameInput(Keys.P);Require(!arcade.Playing,"pause");
                    GameInput(Keys.P);Require(arcade.Playing,"resume");
                    var rand=new Random(180);
                    for(int t=0;t<4000 && !arcade.Finished;t++){
                        if(i==3){int k=rand.Next(12);arcade.PlayClick(25+76*(k%4),55+65*(k/4));}
                        if(i==4)GameInput(keys[rand.Next(4)]);
                        arcade.Step(config);
                    }
                    Require(arcade.Finished && !arcade.Playing && Book.Records[i]>=arcade.Points,"finish and save score "+i);
                    arcade.Redraw(config);PlayAction();
                    Require(arcade.Playing && !arcade.Finished,"retry");
                }
                sheet.Save("assets/arcade.png",ImageFormat.Png);
            }
            arcade.Pause();
        }

        void MakeCollection()
        {
            using(var sheet=new Bitmap(1280,810))
            using(var dc=Graphics.FromImage(sheet)){
                dc.SmoothingMode=SmoothingMode.AntiAlias;
                dc.Clear(Art.C(0x1a1a21));
                for(int i=0;i<50;i++){
                    int x=(i%10)*128,y=(i/10)*162;
                    var look=new BuddyLook();
                    if(i<10)look.Dress(i);
                    else if(i<22)look.DressAnime(i-10);
                    else if(i<34)look.DressPixel(i-22);
                    else look.Pet=i-34;
                    using(var card=Round(x+5,y+5,118,152,14))
                    using(var fill=new SolidBrush(Art.C(i<10?0x382c3d:i<22?0x403148:i<34?0x29324a:0x29363b)))dc.FillPath(fill,card);
                    var st=dc.Save();dc.TranslateTransform(x+9,y+11);
                    Arcade.DrawLook(dc,look,110,6,0);dc.Restore(st);
                    Renderer.Label(dc,look.Title(),x+6,y+126,116,16,Art.C(0xfff9ee),"Microsoft YaHei UI",true);
                }
                sheet.Save("assets/cast.png",ImageFormat.Png);
            }
        }
    }
}
