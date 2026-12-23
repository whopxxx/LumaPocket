using System;
using System.Drawing;

namespace Luma
{
    internal partial class Studio
    {
        void MotionControls()
        {
            Field(155,"待机方式");
            Segment(178,new[]{"自然散步","活泼","定点"},Look.Motion,i=>{
                Look.Motion=i;
                if(i==2){Look.Anchor=arcade.BuddyBounds.Left+Look.Scale/2;Look.Feet=arcade.BuddyBounds.Bottom;}
                else {Look.Anchor=Look.Feet=-1;}
                BuddyRefresh();
            });
            if(Look.Motion==2){
                Field(251,"站位","X "+(Look.Anchor<0?160:Look.Anchor));
                TextAt("按住伙伴拖到画面内喜欢的位置。",876,284,13,Soft);
            }else{
                Field(251,"散步范围",Look.Radius+" px");
                Slider(282,10,110,Look.Radius,v=>{Look.Radius=v;BuddyRefresh();},false);
            }
            Line(876,313,1134,313);
            Field(340,"点播动作","约 4 秒");
            int[] symbols={8,0,6,11,12,14};
            for(int i=0;i<6;i++){
                int id=i+1,x=876+i%2*133,y=369+i/2*62;
                bool hot=Area(x,y,125,54,()=>{Life.Perform(id);BuddyRefresh();});
                Box(x,y,125,54,10,hot?Hover:Card,hot?Pink:Edge);
                var state=g.Save();g.TranslateTransform(x+6,y+6);Sprites.Draw(g,symbols[i],42,4,i==5?2:0);g.Restore(state);
                TextAt(BuddyPose.Moves[id],x+52,y+26,14,Light,true,68,1);
            }
            Switch(596,"闲时隐藏小屋信息栏",Look.HideIdle,()=>{Look.HideIdle=!Look.HideIdle;BuddyRefresh();});
            TextAt("也可以在聊天框说「追蝴蝶」。",876,645,13,Soft);
            Button(876,680,258,38,"恢复自然散步",()=>{Look.Motion=0;Look.Anchor=Look.Feet=-1;Look.Radius=64;BuddyRefresh();},"reset");
        }
    }

    internal sealed partial class BuddyLife
    {
        // Each short story has a setup, two decisions and four endings.
        static readonly string[][] Stories={
            new[]{"一张电影票从天花板飘下来，片名是《明天》。","提前入场","找放映员",
                "幕布上是明天的你，正招手让我们过去。","挥挥手","走进画面",
                "放映员是只黑猫，伸出两只爪子请你选。","左爪","右爪",
                "明天的你也挥了挥手。原来那天会过得不错。","我们走进一场太阳雨，还捡到一颗彩虹糖。",
                "猫爪里藏着遥控器。按下暂停，多睡了十分钟。","爪子里什么也没有。黑猫只是想和你握手。"},
            new[]{"深夜的面包店亮着灯，橱窗里有颗小太阳。","推门进去","隔窗招手",
                "师傅说太阳快熟了。你想加点什么？","撒海盐","抹蜂蜜",
                "太阳朝你滚过来，变成了一只金色的小狗。","带它回家","陪它散步",
                "咬下去听见了海浪声，原来里面夹着一片海。","今天的日出有点甜，我知道是谁干的。","床边多了只会发光的毛团，夜灯退休啦。","我们绕了地球一圈，正好赶上天亮。"},
            new[]{"从海边捡到一部贝壳电话。它响起来了。","接起来","先听听",
                "电话那头说，海底乐团今晚缺个人！","敲架子鼓","唱主旋律",
                "听筒里面竟然传出你小时候的声音。","留句话","放首歌",
                "你敲得太起劲，章鱼八只手都没跟上。","鲸鱼在旁边和声，水母们全亮了！","我说，长大后有人会陪你捡贝壳。","那边也哼起来了。真好，旋律一直没忘。"},
            new[]{"院子里长出两扇门，门牌上只有天气。","选雪天","选晴天",
                "雪人寄来邀请函，请我们参加冰上舞会。","穿冰鞋","坐雪橇",
                "门后是云朵晾晒场。今天的云可以带走。","拿一小朵","挑一大朵",
                "摔了两个跟头，评委说这是最有创意的舞步。","雪橇滑进暖炉旁，正好接住两杯热可可。","小云团住进了口袋，专门给热茶吹风。","把它铺在房顶，今晚有张很软的床。"}
        };
        int storyIndex=-1;
        string[] StoryPaths
        {
            get{
                int n=1+(Branch-4)*3;
                var s=Stories[storyIndex];
                return new[]{s[n],s[n+1]};
            }
        }
        void Story(int choice,Settings cfg)
        {
            move=0;Rps=false;
            if(choice<0){
                storyIndex=(storyIndex+1)%Stories.Length;
                Branch=4;Say(Stories[storyIndex][0]);return;
            }
            var s=Stories[storyIndex];
            if(Branch==4){Branch=5+choice;Say(s[3+3*choice]);return;}
            int result=9+(Branch-5)*2+choice;
            Branch=0;LastFind=-1;Reward(cfg,1);Celebrate(7);Say(s[result],1);
        }
    }
}
