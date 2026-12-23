using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Linq;

namespace Luma
{
    internal partial class Studio
    {
        const int HotkeyId=0x4C55;
        static readonly string[] Shortcuts={"Ctrl + Alt + B","Ctrl + Alt + P","Ctrl + Shift + F9","关闭快捷键"};
        static readonly Keys[] binds={Keys.B,Keys.P,Keys.F9};
        [DllImport("user32.dll",SetLastError=true)]static extern bool RegisterHotKey(IntPtr hwnd,int id,uint mods,uint vk);
        [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr hwnd,int id);
        bool hotkeyBusy,registered;
        DesktopPet pet;
        // A moving desktop figure needs intermediate poses but no extra USB frames.
        readonly Timer petMotion=new Timer{Interval=100};
        bool OnDesk{get{return pet!=null && !pet.IsDisposed;}}
        bool draggingPet;
        Point petDown,handOffset;

        void BindShortcut(){
            if(snapshot || config==null || released)return;
            int n=Book.Shortcut;
            if(registered)UnregisterHotKey(Handle,HotkeyId);
            registered=n<binds.Length && RegisterShortcut(n);
            hotkeyBusy=n<binds.Length && !registered;
        }
        bool RegisterShortcut(int n){return RegisterHotKey(Handle,HotkeyId,n==2?0x4006u:0x4003u,(uint)binds[n]);}
        void ChangeShortcut(int n){
            Book.Shortcut=n;BindShortcut();MarkDirty();
            Toast(hotkeyBusy?"组合键正在使用，可选另一个或从托盘切换":n==3?"全局快捷键已关闭":"桌面切换已设为 "+Shortcuts[n]);
        }
        protected override void OnHandleDestroyed(EventArgs e)
        {
            if(registered){UnregisterHotKey(Handle,HotkeyId);registered=false;}
            base.OnHandleDestroyed(e);
        }
        protected override void WndProc(ref Message m)
        {
            if(m.Msg==0x312 && m.WParam.ToInt32()==HotkeyId){
                if(!released && Enabled && !moving && !sizing && drag==null)TogglePet();
                return;
            }
            base.WndProc(ref m);
        }
        void TogglePet(){if(OnDesk)ReturnPet();else SendPet(null);}
        void SendPet(Point? position)
        {
            if(OnDesk){
                if(position.HasValue){pet.Place(position);pet.Remember();UpdatePet(true);}
                return;
            }
            try{
                var menu=new ContextMenuStrip();
                menu.Items.Add("回到副屏",null,(o,e)=>BeginInvoke((Action)ReturnPet));
                menu.Items.Add("摸摸头",null,(o,e)=>PetAction(1));
                menu.Items.Add("喂点心",null,(o,e)=>PetAction(3));
                menu.Items.Add("今日签",null,(o,e)=>Chat("今日签"));
                menu.Items.Add("聊天与换装",null,(o,e)=>{Restore();ShowBuddy();FocusChat();});
                var zoom=new ToolStripMenuItem("桌宠大小");
                foreach(int size in new[]{96,128,156,192,240,288}){
                    var item=new ToolStripMenuItem(size+" px"){Checked=Book.DesktopSize==size};
                    item.Click+=(o,e)=>{
                        if(!OnDesk)return;
                        foreach(ToolStripMenuItem m in zoom.DropDownItems)m.Checked=m==item;
                        var mid=new Point(pet.Left+pet.Width/2,pet.Bottom-size/2);
                        Book.DesktopSize=size;pet.Place(mid);pet.Remember();UpdatePet(true);
                    };
                    zoom.DropDownItems.Add(item);
                }
                menu.Items.Add(zoom);
                pet=new DesktopPet(config,Life,()=>PetAction(1),ReturnPet,MarkDirty,p=>{
                    if(!Visible || WindowState==FormWindowState.Minimized)return false;
                    Point q=PointToClient(p);
                    if(!View.Contains((int)(q.X/scale),(int)(q.Y/scale)))return false;
                    ReturnPet();return true;
                },menu);
                Life.Say("到桌面啦！双击我就能回副屏。",1);
                pet.Place(position);if(!snapshot)pet.Show();pet.RenderPet(true);
                if(position.HasValue)pet.Remember();
                if(selected!=null&&selected.Kind=="buddy")selected=null;
                ClearThumbnails();PlayRefresh();
                Toast("已到桌面，右键互动，双击或拖回预览可召回");
            }catch(Exception){PetError();}
        }
        void PetError(){
            DismissPet();PlayRefresh();
            Toast("桌宠窗口无法显示，已回到副屏");
            if(!Visible && tray!=null)tray.ShowBalloonTip(2200,"Luma","桌宠暂时无法显示。",ToolTipIcon.Info);
        }
        void DismissPet(){
            if(pet==null)return;
            petMotion.Stop();
            var old=pet;pet=null;
            old.Dispose();
        }
        void ReturnPet()
        {
            DismissPet();
            Life.Say("回来啦！还是这里熟悉。",3);
            ClearThumbnails();
            if(section==0 && S.Layers.Any(a=>a.Kind=="buddy"&&!a.Hidden))PlayRefresh();
            else if(section!=2 || arcade.Mode!=0){keepBuddy=!Visible;ShowBuddy();}
            else PlayRefresh();
            if(!snapshot&&!config.Output&&!Visible)Restore();
            Toast(config.Output?"伙伴已回到副屏":"伙伴已回到预览，投屏仍暂停");
        }
        void UpdatePet(bool force){
            if(!OnDesk)return;
            try{
                pet.RenderPet(force);
                if(!snapshot)petMotion.Enabled=pet.Animating;
            }
            catch(Exception){PetError();}
        }
        bool BuddyPointer(Point p)
        {
            if(section!=2 || arcade.Mode!=0 || !View.Contains(p))return false;
            Point hit=ScreenPoint(p);
            return arcade.BuddyBounds.Contains(hit);
        }
    }
}
