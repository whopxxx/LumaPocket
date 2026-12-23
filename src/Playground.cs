using System;
using System.Drawing;
using System.Windows.Forms;

namespace Luma
{
    internal partial class Studio
    {
        readonly Arcade arcade=new Arcade();
        readonly string[] activities={"口袋伙伴","迷你游戏厅","灵感转盘"};
        void ResetRate()
        {
            int rate=(section==2 && arcade.Fast)?100:
                section==2 && arcade.Mode==0 && !config.Slow && arcade.Gesturing
                    ?(Look.Girl>=0||Look.Portrait>=0?100:125):250;
            if(timer.Interval!=rate)timer.Interval=rate;
        }
        void PlayRefresh()
        {
            ResetRate();
            nextOutput=DateTime.MinValue;
            DrawFrame(true);
        }
        void PlayAction()
        {
            if(arcade.Mode==0){PetAction(1);return;}
            if(arcade.Mode==1)arcade.Toggle();
            if(arcade.Mode==2)arcade.Spin();
            PlayRefresh();
        }
        void PetAction(int action)
        {
            arcade.Life.Action(config,action);BuddyRefresh();
        }
        void Options(string input)
        {
            if(arcade.Rolling)return;
            if(!Arcade.ValidOptions(input)){Toast("请用逗号隔开 2 到 8 项，每项最多 10 个字");return;}
            config.Options=input;arcade.Configure(config.Options);MarkDirty();PlayRefresh();
        }
        void GameInput(Keys key)
        {
            if(arcade.Mode==1 && arcade.Game>0 && arcade.Playing && key!=Keys.P){arcade.PlayKey(key);return;}
            if(key==Keys.Space||key==Keys.Enter || (key==Keys.P && arcade.Mode==1)){PlayAction();return;}
            if(arcade.Mode==1){
                if(key==Keys.Left||key==Keys.A)arcade.Move(-1);
                if(key==Keys.Right||key==Keys.D)arcade.Move(1);
            }
        }
        void PlayTouch()
        {
            if(arcade.Mode==1 && arcade.Playing && arcade.Game>0){var p=ScreenPoint(mouse);arcade.PlayClick(p.X,p.Y);return;}
            if(arcade.Mode==1&&arcade.Playing){arcade.Lane=Math.Max(0,Math.Min(4,ScreenPoint(mouse).X/64));return;}
            PlayAction();
        }
        void Playground()
        {
            int mode=arcade.Mode;
            Art.Rect(g,C(Canvas),223,67,627,681);
            using(var b=new SolidBrush(A(0xffffff,19)))
                for(int i=237;i<850;i+=18)for(int j=132;j<647;j+=18)g.FillEllipse(b,i,j,1.6f,1.6f);
            TextAt("游乐场",23,110,20,Light,true);
            for(int k=0;k<3;k++){
                int n=k,y=150+91*k;
                bool over=Area(14,y,194,78,()=>{arcade.Open(n,config);SyncChat();PlayRefresh();});
                Box(14,y,194,78,12,n==mode?0x2e3a2c:over?Hover:Card,n==mode?0x8ba76b:-1);
                var state=g.Save();
                g.TranslateTransform(24,y+12);
                if(g.IsVisible(0,0,54,54)){
                    if(k==0)Arcade.DrawLook(g,Look,54,3,1);else Sprites.Draw(g,k==1?5:12,54,3,1);
                }
                g.Restore(state);
                TextAt(activities[k],93,y+29,15,n==mode?Lime:Light,true);
                Caption(new[]{"BUDDY","ARCADE","LUCKY PICK"}[k],93,y+51,11,Soft,true);
            }
            if(mode==0)BuddyRail();
            else {
                Line(23,548,197,548);
                TextAt("游玩时临时切换画面",23,586,13,Soft);
                TextAt("回工作台恢复原场景",23,614,13,Soft);
                Button(22,658,175,42,"回到工作台",()=>Navigate(0),"back");
            }
            TextAt(mode==1?Arcade.Games[arcade.Game]:mode==0&&OnDesk?"桌面陪伴":activities[mode],256,107,20,Light,true);
            if(mode==0){
                Button(404,89,139,37,OnDesk?"召回副屏":"带到桌面",TogglePet,"game",OnDesk);
                Button(553,89,120,37,"我的搭配",LookMenu,"star");
                Button(683,89,125,37,"托盘陪伴",PinBuddy,"screen");
            }else Caption("320 × 240",673,107,13,Soft,true,132,2);
            for(int k=22;k>0;k-=2)Box(X-9-k,Y+1-k,PW+18+2*k,PH+23+2*k,k+15,0x000000,-1,10);
            Box(X-12,Y-12,PW+24,PH+24,20,0x282a2e,0x515357);
            Box(X-9,Y-9,PW+18,PH+18,18,0x08090a);
            ImageBox(arcade.Screen.Image,X,Y,PW,PH,10);
            Area(X,Y,PW,PH,PlayTouch,mode==0?"在画面内拖动可定点，拖出预览可带到桌面":"");
            if(mode==0)BuddyControls();
            else if(mode==1)RaceControls();
            else SpinControls();
        }
        void SpinControls()
        {
            bool done=!arcade.Rolling && arcade.Result>=0;
            TextAt(done?"这次选中「"+arcade.Choices[arcade.Result]+"」":"点击转盘或按空格键开始",253,617,16,done?Lime:Soft,true,566,1);
            Button(422,660,228,45,arcade.Rolling?"转动中…":done?"再转一次":"开始转动",PlayAction,"reset",!arcade.Rolling);
            Field(110,"转盘选项",arcade.Choices.Length+"/8");
            for(int i=0;i<arcade.Choices.Length;i++)
            {
                int x=876+(i%2)*132,y=145+(i/2)*40;
                Box(x,y,125,33,7,Card,done&&arcade.Result==i?Lime:-1);
                TextAt(arcade.Choices[i],x+4,y+16,13,Light,false,117,1);
            }
            Button(876,319,258,38,"编辑选项",()=>{if(!arcade.Rolling)Input("用逗号分隔 2 到 8 个选项",config.Options,90,Options);},"pen");
            Field(404,"快捷方案");
            string[] names={"午饭吃什么","今天做什么","抛硬币","掷骰子"};
            string[] sets={"面馆，火锅，寿司，烤肉，炒饭，轻食","散步，听歌，打球，画画，读书，看电影","正面，反面","1，2，3，4，5，6"};
            for(int j=0;j<4;j++){int i=j;Button(876+132*(j%2),433+(j/2)*45,125,36,names[j],()=>Options(sets[i]));}
            Line(876,546,1134,546);
            Field(579,"最近结果",config.Spins+"  SPINS");
            if(arcade.Log.Count==0)TextAt("转动一次试试",876,622,13,Muted);
            for(int j=0;j<arcade.Log.Count;j++){
                Caption("0"+(j+1),876,621+j*29,13,Muted);
                TextAt(arcade.Log[j],910,621+j*29,13,j==0?Lime:Light);
            }
        }
    }
}
