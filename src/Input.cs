using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Luma
{
    internal partial class Studio
    {
        bool moving,sizing;
        int startX,startY,startSize;
        Point start;
        Action<int> drag;
        bool inPreview {get{return section==0 && View.Contains(mouse);}}
        Point Logical(MouseEventArgs e){return new Point((int)(e.X/scale),(int)(e.Y/scale));}
        Layer Under()
        {
            var pt=ScreenPoint(mouse);
            return S.Layers.LastOrDefault(a=>!a.Hidden && !(OnDesk&&a.Kind=="buddy") && a.Bounds.Contains(pt));
        }
        void PickLayer(bool menu)
        {
            var layer=Under();
            selected=layer;
            if(menu)
            {
                if(layer!=null){
                    tab=1;
                    Choose(new[]{"复制图层","上移一层","下移一层","删除图层"},i=>{
                        if(i==0)CopyLayer();else if(i==3)DeleteLayer();else RaiseLayer(i==1?1:-1);
                    });
                }else SceneMenu();
            }
            else if(layer!=null)
            {
                tab=1;start=ScreenPoint(mouse);
                startX=layer.X;startY=layer.Y;
                moving=true;Capture=true;
            }
            Invalidate();
        }
        void ResizeLayer()
        {
            if(selected==null)return;
            start=ScreenPoint(mouse);
            startSize=selected.Size;sizing=true;Capture=true;
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            mouse=Logical(e);
            Hit target=Target(mouse);
            if(target==null){
                if(mouse.X>222 && mouse.X<850){selected=null;Invalidate();}
                return;
            }
            if(e.Button==MouseButtons.Right){if(target.Menu!=null)target.Menu();return;}
            if(e.Button!=MouseButtons.Left)return;
            draggingPet=false;
            if(BuddyPointer(mouse)){
                draggingPet=true;petDown=mouse;Capture=true;
                var pt=ScreenPoint(mouse);
                handOffset=new Point(arcade.BuddyBounds.Left+Look.Scale/2-pt.X,arcade.BuddyBounds.Bottom-pt.Y);
                return;
            }
            target.Click();
            if(target.Drag!=null){drag=target.Drag;Capture=true;drag(mouse.X);}
            if(e.Clicks==2 && moving && selected!=null && selected.Kind=="text"){
                moving=false;Capture=false;EditLabel();
            }
        }
        bool recorded;
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var old=Target(mouse);
            mouse=Logical(e);
            if(draggingPet && e.Button==MouseButtons.Left){
                Cursor=View.Contains(mouse)?Cursors.SizeAll:Cursors.Hand;
                if(!View.Contains(mouse)){
                    arcade.Holding=false;
                    if(!OnDesk)SendPet(PointToScreen(e.Location));
                    else pet.Follow(PointToScreen(e.Location));
                }else if(Math.Abs(mouse.X-petDown.X)+Math.Abs(mouse.Y-petDown.Y)>=8 && !OnDesk){
                    var grab=ScreenPoint(mouse);
                    arcade.DragAt=new Point(grab.X+handOffset.X,grab.Y+handOffset.Y);
                    arcade.Holding=true;DrawFrame(true,true);
                }
                return;
            }
            if(drag!=null){drag(mouse.X);return;}
            if((moving || sizing) && selected!=null)
            {
                var pt=ScreenPoint(mouse);
                int dx=pt.X-start.X,dy=pt.Y-start.Y;
                if(!recorded){
                    if(dx==0 && dy==0)return;
                    Remember();recorded=true;
                }
                if(moving)
                {
                    int x=startX+dx,y=startY+dy;
                    int midX=160-selected.Bounds.Width/2,midY=120-selected.Bounds.Height/2;
                    if((ModifierKeys & Keys.Alt)==0){
                        if(Math.Abs(x-midX)<3)x=midX;
                        if(Math.Abs(y-midY)<3)y=midY;
                    }
                    selected.X=x;selected.Y=y;
                }else{
                    int max=selected.MaxSize;
                    selected.Size=Math.Max(8,Math.Min(max,startSize+(Math.Abs(dy)>Math.Abs(dx)?dy:dx/2)));
                }
                Changed();return;
            }
            var target=Target(mouse);
            Cursor=target==null?Cursors.Default:target.Drag!=null?Cursors.SizeWE:target.Hint=="拖动缩放"?Cursors.SizeNWSE:
                inPreview?(Under()==null?Cursors.Default:Cursors.SizeAll):target.Box.Width==W?Cursors.Default:Cursors.Hand;
            string s=target==null?"":target.Hint??"";
            if(s!=hint){hint=s;tip.SetToolTip(this,s);}
            if(target!=old)Invalidate();
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if(!Capture){mouse=new Point(-1,-1);Invalidate();}
        }
        void EndDrag()
        {
            bool edited=drag!=null || recorded;
            moving=sizing=recorded=false;drag=null;
            if(edited){nextOutput=DateTime.MinValue;DrawFrame(true);}
            Invalidate();
        }
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if(!Capture && (moving||sizing||drag!=null))EndDrag();
            if(!Capture && draggingPet && Control.MouseButtons!=MouseButtons.None)draggingPet=arcade.Holding=false;
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if(draggingPet && e.Button==MouseButtons.Left){
                draggingPet=false;Capture=false;
                var end=Logical(e);
                bool held=arcade.Holding;
                arcade.Holding=false;
                if(!View.Contains(end))SendPet(PointToScreen(e.Location));
                else if(Math.Abs(end.X-petDown.X)+Math.Abs(end.Y-petDown.Y)<8)PetAction(1);
                else if(OnDesk)ReturnPet();
                else if(held){
                    Look.Anchor=arcade.BuddyBounds.Left+Look.Scale/2;
                    Look.Feet=arcade.BuddyBounds.Bottom;Look.Motion=2;
                    BuddyRefresh();Toast("已停在这里，在「动作」里可恢复散步");
                }
                return;
            }
            if(moving && selected!=null && selected.Kind=="buddy" && !View.Contains(Logical(e))){
                selected.X=startX;selected.Y=startY;
                if(recorded && undo.Count>0)undo.RemoveAt(undo.Count-1);
                EndDrag();Capture=false;SendPet(PointToScreen(e.Location));return;
            }
            EndDrag();Capture=false;
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            int by=-Math.Sign(e.Delta);
            if(section==1){
                if(mouse.X>222 && mouse.X<850 && page+by>=0 && (page+by)*9<keys.Length)VisitShelf(shelf,page+by);
                return;
            }
            if(section!=0)return;
            if(mouse.X<222)scroll=Math.Max(0,Math.Min(config.Scenes.Count-6,scroll+by));
            else if(tab==1 && selected==null && mouse.X>850)layerScroll=Math.Max(0,Math.Min(S.Layers.Count-9,layerScroll+by));
            else if(inPreview && selected!=null)Edit(()=>selected.Size=Math.Max(8,Math.Min(selected.MaxSize,selected.Size-by*2)));
            Invalidate();
        }
        protected override bool ProcessCmdKey(ref Message msg,Keys key)
        {
            if(chatBox!=null && chatBox.Focused){
                if(key==Keys.Enter){SubmitChat();return true;}
                if(key==Keys.Escape){chatBox.Hide();return true;}
                return base.ProcessCmdKey(ref msg,key);
            }
            if(moving||sizing||drag!=null)return true;
            if(section!=0){
                if(key==Keys.Escape){Navigate(0);return true;}
                if(section==2){
                    if(arcade.Mode==0 && key==Keys.Enter){FocusChat();return true;}
                    GameInput(key);if(key!= (Keys.Alt|Keys.F4))return true;
                }
                if(section==1 && (key==Keys.Left||key==Keys.Right)){
                    int target=page+(key==Keys.Right?1:-1);
                    if(target>=0 && target*9<keys.Length)VisitShelf(shelf,target);
                    return true;
                }
                return base.ProcessCmdKey(ref msg,key);
            }
            if(key==(Keys.Control|Keys.Z))History(true);
            else if(key==(Keys.Control|Keys.Y))History(false);
            else if(key==(Keys.Control|Keys.S)){Save();if(!dirty)Toast("已保存所有场景");}
            else if(key==(Keys.Control|Keys.D)){if(selected!=null)CopyLayer();else DuplicateScene();}
            else if(key==Keys.Delete)DeleteLayer();
            else if(key==Keys.Escape){selected=null;Invalidate();}
            else if(key==Keys.F2)Rename();
            else if(key==Keys.Space && HasFocus)StartFocus();
            else if(key==Keys.Enter && selected!=null && selected.Kind=="text")EditLabel();
            else if(selected!=null && (key & Keys.KeyCode)>=Keys.Left && (key & Keys.KeyCode)<=Keys.Down)
            {
                Edit(()=>{
                    int n=(key&Keys.Shift)!=0?10:1;
                    switch(key & Keys.KeyCode){
                        case Keys.Left:selected.X-=n;break;
                        case Keys.Right:selected.X+=n;break;
                        case Keys.Up:selected.Y-=n;break;
                        case Keys.Down:selected.Y+=n;break;
                    }
                });
            }
            else return base.ProcessCmdKey(ref msg,key);
            return true;
        }
    }
}
