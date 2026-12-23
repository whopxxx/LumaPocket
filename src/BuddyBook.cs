using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;

namespace Luma
{
    // A saved look includes the room and companion, but never the shared progress or chats.
    public sealed class BuddyLook
    {
        public string Sketch;
        public int Portrait=-1,Face=-1;
        public int Motion,Anchor=-1,Feet=-1,Radius=64;
        public bool HideIdle=true,NoProp;
        public int Pixel=-1,Hair=-1,Clothes=-1;
        public int Girl=-1,Pet,Room,Weather,Sidekick=-1,Scale=162;
        public int[] Outfit=Chibi.Preset(0);
        public bool Valid()
        {
            return Portrait>=-1 && Portrait<Anime.Names.Length && (Portrait<0 || (Sketch==null && Pixel<0 && Girl<0)) &&
                Face>=-1 && Face<(Portrait>=0?Anime.FaceNames.Length:Chibi.Faces.Length) &&
                Motion>=0 && Motion<=2 && Anchor>=-1 && Anchor<320 && Feet>=-1 && Feet<240 && Radius>=10 && Radius<=110 &&
                (Sketch==null || (Pixel<0 && Girl<0 && PixelPad.Valid(Sketch))) && Pixel>=-1 && Pixel<PixelCast.Names.Length && (Girl<0 || Pixel<0) &&
                Hair>=-1 && Hair<Chibi.HairColors.Length && Clothes>=-1 && Clothes<Chibi.DressColors.Length &&
                Girl>=-1 && Girl<Chibi.Names.Length && Pet>=0 && Pet<Sprites.Names.Length &&
                Room>=0 && Room<=Rooms.Names.Length+1 && Weather>=0 && Weather<Effects.Names.Length &&
                Sidekick>=-1 && Sidekick<Sprites.Names.Length && Scale>=68 && Scale<=180 && ValidOutfit(Outfit);
        }
        public static bool ValidOutfit(int[] parts)
        {
            return parts!=null && parts.Length==5 && parts.All(n=>n>=0) && parts[0]<Chibi.HairNames.Length &&
                parts[1]<Chibi.DressNames.Length && parts[2]<Chibi.HatNames.Length &&
                parts[3]<Chibi.HairColors.Length && parts[4]<Chibi.DressColors.Length;
        }
        public BuddyLook Copy()
        {
            var l=(BuddyLook)MemberwiseClone();l.Outfit=(int[])Outfit.Clone();return l;
        }
        public string Title(){return Portrait>=0?Anime.Names[Portrait]:Sketch!=null?"手绘精灵":Pixel>=0?PixelCast.Names[Pixel]:Girl>=0?Chibi.Names[Girl]:Sprites.Names[Pet];}
        public void DressPixel(int id){Sketch=null;Portrait=Girl=Face=-1;Pixel=id;Hair=Clothes=-1;}
        public void DressAnime(int id){Sketch=null;Pixel=Girl=Face=-1;Portrait=id;Hair=Clothes=-1;NoProp=false;}
        public void Adopt(int id){Sketch=null;Face=Portrait=Pixel=Girl=-1;Pet=id;}
        public void Dress(int id)
        {
            Sketch=null;Portrait=Face=Pixel=-1;Girl=id;Outfit=(int[])Chibi.Preset(id).Clone();
        }
        internal static void PaintGirl(System.Drawing.Graphics g,int size,int frame,int mood,int[] parts,int face=-1,BuddyPose pose=default(BuddyPose))
        {
            var state=g.Save();
            Chibi.Draw(g,size,frame,mood,parts[0],parts[1],parts[2],parts[3],parts[4],face,pose);
            g.Restore(state);
        }
    }
    public sealed class BuddyBook
    {
        public BuddyLook Look=new BuddyLook();
        public BuddyLook[] Slots=new BuddyLook[4];
        public string Nick="搭档";
        public int Voice,Finds,DrawDate;
        public int[] Records=new int[7];
        public int Cleared;
        public bool StartWithBuddy,Quiet;
        public int DesktopSize=156,DesktopX=int.MinValue,DesktopY=int.MinValue,Shortcut;
        public string LastSketch;
        public string[] Words=new string[5],Answers=new string[5];
        public void Normalize(int previous)
        {
            if(Look==null||!Look.Valid())Look=new BuddyLook();
            if(Records==null || Records.Length!=7)Records=new int[7];
            Look.Pet=previous;
            if(DesktopSize<80||DesktopSize>300)DesktopSize=156;
            if(Shortcut<0||Shortcut>3)Shortcut=0;
            if(!PixelPad.Valid(LastSketch))LastSketch=null;
            if(Slots==null || Slots.Length!=4)Slots=new BuddyLook[4];
            for(int i=0;i<Slots.Length;i++)if(Slots[i]!=null && !Slots[i].Valid())Slots[i]=null;
            if(string.IsNullOrWhiteSpace(Nick)||Nick.Length>6)Nick="搭档";
            if(Voice<0 || Voice>=BuddyTalk.Voices.Length)Voice=0;
            if(Words==null||Words.Length!=5||Answers==null||Answers.Length!=5){Words=new string[5];Answers=new string[5];}
            for(int i=0;i<5;i++)
                if(string.IsNullOrWhiteSpace(Words[i]) || Words[i].Length>12 ||
                   string.IsNullOrWhiteSpace(Answers[i]) || Answers[i].Length>30)Words[i]=Answers[i]=null;
        }
        public bool Found(int i){return (Finds&(1<<i))!=0;}
        public bool Unlock(int id)
        {
            if(Found(id))return false;
            Finds|=1<<id;return true;
        }
        public void Rule(int index,string key,string line)
        {
            key=key.Trim();line=line.Trim();
            if(key.Length<1||key.Length>12||line.Length<1||line.Length>30)
                throw new ArgumentException("暗号限 12 字，回复限 30 字");
            for(int i=0;i<Words.Length;i++)
                if(index!=i && string.Equals(key,Words[i],StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("这个暗号已经用过了");
            Words[index]=key;Answers[index]=line;
        }
    }

    // Ephemeral reactions and dialogue. Only explicit custom rules, collection and progress are saved.
    internal sealed partial class BuddyLife
    {
        public static readonly string[] Titles={
            "软乎乎","星星邮差","小小饲养员","晚安电台","暗号对上了","秘密通道",
            "猜拳冠军","今日有光","双人合照","时间魔法","星际旅客","星愿列车"};
        public static readonly string[] Clues={
            "试着连摸三次头","说一句「摘星星」","一起吃点心，再打个盹","和伙伴说晚安",
            "设置一个专属暗号并说出来","聊聊上上下下左右左右","赢一局猜拳","抽一张今日签",
            "给伙伴找一位小跟班","完成一次专注计时","去星际快递接住一颗星并结算","去冒险，寻找列车"};
        public static readonly string[] Memories={
            "摸头权限永久生效！头发乱了也算数。","寄给你的星星到了。签收人请许愿。",
            "梦里还有一块小蛋糕，我给你留着。","晚安电台收工啦。祝你梦到一朵云。",
            "这是只有我们两个知道的暗号。","隐藏关卡开启！奖励是十秒钟的烟花。",
            "猜拳冠军的奖杯，先摆在窗台上！","把今天这点好运，折成小船送给你。",
            "我们三个一起出门，影子也要排队！","你专心的时候，我偷偷种了一颗星。",
            "飞船捎回了星星，还带了一小袋月光。","车票背面写着，下一站是你的愿望。"};
        public static readonly string[] Signs={
            "云朵签 · 今天适合把步子放慢一点。","草莓签 · 给今天加一小勺甜。",
            "猫爪签 · 去窗边接住第一束阳光。","小鱼签 · 换条路，也许有新风景。",
            "月光签 · 把喜欢的歌再听一遍。","铃铛签 · 给想念的人发声问候。",
            "灯塔签 · 今天先完成最小的那件事。","飞船签 · 给自己十分钟，试个新点子。",
            "花火签 · 把一件小开心记下来。","钥匙签 · 重拾一件搁了很久的爱好。"};
        public readonly List<string> Recent=new List<string>();
        public string Line="";
        public int Branch,LastFind=-1;
        public bool Rps;
        int count,taps,mood,burst;
        DateTime moodEnd,burstEnd,nextIdle,touched,ate,displayEnd;
        readonly Random rng;
        public BuddyLife():this(new Random()){}
        internal BuddyLife(Random random){rng=random;count=random.Next(8000);}
        public int Mood {get{return DateTime.UtcNow<moodEnd?mood:0;}}
        public int Burst {get{return DateTime.UtcNow<burstEnd?burst:0;}}
        public bool NewBadge {get{return LastFind>=0 && DateTime.UtcNow<burstEnd;}}
        public string[] Paths
        {
            get{
                switch(Branch){
                    case 1:return new[]{"去月台","进森林"};
                    case 2:return new[]{"坐上列车","拆开信封"};
                    case 3:return new[]{"敲敲树洞","跟着萤火虫"};
                    default:return Branch>=4?StoryPaths:new string[0];
                }
            }
        }
        public void Begin(Settings c)
        {
            move=0;Rps=false;Branch=0;taps=0;LastFind=-1;burst=0;
            React(c,"hello",0);
        }
        void Log(string text){
            Recent.Insert(0,text);if(Recent.Count>12)Recent.RemoveAt(12);
        }
        public void Say(string text,int expression=1,int seconds=6)
        {
            if(string.IsNullOrWhiteSpace(text))return;
            Line=text;Log(text);mood=expression;
            moodEnd=DateTime.UtcNow.AddSeconds(seconds);
            displayEnd=DateTime.UtcNow.AddSeconds(22);
            nextIdle=DateTime.UtcNow.AddSeconds(rng.Next(40,82));
        }
        public void React(Settings c,string action,int expression=0)
        {
            Say(Fresh(c,action,true),expression,expression==2?14:6);
        }
        string Fresh(Settings c,string prompt,bool reaction)
        {
            string best=null;int oldest=-1;
            for(int i=0;i<8;i++){
                string line=reaction?BuddyTalk.React(prompt,c.Buddy.Voice,c.FriendName,c.Buddy.Nick,count++,DateTime.Now):
                    BuddyTalk.Reply(prompt,c.Buddy.Voice,c.FriendName,c.Buddy.Nick,count++,DateTime.Now);
                int index=Recent.IndexOf(line);
                if(index<0)return line;
                if(index>oldest){best=line;oldest=index;}
            }
            return best;
        }
        public string VisibleLine(Settings c)
        {
            if(Line.Length==0)Begin(c);
            if(!Rps && Branch==0){
                if(!c.Buddy.Quiet && DateTime.UtcNow>=nextIdle)React(c,"idle");
                if(DateTime.UtcNow>displayEnd)return "";
            }
            return Line;
        }
        void Celebrate(int id)
        {
            burst=id;burstEnd=DateTime.UtcNow.AddSeconds(10);
        }
        public void Replay(int id)
        {
            Branch=0;Rps=false;LastFind=id;
            Celebrate(id==5||id==6?10:id==11||id==1?3:7);Say(Memories[id],1,10);
        }
        public void Discover(Settings c,int id,string message=null)
        {
            bool first=c.Buddy.Unlock(id);
            if(first)c.Hearts=Math.Min(99999,c.Hearts+3);
            Replay(id);if(!first)LastFind=-1;
            if(message!=null){Recent.RemoveAt(0);Say(message,1,10);}
        }
        public void Reward(Settings c,int value)
        {
            int old=c.Hearts/20;
            c.Hearts=Math.Min(99999,c.Hearts+value);
            if(c.Hearts/20>old){LastFind=-1;Celebrate(10);}
        }
        public void Action(Settings c,int action)
        {
            move=0;Branch=0;Rps=false;
            int old=c.Hearts/20;
            Reward(c,action==2?1:2);
            if(action==1 && (DateTime.UtcNow-touched).TotalSeconds<3)taps++;
            else taps=action==1?1:0;
            touched=DateTime.UtcNow;
            if(action==3)ate=touched;
            if(taps==3){taps=0;Discover(c,0);return;}
            if(action==2 && (touched-ate).TotalSeconds<30){ate=DateTime.MinValue;Discover(c,2);mood=2;return;}
            React(c,c.Hearts/20>old?"level":action==1?"touch":action==2?"sleep":"feed",action);
        }
        public void DrawSign(Settings c,DateTime day)
        {
            string dayKey=day.ToString("yyyyMMdd",CultureInfo.InvariantCulture);
            int ticket=int.Parse(dayKey,CultureInfo.InvariantCulture);
            if(c.Buddy.DrawDate!=ticket){
                c.Buddy.DrawDate=ticket;Reward(c,1);
            }
            Discover(c,7,Signs[(day.DayOfYear*7+day.Year)%Signs.Length]);
        }
        public void StartRps(){
            Rps=true;Branch=0;Say("石头、剪刀、布！你准备出什么？",3);
        }
        public void Throw(Settings c,int hand)
        {
            string[] names={"石头","剪刀","布"};
            int mine=rng.Next(3);
            Rps=false;string s="我出"+names[mine]+"，你出"+names[hand]+"。";
            if(mine==(hand+1)%3){Reward(c,2);Discover(c,6,s+"你赢啦！");}
            else Say(s+(hand==mine?"平局，再来？":"我赢了！再来一局？"),3);
        }
        public void Adventure(int path,Settings c)
        {
            Rps=false;
            if(path>=0&&Branch>=4){Story(path,c);return;}
            if(path<0){Branch=1;Say("一张会发光的地图掉了下来，想去哪？");return;}
            int prev=Branch;Branch=0;
            if(prev==1){
                Branch=path==0?2:3;
                Say(path==0?"银河列车进站了，长椅上还有一封信。":"树洞里有呼噜声，远处飘着点点绿光。");
            }else if(prev==2 && path==0)Discover(c,11);
            else{
                LastFind=-1;
                if(prev==2){Say("信里是明天的我们寄来的两张返程票。");Celebrate(3);}
                else if(path==0){Say("小松鼠醒了，送给你一顶橡果帽。");Celebrate(5);}
                else{Say("一整片萤火虫为我们点亮了回家的路。");Celebrate(4);}
            }
        }
        public void Chat(Settings c,string input)
        {
            string s=(input??"").Trim();
            if(s.Length==0)return;
            var b=c.Buddy;
            if(Branch>=4){
                var answers=StoryPaths;
                for(int j=0;j<answers.Length;j++)if(s==answers[j]||s==(j+1).ToString()){Story(j,c);return;}
            }
            Branch=0;Rps=false;move=0;
            for(int i=0;i<b.Words.Length;i++)
                if(string.Equals(s,b.Words[i],StringComparison.OrdinalIgnoreCase))
                {Discover(c,4,b.Answers[i]);return;}
            if(Choreography(s))return;
            if(s=="小剧场"||s.Contains("说个故事")||s.Contains("讲个故事")){Story(-1,c);return;}
            if(s.Contains("摘星星")||s.Contains("流星雨")){Discover(c,1);return;}
            if(s.Contains("上上下下左右左右")||s=="↑↑↓↓←→←→"){Discover(c,5);return;}
            if(s.Contains("晚安")){Discover(c,3,Fresh(c,s,false));mood=2;return;}
            if(s.Contains("冒险")||s=="出发"){Adventure(-1,c);return;}
            if(s.Contains("猜拳")){StartRps();return;}
            if(s.Contains("抽签")||s=="今日签"){DrawSign(c,DateTime.Today);return;}
            if(s.Contains("放烟花")){LastFind=-1;Celebrate(10);Say("三、二、一，抬头看！",3);return;}
            if(s=="你叫什么"||s=="你的名字"){Say("我是"+c.FriendName+"，今天轮到我陪你啦。");return;}
            Say(Fresh(c,s,false),1);
        }
    }
}
