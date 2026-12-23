using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Luma
{
    internal partial class Studio
    {
        const int Pink=0xffb7cc;
        int buddyTab,clue;
        BuddyLook Look {get{return config.Buddy.Look;}}
        BuddyBook Book {get{return config.Buddy;}}
        BuddyLife Life {get{return arcade.Life;}}
        TextBox chatBox;
        readonly Dictionary<int,Bitmap> roomCards=new Dictionary<int,Bitmap>();
        void ReleaseRooms(){
            foreach(var b in roomCards.Values)b.Dispose();
            roomCards.Clear();
        }
        void SyncChat()
        {
            if(chatBox!=null){chatBox.Hide();chatBox.Clear();}
            if(section!=2 || arcade.Mode!=0)ReleaseRooms();
        }
        void FocusChat()
        {
            if(chatBox==null){
                chatBox=new TextBox{BorderStyle=BorderStyle.None,MaxLength=80,BackColor=C(Card),ForeColor=C(Light),
                    Font=Face((int)Math.Round(scale*15),false,"Microsoft YaHei UI"),AccessibleName="和伙伴聊天"};
                chatBox.SetBounds((int)(285*scale),(int)(684*scale),(int)(388*scale),(int)(23*scale));
                Controls.Add(chatBox);
                chatBox.LostFocus+=(o,e)=>{if(chatBox.TextLength==0)chatBox.Hide();};
                chatBox.KeyDown+=(o,e)=>{
                    if(e.KeyCode==Keys.Enter){SubmitChat();e.SuppressKeyPress=true;}
                    else if(e.KeyCode==Keys.Escape){chatBox.Hide();e.SuppressKeyPress=true;}
                };
            }
            chatBox.Show();chatBox.Focus();
        }
        void SubmitChat(){
            if(chatBox==null||string.IsNullOrWhiteSpace(chatBox.Text)){FocusChat();return;}
            string line=chatBox.Text.Trim();chatBox.Clear();
            Chat(line);
            FocusChat();
        }
        void Chat(string line){Life.Chat(config,line);BuddyRefresh();}
        void BuddyRefresh(){
            MarkDirty();ClearThumbnails();PlayRefresh();UpdatePet(true);
        }
        public void ShowBuddy(){arcade.Open(0,config);Navigate(2);buddyTab=0;castPage=3;}
        void ShowBuddyTab(int n){
            buddyTab=n;
            if(n!=2)ReleaseRooms();
            Invalidate();
        }
        void PinBuddy(){
            if(!config.Output){Toast("请先开始投屏");return;}
            if(OnDesk)ReturnPet();
            keepBuddy=true;Hide();
            tray.ShowBalloonTip(2200,"Luma","伙伴已留在副屏，右键托盘图标可以互动或恢复场景。",ToolTipIcon.Info);
        }
        void TakeLook(BuddyLook look)
        {
            if(look==null || !look.Valid()){Toast("这套搭配无法读取");return;}
            Book.Look=look.Copy();config.Friend=Look.Pet;castPage=Look.Portrait>=0?3:Look.Pixel>=0?1:Look.Girl>=0?0:2;
            Life.Begin(config);BuddyRefresh();
        }
        void LookMenu(){
            var items=Book.Slots.Select((l,i)=>"搭配 "+(i+1)+"   "+(l==null?"存入当前造型":l.Title())).ToList();
            items.Add("导出当前搭配");items.Add("导入搭配");
            Choose(items.ToArray(),i=>{
                if(i>=4){LookFile(i==4);return;}
                if(Book.Slots[i]==null){SaveSlot(i);return;}
                Choose(new[]{"穿上这套","用当前造型替换"},k=>{if(k==0)TakeLook(Book.Slots[i]);else SaveSlot(i);});
            });
        }
        void SaveSlot(int i){
            Book.Slots[i]=Look.Copy();MarkDirty();Toast("已记住搭配 "+(i+1)+"，包括小屋与跟班");
        }
        void LookFile(bool export)
        {
            try{
                var ser=new JavaScriptSerializer();
                using(FileDialog d=export?(FileDialog)new SaveFileDialog{FileName="我的搭配.buddy.json"}:new OpenFileDialog()){
                    d.Filter="Luma 伙伴搭配|*.buddy.json|JSON|*.json";
                    if(d.ShowDialog(this)!=DialogResult.OK)return;
                    if(export){File.WriteAllText(d.FileName,ser.Serialize(Look));Toast("已导出外观和小屋，不含聊天内容");}
                    else{
                        if(new FileInfo(d.FileName).Length>10000)throw new InvalidDataException();
                        string raw=File.ReadAllText(d.FileName);
                        if(!raw.Contains("\"Outfit\"")||!raw.Contains("\"Girl\""))throw new InvalidDataException();
                        TakeLook(ser.Deserialize<BuddyLook>(raw));
                    }
                }
            }catch(Exception){Toast("搭配文件无效或无法访问");}
        }
        void AddBuddy(){
            if(S.Layers.Count>=32){Toast("请先移除一个图层");return;}
            if(OnDesk)DismissPet();
            if(section!=0)Navigate(0,false);
            Edit(()=>SelectLayer(S.Add("buddy",165,69,123,-1)));
            Toast("伙伴已加入，拖动摆放，换装自动同步");
        }
        void BuddyRail()
        {
            Line(23,427,198,427);
            TextAt(config.FriendName,24,465,17,Light,true,142);
            IconButton("pen",181,465,"修改伙伴名字",()=>Input("伙伴叫什么？",config.FriendName,6,v=>{
                config.FriendName=v;Life.Say("收到！我以后就叫"+v+"啦。");BuddyRefresh();
            }),true,15);
            Caption("LV. "+(1+config.Hearts/20),24,501,14,Pink,true);
            TextAt("亲密度 "+(config.Hearts%20)+" / 20",82,501,12,Soft,false,114,2);
            Box(24,523,172,6,3,Edge);
            if(config.Hearts%20>0)Box(24,523,172*(config.Hearts%20)/20f,6,3,Pink);
            Button(22,558,175,40,"加到当前场景",AddBuddy,"add");
            Button(22,612,175,40,"保存此刻合影",()=>Export(true),"save");
            Button(22,674,175,40,"回到工作台",()=>Navigate(0),"back");
        }
        void BuddyControls()
        {
            string[] tabs={"形象","换装","小屋","动作","聊天","彩蛋"};
            int[] order={0,1,2,5,3,4};
            Line(850,124,W,124);
            for(int j=0;j<order.Length;j++){
                int n=order[j],x=855+j*50;
                bool over=Area(x,67,50,57,()=>ShowBuddyTab(n));
                TextAt(tabs[j],x,96,14,buddyTab==n?Lime:over?Light:Soft,true,50,1);
                if(buddyTab==n)Box(x+10,121,31,3,1,Lime);
            }
            if(buddyTab==0)Cast();
            if(buddyTab==1)Wardrobe();
            if(buddyTab==2)House();
            if(buddyTab==3)Dialogues();
            if(buddyTab==4)Album();
            if(buddyTab==5)MotionControls();
            if(Life.Rps){
                string[] h={"石头","剪刀","布","不玩了"};
                for(int i=0;i<4;i++){
                    int k=i;
                    Button(268+i*136,603,128,40,h[i],()=>{if(k<3)Life.Throw(config,k);else Life.Begin(config);BuddyRefresh();});
                }
            }else if(Life.Branch!=0){
                var paths=Life.Paths;
                for(int i=0;i<2;i++){int k=i;Button(268+192*k,603,180,40,paths[k],()=>{Life.Adventure(k,config);BuddyRefresh();},"",k==0);}
                Button(652,603,151,40,"回家",()=>{Life.Begin(config);PlayRefresh();});
            }else{
                string[] acts={"摸摸头","喂点心","小憩","猜拳","冒险","今日签"};
                for(int i=0;i<acts.Length;i++){
                    int k=i;
                    Button(268+91*k,603,82,40,acts[k],()=>{
                        if(k<3)PetAction(new[]{1,3,2}[k]);
                        else {
                            if(k==3)Life.StartRps();
                            if(k==4)Life.Adventure(-1,config);
                            if(k==5)Life.DrawSign(config,DateTime.Today);
                            BuddyRefresh();
                        }
                    },"",false,i==0?Pink:Light);
                }
            }
            bool overChat=Area(268,670,424,49,FocusChat);
            Box(268,670,424,49,10,Card,overChat || (chatBox!=null&&chatBox.Focused)?Lime:Edge);
            if(chatBox==null||!chatBox.Visible)TextAt("和"+config.FriendName+"聊聊，试试「摘星星」",286,694,14,Soft,false,390);
            Button(704,670,100,49,"发送",SubmitChat,"",true);
        }
        void SetPart(int part,int choice)
        {
            if(Look.Pixel>=0||Look.Portrait>=0){
                if(part==3)Look.Hair=choice;
                else Look.Clothes=choice;
                BuddyRefresh();return;
            }
            Look.Sketch=null;
            if(Look.Girl<0)Look.Girl=0;
            Look.Outfit[part]=choice;BuddyRefresh();
        }
        void Hues(int[] colors,int part,int y)
        {
            int chosen=Look.Pixel<0&&Look.Portrait<0?Look.Outfit[part]:part==3?Look.Hair:Look.Clothes;
            for(int i=0;i<colors.Length;i++){
                int k=i,x=895+i%6*44,cy=y+39*(i/6);
                bool over=Area(x-17,cy-17,35,35,()=>SetPart(part,k));
                Circle(x,cy,12,colors[i]);
                if(over||chosen==i)using(var p=new Pen(C(over?Soft:Light),1.5f))g.DrawEllipse(p,x-15,cy-15,30,30);
                if(chosen==i)Glyph("check",x,cy,C(colors[i]).GetBrightness()>.63f?Ink:Light,14);
            }
        }
        void Wardrobe()
        {
            if(Look.Pixel>=0||Look.Portrait>=0){PixelClothes();return;}
            if(Look.Sketch!=null){SketchPanel();return;}
            Field(158,"发型");
            Drop(179,Chibi.HairNames[Look.Outfit[0]],()=>Choose(Chibi.HairNames,k=>SetPart(0,k)));
            Hues(Chibi.HairColors,3,249);
            Field(331,"服装");
            Drop(354,Chibi.DressNames[Look.Outfit[1]],()=>Choose(Chibi.DressNames,k=>SetPart(1,k)));
            Hues(Chibi.DressColors,4,424);
            Field(508,"头饰");
            Drop(530,Chibi.HatNames[Look.Outfit[2]],()=>Choose(Chibi.HatNames,k=>SetPart(2,k)));
            Field(609,"脸型");
            FacePicker(935,590,false);
            Button(876,653,120,46,"重置",()=>ChooseLook(Math.Max(0,Look.Girl),true),"reset");
            Button(1006,653,128,46,"随机搭配",()=>{
                if(Look.Girl<0)Look.Dress(0);
                Styling.Shuffle(Look,dice);
                Life.React(config,"gift",1);BuddyRefresh();
            },"spark",true);
        }
        void House()
        {
            Field(153,"挑个小屋");
            Button(954,136,98,33,"工作台壁纸",()=>{Look.Room=Rooms.Names.Length+1;BuddyRefresh();},"",Look.Room==Rooms.Names.Length+1);
            Button(1058,136,76,33,"经典夜景",()=>{Look.Room=Rooms.Names.Length;BuddyRefresh();},"",Look.Room==Rooms.Names.Length);
            for(int i=0;i<8;i++){
                int k=i,x=876+(i%2)*134,y=176+(i/2)*78;
                Bitmap b;
                if(!roomCards.TryGetValue(i,out b)){
                    using(var bg=Rooms.Paint(i))b=roomCards[i]=new Bitmap(bg,122,92);
                }
                bool hot=Area(x,y,124,70,()=>{Look.Room=k;BuddyRefresh();},Rooms.Names[k]);
                var s=g.Save();
                using(var p=Round(x,y,124,70,8))g.SetClip(p,CombineMode.Intersect);
                g.DrawImage(b,x,y-10,124,93);
                Art.Rect(g,A(0x141117,192),x,y+45,124,26);
                TextAt(Rooms.Names[k],x,y+57,12,Light,true,124,1);
                g.Restore(s);
                Box(x,y,124,70,8,-1,Look.Room==i?Lime:hot?Soft:Edge);
            }
            Field(510,"氛围特效");
            Drop(529,Effects.Names[Look.Weather],()=>Choose(Effects.Names,i=>{Look.Weather=i;BuddyRefresh();}));
            Field(598,"小跟班");
            var side=new[]{"不带跟班"}.Concat(Sprites.Names).ToArray();
            Drop(617,side[Look.Sidekick+1],()=>Choose(side,i=>{Look.Sidekick=i-1;if(i>0&&!Book.Found(8))Life.Discover(config,8);BuddyRefresh();}));
            Field(683,"角色大小",Look.Scale+" px");
            Slider(709,68,180,Look.Scale,v=>{Look.Scale=v;BuddyRefresh();},false);
        }
        void EditWord(int i)
        {
            Input("对伙伴说什么？（最多 12 字）",Book.Words[i]??"",12,k=>
                Input("希望伙伴怎么回复？（最多 30 字）",Book.Answers[i]??"",30,t=>{
                    try{Book.Rule(i,k,t);BuddyRefresh();Toast("暗号已保存，试着在下方输入");}
                    catch(ArgumentException ex){Toast(ex.Message);}
                }));
        }
        void Dialogues()
        {
            Field(158,"聊天性格");
            Segment(180,BuddyTalk.Voices,Book.Voice,i=>{Book.Voice=i;Life.Begin(config);BuddyRefresh();});
            Field(252,"伙伴如何称呼你");
            Drop(272,Book.Nick,()=>Input("你的昵称",Book.Nick,6,v=>{Book.Nick=v;Life.Begin(config);BuddyRefresh();}));
            Field(350,"专属暗号");
            Button(1010,332,124,34,"最近的回复",()=>{
                if(Life.Recent.Count==0){Toast("还没有收到回复");return;}
                string[] lines=Life.Recent.ToArray();
                Choose(lines,i=>{Life.Branch=0;Life.Rps=false;Life.Say(lines[i]);PlayRefresh();UpdatePet(true);});
            },"clock");
            for(int i=0;i<5;i++){
                int j=i,y=374+i*45;
                bool has=Book.Words[i]!=null;
                bool over=Area(876,y,has?213:258,38,()=>EditWord(j),has?Book.Answers[i]:"新建一问一答");
                Box(876,y,has?213:258,38,7,over?Hover:Card);
                Glyph(has?"pen":"add",895,y+19,Soft,15);
                TextAt(has?Book.Words[i]:"添加暗号",914,y+19,13,has?Light:Soft,false,169);
                if(has)IconButton("delete",1118,y+19,"移除这条暗号",()=>{
                    if(MessageBox.Show(this,"移除「"+Book.Words[j]+"」和对应回复？","移除暗号",MessageBoxButtons.OKCancel)==DialogResult.OK){
                        Book.Answers[j]=Book.Words[j]=null;BuddyRefresh();
                    }
                });
            }
            Switch(628,"闲时主动说话",!Book.Quiet,()=>{Book.Quiet=!Book.Quiet;BuddyRefresh();});
            Button(876,661,102,39,"听个故事",()=>Chat("小剧场"),"star");
            Button(986,661,148,39,"换个话题",()=>Chat("换个话题"),"reset");
            TextAt("离线关键词对话，普通聊天不存盘。",876,723,13,Soft);
        }
        void Album()
        {
            Field(158,"纪念章",Enumerable.Range(0,12).Count(i=>Book.Found(i))+" / 12");
            int[] icons={0,5,10,14,8,3,11,12,1,7,9,15};
            for(int i=0;i<12;i++){
                int k=i,x=875+i%3*89,y=183+i/3*98;
                bool open=Book.Found(i);
                bool over=Area(x,y,82,90,()=>{clue=k;if(open){Life.Replay(k);PlayRefresh();}else Invalidate();});
                Box(x,y,82,90,10,open?0x3c3232:over?Hover:Card,clue==k?Lime:open?0x6c5339:Edge);
                if(open){
                    var s=g.Save();g.TranslateTransform(x+15,y+6);
                    Sprites.Draw(g,icons[i],52,4,1);g.Restore(s);
                }else{
                    Glyph("star",x+41,y+32,Muted,29);
                    Caption((i+1).ToString("00"),x,y+34,9,Light,true,82,1);
                }
                TextAt(BuddyLife.Titles[i],x+1,y+71,12,open?0xffda91:Soft,true,80,1);
            }
            Field(605,Book.Found(clue)?"已解锁 · 点击重温":"发现线索");
            TextAt(BuddyLife.Clues[clue],876,645,13,Light,false,258);
            TextAt("每枚新纪念章增加 3 点亲密度。",876,693,13,Soft);
        }
    }
}
