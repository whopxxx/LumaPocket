using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Luma
{
    internal sealed class Renderer : IDisposable
    {
        public static readonly string[] Faces={"Arial","Bahnschrift","Consolas","Georgia"};
        public readonly Bitmap Image=new Bitmap(320,240,PixelFormat.Format24bppRgb);
        Bitmap background;
        public BuddyLook Companion;
        public bool Away;
        int design=-1,accent;
        string photo;
        static readonly CultureInfo En=CultureInfo.InvariantCulture;
        static Color C(int rgb){return Art.C(rgb);}
        static Color A(int rgb,int alpha){return Art.A(rgb,alpha);}
        public void Render(Scene s,Stats stats,DateTime now)
        {
            int designId=s.Wallpaper>=0?-10-s.Wallpaper:s.Solid>=0?6+s.Solid:s.Blank?-2:s.Design;
            if(design!=designId || accent!=s.Accent || photo!=s.Photo)
            {
                if(background!=null)background.Dispose();
                background=Art.Background(s);
                design=designId;accent=s.Accent;photo=s.Photo;
            }
            using(var g=Graphics.FromImage(Image))
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.DrawImageUnscaled(background,0,0);
                if(s.Shade!=0)Art.Rect(g,A(0,s.Shade*255/100),0,0,320,240);
                if(s.Effect>0){
                    var state=g.Save();
                    Effects.Draw(g,s.Effect,Frame(now),s.Accent,s.Strength);
                    g.Restore(state);
                }
                foreach(var l in s.Layers)
                {
                    var dims=LayerSize(s,l,stats,now);
                    l.X=Math.Max(0,Math.Min(320-dims.Width,l.X));
                    l.Y=Math.Max(0,Math.Min(240-dims.Height,l.Y));
                    l.Bounds=new Rectangle(l.X,l.Y,dims.Width,dims.Height);
                    if(l.Hidden)continue;
                    var state=g.Save();
                    g.TranslateTransform(l.X,l.Y);
                    g.ScaleTransform(dims.Width/(float)natural.Width,dims.Height/(float)natural.Height);
                    Draw(g,l,s,stats,now);
                    g.Restore(state);
                }
            }
        }
        internal static int Frame(DateTime t){return (int)((t.Ticks/2500000)%10000000);}
        Size natural;
        string text,face;
        static string Time(Scene s,Layer l,DateTime t)
        {
            string f=s.Twelve?"hh:mm":"HH:mm";
            if(l.Style==1)f+=":ss";
            return t.ToString(f,En);
        }
        static string Date(Layer l,DateTime t)
        {
            switch(l.Style)
            {
                case 1: return t.ToString("MM 月 dd 日  ddd",CultureInfo.GetCultureInfo("zh-CN"));
                case 2: return t.ToString("ddd  /  dd",En).ToUpperInvariant();
                case 3: return t.ToString("yyyy.MM.dd",En);
                default:return t.ToString("ddd   /   dd  MMM   yyyy",En).ToUpperInvariant();
            }
        }
        static GraphicsPath Glyphs(string value,string font,float size)
        {
            var path=new GraphicsPath();
            using(var family=new FontFamily(font))
            using(var fmt=StringFormat.GenericTypographic)
                path.AddString(value,family,(int)FontStyle.Bold,size,new PointF(0,0),fmt);
            return path;
        }
        internal static void Label(Graphics g,string value,float x,float y,float width,float height,Color color,string font="Arial",bool center=false)
        {
            if(string.IsNullOrWhiteSpace(value))return;
            using(var path=Glyphs(value,font,height))
            using(var b=new SolidBrush(color))
            {
                var box=path.GetBounds();
                if(box.Width<=0 || box.Height<=0)return;
                float scale=Math.Min(width/box.Width,height*.78f/box.Height);
                float dx=x+(center?(width-box.Width*scale)/2:0);
                using(var m=new Matrix(scale,0,0,scale,dx-box.X*scale,y+(height-box.Height*scale)/2-box.Y*scale))
                    path.Transform(m);
                g.FillPath(b,path);
            }
        }
        Size LayerSize(Scene s,Layer l,Stats stats,DateTime now)
        {
            int w=l.Size,h=l.Size;
            face=Faces[s.Font];
            switch(l.Kind)
            {
                case "metric":
                    if(l.Style==2){w=(int)(l.Size*5.0);h=(int)(l.Size*1.2);}
                    else if(l.Style==3){w=(int)(l.Size*2.7);h=w;}
                    else{w=(int)(l.Size*4.45);h=l.Style==1?(int)(l.Size*2.06):l.Size;}
                    break;
                case "dial":case "focus":case "sprite":case "anime":case "chibi":case "pixel":case "decal":case "buddy":break;
                default:
                    text=l.Kind=="time"?Time(s,l,now):l.Kind=="date"?Date(l,now):l.Text;
                    if(l.Kind=="text" && l.Style==1)face="Consolas";
                    if(l.Kind=="date")face=l.Style==1?"Microsoft YaHei UI":"Consolas";
                    if(l.Kind=="text" && l.Style==2)face="Microsoft YaHei UI";
                    using(var p=Glyphs(string.IsNullOrWhiteSpace(text)?" ":text,face,h))
                    {
                        var b=p.GetBounds();
                        float desired=h*(l.Kind=="time"?.73f:.78f);
                        w=Math.Max(8,(int)Math.Ceiling(b.Width*desired/Math.Max(1,b.Height)));
                        if(l.Kind=="time")w=(int)(h*(l.Style==1?3.96:2.55));
                        if(l.Kind=="date" && l.Style==2){w=(int)(h*5.75);h=(int)(h*2.0);}
                    }
                    break;
            }
            natural=new Size(w,h);
            float factor=Math.Min(1f,Math.Min(320f/w,240f/h));
            return new Size(Math.Max(1,(int)(w*factor)),Math.Max(1,(int)(h*factor)));
        }
        void Draw(Graphics g,Layer l,Scene s,Stats st,DateTime now)
        {
            int rgb=l.Color<0?s.Accent:l.Color;
            Color fg=C(rgb),ac=C(s.Accent);
            float w=natural.Width,h=natural.Height;
            if(l.Character){
                int mood=l.Style;
                if(mood==0)mood=st.Running?2:st.Values[0]>=65?3:now.Hour<6?2:st.Values[0]>=30?1:0;
                if(l.Kind=="chibi")BuddyLook.PaintGirl(g,l.Size,Frame(now),mood,l.Outfit,l.Source);
                else if(l.Kind=="anime")Anime.Draw(g,l.Source,l.Size,Frame(now),mood,-1,-1,-1);
                else if(l.Kind=="decal")Decals.Draw(g,l.Source,l.Size,Frame(now),mood);
                else if(l.Kind=="pixel")PixelCast.Draw(g,l.Source,l.Size,Frame(now),mood,-1,-1);
                else if(l.Kind=="buddy"){
                    if(!Away){
                        var look=Companion??new BuddyLook();
                        var pose=BuddyPose.At(look,BuddyPose.Seconds,mood);
                        if(l.Style==0){
                            float dx=Math.Max(-l.X,Math.Min(320-l.X-l.Size,pose.X*Math.Min(.25f,l.Size/480f)));
                            g.TranslateTransform(dx,0);
                            l.Bounds=new Rectangle(l.X+(int)dx,l.Y,l.Size,l.Size);
                        }
                        else pose=new BuddyPose{Mood=mood};
                        pose.Paint(g,look,l.Size,Frame(now),true);
                    }
                }
                else Sprites.Draw(g,l.Source,l.Size,Frame(now),mood);
            }
            else if(l.Kind=="dial" || l.Kind=="focus")
            {
                bool timer=l.Kind=="focus";
                float rad=w/2;
                g.TranslateTransform(rad,rad);
                for(int i=0;i<60;i++)
                {
                    bool major=i%5==0;
                    bool active=i<60.0*st.Remaining/st.Total;
                    Art.Line(g,timer?(active?ac:A(rgb,55)):fg,(major?.019f:.008f)*w,0,3-rad,0,w*(major?.084f:.046f)-rad);
                    g.RotateTransform(6);
                }
                if(timer)
                {
                    Label(g,st.Running?"FOCUS":st.Remaining==0?"DONE":st.Remaining==st.Total?"READY":"PAUSED",-rad,-w*.21f,w,w*.068f,ac,"Consolas",true);
                    Label(g,(st.Remaining/60).ToString("00")+":"+(st.Remaining%60).ToString("00"),-w*.38f,-w*.13f,w*.76f,w*.26f,fg,face,true);
                    Label(g,st.Total/60+" MIN",-rad,w*.16f,w,w*.062f,fg,"Consolas",true);
                }
                else
                {
                    g.RotateTransform(now.Hour*30+now.Minute*.5f);
                    Art.Line(g,fg,w*.047f,0,w*.05f,0,-w*.24f);
                    g.RotateTransform(now.Minute*6-now.Hour*30-now.Minute*.5f);
                    Art.Line(g,fg,w*.028f,0,w*.07f,0,-w*.37f);
                    g.RotateTransform((now.Second-now.Minute)*6);
                    Art.Line(g,ac,w*.013f,0,w*.10f,0,-w*.44f);
                    Art.Dot(g,ac,0,0,w*.042f);
                }
            }
            else if(l.Kind=="metric")
            {
                int id=l.Source;
                string tag=id==3 && s.Layers.Any(other=>!other.Hidden && other.Kind=="metric" && other.Source==2)?"TEMP":Stats.Tags[id],value=st.Value(id);
                if(id==13)tag="USED";
                float ratio=st.Ratio(id);
                if(l.Style==0){
                    Label(g,tag,0,h*.15f,w*.39f,h*.7f,ac,"Consolas");
                    Label(g,value,w*.42f,0,w*.58f,h,fg,face);
                }else if(l.Style==1){
                    Art.Dot(g,ac,2.5f,h*.15f,2.4f);
                    Label(g,tag,10,0,w-10,h*.30f,fg,"Consolas");
                    Label(g,value,0,h*.41f,w*.68f,h*.58f,fg,face);
                    for(int i=0;i<6;i++)
                        Art.Rect(g,i<Math.Round(6*ratio)?ac:A(rgb,66),w*.71f+(w*.05f*i),h*.55f,w*.026f,h*.30f);
                }else if(l.Style==2){
                    Label(g,tag+"  /  LIVE",0,0,w,h*.23f,ac,"Consolas");
                    Label(g,value,0,h*.27f,w*.455f,h*.76f,fg,face);
                    float x=w*.51f,dx=w*.49f/47;
                    for(int row=0;row<4;row++)Art.Line(g,A(rgb,38),1,x,h*(.22f+row*.23f),w,h*(.22f+row*.23f));
                    for(int i=1;i<48;i++){
                        float a=(float)st.History[id,i-1], b=(float)st.History[id,i];
                        float y=h*(.91f-.78f*b);
                        if(i<48-st.Samples)continue;
                        Art.Line(g,A(s.Accent,38),dx,x+i*dx,y,x+i*dx,h*.92f);
                        Art.Line(g,ac,1.8f,x+(i-1)*dx,h*(.91f-.78f*a),x+i*dx,y);
                    }
                    Art.Dot(g,ac,w-2,h*(.91f-.78f*ratio),2.5f);
                }else{
                    using(var p=new Pen(A(rgb,55),w*.054f))g.DrawArc(p,w*.04f,w*.04f,w*.92f,w*.92f,130,280);
                    // GDI+ can reject an arc whose endpoints land on the same subpixel.
                    if(ratio>0)using(var p=new Pen(ac,w*.054f))g.DrawArc(p,w*.04f,w*.04f,w*.92f,w*.92f,130,Math.Max(2,280*ratio));
                    Label(g,value,w*.10f,h*.33f,w*.8f,h*.33f,fg,face,true);
                    Label(g,tag,w*.12f,h*.68f,w*.76f,h*.17f,fg,"Consolas",true);
                }
            }
            else if(l.Kind=="date" && l.Style==2)
            {
                Label(g,text,0,0,w,h*.48f,fg,face);
                Label(g,now.ToString("MMM yyyy",En).ToUpperInvariant(),0,h*.57f,w,h*.42f,fg,face);
            }
            else if(l.Kind=="time" && s.Twelve){
                Label(g,text,0,0,w*.85f,h,fg,face);
                Label(g,now.ToString("tt",En),w*.87f,h*.60f,w*.13f,h*.21f,fg,"Arial");
            }
            else Label(g,text,0,0,w,h,fg,face);
        }
        public void Dispose(){Image.Dispose();if(background!=null)background.Dispose();}
        static readonly ImageCodecInfo Codec=ImageCodecInfo.GetImageEncoders().First(c=>c.MimeType=="image/jpeg");
        public byte[] Jpeg(bool flip)
        {
            using(var frame=new Bitmap(Image))
            using(var ms=new MemoryStream(32768))
            using(var args=new EncoderParameters(1))
            {
                frame.RotateFlip(flip?RotateFlipType.Rotate270FlipNone:RotateFlipType.Rotate90FlipNone);
                args.Param[0]=new EncoderParameter(Encoder.Quality,85L);
                frame.Save(ms,Codec,args);
                return ms.ToArray();
            }
        }
    }
}
