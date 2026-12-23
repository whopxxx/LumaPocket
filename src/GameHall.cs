using System;
using System.Drawing;
using System.Windows.Forms;

namespace Luma
{
    internal abstract class MiniGame
    {
        public int Score;
        public bool Ended,Won;
        public abstract void Reset(int type);
        public abstract void Key(Keys k);
        public abstract void Click(int x,int y);
        public abstract void Step();
        public abstract void Draw(Graphics g,BuddyLook look,int frame);
    }

    internal sealed partial class Arcade
    {
        public static readonly string[] Games={"星际快递","甜点跑酷","云朵弹跳","萌宠翻牌","数字合并","节奏敲击","欢乐打地鼠"};
        public static readonly string[] Targets={"接住金星，避开尖刺，拿到 30 分","越过甜点小径，跑完 300 米","踩着云朵，到达 108 米的高空","20 次机会，找到全部 6 对图案","合并相同数字，拼出 256","跟着判定线，24 秒拿到 260 分","躲开炸弹，24 秒拿到 150 分"};
        public int Game { get; private set; }
        MiniGame play;
        public void SelectGame(int game)
        {
            Playing=Started=Finished=false;
            Points=Streak=ticks=hitTicks=bonusTicks=0;Lane=2;shipX=160;Lives=3;drops.Clear();
            Game=game;
            play=null;
            if(game!=0)ResetGame();
        }
        void ResetGame(){
            if(play==null){
                if(Game<=2)play=new JumpGames();
                else if(Game<=4)play=new BoardGames();
                else play=new RhythmGames();
            }
            Points=0;
            play.Reset((Game-1)%2);
        }
        public void PlayKey(Keys k){if(Playing && play!=null)play.Key(k);}
        public void PlayClick(int x,int y){if(Playing && play!=null)play.Click(x,y);}
        bool AdvanceGame(Settings cfg)
        {
            if(!play.Ended)play.Step();
            Points=play.Score;
            if(!play.Ended)return false;
            Playing=false;Finished=true;
            cfg.Buddy.Records[Game]=Math.Max(cfg.Buddy.Records[Game],Points);
            if(play.Won)cfg.Buddy.Cleared|=1<<Game;
            Life.Reward(cfg,play.Won?6:Points>0?1:0);
            return true;
        }
        void DrawGame(Graphics g,Settings cfg,int f)
        {
            var s=g.Save();play.Draw(g,cfg.Buddy.Look,f);g.Restore(s);
            if(Playing)return;
            Art.Rect(g,Art.A(0x111322,85),0,0,320,240);
            Chip(g,new RectangleF(22,66,276,108),15,Art.A(0x191a2b,246));
            int tone=Finished&&!play.Won?0xffb484:0xbcf879;
            Spark(g,55,104,8,tone,5);Spark(g,265,104,8,tone,5);
            Type(g,Finished?(play.Won?"挑战成功":"本轮结束"):Started?"已暂停":Games[Game],68,88,184,28,0xfff8f6,true);
            string t=Finished?"得分 "+Points+"    /    纪录 "+cfg.Buddy.Records[Game]:Started?"按 P 继续":Targets[Game];
            Type(g,t,32,132,256,16,tone,true);
        }
    }

    internal partial class Studio
    {
        void RaceControls()
        {
            int id=arcade.Game;
            string[] actions={"左右键 / A、D 移动，也可以点击跑道","空格、↑ 或点击跳跃，连按两次可二段跳","左右键 / A、D 换方向，或点击想去的位置","点击翻牌，或用方向键移动、空格键确认","方向键 / WASD 滑动，或点击画面中的箭头","按 D F J K 或点击四条轨道，越准分越高","按 QWE、ASD、ZXC 或直接点击地鼠"};
            string[] tips={"连接 5 颗金星开始加分。","高塔需要二段跳，记得捡甜点。","伙伴会自动起跳，连上 18 层。","连续配对有加分，留意伙伴牌。","连续合并 3 次会生成数字 4。","看准光点落线的时机，空按扣分。","地鼠加 10 分，炸弹扣 10 分。"};
            int[] icons={5,10,11,0,12,6,1};
            int clears=0;
            for(int i=0;i<7;i++)if((Book.Cleared&(1<<i))!=0)clears++;
            Field(106,"选择游戏",clears+" / 7  通关");
            for(int j=0;j<7;j++){
                int k=j,y=138+60*k;
                bool over=Area(876,y,258,52,()=>{
                    if(arcade.Game!=k){arcade.SelectGame(k);PlayRefresh();}
                });
                Box(876,y,258,52,10,k==id?0x303c2c:over?Hover:Card,k==id?0x92b676:-1);
                var state=g.Save();g.TranslateTransform(884,y+4);
                if(k==3)Arcade.DrawLook(g,Look,44,3,1);
                else Sprites.Draw(g,icons[k],44,3,1);
                g.Restore(state);
                TextAt(Arcade.Games[k],938,y+26,15,k==id?Lime:Light,true);
                if((Book.Cleared&(1<<k))!=0)Glyph("filled",1038,y+25,0xffda85,14);
                Caption(Book.Records[k].ToString("00"),1050,y+26,15,k==id?Lime:Soft,true,68,2);
            }
            Line(876,570,1134,570);
            Field(604,"挑战目标","最高 "+Book.Records[id]);
            TextAt(Arcade.Targets[id],876,644,14,Light,true,258);
            TextAt(tips[id],876,674,13,Soft,false,258);
            TextAt(id!=4?"出场伙伴  ·  "+config.FriendName:"通关可获得 6 点亲密度",876,710,13,Pink,false,258);
            TextAt(actions[id],249,617,16,Light,true,574,1);
            Button(347,658,223,46,arcade.Playing?"暂停   P":arcade.Finished?"再玩一局":arcade.Started?"继续   P":"开始游戏   空格",PlayAction,arcade.Playing?"pause":"play",true);
            Button(585,658,140,46,"重新开始",()=>{arcade.SelectGame(id);PlayAction();},"reset");
        }
    }
}
