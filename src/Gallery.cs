using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace Luma
{
    internal partial class Studio
    {
        int section,shelf,page,picked=-1;
        int[] keys=new int[0];
        readonly Random dice=new Random();
        readonly Dictionary<int,Bitmap> covers=new Dictionary<int,Bitmap>();
        readonly Renderer demo=new Renderer();
        Scene candidate;
        DateTime previewUntil;
        bool Previewing {get{return section==1 && candidate!=null && DateTime.UtcNow<previewUntil;}}
        public void ShowLibrary(){Navigate(1);}
        void ClearCovers(){
            foreach(var b in covers.Values)b.Dispose();
            covers.Clear();
        }
        void Navigate(int destination,bool send=true)
        {
            if(section==2)arcade.Pause();
            section=destination;tab=0;selected=null;previewUntil=DateTime.MinValue;
            toast="";SyncChat();
            ClearCovers();candidate=null;ClearThumbnails();
            if(section==1)VisitShelf(shelf,page,picked);
            if(section==2)arcade.Redraw(config);
            ResetRate();nextOutput=DateTime.MinValue;
            DrawFrame(send);
        }
        void VisitShelf(int which,int number=0,int prefer=-1)
        {
            shelf=which;
            keys=shelf==5 ? config.Favorites.ToArray() : Enumerable.Range(100*shelf,Library.Count(shelf)).ToArray();
            if(shelf==0)keys=keys.Skip(24).Concat(keys.Take(24)).ToArray();
            if(shelf==8)keys=keys.Skip(Library.FirstPortrait).Concat(keys.Take(Library.FirstPortrait)).ToArray();
            page=Math.Min(Math.Max(0,number),Math.Max(0,(keys.Length-1)/9));
            ClearCovers();
            if(keys.Length==0){CancelPick();return;}
            Pick(keys.Skip(9*page).Take(9).Contains(prefer)?prefer:keys[9*page]);
        }
        void CancelPick()
        {
            picked=-1;candidate=null;previewUntil=DateTime.MinValue;
            nextOutput=DateTime.MinValue;DrawFrame(true);Invalidate();
        }
        void Pick(int key)
        {
            try{
                candidate=key<0?Library.Surprise(dice):Library.Apply(S,key);
                picked=key;previewUntil=DateTime.MinValue;
                sampleAt=nextOutput=DateTime.MinValue;DrawFrame(true);
            }catch(InvalidOperationException ex){CancelPick();Toast(ex.Message);}
        }
        void Star(int key)
        {
            if(!config.Favorites.Remove(key))config.Favorites.Insert(0,key);
            if(shelf==5)VisitShelf(5,page,picked);
            MarkDirty();Invalidate();
        }
        void ApplyPick(bool create)
        {
            if(candidate==null)return;
            var choice=candidate.Copy();
            if(create){
                if(config.Scenes.Count>=24){Toast("场景已满，可以先导出并移除旧场景");return;}
                if(picked>=100)choice.Name=Library.Title(picked)+" · "+S.Name.Substring(0,Math.Min(S.Name.Length,14));
                Navigate(0,false);NewScene(choice);
            }else{
                int key=picked;
                Navigate(0,false);
                Edit(()=>config.Scenes[config.Index]=choice);
                if((key>=200&&key<300)||key>=600)SelectLayer(S.Layers.Last());
                sampleAt=DateTime.MinValue;
            }
            Toast(create?"已加入我的场景":"已应用，可用 Ctrl+Z 撤销");
        }
        void PreviewPick()
        {
            if(!config.Output){Toast("先在右上角开始投屏");return;}
            previewUntil=Previewing?DateTime.MinValue:DateTime.UtcNow.AddSeconds(8);
            nextOutput=DateTime.MinValue;DrawFrame(true);
        }
        void Navigation()
        {
            string[] labels={"工作台","素材库","游乐场"};
            for(int j=0;j<3;j++){
                int k=j,x=310+107*j;
                bool over=Area(x,14,101,38,()=>{if(section!=k)Navigate(k);});
                if(k==section||over)Box(x,14,101,38,10,k==section?0x313d2b:Card);
                int color=k==section?Lime:over?Light:Soft;
                Glyph(new[]{"screen","tiles","game"}[k],x+23,33,color,16);
                TextAt(labels[k],x+40,33,14,color,true);
            }
        }
        Bitmap Cover(int key)
        {
            Bitmap img;
            if(covers.TryGetValue(key,out img))return img;
            int n=key%100;
            using(var r=new Renderer())
            {
                if(key<100)r.Render(Library.Decorated(n),stats,DateTime.Now);
                else if(key<200)r.Render(new Scene{Wallpaper=n},stats,DateTime.Now);
                else using(var dc=Graphics.FromImage(r.Image)){
                    dc.SmoothingMode=SmoothingMode.AntiAlias;
                    dc.Clear(C(0x101620));
                    if(key<300||key>=600){
                        int[] tints={0x313744,0x2a333d,0x392b42,0x203937};
                        dc.Clear(C(tints[n%4]));
                        for(int x=0;x<320;x+=18)for(int y=0;y<240;y+=18)Art.Dot(dc,A(0xffffff,22),x,y,1);
                        dc.TranslateTransform(68,28);
                        if(key<300)Sprites.Draw(dc,n,184,6,1);
                        else if(key<700)Decals.Draw(dc,n,184,6,1);
                        else if(key<800)PixelCast.Draw(dc,n,184,6,1,-1,-1);
                        else{
                            bool portrait;
                            int source=Library.FigureSource(key,out portrait);
                            if(portrait){dc.TranslateTransform(-15,-15);Anime.Draw(dc,source,214,6,0,-1,-1,-1);}
                            else BuddyLook.PaintGirl(dc,184,6,0,Chibi.Preset(source));
                        }
                    }else if(key<400){
                        using(var sky=new LinearGradientBrush(new Rectangle(0,0,320,240),C(0x111327),C(0x2e3357),90))dc.FillRectangle(sky,0,0,320,240);
                        Effects.Draw(dc,n,32,0xffc575,100);
                        if(n==0)Renderer.Label(dc,"OFF",0,94,320,48,C(Muted),"Arial",true);
                    }else{
                        var pal=Library.Swatches[n];
                        for(int j=0;j<5;j++)Art.Rect(dc,C(pal[j]),j*64,0,64,240);
                    }
                }
                img=new Bitmap(185,139);
                using(var dc=Graphics.FromImage(img)){
                    dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    dc.DrawImage(r.Image,0,0,185,139);
                }
            }
            covers[key]=img;return img;
        }
        void Gallery()
        {
            Art.Rect(g,C(Canvas),223,67,627,681);
            TextAt("浏览素材",24,109,19,Light,true);
            string[] symbols={"tiles","photo","game","spark","sun","star","add","game","star"};
            int[] order={0,1,2,6,7,8,3,4,5};
            Caption(order.Sum(a=>Library.Count(a))+"",148,109,15,Lime,true,43,2);
            for(int i=0;i<order.Length;i++)
            {
                int n=order[i],y=139+44*i+(n==5?8:0);
                int amount=n==5?config.Favorites.Count:Library.Count(n);
                bool hot=Area(14,y,194,40,()=>VisitShelf(n));
                int color=n==shelf?Lime:hot?Light:Soft;
                if(hot||n==shelf)Box(14,y,194,40,10,n==shelf?0x303a2b:Card);
                Glyph(symbols[n],39,y+20,color);
                TextAt(Library.Shelves[n],60,y+20,15,color,true);
                Caption(amount.ToString("00"),146,y+20,13,color,false,43,2);
            }
            Line(24,490,198,490);
            Box(16,556,190,168,14,0x282c33,0x3b4047);
            Glyph("spark",47,590,0xffdc85,22);TextAt("灵感盲盒",68,591,16,Light,true);
            TextAt("随机搭配一套新场景",32,632,13,Soft);
            Button(32,664,158,40,picked<0&&candidate!=null?"再来一次":"试试手气",()=>Pick(-1),"reset",true);
            TextAt(Library.Shelves[shelf],247,109,20,Light,true);
            Caption(keys.Length.ToString("00")+"   ITEMS",353,110,12,Muted,true);
            int pages=Math.Max(1,(keys.Length+8)/9);
            IconButton("back",708,109,"上一页",()=>VisitShelf(shelf,page-1),page>0);
            Caption((page+1)+"  /  "+pages,729,109,14,Soft,true,56,1);
            IconButton("next",805,109,"下一页",()=>VisitShelf(shelf,page+1),page<pages-1);
            if(keys.Length==0){
                Glyph("star",536,340,Muted,46);
                TextAt("点击卡片上的星标，收藏喜欢的素材",270,404,15,Soft,false,530,1);
            }
            for(int i=0;i<9&&9*page+i<keys.Length;i++){
                int k=keys[9*page+i],x=245+(i%3)*196,y=149+(i/3)*192;
                bool over=Area(x,y,182,177,()=>Pick(k),"选择素材");
                bool active=k==picked;
                Box(x,y,182,177,11,active?0x2c3628:over?Hover:Paper,active?0x9fc477:over?0x565b65:0x2e3034);
                ImageBox(Cover(k),x+6,y+6,170,127,7);
                TextAt(Library.Title(k),x+13,y+154,14,active?Lime:Light,true,128);
                bool fav=config.Favorites.Contains(k);
                bool star=Area(x+138,y+137,39,36,()=>Star(k),fav?"取消收藏":"收藏");
                Glyph(fav?"filled":"star",x+158,y+154,star?Light:fav?0xffd56e:Muted,16);
            }
            TextAt("应用预览",876,109,17,Light,true);
            if(candidate==null){
                TextAt("选择任意素材查看效果",875,217,14,Soft);
                return;
            }
            Caption("320 × 240",1033,109,12,Muted,true,100,2);
            Box(871,143,266,202,12,0x0a0b0b,Edge);
            ImageBox(demo.Image,876,148,256,192,9);
            TextAt(picked<0?candidate.Name:Library.Title(picked),876,383,20,Light,true,250);
            string info=picked<0?"随机搭配":Library.Shelves[picked/100];
            TextAt(info+"   /   "+(candidate.Animated?"动态":"静态"),876,416,13,Soft);
            Line(876,450,1134,450);
            string desc=picked<100?"整套布局和配色一起使用。":picked<200?"替换壁纸，保留你排好的图层。":picked<300||picked>=600?"新增独立图层，可拖动、缩放或换形象。":picked<400?"特效位于壁纸上方、文字下方。":"更新主题色和图层的明暗配色。";
            TextAt(desc,876,482,13,Light);
            if(picked>=700 || picked>=200&&picked<300)
                Button(876,502,258,36,"设为口袋伙伴",()=>{
                    int key=picked;
                    ShowBuddy();
                    if(key>=800){
                        bool portrait;
                        int source=Library.FigureSource(key,out portrait);
                        if(portrait)ChooseAnime(source);
                        else ChooseLook(source,true);
                    }else if(key>=700)ChoosePixel(key%100);
                    else ChooseLook(key%100,false);
                },"game");
            else TextAt(picked<100?"新建场景可保留现在的设计。":"应用后可用 Ctrl+Z 撤销。",876,509,13,Soft);
            Button(876,552,258,41,Previewing?"结束试播  "+Math.Max(1,Math.Ceiling((previewUntil-DateTime.UtcNow).TotalSeconds))+"s":"副屏试播 8 秒",PreviewPick,Previewing?"pause":"play");
            Button(876,625,258,42,"应用到当前场景",()=>ApplyPick(false),"check",picked>=100);
            Button(876,678,258,42,"新建为独立场景",()=>ApplyPick(true),"add",picked<100);
        }
    }
}
