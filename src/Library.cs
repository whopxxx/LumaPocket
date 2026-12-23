using System;
using System.Linq;
using System.Drawing;

namespace Luma
{
    // Library keys are persistent. Hundreds identify the shelf, the remainder the item.
    internal static class Library
    {
        public static readonly string[] Shelves={"精选场景","插画壁纸","像素贴纸","动态特效","主题配色","我的收藏","插画贴纸","像素角色","动漫角色"};
        static readonly int[] Motion={3,2,4,1,0,8,8,3,0,0,3,5};
        static readonly string[] ExtraTitles={"网络速览","留白时钟","显卡仪表","猫咪值班","暖心咖啡","月球来信"};
        static readonly string[] Palettes={"赤橙汽水","青柠薄荷","海盐苏打","午夜蓝莓","龙舌兰","樱桃果冻","日落加州","电子紫","森林来信","太妃糖","冰川","棉花糖"};
        // Highlight, foreground, backdrop and two complementary tones.
        public static readonly int[][] Swatches={
            new[]{0xff6738,0xfff4e7,0x241a1a,0xffbd62,0xf39580},
            new[]{0xbcf879,0xeaffef,0x11231e,0x62927d,0x45d0a5},
            new[]{0x55dbfe,0xf6ffff,0x112432,0x278ab6,0xa2efff},
            new[]{0x8e9dff,0xfaf9ff,0x191838,0x5255a6,0xe8caff},
            new[]{0xffdd4b,0xeef2dc,0x20271c,0xafbf65,0xf69452},
            new[]{0xff75a9,0xfff1f6,0x2a1024,0xba337d,0xffb9d5},
            new[]{0xff9263,0xffefbb,0x241535,0x855ce2,0xe8516e},
            new[]{0xdb92ff,0xeceaff,0x1b1537,0x6574ff,0x67ddff},
            new[]{0x94dab6,0xfff2db,0x102c30,0x4e8373,0xdde3a6},
            new[]{0xf2ad6b,0xffecd9,0x33271f,0xad6045,0xdda680},
            new[]{0xb2faf7,0xf4f8ff,0x122334,0x3b77a5,0xabbce5},
            new[]{0xffabb6,0xfff4d4,0x28213c,0xd1a8ef,0x9de4ed}
        };
        public static int Count(int shelf)
        {
            switch(shelf){
                case 0:return 24+Showcase.Names.Length;
                case 1:return Wallpapers.Names.Length;
                case 2:return Sprites.Names.Length;
                case 3:return Effects.Names.Length;
                case 4:return Swatches.Length;
                case 6:return Decals.Names.Length;
                case 7:return PixelCast.Names.Length;
                case 8:return Chibi.Names.Length+Anime.Names.Length;
                default:return 0;
            }
        }
        public static bool Valid(int key){return key>=0 && key%100<Count(key/100);}
        // Favorites store these keys. Keep 800–807 and 808–819 at their
        // original indices and append new chibis after the twelve portraits.
        internal const int FirstPortrait=8;
        const int AfterPortraits=20;
        internal static int FigureSource(int key,out bool portrait)
        {
            int n=key%100;
            portrait=n>=FirstPortrait && n<AfterPortraits;
            if(portrait)return n-FirstPortrait;
            return n<FirstPortrait?n:n-(AfterPortraits-FirstPortrait);
        }
        public static string Title(int key)
        {
            int n=key%100;
            switch(key/100){
                case 0:return n<12?Wallpapers.Names[n]:n<18?Scene.Titles[n-12]:n<24?ExtraTitles[n-18]:Showcase.Names[n-24];
                case 1:return Wallpapers.Names[n];
                case 2:return Sprites.Names[n];
                case 3:return Effects.Names[n];
                case 6:return Decals.Names[n];
                case 7:return PixelCast.Names[n];
                case 8:
                    bool portrait;
                    int source=FigureSource(key,out portrait);
                    return portrait?Anime.Names[source]:Chibi.Names[source];
                default:return Palettes[n];
            }
        }
        public static Scene Decorated(int n)
        {
            Scene s;
            if(n>=24){s=Showcase.Create(n-24);s.Wallpaper=Wallpapers.CoverStart+n-24;}
            else if(n<12)
            {
                s=new Scene{Design=0,Wallpaper=n,Effect=Motion[n],Accent=Wallpapers.Accents[n],Name=Title(n)};
                bool day=n==3||n==4||n==8||n==9;
                int ink=day?0x142737:0xfffaf0;
                if(n==8 || n==10){
                    s.Add("dial",12,12,107,ink);
                    s.Add("time",19,124,33,ink);
                }else{
                    s.Add("time",15,10,n==4?55:62,ink);
                    s.Add("date",18,n==4?67:73,12,ink,0,n==1||n==11?1:n==4?3:0);
                }
                if(n==2||n==7){
                    s.Add("sprite",17,119,58,-1,n==2?3:11);
                }
                if(n==5||n==10){
                    s.Add("metric",15,201,17,0xfbfbff,6);
                    s.Add("metric",116,201,17,0xfbfbff,7);
                    s.Add("metric",219,201,17,0xfbfbff,8);
                }else{
                    s.Add("metric",15,192,18,0xfffbf2,0,1);
                    s.Add("metric",116,192,18,0xfffbf2,3,1);
                    s.Add("metric",218,192,18,0xfffbf2,1,1);
                }
            }
            else if(n<18)s=Scene.Preset(n-12);
            else if(n==18)s=Network();
            else if(n==19)s=Simple();
            else if(n==20)s=Graphic();
            else{
                int t=n-21;
                s=new Scene{Blank=true,Name=Title(n),Accent=new[]{0xc9f495,0xffb478,0xc6aeff}[t],
                    Solid=new[]{0x1c2c2b,0x2f2225,0x16182f}[t],Effect=new[]{4,1,3}[t],Strength=48};
                s.Add("text",16,14,13,-1,0,1,new[]{"PANEL  /  CAT","COFFEE  BREAK","MOON  MAIL"}[t]);
                s.Add("time",211,9,34,0xfdf9ec);
                s.Add("sprite",87,44,146,-1,new[]{0,7,5}[t]);
                s.Add("text",17,203,15,0xfff8ed,0,2,new[]{"喵，今天也辛苦啦","喝一杯再出发","星星是宇宙的回信"}[t]);
                s.Add("metric",221,202,17,0xfff8ed,0);
            }
            s.Template=n;
            return s;
        }
        public static void Tint(Scene s,int id)
        {
            int[] pal=Swatches[id];
            s.Accent=pal[0];
            if(s.Blank && s.Photo==null && s.Wallpaper<0)s.Solid=pal[2];
            foreach(var l in s.Layers)
            {
                if(l.Color<0||l.Kind=="sprite")continue;
                l.Color=Art.C(l.Color).GetBrightness()>.5f?pal[1]:pal[2];
            }
        }
        public static Scene Apply(Scene current,int key)
        {
            var s=current.Copy();
            int n=key%100;
            switch(key/100){
                case 0:return Decorated(n);
                case 1:
                    s.Wallpaper=n;s.Solid=-1;s.Photo=null;s.Shade=0;
                    break;
                case 2:case 6:case 7:case 8:
                    if(s.Layers.Count>=32)throw new InvalidOperationException("图层已满，先移除一个图层");
                    if(key<300)s.Add("sprite",122,82,76,-1,n);
                    else if(key<700)s.Add("decal",119,79,82,-1,n);
                    else if(key<800)s.Add("pixel",106,66,108,-1,n);
                    else{
                        bool portrait;
                        int source=FigureSource(key,out portrait);
                        if(portrait)s.Add("anime",96,56,128,-1,source);
                        else s.Add("chibi",106,66,108,-1,source).Outfit=(int[])Chibi.Preset(source).Clone();
                    }
                    break;
                case 3:s.Effect=n;s.Strength=65;break;
                case 4:Tint(s,n);break;
            }
            return s;
        }
        public static Scene Surprise(Random dice)
        {
            if(dice.Next(4)==0)return Decorated(24+dice.Next(Showcase.Names.Length));
            int n=dice.Next(12);
            var s=Decorated(n);
            s.Name=Title(n)+" · 灵感版";
            s.Font=dice.Next(4);
            Tint(s,dice.Next(Palettes.Length));
            s.Effect=new[]{1,2,3,4,5,7,8,10}[dice.Next(8)];
            s.Strength=dice.Next(32,74);
            s.Layers.RemoveAll(l=>l.Kind=="sprite");
            int x=n==8||n==10?120:22;
            if(dice.Next(2)==1){
                s.Wallpaper=dice.Next(12,Wallpapers.Names.Length);
                s.Name=Wallpapers.Names[s.Wallpaper]+" · 灵感版";
                s.Shade=33;
                foreach(var layer in s.Layers)if(layer.Color>=0)layer.Color=0xfffaf2;
            }
            int kind=dice.Next(4);
            if(kind==0)s.Add("sprite",x,119,62,-1,dice.Next(Sprites.Names.Length),1);
            if(kind==1)s.Add("decal",x,119,62,-1,dice.Next(Decals.Names.Length),1);
            if(kind==2)s.Add("pixel",x,115,72,-1,dice.Next(PixelCast.Names.Length),1);
            if(kind==3){
                int girl=dice.Next(Chibi.Names.Length);
                s.Add("chibi",x,110,78,-1,girl,1).Outfit=Chibi.Preset(girl);
            }
            return s;
        }
        static Scene Network()
        {
            const int blue=0x6fe3ff, grey=0xa4aeb7, white=0xf6f7f8;
            var s=new Scene{Name="网络速览",Design=1,Accent=blue,Blank=true};
            s.Add("text",16,16,13,-1,0,1,"NETWORK   /   I O");
            s.Add("time",241,12,23,white);
            s.Add("metric",15,52,31,white,6,3);
            s.Add("metric",116,51,31,white,7,3);
            s.Add("metric",218,51,31,white,8,3);
            s.Add("text",18,154,12,grey,0,1,"SYSTEM   /   LOCAL");
            s.Add("metric",17,184,18,white,0,1);
            s.Add("metric",120,184,18,white,1,1);
            s.Add("metric",222,184,18,white,5,1);
            return s;
        }
        static Scene Simple()
        {
            var s=new Scene{Name="留白时钟",Design=3,Accent=0xff572f,Blank=true};
            s.Add("date",19,20,15,0xf9f5ee,0,1);
            s.Add("text",211,23,12,-1,0,1,"LOCAL TIME");
            s.Add("time",16,55,110,0xfff9f0);
            s.Add("text",20,186,18,-1,0,2,"慢一点，也很好。");
            s.Add("date",205,190,13,0xe0e0de,0,3);
            return s;
        }
        static Scene Graphic()
        {
            const int white=0xf7ede0;
            var s=new Scene{Name="显卡仪表",Design=1,Accent=0xff9564,Blank=true};
            s.Add("text",17,14,13,-1,0,1,"GEFORCE   /   GPU");
            s.Add("time",213,11,22,white,0,1);
            s.Add("metric",16,46,56,white,3,2);
            s.Add("metric",16,127,18,white,2,1);
            s.Add("metric",118,127,18,white,9,1);
            s.Add("metric",220,127,18,white,11,1);
            s.Add("metric",16,184,18,white,4,1);
            s.Add("metric",118,184,18,white,13,1);
            s.Add("metric",220,184,18,white,10,1);
            return s;
        }
    }
}
