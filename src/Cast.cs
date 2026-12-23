using System;
using System.Drawing;
using System.Windows.Forms;

namespace Luma
{
    internal partial class Studio
    {
        int castPage=3;
        void ChooseLook(int i,bool girl)
        {
            castPage=girl?0:2;
            if(girl)Look.Dress(i);
            else Look.Adopt(config.Friend=i);
            Life.Begin(config);BuddyRefresh();
        }
        void ChoosePixel(int i)
        {
            castPage=1;
            Look.DressPixel(i);Life.Begin(config);BuddyRefresh();
        }
        void ChooseAnime(int i)
        {
            castPage=3;
            Look.DressAnime(i);Life.Begin(config);BuddyRefresh();
        }
        void EditSketch()
        {
            string data=PixelPad.Edit(this,Look.Sketch??Book.LastSketch);
            if(!PixelPad.Valid(data))return;
            Book.LastSketch=Look.Sketch=data;Look.Girl=Look.Pixel=Look.Portrait=Look.Face=-1;
            Life.Say("我从画纸里跑出来啦！",3);BuddyRefresh();
        }
        void DrawCastIcon(int i,int size,bool over)
        {
            if(!g.IsVisible(0,0,size,size))return;
            // Preset icons are immutable. Keep the twelve bitmaps only until navigation.
            if(over){Anime.Draw(g,i,size,4,1,-1,-1,-1);return;}
            int key=-1-i;
            Bitmap icon;
            if(!covers.TryGetValue(key,out icon)){
                int px=(int)Math.Ceiling(scale*size);
                icon=new Bitmap(px,px,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                using(var dc=Graphics.FromImage(icon))Anime.Draw(dc,i,px,4,0,-1,-1,-1);
                covers.Add(key,icon);
            }
            g.DrawImage(icon,0,0,size,size);
        }
        void Cast()
        {
            Segment(140,new[]{"全身 12","Q 版 8","像素 12","萌物 16"},(castPage+1)%4,i=>{castPage=(i+3)%4;Invalidate();});
            var names=castPage==0?Chibi.Names:castPage==1?PixelCast.Names:castPage==3?Anime.Names:Sprites.Names;
            int cols=castPage==0?3:4,width=castPage==0?89:66,height=castPage==2?78:104;
            int current=Look.Sketch!=null?-1:castPage==0?Look.Girl:castPage==1?Look.Pixel:castPage==3?Look.Portrait:Look.Girl<0&&Look.Portrait<0&&Look.Pixel<0?Look.Pet:-1;
            for(int i=0;i<names.Length;i++){
                int k=i,x=876+(i%cols)*width,y=195+(i/cols)*height;
                bool over=Area(x,y,width-7,height-7,()=>{if(castPage==3)ChooseAnime(k);else if(castPage==1)ChoosePixel(k);else ChooseLook(k,castPage==0);},names[k]);
                int color=castPage==0||castPage==3?Pink:castPage==1?0xb4bfff:Lime;
                Box(x,y,width-7,height-7,9,over?Hover:castPage==3?0x352e42:castPage==0?0x332d38:castPage==1?0x2b3043:Card,i==current?color:-1);
                int size=castPage==0?72:castPage==3?76:castPage==1?56:46;
                var state=g.Save();g.TranslateTransform(x+(width-7-size)/2,y+(height-25-size)/2);
                if(castPage==0)BuddyLook.PaintGirl(g,size,6,over?1:0,Chibi.Preset(i));
                else if(castPage==1)PixelCast.Draw(g,i,size,3,over?1:0,-1,-1);
                else if(castPage==3)DrawCastIcon(i,size,over);
                else Sprites.Draw(g,i,size,3,over?1:0);
                g.Restore(state);
                TextAt(names[i],x+1,y+height-21,names[i].Length>4?10:11,i==current?color:Light,false,width-9,1);
            }
            if(castPage==0){
                bool hot=Area(1054,403,82,97,EditSketch);
                Box(1054,403,82,97,9,hot?Hover:Card,Look.Sketch!=null?Lime:Edge);
                Glyph("pen",1095,440,Lime,23);
                TextAt("手绘精灵",1054,478,12,Lime,true,82,1);
            }
            Button(876,518,125,38,Look.Sketch!=null?"继续画":"自己画一个",EditSketch,"pen");
            Button(1009,518,125,38,Look.Portrait>=0?"造型与道具":Look.Pixel>=0?"换色":"换装搭配",()=>ShowBuddyTab(1),"spark",true);
            Line(876,575,1134,575);
            Field(602,"桌面快捷键",hotkeyBusy?"已占用，点下方更换":"");
            Drop(621,Shortcuts[Book.Shortcut],()=>Choose(Shortcuts,ChangeShortcut));
            Switch(704,"登录后默认显示伙伴",Book.StartWithBuddy,()=>{Book.StartWithBuddy=!Book.StartWithBuddy;BuddyRefresh();});
        }
        void SketchPanel()
        {
            Field(158,"我的手绘精灵","16 × 16");
            Box(876,191,258,258,12,Card,Edge);
            var st=g.Save();g.TranslateTransform(893,208);
            PixelPad.Draw(g,Look.Sketch,224,0,0);g.Restore(st);
            Button(876,473,258,42,"打开像素画板",EditSketch,"pen",true);
            TextAt("可以带上它玩游戏，或拖到桌面。",876,556,13,Light);
            TextAt("在「我的搭配」里另存或导出。",876,590,13,Soft);
        }
        void FacePicker(int x,int y,bool anime){
            var options=anime?Anime.FaceNames:Chibi.Faces;
            string name=Look.Face<0?"角色原貌":options[Look.Face];
            Button(x,y,1134-x,38,name,()=>{
                var all=new string[options.Length+1];
                all[0]="角色原貌";Array.Copy(options,0,all,1,options.Length);
                Choose(all,i=>{
                    if(!anime && Look.Girl<0)Look.Dress(0);
                    Look.Face=i-1;BuddyRefresh();
                });
            },"down");
        }
        void PixelClothes()
        {
            bool anime=Look.Portrait>=0;
            Field(158,anime?"日系全身角色":"像素角色");
            Drop(179,Look.Title(),()=>{if(anime)Choose(Anime.Names,ChooseAnime);else ChoosePixelMenu();});
            Field(263,"头发颜色");Hues(Chibi.HairColors,3,310);
            Field(416,"服装颜色");Hues(Chibi.DressColors,4,463);
            if(anime){
                Field(555,"脸型");FacePicker(935,536,true);
                Switch(607,"显示专属道具",!Look.NoProp,()=>{Look.NoProp=!Look.NoProp;BuddyRefresh();});
            }
            else TextAt("用「我的搭配」保存换色后的伙伴。",876,585,13,Soft);
            Button(876,654,120,46,"还原",()=>{if(anime)ChooseAnime(Look.Portrait);else ChoosePixel(Look.Pixel);},"reset");
            Button(1006,654,128,46,anime?"随机搭配":"随机配色",()=>{
                if(anime)Styling.Shuffle(Look,dice);
                else {Look.Hair=dice.Next(12);Look.Clothes=dice.Next(12);}
                BuddyRefresh();
            },"spark",true);
        }
        void ChoosePixelMenu(){Choose(PixelCast.Names,ChoosePixel);}
    }
}
