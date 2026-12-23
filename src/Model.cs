using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Luma
{
    public class Layer
    {
        public string Kind, Text = "";
        public int X, Y, Size, Color = -1, Source, Style;
        public bool Hidden;
        public int[] Outfit;
        [ScriptIgnore] public bool Character {get{return Kind=="sprite"||Kind=="chibi"||Kind=="anime"||Kind=="decal"||Kind=="pixel"||Kind=="buddy";}}
        [ScriptIgnore] public int MaxSize {get{return Kind=="dial"||Kind=="focus"?240:Character?220:110;}}
        [ScriptIgnore] public Rectangle Bounds;
        public Layer Copy() {
            Layer copy=(Layer)MemberwiseClone();
            if(Outfit!=null)copy.Outfit=(int[])Outfit.Clone();
            return copy;
        }
        [ScriptIgnore] public string Name
        {
            get
            {
                switch(Kind) {
                    case "time":return "数字时钟";
                    case "date":return "日期";
                    case "dial":return "指针时钟";
                    case "focus":return "专注计时";
                    case "sprite":return Sprites.Names[Source];
                    case "chibi":return Chibi.Names[Source];
                    case "anime":return Anime.Names[Source];
                    case "decal":return Decals.Names[Source];
                    case "pixel":return PixelCast.Names[Source];
                    case "buddy":return "我的口袋伙伴";
                    case "metric":return Stats.Names[Source];
                    default:return Text.Length==0?"文字":Text;
                }
            }
        }
    }

    public class Scene
    {
        public string Name, Photo;
        public int Design, Accent, Font, Shade, Solid=-1;
        public int Wallpaper=-1,Effect,Strength=65,Template=-1;
        [ScriptIgnore] public bool Animated {get{return Effect>0 || Layers.Any(l=>l.Character&&!l.Hidden);}}
        public bool Twelve, Blank;
        public List<Layer> Layers = new List<Layer>();
        public Scene Copy()
        {
            var s=(Scene)MemberwiseClone();
            s.Layers=Layers.Select(l=>l.Copy()).ToList();
            return s;
        }
        public Layer Add(string kind,int x,int y,int size,int color,int source=0,int style=0,string text="")
        {
            var l=new Layer{Kind=kind,X=x,Y=y,Size=size,Color=color,Source=source,Style=style,Text=text};
            Layers.Add(l);
            return l;
        }
        public static readonly string[] Titles={"日照金山","性能脉冲","星际漫游","白昼时计","专注一刻","像素伙伴"};
        public static readonly string[] Codes={"ALPINE","PULSE","ORBIT","DIAL","FOCUS","PIXEL"};
        public static readonly int[] Colors={0xff632e,0xbaff67,0xb2afff,0xf75028,0xadf6c9,0xffcc53};
        public static Scene Preset(int i)
        {
            const int ivory=0xfff8e9, white=0xf6f8fb, ink=0x132429, ash=0xb4b8be;
            var s=new Scene{Name=Titles[i],Design=i,Accent=Colors[i]};
            switch(i)
            {
                case 0:
                    s.Add("time",13,5,72,ink);
                    s.Add("date",19,76,13,ink,0,0);
                    s.Add("metric",19,190,18,ivory,0,1);
                    s.Add("metric",120,190,18,ivory,3,1);
                    s.Add("metric",222,190,18,ivory,1,1);
                    break;
                case 1:
                    s.Add("text",16,12,12,-1,0,1,"SYSTEM   /   01");
                    s.Add("time",251,9,18,white);
                    s.Add("metric",14,39,58,white,0,2);
                    s.Add("metric",17,127,18,white,2,1);
                    s.Add("metric",120,127,18,white,3,1);
                    s.Add("metric",223,127,18,white,4,1);
                    s.Add("metric",17,186,18,white,1,1);
                    s.Add("metric",120,186,18,white,5,1);
                    s.Add("metric",223,186,18,white,11,1);
                    break;
                case 2:
                    s.Add("date",20,16,13,-1,0,0);
                    s.Add("time",13,30,76,white);
                    s.Add("metric",17,202,16,white,0);
                    s.Add("metric",118,202,16,white,2);
                    s.Add("metric",218,202,16,white,3);
                    break;
                case 3:
                    s.Add("dial",10,32,174,ink);
                    s.Add("date",198,39,17,ink,0,2);
                    s.Add("time",195,89,37,ink);
                    s.Add("metric",199,164,17,ink,0,1);
                    break;
                case 4:
                    s.Add("focus",61,11,198,white);
                    s.Add("text",103,212,12,-1,0,1,"ONE AT A TIME");
                    break;
                case 5:
                    s.Add("text",16,13,14,-1,0,1,"GOOD DAY!");
                    s.Add("time",16,159,58,white);
                    s.Add("date",210,175,14,ash,0,2);
                    break;
            }
            return s;
        }
        public void Validate()
        {
            if(Design<0 || Design>=Titles.Length || Layers==null || Layers.Count>32 ||
               Effect<0 || Effect>=Effects.Names.Length || Strength<1 || Strength>100 ||
               !Wallpapers.Valid(Wallpaper) || Template< -1 || Template>=Library.Count(0) ||
               string.IsNullOrWhiteSpace(Name) || Name.Length>28 || Font<0 || Font>3 ||
               Shade<0 || Shade>100 || Accent<0 || Accent>0xffffff || Solid< -1 || Solid>0xffffff) throw new InvalidDataException("场景数据无效");
            foreach(var l in Layers)
            {
                if(l==null || !new[]{"time","metric","text","focus","date","dial","sprite","chibi","anime","decal","pixel","buddy"}.Contains(l.Kind) ||
                   (l.Kind=="chibi" && !BuddyLook.ValidOutfit(l.Outfit)) ||
                   l.Size<8 || l.Size>l.MaxSize || l.Color< -1 || l.Color>0xffffff ||
                   l.Source<0 || l.Source>=(l.Kind=="sprite"?Sprites.Names.Length:l.Kind=="chibi"?Chibi.Names.Length:l.Kind=="anime"?Anime.Names.Length:l.Kind=="pixel"?PixelCast.Names.Length:l.Kind=="decal"?Decals.Names.Length:Stats.Names.Length) || l.Style<0 || l.Style>3 ||
                   l.X<0 || l.Y<0 || l.X>=320 || l.Y>=240 || l.Text==null || l.Text.Length>80)
                    throw new InvalidDataException("图层数据无效");
            }
            if(!string.IsNullOrEmpty(Photo))
            {
                if(Photo.Length>450000) throw new InvalidDataException();
                using(var b=ReadPhoto()) if(b.Width!=320 || b.Height!=240) throw new InvalidDataException();
            }
        }
        public Bitmap ReadPhoto()
        {
            using(var stream=new MemoryStream(Convert.FromBase64String(Photo)))
            using(var img=Image.FromStream(stream)){
                if(img.Width!=320 || img.Height!=240)throw new InvalidDataException("壁纸尺寸无效");
                return new Bitmap(img);
            }
        }
        public void LoadPhoto(string file)
        {
            using(var img=Image.FromFile(file))
            using(var b=new Bitmap(320,240))
            using(var stream=new MemoryStream())
            {
                if(img.PropertyIdList.Contains(0x112))
                {
                    int n=img.GetPropertyItem(0x112).Value[0];
                    if(n==6)img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    if(n==3)img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    if(n==8)img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                }
                float scale=Math.Max(320f/img.Width,240f/img.Height);
                float w=img.Width*scale,h=img.Height*scale;
                using(var g=Graphics.FromImage(b))
                {
                    g.Clear(System.Drawing.Color.Black);
                    g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(img,(320-w)/2,(240-h)/2,w,h);
                }
                b.Save(stream,ImageFormat.Png);
                Photo=Convert.ToBase64String(stream.ToArray());
                Solid=Wallpaper=-1;
                if(Shade==100)Shade=0;
            }
        }
    }

    public class Settings
    {
        public List<Scene> Scenes=new List<Scene>();
        public int Index, Brightness=25, Interval=1, Cycle, Minutes=25;
        public bool Output, Flip, Tray=true;
        public List<int> Favorites=new List<int>();
        public int Best,Friend,Hearts,Spins;
        public BuddyBook Buddy=new BuddyBook();
        public string FriendName="小满",Options="面馆，火锅，寿司，烤肉，炒饭，轻食";
        public bool Slow;
        [ScriptIgnore] public Scene Current {get{return Scenes[Index];}}
        public static string Folder { get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LumaPanel");}}
        static string FileName {get{return Path.Combine(Folder,"studio.json");}}
        static JavaScriptSerializer Serializer {get{return new JavaScriptSerializer{MaxJsonLength=12000000};}}
        public static Settings Load()
        {
            if(File.Exists(FileName))
            {
                try
                {
                    var s=Serializer.Deserialize<Settings>(File.ReadAllText(FileName));
                    if(s.Scenes.Count>24 || s.Index<0 || s.Index>=s.Scenes.Count ||
                       !new[]{1,2,5}.Contains(s.Interval) || !new[]{0,15,30,60,300}.Contains(s.Cycle) ||
                       s.Minutes<1 || s.Minutes>120 || s.Brightness<1 || s.Brightness>100)
                        throw new InvalidDataException();
                    foreach(var scene in s.Scenes)scene.Validate();
                    if(s.Favorites==null)s.Favorites=new List<int>();
                    s.Favorites=s.Favorites.Where(Library.Valid).Distinct().ToList();
                    if(s.Friend<0||s.Friend>=Sprites.Names.Length)s.Friend=0;
                    if(s.Buddy==null)s.Buddy=new BuddyBook();
                    s.Buddy.Normalize(s.Friend);
                    s.Buddy.Records[0]=Math.Max(s.Best,s.Buddy.Records[0]);
                    if(string.IsNullOrEmpty(s.FriendName))s.FriendName="小满";
                    if(!Arcade.ValidOptions(s.Options))s.Options=new Settings().Options;
                    return s;
                }
                catch(Exception)
                {
                    File.Copy(FileName,FileName+"."+DateTime.Now.Ticks+".bak");
                }
            }
            var d=new Settings();
            for(int i=0;i<Scene.Titles.Length;i++) d.Scenes.Add(Scene.Preset(i));
            return d;
        }
        public void Save()
        {
            Directory.CreateDirectory(Folder);
            string temp=FileName+".tmp";
            File.WriteAllText(temp,Serializer.Serialize(this));
            if(File.Exists(FileName))File.Replace(temp,FileName,null);
            else File.Move(temp,FileName);
        }
        public static void Export(string path,Scene s) {File.WriteAllText(path,Serializer.Serialize(s));}
        public static Scene Import(string path)
        {
            if(new FileInfo(path).Length>700000)throw new InvalidDataException("场景文件过大");
            var s=Serializer.Deserialize<Scene>(File.ReadAllText(path));
            s.Validate();
            return s;
        }
    }

    internal sealed class Stats : IDisposable
    {
        public static string[] Names={"CPU 使用率","内存使用率","GPU 使用率","显卡温度","显存使用率","系统盘使用率","下载速度","上传速度","开机时长","显卡功耗","显卡频率","显卡风扇","已用内存","已用显存","磁盘可用空间"};
        public static string[] Tags={"CPU","RAM","GPU","GPU","VRAM","DISK","DL","UL","UP","PWR","CLK","FAN","RAM","VRAM","FREE"};
        public Telemetry T=new Telemetry();
        public double[] Values=new double[Names.Length];
        public double[,] History=new double[Names.Length,48];
        public int Samples;
        public int Remaining=1500,Total=1500;
        public bool Running;
        DateTime deadline;
        public void Reset(int minutes){Running=false;Remaining=Total=minutes*60;}
        public void Toggle()
        {
            if(Remaining==0)Remaining=Total;
            Running=!Running;
            if(Running)deadline=DateTime.UtcNow.AddSeconds(Remaining);
        }
        public bool Tick()
        {
            if(!Running)return false;
            Remaining=Math.Max(0,(int)Math.Ceiling((deadline-DateTime.UtcNow).TotalSeconds));
            if(Remaining==0){Running=false;return true;}
            return false;
        }
        static bool NeedsGpu(Scene s)
        {
            return s!=null && s.Layers.Any(l=>!l.Hidden && l.Kind=="metric" &&
                (l.Source>=2 && l.Source<=4 || l.Source>=9 && l.Source<=11 || l.Source==13));
        }
        public void Sample(Scene s,Scene preview=null)
        {
            T.GpuEnabled=NeedsGpu(s)||NeedsGpu(preview);
            T.Sample();
            Values=new[]{T.Cpu,T.Ram,T.Gpu,T.GpuTemp,T.Vram,T.Disk,T.Down,T.Up,T.Uptime,T.GpuPower,T.GpuClock,T.GpuFan,T.RamGB,T.VramGB,T.DiskFreeGB};
            for(int i=0;i<Values.Length;i++)
            {
                for(int j=1;j<48;j++) History[i,j-1]=History[i,j];
                History[i,47]=Ratio(i);
            }
            Samples=Math.Min(48,Samples+1);
        }
        public float Ratio(int i)
        {
            double max=100;
            if(i==6||i==7)max=125000000;
            if(i==8)max=86400;
            if(i==9)max=200;
            if(i==10)max=3000;
            if(i==12)max=T.RamTotalGB;
            if(i==13)max=T.VramTotalGB;
            if(i==14)max=T.DiskTotalGB;
            return (float)Math.Max(0,Math.Min(1,Values[i]/Math.Max(1,max)));
        }
        public string Value(int i)
        {
            double v=Values[i];
            if(v<0)return "—";
            if(i==3)return v.ToString("0")+"°C";
            if(i==6||i==7)return v<1024 ? v.ToString("0")+"B/s" : v<1048576 ? (v/1024).ToString("0")+"K/s":(v/1048576).ToString("0.#")+"M/s";
            if(i==8)return v<3600?((int)v/60)+"m":(v/3600).ToString("0.#")+"h";
            if(i==9)return v.ToString("0")+"W";
            if(i==10)return v.ToString("0")+"M";
            if(i>=12)return v.ToString("0.#")+"G";
            return v.ToString("0")+"%";
        }
        public void Dispose(){T.Dispose();}
    }
}
