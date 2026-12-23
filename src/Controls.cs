using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace Luma
{
    internal partial class Studio : Form
    {
        const int Paper=0x1c1d20, Canvas=0x141518, Card=0x27292e, Hover=0x303338, Edge=0x35373b;
        const int Light=0xf1f3f5, Soft=0xa3a6af, Muted=0x878b94, Lime=0xc0ef85, Ink=0x141b10, Warn=0xff997c;
        Graphics g;
        float scale;
        Point mouse=new Point(-1,-1);
        class Hit
        {
            public Rectangle Box;
            public Action Click,Menu;
            public Action<int> Drag;
            public string Hint;
        }
        readonly List<Hit> hits=new List<Hit>();
        readonly Dictionary<string,Font> fonts=new Dictionary<string,Font>();
        readonly ToolTip tip=new ToolTip{ShowAlways=true,InitialDelay=440,ReshowDelay=250};
        string hint="";
        Hit Target(Point pt){return hits.LastOrDefault(h=>h.Box.Contains(pt));}
        bool Area(int x,int y,int w,int h,Action click,string title="",Action menu=null,Action<int> drag=null)
        {
            var hit=new Hit{Box=new Rectangle(x,y,w,h),Click=click,Hint=title,Menu=menu,Drag=drag};
            hits.Add(hit);
            return hit.Box.Contains(mouse);
        }
        static Color C(int rgb){return Art.C(rgb);}
        static Color A(int rgb,int alpha){return Art.A(rgb,alpha);}
        internal static GraphicsPath Round(float x,float y,float w,float h,float r)
        {
            var p=new GraphicsPath();
            float d=Math.Min(Math.Min(w,h),r*2);
            p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
            p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);
            p.CloseFigure();
            return p;
        }
        void Box(float x,float y,float w,float h,float r,int color,int border=-1,int alpha=255)
        {
            using(var path=Round(x,y,w,h,r))
            {
                if(color>=0)using(var b=new SolidBrush(A(color,alpha)))g.FillPath(b,path);
                if(border>=0)using(var p=new Pen(C(border)))g.DrawPath(p,path);
            }
        }
        void ImageBox(Image img,int x,int y,int w,int h,int r)
        {
            var state=g.Save();
            using(var path=Round(x,y,w,h,r))g.SetClip(path,CombineMode.Intersect);
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.DrawImage(img,x,y,w,h);
            g.Restore(state);
        }
        Font Face(int size,bool bold,string family)
        {
            string key=family+size+bold;
            Font f;
            if(!fonts.TryGetValue(key,out f))
                fonts[key]=f=new Font(family,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
            return f;
        }
        void TextAt(string s,int x,int cy,int size=14,int rgb=Light,bool bold=false,int width=0,int align=0,string family="Microsoft YaHei UI")
        {
            if(string.IsNullOrEmpty(s))return;
            using(var format=StringFormat.GenericTypographic)
            using(var b=new SolidBrush(C(rgb)))
            {
                format.Alignment=(StringAlignment)align;
                format.LineAlignment=StringAlignment.Center;
                format.FormatFlags=StringFormatFlags.NoWrap;
                format.Trimming=StringTrimming.EllipsisCharacter;
                g.DrawString(s,Face(size,bold,family),b,new RectangleF(x,cy-size,size==0?1:width<=0?600:width,size*2+1),format);
            }
        }
        void Caption(string s,int x,int cy,int size=12,int rgb=Muted,bool bold=false,int width=0,int align=0)
        {TextAt(s,x,cy,size,rgb,bold,width,align,"Segoe UI");}
        void Line(int x,int y,int x2,int y2,int c=Edge,float width=1){Art.Line(g,C(c),width,x,y,x2,y2);}
        void Circle(int x,int y,float r,int c){Art.Dot(g,C(c),x,y,r);}
        // Stroke icons share an 18 px grid.
        void Glyph(string id,int cx,int cy,int color=Soft,float size=18)
        {
            var state=g.Save();
            g.TranslateTransform(cx,cy);g.ScaleTransform(size/18,size/18);
            using(var pen=new Pen(C(color),1.55f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
            {
                Action<int,int,int,int> L=(x,y,a,b)=>g.DrawLine(pen,x,y,a,b);
                Action<int,int,int,int> R=(x,y,w,h)=>{using(var p=Round(x,y,w,h,1.6f))g.DrawPath(pen,p);};
                Action<int,int,int> O=(x,y,r)=>g.DrawEllipse(pen,x-r,y-r,2*r,2*r);
                switch(id)
                {
                    case "tiles": R(-7,-7,5,5);R(2,-7,5,5);R(-7,2,5,5);R(2,2,5,5);break;
                    case "star":case "filled":case "spark":
                        int n=id=="spark"?8:10;
                        PointF[] points=new PointF[n];
                        for(int i=0;i<n;i++){
                            float rad=i%2==0?8:n==10?4:2.6f;
                            double a=i*Math.PI*2/n-Math.PI/2;
                            points[i]=new PointF(rad*(float)Math.Cos(a),rad*(float)Math.Sin(a));
                        }
                        if(id=="filled")using(var b=new SolidBrush(C(color)))g.FillPolygon(b,points);
                        g.DrawPolygon(pen,points);break;
                    case "game":
                        g.DrawBezier(pen,-8,4,-8,-8,-5,-5,0,-5);g.DrawBezier(pen,0,-5,5,-5,8,-8,8,4);
                        g.DrawBezier(pen,-8,4,-7,8,-5,4,-3,3);g.DrawBezier(pen,8,4,7,8,5,4,3,3);
                        L(-3,3,3,3);L(-5,-1,-1,-1);L(-3,-3,-3,1);O(3,0,1);O(5,-2,1);break;
                    case "min":L(-5,0,5,0);break;
                    case "close":L(-5,-5,5,5);L(5,-5,-5,5);break;
                    case "add":L(-6,0,6,0);L(0,-6,0,6);break;
                    case "next": L(-2,-4,2,0);L(2,0,-2,4);break;
                    case "back": L(2,-4,-2,0);L(-2,0,2,4);break;
                    case "down": L(-4,-2,0,2);L(0,2,4,-2);break;
                    case "up": L(-4,2,0,-2);L(0,-2,4,2);break;
                    case "pen":L(-6,3,4,-7);L(4,-7,7,-4);L(7,-4,-3,6);L(-3,6,-7,7);L(-7,7,-6,3);L(2,-5,5,-2);break;
                    case "export":case "import":
                        L(-7,2,-7,6);L(7,2,7,6);L(-7,6,7,6);L(0,-7,0,2);
                        if(id=="import"){L(-3,-1,0,2);L(0,2,3,-1);}
                        else{L(-3,-4,0,-7);L(0,-7,3,-4);}
                        break;
                    case "screen":R(-8,-6,16,11);L(0,5,0,8);L(-4,8,4,8);break;
                    case "clock":case "time":case "dial":case "focus":O(0,0,7);L(0,-4,0,0);L(0,0,3,2);break;
                    case "photo":R(-7,-6,14,12);O(-3,-2,1);L(-6,5,2,-2);L(2,-2,7,3);break;
                    case "date":R(-7,-6,14,13);L(-7,-2,7,-2);L(-3,-8,-3,-4);L(3,-8,3,-4);L(-3,2,-1,2);break;
                    case "metric":L(-8,0,-4,0);L(-4,0,-2,-6);L(-2,-6,2,6);L(2,6,4,0);L(4,0,8,0);break;
                    case "text":L(-6,-6,6,-6);L(0,-6,0,6);L(-3,6,3,6);L(-6,-6,-6,-4);L(6,-6,6,-4);break;
                    case "play":using(var b=new SolidBrush(C(color)))g.FillPolygon(b,new[]{new Point(-4,-6),new Point(6,0),new Point(-4,6)});break;
                    case "pause":pen.Width=2.8f;L(-3,-5,-3,5);L(3,-5,3,5);break;
                    case "check":L(-5,0,-2,3);L(-2,3,5,-4);break;
                    case "undo":case "redo":if(id=="redo")g.ScaleTransform(-1,1);
                        L(-7,-2,1,-2);L(-7,-2,-3,-6);L(-7,-2,-3,2);g.DrawBezier(pen,1,-2,5,-2,7,1,7,5);break;
                    case "save":R(-8,-5,16,11);O(0,0,3);L(-3,-5,-2,-7);L(-2,-7,2,-7);L(2,-7,3,-5);break;
                    case "eye":g.DrawBezier(pen,-8,0,-4,-7,4,-7,8,0);g.DrawBezier(pen,-8,0,-4,7,4,7,8,0);O(0,0,2);break;
                    case "hidden":L(-6,-6,6,6);g.DrawBezier(pen,-8,0,-4,7,4,7,8,0);g.DrawBezier(pen,-7,-1,-4,-7,4,-7,8,0);break;
                    case "more":for(int x=-5;x<=5;x+=5)Art.Dot(g,C(color),x,0,1.3f);break;
                    case "reset":g.DrawArc(pen,-6,-6,12,12,210,310);L(-5,-3,-6,-7);L(-5,-3,-1,-4);break;
                    case "copy":R(-6,-7,10,11);R(-3,-4,10,11);break;
                    case "delete":L(-7,-5,7,-5);L(-2,-7,2,-7);L(-5,-5,-4,7);L(5,-5,4,7);L(-4,7,4,7);L(-1,-2,-1,4);L(1,-2,1,4);break;
                    case "sun":O(0,0,3);for(int j=0;j<8;j++){L(0,-6,0,-8);g.RotateTransform(45);}break;
                }
            }
            g.Restore(state);
        }
        void IconButton(string id,int x,int cy,string title,Action act,bool enabled=true,int size=18)
        {
            bool hover=enabled && Area(x-16,cy-16,32,32,act,title);
            if(hover)Box(x-16,cy-16,32,32,7,Hover);
            Glyph(id,x,cy,enabled?hover?Light:Soft:0x51545b,size);
        }
        void Button(int x,int y,int w,int h,string label,Action act,string icon="",bool primary=false,int color=Light)
        {
            bool hover=Area(x,y,w,h,act);
            Box(x,y,w,h,8,primary?(hover?0xd3fca2:Lime):(hover?Hover:Card),primary?-1:Edge);
            if(primary)color=Ink;
            if(icon!="")Glyph(icon,x+w/2-label.Length*7-10,y+h/2,color,16);
            TextAt(label,x+(icon!=""?11:0),y+h/2,13,color,primary,w,1);
        }
        void Switch(int cy,string name,bool value,Action toggle)
        {
            bool over=Area(876,cy-18,258,36,toggle);
            TextAt(name,876,cy,14,over?Light:0xd8d9de);
            Box(1096,cy-11,38,22,11,value?Lime:over?0x62666d:0x484b50);
            Circle(value?1123:1107,cy,7,value?Ink:Light);
        }
        void Segment(int y,string[] items,int index,Action<int> select)
        {
            Box(876,y,258,39,8,0x121316);
            int w=252/items.Length;
            for(int k=0;k<items.Length;k++){
                int i=k,x=879+i*w;
                bool over=Area(x,y+3,w,33,()=>select(i));
                if(i==index || over)Box(x,y+3,w,33,6,i==index?0x37393f:Card);
                TextAt(items[i],x,y+19,13,i==index?Light:Soft,false,w,1);
            }
        }
        void Slider(int cy,int min,int max,int value,Action<int> change,bool record=true)
        {
            int x=880,w=250,px=x+(int)(w*(value-min)/(float)(max-min));
            Action<int> drag=mx=>change(Math.Max(min,Math.Min(max,(int)Math.Round(min+(mx-x)*(max-min)/(float)w))));
            bool hover=Area(x-5,cy-12,w+10,24,()=>{if(record)Remember();},null,null,drag);
            Box(x,cy-2,w,4,2,0x43454c);
            if(px>x)Box(x,cy-2,px-x,4,2,Lime);
            Circle(px,cy,hover?8:7,Lime);
        }
        void Palette(int cy,int value,Action<int> set,bool layer=false)
        {
            int[] colors=layer?new[]{-1,0xffffff,0x132429,0xff6939,0xffce61,0xbafb80,0x81bcff}
                : new[]{0xff632e,0xffc355,0xbaff67,0x63e4cb,0x79b9ff,0xb2afff,0xff99ba};
            for(int i=0;i<8;i++)
            {
                int x=891+i*32;
                int rgb=i==7?value:colors[i];
                bool over=Area(x-15,cy-16,31,32,i==7?(Action)(()=>PickColor(value,set)):(()=>set(rgb)),
                    i==7?"自定义颜色":rgb<0?"跟随主题色":"#"+rgb.ToString("X6"));
                if((i==7?!colors.Contains(value):value==rgb)||over)
                    using(var p=new Pen(C(over?Soft:Light),1.4f))g.DrawEllipse(p,x-14,cy-14,28,28);
                Circle(x,cy,10.8f,i==7?Hover:rgb<0?S.Accent:rgb);
                if(i==7)Glyph("add",x,cy,Light,14);
                else if(rgb==value)Glyph("check",x,cy,C(rgb<0?S.Accent:rgb).GetBrightness()<.45f?Light:Ink,14);
            }
        }
        void PickColor(int rgb,Action<int> set)
        {
            using(var d=new ColorDialog{FullOpen=true,Color=C(rgb<0?S.Accent:rgb)})
                if(d.ShowDialog(this)==DialogResult.OK)set(d.Color.ToArgb()&0xffffff);
        }
        void Drop(int y,string value,Action choose)
        {
            bool over=Area(876,y,258,39,choose);
            Box(876,y,258,39,8,over?Hover:Card,Edge);
            TextAt(value,890,y+19,14,Light,false,210);
            Glyph("down",1114,y+19,Soft,16);
        }
        void Field(int cy,string label,string val="")
        {
            TextAt(label,876,cy,14,Light,true);
            Caption(val,1000,cy,14,Soft,false,134,2);
        }
    }
}
