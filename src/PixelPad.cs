using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Luma
{
    internal static class PixelPad
    {
        const string Digits="0123456789ABCDEF";
        static readonly string Blank=new string('0',256);
        const string Kitten=
            "0000000000000000"+
            "0011000000001100"+
            "001C10000001C100"+
            "0015C111111C5100"+
            "0015CCCCCCCC5100"+
            "01CC2C2CC2C2CC10"+
            "01C2222222222C10"+
            "01C2212222122C10"+
            "0125512112155210"+
            "0122222112222210"+
            "0012222222222100"+
            "0001444444441000"+
            "0001C221712C1000"+
            "00012C2222C21000"+
            "0000111111110000"+
            "0000000000000000";
        static readonly int[] Colors={0,0x241f35,0xfffbef,0xbdb5cd,0xe64862,0xff90ab,0xff9450,0xffd859,
            0x9b613e,0xffcea3,0x87d858,0x42c9ac,0x88d8ff,0x4672d7,0x9e76ec,0xe084e4};
        static readonly string[] Names={"透明橡皮","墨色","象牙白","雾灰","莓果红","樱花粉","橘子","柠檬黄",
            "可可","杏仁","嫩芽绿","薄荷","晴空蓝","靛蓝","薰衣草","丁香"};
        static Color C(int v){return Color.FromArgb(unchecked((int)0xff000000)|v);}
        public static bool Valid(string data)
        {
            if(data==null || data.Length!=256 || data==Blank)return false;
            foreach(char c in data)if(Digits.IndexOf(c)<0)return false;
            return true;
        }
        public static string Edit(IWin32Window owner,string prev)
        {
            using(var editor=new Editor(prev))
                return editor.ShowDialog(owner)==DialogResult.OK?editor.Data:null;
        }
        static readonly int[] Bob={0,1,2,2,2,1,0,-1,-2,-2,-2,-1};
        public static void Draw(Graphics g,string data,int size,int frame,int mood)
        {
            if(size<=0 || !Valid(data))return;
            int phase=(frame&int.MaxValue)%24;
            int wave=Bob[(mood==2?phase/2:mood==3?phase*3:phase)%12];
            int pad=size/18,side=size-2*pad;
            int top=pad+(int)Math.Round(wave*pad*(mood==1||mood==3?.5:.25));
            var state=g.Save();
            try{
                g.SmoothingMode=SmoothingMode.None;
                g.PixelOffsetMode=PixelOffsetMode.None;
                using(var brush=new SolidBrush(Color.Black)){
                    for(int y=0;y<16;y++)
                    for(int x=0;x<16;){
                        char color=data[y*16+x];
                        int end=x+1;
                        while(end<16 && data[y*16+end]==color)end++;
                        if(color!='0'){
                            brush.Color=C(Colors[Digits.IndexOf(color)]);
                            int left=x*side/16,upper=y*side/16;
                            g.FillRectangle(brush,pad+left,top+upper,end*side/16-left,(y+1)*side/16-upper);
                        }
                        x=end;
                    }
                }
            }finally{g.Restore(state);}
        }

        sealed class Editor : Form
        {
            const int Paper=0x1c1d20,Panel=0x27292e,Canvas=0x141518,Line=0x393c43;
            const int White=0xf2f4f8,Soft=0xb3b6c0,Faded=0x737680,Lime=0xc0ef85;
            const int W=752,H=602,Cell=24;
            static readonly Rectangle Grid=new Rectangle(26,75,384,384);
            static readonly Rectangle Preview=new Rectangle(462,75,264,189);
            static readonly string[] Actions={"撤销","重做","镜像绘制","网格","左右翻转","猫咪草图","清空画板","取消","保存伙伴"};
            static readonly Rectangle[] Buttons={
                new Rectangle(26,476,75,35),new Rectangle(110,476,75,35),
                new Rectangle(194,476,125,35),new Rectangle(328,476,82,35),
                new Rectangle(462,423,264,35),new Rectangle(462,476,127,35),
                new Rectangle(599,476,127,35),new Rectangle(502,544,96,37),new Rectangle(609,544,117,37)
            };
            readonly List<string> undo=new List<string>(),redo=new List<string>();
            readonly Timer animate=new Timer{Interval=250};
            readonly Font normal=new Font("Microsoft YaHei UI",14,FontStyle.Regular,GraphicsUnit.Pixel);
            readonly Font small=new Font("Microsoft YaHei UI",12,FontStyle.Regular,GraphicsUnit.Pixel);
            readonly Font title=new Font("Microsoft YaHei UI",18,FontStyle.Bold,GraphicsUnit.Pixel);
            readonly float scale;
            public string Data {get;private set;}
            int color=12,frame;
            bool mirror,grid=true,stroke;
            Point mouse=new Point(-1,-1);
            int last=-1,pressed=-1;
            char ink;
            string before;

            public Editor(string previous)
            {
                Data=Valid(previous)?previous:Blank;
                Text="像素画板  ·  Luma";
                BackColor=C(Paper);ForeColor=C(White);
                ShowInTaskbar=false;ShowIcon=false;MaximizeBox=MinimizeBox=false;
                FormBorderStyle=FormBorderStyle.FixedDialog;StartPosition=FormStartPosition.CenterParent;
                AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;KeyPreview=true;
                var area=Screen.FromPoint(Cursor.Position).WorkingArea;
                using(var dc=Graphics.FromHwnd(IntPtr.Zero))
                    scale=Math.Min(dc.DpiX/96f,Math.Min((area.Width-34f)/W,(area.Height-68f)/H));
                ClientSize=new Size((int)Math.Ceiling(W*scale),(int)Math.Ceiling(H*scale));
                animate.Tick+=(o,e)=>{
                    frame=(frame+1)%24;
                    Invalidate(new Rectangle((int)(Preview.X*scale),(int)(Preview.Y*scale),
                        (int)Math.Ceiling(Preview.Width*scale)+1,(int)Math.Ceiling(Preview.Height*scale)+1));
                };
            }
            protected override void OnShown(EventArgs e){base.OnShown(e);animate.Start();}
            protected override void Dispose(bool disposing)
            {
                if(disposing){animate.Dispose();normal.Dispose();small.Dispose();title.Dispose();}
                base.Dispose(disposing);
            }

            static int CellAt(Point p)
            {
                if(!Grid.Contains(p))return -1;
                return (p.X-Grid.X)/Cell+16*((p.Y-Grid.Y)/Cell);
            }
            Point Logical(MouseEventArgs e){return new Point((int)Math.Floor(e.X/scale),(int)Math.Floor(e.Y/scale));}
            static Rectangle Swatch(int n){return new Rectangle(462+n%8*33,313+n/8*38,32,34);}
            static int ButtonAt(Point p){for(int i=0;i<Buttons.Length;i++)if(Buttons[i].Contains(p))return i;return -1;}
            static int ColorAt(Point p){for(int i=0;i<16;i++)if(Swatch(i).Contains(p))return i;return -1;}
            bool EnabledAction(int i)
            {
                if(i==0)return undo.Count!=0;
                if(i==1)return redo.Count!=0;
                if(i==4||i==6||i==8)return Data!=Blank;
                return true;
            }
            void Remember(string old)
            {
                if(old==Data)return;
                if(undo.Count==64)undo.RemoveAt(0);
                undo.Add(old);redo.Clear();
            }
            void History(List<string> from,List<string> to)
            {
                if(from.Count==0)return;
                to.Add(Data);Data=from[from.Count-1];from.RemoveAt(from.Count-1);
            }
            void Act(int i)
            {
                if(!EnabledAction(i)||stroke)return;
                string old=Data;
                switch(i){
                    case 0:History(undo,redo);break;
                    case 1:History(redo,undo);break;
                    case 2:mirror=!mirror;break;
                    case 3:grid=!grid;break;
                    case 4:
                        var cells=Data.ToCharArray();
                        for(int y=0;y<16;y++)Array.Reverse(cells,y*16,16);
                        Data=new string(cells);Remember(old);break;
                    case 5:Data=Kitten;Remember(old);break;
                    case 6:Data=Blank;Remember(old);break;
                    case 7:DialogResult=DialogResult.Cancel;return;
                    case 8:if(Valid(Data))DialogResult=DialogResult.OK;return;
                }
                Invalidate();
            }

            // Fill skipped cells on fast pointer moves. One drag creates one undo step.
            void PaintTo(int cell)
            {
                if(cell==last)return;
                if(cell<0){last=-1;return;}
                var cells=Data.ToCharArray();
                int start=last<0?cell:last;
                int x=start%16,y=start/16,dx=cell%16-x,dy=cell/16-y;
                int n=Math.Max(1,Math.Max(Math.Abs(dx),Math.Abs(dy)));
                for(int i=0;i<=n;i++){
                    int xx=x+(int)Math.Round((double)dx*i/n);
                    int yy=y+(int)Math.Round((double)dy*i/n);
                    cells[yy*16+xx]=ink;
                    if(mirror)cells[yy*16+15-xx]=ink;
                }
                last=cell;Data=new string(cells);Invalidate();
            }
            void Finish()
            {
                if(stroke){stroke=false;Remember(before);last=-1;before=null;}
                pressed=-1;Invalidate();
            }
            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if(stroke)return;
                mouse=Logical(e);int i=CellAt(mouse);
                if(i>=0){
                    if(e.Button==MouseButtons.Middle||(ModifierKeys&Keys.Alt)!=0){
                        color=Digits.IndexOf(Data[i]);Invalidate();return;
                    }
                    if(e.Button!=MouseButtons.Left&&e.Button!=MouseButtons.Right)return;
                    before=Data;ink=e.Button==MouseButtons.Right?'0':Digits[color];
                    stroke=true;last=-1;Capture=true;PaintTo(i);
                }else if(e.Button==MouseButtons.Left){
                    int n=ColorAt(mouse);
                    if(n>=0)color=n;else pressed=ButtonAt(mouse);
                    Invalidate();
                }
            }
            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                Point prev=mouse;mouse=Logical(e);
                int cell=CellAt(mouse),button=ButtonAt(mouse);
                if(stroke)PaintTo(cell);
                Cursor=cell>=0?Cursors.Cross:ColorAt(mouse)>=0||button>=0&&EnabledAction(button)?Cursors.Hand:Cursors.Default;
                if(cell!=CellAt(prev)||button!=ButtonAt(prev)||ColorAt(mouse)!=ColorAt(prev))Invalidate();
            }
            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                mouse=Logical(e);
                if(stroke)PaintTo(CellAt(mouse));
                int action=pressed;Finish();Capture=false;
                if(e.Button==MouseButtons.Left&&action>=0&&ButtonAt(mouse)==action)Act(action);
            }
            protected override void OnMouseCaptureChanged(EventArgs e)
            {
                base.OnMouseCaptureChanged(e);if(!Capture && stroke)Finish();
            }
            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);if(!stroke){mouse=new Point(-1,-1);Invalidate();}
            }
            protected override bool ProcessCmdKey(ref Message msg,Keys key)
            {
                if(key==Keys.Escape){
                    if(stroke){Data=before;Finish();Capture=false;}else Act(7);
                }else if(key==(Keys.Control|Keys.Z))Act(0);
                else if(key==(Keys.Control|Keys.Y)||key==(Keys.Control|Keys.Shift|Keys.Z))Act(1);
                else if(key==(Keys.Control|Keys.S)||key==Keys.Enter)Act(8);
                else if(key==Keys.M)Act(2);
                else if(key==Keys.G)Act(3);
                else if(key==Keys.E){color=0;Invalidate();}
                else return base.ProcessCmdKey(ref msg,key);
                return true;
            }
            static void TextBox(Graphics g,string text,Font font,int rgb,float x,float y,float width,StringAlignment align=StringAlignment.Near)
            {
                using(var brush=new SolidBrush(C(rgb)))
                using(var format=StringFormat.GenericTypographic){
                    format.Alignment=align;format.LineAlignment=StringAlignment.Center;format.FormatFlags=StringFormatFlags.NoWrap;
                    g.DrawString(text,font,brush,new RectangleF(x,y-15,width,30),format);
                }
            }
            static void Box(Graphics g,Rectangle bounds,int rgb,int edge)
            {
                int x=bounds.Left,y=bounds.Top,r=bounds.Right,b=bounds.Bottom;
                using(var shape=new GraphicsPath()){
                    shape.AddArc(x,y,14,14,180,90);shape.AddArc(r-14,y,14,14,270,90);
                    shape.AddArc(r-14,b-14,14,14,0,90);shape.AddArc(x,b-14,14,14,90,90);
                    shape.CloseFigure();
                    using(var brush=new SolidBrush(C(rgb)))g.FillPath(brush,shape);
                    using(var pen=new Pen(C(edge)))g.DrawPath(pen,shape);
                }
            }
            static void Rect(Graphics g,int c,int x,int y,int w,int h)
            {
                using(var brush=new SolidBrush(C(c)))g.FillRectangle(brush,x,y,w,h);
            }
            void DrawGrid(Graphics g)
            {
                int hover=CellAt(mouse);
                g.SmoothingMode=SmoothingMode.None;
                using(var brush=new SolidBrush(C(Canvas)))
                using(var pen=new Pen(C(0x555860))){
                    for(int i=0;i<256;i++){
                        int x=Grid.X+i%16*Cell,y=Grid.Y+i/16*Cell;
                        int index=Digits.IndexOf(Data[i]);
                        brush.Color=C(index==0?(i%2==i/16%2?0x43464f:0x393c44):Colors[index]);
                        g.FillRectangle(brush,x,y,Cell,Cell);
                    }
                    if(grid)for(int i=0;i<=16;i++){
                        int x=Grid.X+i*Cell,y=Grid.Y+i*Cell;
                        g.DrawLine(pen,Grid.X,y,Grid.Right,y);g.DrawLine(pen,x,Grid.Y,x,Grid.Bottom);
                    }
                    if(mirror){
                        pen.Color=C(Lime);pen.DashStyle=DashStyle.Dash;
                        g.DrawLine(pen,Grid.X+8*Cell,Grid.Y,Grid.X+8*Cell,Grid.Bottom);
                    }
                    if(hover>=0)for(int i=0;i<(mirror?2:1);i++){
                        int x=Grid.X+(i==0?hover%16:15-hover%16)*Cell;
                        int y=Grid.Y+hover/16*Cell;
                        brush.Color=Color.FromArgb(140,C(color==0?Canvas:Colors[color]));
                        g.FillRectangle(brush,x,y,Cell,Cell);
                        pen.Width=2;pen.Color=C(White);pen.DashStyle=DashStyle.Solid;
                        g.DrawRectangle(pen,x+1,y+1,Cell-2,Cell-2);
                    }
                }
                g.SmoothingMode=SmoothingMode.AntiAlias;
            }
            void DrawPalette(Graphics g)
            {
                int over=ColorAt(mouse);
                TextBox(g,"调色板",normal,White,462,290,100);
                TextBox(g,Names[over>=0?over:color],small,Lime,551,290,175,StringAlignment.Far);
                for(int n=0;n<16;n++){
                    Rectangle s=Swatch(n);
                    int x=s.X+4,y=s.Y+5;
                    if(n==0){
                        Rect(g,0xd5d8db,x,y,24,24);Rect(g,Faded,x,y,12,12);Rect(g,Faded,x+12,y+12,12,12);
                        using(var p=new Pen(C(0xff6969),2.3f))g.DrawLine(p,x,y+24,x+24,y);
                    }else Box(g,new Rectangle(x,y,24,24),Colors[n],Colors[n]);
                    if(n==color||n==over){
                        using(var p=new Pen(C(n==color?Lime:Soft),1.6f))g.DrawRectangle(p,x-2,y-2,28,28);
                    }
                }
                TextBox(g,"首格为橡皮，棋盘格区域保存为透明",small,Soft,462,400,265);
            }
            void DrawButtons(Graphics g)
            {
                int over=ButtonAt(mouse);
                for(int i=0;i<Buttons.Length;i++){
                    bool enabled=EnabledAction(i);
                    bool active=i==2&&mirror||i==3&&grid;
                    int background=i==8&&enabled?Lime:active?0x2b3828:enabled&&over==i?0x363940:Panel;
                    int fg=!enabled?Faded:i==8?0x162016:active?Lime:i==6?0xffab99:White;
                    var r=Buttons[i];
                    Box(g,r,background,active?0x729953:i==8&&enabled?Lime:Line);
                    TextBox(g,Actions[i],normal,fg,r.Left,r.Top+r.Height*.5f,r.Width,StringAlignment.Center);
                }
            }
            void PaintPad(Graphics g)
            {
                var state=g.Save();
                try{
                    g.ScaleTransform(scale,scale);
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.TextRenderingHint=TextRenderingHint.ClearTypeGridFit;
                    TextBox(g,"像素画板",title,White,26,35,115);
                    TextBox(g,"16 × 16",normal,Lime,121,35,80);
                    TextBox(g,"左键绘制    右键擦除    中键取色",small,Soft,207,36,209,StringAlignment.Far);
                    Rect(g,Line,436,22,1,490);
                    DrawGrid(g);
                    TextBox(g,"动态预览",normal,White,462,36,120);
                    TextBox(g,"4 FPS",small,Soft,609,36,117,StringAlignment.Far);
                    Box(g,Preview,Canvas,Line);
                    if(Data==Blank){
                        TextBox(g,"画出你的第一格",normal,Soft,462,151,264,StringAlignment.Center);
                        TextBox(g,"或试试下方的猫咪草图",small,Soft,462,179,264,StringAlignment.Center);
                    }else{
                        var layer=g.Save();g.TranslateTransform(504,79);
                        PixelPad.Draw(g,Data,180,frame,0);
                        g.Restore(layer);
                    }
                    DrawPalette(g);
                    Rect(g,Line,26,529,700,1);
                    TextBox(g,"Ctrl + Z 撤销     Ctrl + Y 重做     M 镜像绘制     G 网格",small,Soft,26,562,450);
                    DrawButtons(g);
                }finally{g.Restore(state);}
            }
            protected override void OnPaint(PaintEventArgs e){PaintPad(e.Graphics);}
        }
    }
}
