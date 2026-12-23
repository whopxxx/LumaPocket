using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace Luma
{
    internal partial class Studio
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            if(selected==null){
                bool gallery=section==1;
                Rectangle box=gallery?new Rectangle(876,148,256,192):View;
                var rect=Rectangle.Ceiling(new RectangleF(box.X*scale,box.Y*scale,box.Width*scale,box.Height*scale));
                if(e.ClipRectangle==rect && (!gallery||candidate!=null)){
                    g=e.Graphics;g.ScaleTransform(scale,scale);
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    Art.Rect(g,C(gallery?0x0a0b0b:0x08090a),box.X,box.Y,box.Width,box.Height);
                    ImageBox(gallery?demo.Image:section==2?arcade.Screen.Image:render.Image,box.X,box.Y,box.Width,box.Height,gallery?9:10);
                    return;
                }
            }
            PaintStudio(e.Graphics);
        }
        void PaintStudio(Graphics dc)
        {
            hits.Clear();g=dc;
            g.Clear(C(Paper));
            g.ScaleTransform(scale,scale);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=TextRenderingHint.ClearTypeGridFit;
            TopBar();Navigation();
            if(section==0){Scenes();Workspace();Inspector();}
            else if(section==1)Gallery();
            else Playground();
            Line(0,66,W,66);Line(222,66,222,H);Line(850,66,850,H);
            if(toast!=""){
                int y=section==2 && arcade.Mode==0?85:585;
                Box(313,y,446,42,10,0x31343a,0x42464c);
                TextAt(toast,327,y+21,13,Light,false,418,1);
            }
        }
        internal static void Mark(Graphics dc,float x,float y,float size)
        {
            var state=dc.Save();
            dc.TranslateTransform(x+size/2,y+size/2);
            dc.ScaleTransform(size/36,size/36);
            using(var brush=new SolidBrush(C(Lime)))
            {
                for(int i=0;i<8;i++)
                {
                    using(var p=Round(-2.9f,-17,5.8f,13,2.9f))dc.FillPath(brush,p);
                    dc.RotateTransform(45);
                }
            }
            dc.Restore(state);
        }
        void TopBar()
        {
            Area(0,0,1160,66,()=>{ReleaseCapture();SendMessage(Handle,0xa1,(IntPtr)2,IntPtr.Zero);});
            Mark(g,23,16,34);
            Caption("Luma",66,32,26,Light,true);
            Line(149,22,149,44,0x404246);
            TextAt("副屏工作室",168,33,14,Soft);
            Glyph("screen",752,33,Soft,17);
            Caption("COOLLEO",770,33,13,Light,true);
            int statusColor=config.Output?(output.Error!=""?Warn:Lime):Soft;
            Circle(857,33,3.5f,statusColor);
            if(Area(847,16,83,34,()=>{if(section!=0)Navigate(0);tab=2;selected=null;Invalidate();},"查看连接设置"))Box(864,17,63,32,7,Hover);
            TextAt(config.Output?output.Status:"仅预览",868,33,13,statusColor);
            Button(944,15,103,36,config.Output?"暂停投屏":"开始投屏",ToggleOutput,config.Output?"pause":"play",!config.Output);
            Line(1065,21,1065,45);
            IconButton("min",1092,33,"最小化",()=>WindowState=FormWindowState.Minimized);
            IconButton("close",1133,33,config.Tray?"收进系统托盘":"退出",Close);
        }
        void Scenes()
        {
            TextAt("我的场景",22,100,15,Light,true);
            Caption(config.Scenes.Count.ToString("00"),98,100,12,Muted,true);
            if(config.Scenes.Count>6){
                IconButton("up",124,100,"向上滚动",()=>{scroll--;Invalidate();},scroll>0,15);
                IconButton("down",153,100,"向下滚动",()=>{scroll++;Invalidate();},scroll<config.Scenes.Count-6,15);
            }
            IconButton("add",188,100,"新建场景",()=>Choose(new[]{"复制当前场景","空白场景","从预设新建"},i=>{
                if(i==0)DuplicateScene();
                if(i==1)NewScene(new Scene{Design=1,Name="空白场景",Accent=Lime,Blank=true});
                if(i==2)Choose(Scene.Titles,k=>NewScene(Scene.Preset(k)));
            }));
            for(int row=0;row<6 && scroll+row<config.Scenes.Count;row++)
            {
                int idx=scroll+row;
                var s=config.Scenes[idx];int y=129+row*87;
                bool active=config.Index==idx;
                bool over=Area(13,y,196,78,()=>{if(!active)SwitchScene(idx);},"右键管理场景",()=>{if(!active)SwitchScene(idx);SceneMenu();});
                if(active || over)Box(13,y,196,78,11,active?0x2b3229:Card,active?0x89aa66:-1);
                Bitmap b=render.Image;
                if(!active && !thumbs.TryGetValue(s,out b)){
                    using(var r=new Renderer()){
                        r.Companion=Look;r.Render(s,stats,DateTime.Now);
                        b=thumbs[s]=new Bitmap(r.Image,new Size(104,78));
                    }
                }
                ImageBox(b,24,y+10,78,58,5);
                Box(24,y+10,78,58,5,-1,active?0x4e5844:0x36373a);
                TextAt(s.Name,115,y+28,14,active?Lime:Light,true,89);
                Caption(s.Animated?"MOTION":s.Blank||s.Wallpaper>=0?"CUSTOM":Scene.Codes[s.Design],115,y+50,10,active?0xb0bcab:Muted,true);
            }
            Line(21,669,201,669);
            Button(20,689,86,37,"导入",()=>Browse(false),"import");
            Button(116,689,86,37,"导出",()=>Export(false),"export");
        }
        void Workspace()
        {
            Art.Rect(g,C(Canvas),223,67,627,681);
            using(var brush=new SolidBrush(A(0xffffff,19)))
                for(int i=237;i<850;i+=18)for(int j=130;j<650;j+=18)
                    g.FillEllipse(brush,i,j,1.45f,1.45f);
            TextAt(S.Name,254,104,19,Light,true,262);
            int nameWidth;
            using(var fmt=StringFormat.GenericTypographic)
                nameWidth=(int)g.MeasureString(S.Name,Face(19,true,"Microsoft YaHei UI"),268,fmt).Width;
            IconButton("pen",Math.Min(534,276+nameWidth),104,"重命名场景",Rename,true,15);
            IconButton("undo",682,104,"撤销  Ctrl+Z",()=>History(true),undo.Count>0);
            IconButton("redo",720,104,"重做  Ctrl+Y",()=>History(false),redo.Count>0);
            Line(751,94,751,114);
            IconButton("save",778,104,"保存本帧为 PNG",()=>Export(true));
            IconButton("more",815,104,"场景操作",SceneMenu);
            for(int k=26;k>0;k-=2)Box(X-9-k,Y+1-k,PW+18+2*k,PH+23+2*k,k+15,0x000000,-1,8+k/3);
            Box(X-12,Y-12,PW+24,PH+24,20,0x282a2e,0x515357);
            Box(X-9,Y-9,PW+18,PH+18,18,0x08090a,0x010102);
            ImageBox(render.Image,X,Y,PW,PH,10);
            Area(X,Y,PW,PH,()=>PickLayer(false),"",()=>PickLayer(true));
            if(selected!=null&&!selected.Hidden && tab==1)
            {
                var r=selected.Bounds;
                int x=X+(int)(r.X*Zoom), y=Y+(int)(r.Y*Zoom),w=(int)(r.Width*Zoom),h=(int)(r.Height*Zoom);
                if(moving && Math.Abs(r.X+r.Width/2-160)<1)Line(X+PW/2,Y,X+PW/2,Y+PH,0x85c9ff);
                if(moving && Math.Abs(r.Y+r.Height/2-120)<1)Line(X,Y+PH/2,X+PW,Y+PH/2,0x85c9ff);
                using(var p=new Pen(C(0x202625),3))g.DrawRectangle(p,x,y,w,h);
                using(var p=new Pen(C(Lime),1.5f))g.DrawRectangle(p,x,y,w,h);
                foreach(int ax in new[]{x,x+w})foreach(int ay in new[]{y,y+h})Box(ax-3,ay-3,6,6,1,Lime,Ink);
                Area(x+w-6,y+h-6,13,13,()=>ResizeLayer(),"拖动缩放");
            }
            if(HasFocus)
            {
                Button(427,596,132,36,stats.Running?"暂停专注":"开始专注",StartFocus,stats.Running?"pause":"play",true);
                Button(569,596,79,36,"重置",()=>{stats.Reset(config.Minutes);Sample();},"reset");
            }
            else
            {
                Caption("320 × 240",X+2,612,13,Soft,true);
                Caption("160 %",X+PW-66,612,13,Soft,true,64,2);
                TextAt(selected==null?"点击选择图层，拖动调整位置":"方向键微调    ·    Delete 删除图层",393,612,13,Muted,false,286,1);
            }
            Box(250,658,572,57,14,0x232528,0x393b3e);
            string[] actions={"文字","时钟","日期","数据","壁纸","伙伴"};
            string[] icons={"text","clock","date","metric","photo","game"};
            for(int j=0;j<actions.Length;j++)
            {
                int i=j,x=255+i*94;
                bool hover=Area(x,664,93,45,()=>{
                    if(i==1)Choose(new[]{"数字时钟","指针时钟","专注计时"},k=>Add(new[]{"time","dial","focus"}[k]));
                    else if(i==4)Browse(true);
                    else if(i==5)AddBuddy();
                    else Add(icons[i]);
                },i==4?"设置当前场景壁纸":"添加"+actions[i]+"图层");
                if(hover)Box(x,664,93,45,9,Hover);
                if(i>0)Line(x-1,677,x-1,696,0x3c3d42);
                Glyph(icons[i],x+26,686,hover?Lime:Light,18);
                TextAt(actions[i],x+45,686,14,hover?Lime:Light);
            }
        }
        void Inspector()
        {
            string[] tabs={"样式","图层","设置"};
            Line(850,123,1159,123);
            for(int j=0;j<3;j++)
            {
                int i=j,x=857+99*i;
                bool hover=Area(x,67,99,56,()=>{tab=i;if(i!=1)selected=null;else layerScroll=0;Invalidate();});
                TextAt(tabs[i],x,95,15,tab==i?Lime:hover?Light:Soft,true,99,1);
                if(i==tab)Box(x+33,121,33,3,1,Lime);
            }
            if(tab==0)StylePanel();
            else if(tab==1)LayersPanel();
            else DevicePanel();
        }
        void StylePanel()
        {
            Field(151,"主题色","#"+S.Accent.ToString("X6"));
            Palette(187,S.Accent,c=>Edit(()=>S.Accent=c));
            Field(229,"数字字体");
            string[] fonts={"Arial Bold","Bahnschrift","Consolas","Georgia"};
            Drop(249,fonts[S.Font],()=>Choose(fonts,i=>Edit(()=>S.Font=i)));
            Segment(299,new[]{"24 小时","12 小时"},S.Twelve?1:0,i=>Edit(()=>S.Twelve=i==1));
            Field(369,"场景壁纸");
            if(S.Photo!=null || S.Solid>=0 || S.Wallpaper>=0){
                bool over=Area(1065,354,73,32,()=>Edit(()=>{S.Photo=null;S.Solid=-1;S.Wallpaper=S.Template>=0 && S.Template<12?S.Template:S.Template>=24?Wallpapers.CoverStart+S.Template-24:-1;S.Shade=0;}));
                TextAt("还原背景",1076,369,13,over?Light:Soft);
            }
            Button(876,391,124,37,"本地图片",()=>Browse(true),"photo");
            Button(1008,391,58,37,"纯色",()=>PickColor(S.Solid<0?0x152232:S.Solid,c=>Edit(()=>{S.Photo=null;S.Wallpaper=-1;S.Solid=c;S.Shade=0;})));
            Button(1074,391,60,37,"图库",()=>{shelf=1;page=0;Navigate(1);});
            Field(457,"背景压暗",S.Shade+"%");
            Slider(481,0,100,S.Shade,v=>{S.Shade=v;Changed();});
            Field(519,"动态特效",S.Effect>0?S.Strength+"%":"");
            Drop(540,Effects.Names[S.Effect],()=>Choose(Effects.Names,i=>Edit(()=>S.Effect=i)));
            if(S.Effect>0)Slider(604,1,100,S.Strength,v=>{S.Strength=v;Changed();});
            else TextAt("试试飘雪、极光或流星",876,605,13,Muted);
            Line(876,630,1134,630);
            Glyph("sun",885,660,Light,18);
            TextAt("屏幕亮度",903,660,14,Light,true);
            Caption(config.Brightness+"%",1055,660,14,Soft,false,79,2);
            Slider(695,1,100,config.Brightness,v=>{config.Brightness=v;Changed(false);},false);
        }
        void LayersPanel()
        {
            if(selected==null){
                Field(159,"场景图层",S.Layers.Count.ToString("00"));
                if(S.Layers.Count==0)TextAt("使用预览下方的工具添加图层",876,225,14,Soft);
                for(int j=0;j<9 && j+layerScroll<S.Layers.Count;j++){
                    var l=S.Layers[S.Layers.Count-1-j-layerScroll];int y=184+55*j;
                    bool hover=Area(876,y,258,47,()=>SelectLayer(l));
                    Box(876,y,258,47,8,hover?Hover:Card);
                    Glyph(l.Character?"game":l.Kind,897,y+23,l.Hidden?Muted:Lime);
                    TextAt(l.Name,918,y+23,14,l.Hidden?Muted:Light,false,158);
                    IconButton(l.Hidden?"hidden":"eye",1111,y+23,l.Hidden?"显示":"隐藏",()=>Edit(()=>l.Hidden=!l.Hidden));
                }
                if(S.Layers.Count>9){
                    IconButton("up",1080,158,"向上滚动",()=>{layerScroll--;Invalidate();},layerScroll>0);
                    IconButton("down",1047,158,"向下滚动",()=>{layerScroll++;Invalidate();},layerScroll<S.Layers.Count-9);
                }
                TextAt("点击图层编辑属性，越靠上越靠前",876,705,13,Soft);
                return;
            }
            Layer a=selected;
            IconButton("back",884,160,"全部图层",()=>SelectLayer(null));
            TextAt(a.Name,907,160,15,Light,true,169);
            IconButton(a.Hidden?"hidden":"eye",1119,160,a.Hidden?"显示":"隐藏",()=>Edit(()=>a.Hidden=!a.Hidden));
            if(a.Kind=="metric"){
                Field(208,"监控指标");
                Drop(227,Stats.Names[a.Source],()=>Choose(Stats.Names,i=>Edit(()=>{a.Source=i;sampleAt=DateTime.MinValue;})));
                Segment(281,new[]{"简洁","刻度","曲线","圆环"},a.Style,i=>Edit(()=>a.Style=i));
            }else if(a.Kind=="text"){
                Field(208,"文字内容");
                Drop(227,a.Text,EditLabel);
                Segment(281,new[]{"主题字体","等宽","雅黑"},a.Style,i=>Edit(()=>a.Style=i));
            }else if(a.Kind=="date"){
                Field(208,"日期样式");
                string[] list={"星期 / 日 月 年","中文日期","英文双行","年.月.日"};
                Drop(227,list[a.Style],()=>Choose(list,i=>Edit(()=>a.Style=i)));
            }else if(a.Kind=="time"){
                Field(208,"时钟样式");
                Segment(227,new[]{"时 · 分","时 · 分 · 秒"},a.Style,i=>Edit(()=>a.Style=i));
                Switch(304,"12 小时制",S.Twelve,()=>Edit(()=>S.Twelve=!S.Twelve));
            }else if(a.Kind=="focus")FocusPanel(215);
            else if(a.Kind=="dial")TextAt("表针颜色跟随场景主题色",876,226,14,Soft);
            if(a.Character){
                if(a.Kind=="buddy"){
                    Field(208,"跟随换装   ·   "+Look.Title());
                    Button(876,227,258,38,OnDesk?"从桌面召回伙伴":"打开伙伴衣橱",()=>{if(OnDesk)ReturnPet();else ShowBuddy();},"game");
                }else if(a.Kind=="anime"){
                    Field(208,"全身角色");
                    Drop(227,Anime.Names[a.Source],()=>Choose(Anime.Names,i=>Edit(()=>a.Source=i)));
                }else if(a.Kind=="pixel"||a.Kind=="decal"){
                    var names=a.Kind=="pixel"?PixelCast.Names:Decals.Names;
                    Field(208,a.Kind=="pixel"?"像素角色":"更换插画");
                    Drop(227,names[a.Source],()=>Choose(names,i=>Edit(()=>a.Source=i)));
                }else if(a.Kind=="chibi"){
                    Field(208,"更换角色");
                    Drop(227,Chibi.Names[a.Source],()=>Choose(Chibi.Names,i=>Edit(()=>{a.Source=i;a.Outfit=(int[])Chibi.Preset(i).Clone();})));
                }else{
                    Field(208,"更换贴纸");
                    Drop(227,Sprites.Names[a.Source],()=>Choose(Sprites.Names,i=>Edit(()=>a.Source=i)));
                }
                Segment(281,new[]{"自动","开心","困倦","活力"},a.Style,i=>Edit(()=>a.Style=i));
                if(a.Kind=="decal")TextAt("切换动作，试试不同的动态效果。",876,365,13,Soft);
                else{
                    TextAt("自动模式会跟随 CPU 负载、时间",876,365,13,Soft);
                    TextAt("和专注状态改变表情。",876,390,13,Soft);
                }
            }else{
                Field(355,"图层颜色",a.Color<0?"AUTO":"#"+a.Color.ToString("X6"));
                Palette(395,a.Color,c=>Edit(()=>a.Color=c),true);
            }
            Field(448,"大小",a.Size+" px");
            Slider(477,8,a.MaxSize,a.Size,v=>{a.Size=v;Changed();});
            Field(521,"位置","X "+a.X+"      Y "+a.Y);
            Button(876,546,123,36,"上移一层",()=>RaiseLayer(1),"up");
            Button(1011,546,123,36,"下移一层",()=>RaiseLayer(-1),"down");
            Line(876,630,1134,630);
            Button(876,666,123,39,"复制图层",CopyLayer,"copy");
            Button(1011,666,123,39,"删除图层",DeleteLayer,"delete",false,Warn);
        }
        void FocusPanel(int y)
        {
            Field(y,"专注时长",config.Minutes+" min");
            Slider(y+28,1,120,config.Minutes,v=>{config.Minutes=v;stats.Reset(v);Changed(false);},false);
            Button(876,y+49,124,35,stats.Running?"暂停":"开始",StartFocus,stats.Running?"pause":"play");
            Button(1010,y+49,124,35,"重置",()=>{stats.Reset(config.Minutes);Sample();},"reset");
        }
        void DevicePanel()
        {
            Field(158,"设备连接",config.Output?"USB HID":"OFF");
            TextAt("Coolleo   ·   SMP_V1_2_4   ·   320 × 240",876,187,13,Soft);
            if(config.Output && output.Error!=""){
                var msg=output.Error;
                Area(876,201,258,40,()=>MessageBox.Show(this,msg,"连接状态"),msg);
                TextAt(msg,876,216,12,Warn,false,258);
            }else TextAt(config.Output?"已发送 "+output.Frames+" 帧":"开始投屏前请先退出官方程序",876,216,13,config.Output?Lime:Soft);
            Switch(259,"翻转 180°",config.Flip,Flip);
            Field(306,"刷新间隔");
            var rates=new[]{1,2,5};
            Segment(328,new[]{"1 秒","2 秒","5 秒"},Array.IndexOf(rates,config.Interval),i=>{config.Interval=rates[i];Sample();Changed(false);});
            Field(402,"托盘自动轮播");
            string[] cycles={"关闭","每 15 秒","每 30 秒","每分钟","每 5 分钟"};
            int[] periods={0,15,30,60,300};
            Drop(425,cycles[Array.IndexOf(periods,config.Cycle)],()=>Choose(cycles,i=>{config.Cycle=periods[i];Schedule();Changed(false);}));
            Switch(494,"动效跟随刷新间隔",config.Slow,()=>{config.Slow=!config.Slow;Changed(false);});
            Switch(534,"登录 Windows 后启动",autostart,ToggleStartup);
            Switch(574,"关闭窗口时收进托盘",config.Tray,()=>{config.Tray=!config.Tray;Changed(false);});
            Line(876,601,1134,601);
            FocusPanel(632);
        }
    }
}
