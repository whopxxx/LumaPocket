![LumaPocket · 320 × 240 山景仪表盘和星砂猫铃](assets/hero.png)

<p align="center">
  <strong>简体中文</strong> · <a href="README.en.md">English</a>　｜　
  <a href="https://github.com/whopxxx/LumaPocket/releases/download/v3.4.0/LumaPocket-v3.4.0-win-x64.zip"><strong>下载 Windows x64 版</strong></a> ·
  <a href="docs/guide.zh-CN.md">使用指南</a> ·
  <a href="https://github.com/whopxxx/LumaPocket/releases/latest">发布说明</a>
</p>

**LumaPocket** 是一款独立开发的 Coolleo 副屏工作室。在 320 × 240 的小屏上放一个时钟、两行硬件读数，再让自己画的像素猫在壁纸前散步。按 **Ctrl + Alt + B**，猫就来到 Windows 桌面，副屏继续显示原来的仪表盘。

| 性能脉冲 | 口袋伙伴 | 甜点跑酷 |
| :---: | :---: | :---: |
| ![CPU 趋势和显卡读数](assets/pulse.gif) | ![星砂猫铃散步和挥手](assets/fullbody.gif) | ![蜜桃学妹跳过障碍收集甜甜圈](assets/runner.gif) |

三段演示均由程序实际渲染，性能读数使用模拟数据。没有副屏也能在电脑上预览、玩游戏和使用桌宠。

## 3.4 新伙伴

打开 **游乐场 → 口袋伙伴 → 形象 → Q 版 10**，第三排的潮汐泡芙戴着水母伞帽，白露小龙穿着带尾巴的玉兰云衫。去「换装」把伞帽和龙角换给其他角色，或者点「随机搭配」试试新配色。

![潮汐泡芙和白露小龙挥手、歪头和跳舞](assets/duet.gif)

原有 48 位伙伴全部重绘，已有的角色选择、搭配和素材收藏可以继续使用。[50 位伙伴图鉴](assets/cast.png) · [可换装的 Q 版角色](assets/chibi.png) · [全身角色](assets/portraits.png) · [角色设计手记](docs/character-art.md)

## 为什么做 LumaPocket

最初只想让副屏一直显示时间、温度和负载。为了这几行信息，电脑要长期运行多少东西？我们在同一台 Windows 11 电脑上，分别让 Coolleo Center Lite 和 LumaPocket 在后台驱动同一块屏，测了一次。

| 同机后台实测 | LumaPocket 3.3 | Coolleo Center Lite 5.1.013.1030 |
| --- | ---: | ---: |
| 进程数 | **1** | 9 |
| 进程树私有内存中位数 | **52.47 MiB** | 1,227.82 MiB |
| 平均 CPU 占整机比例 | **< 0.01%** | 2.81% |

**测试版本**　表中测量来自 3.3 版，3.4 版尚未重新测量。两款软件分别启动，预热约 20 秒后采样 30 秒。Luma 使用「日照金山」静态仪表盘，每秒刷新。原版使用已有配置。两边的画面和刷新策略不同，动画、游戏和编辑时的开销会变化。私有内存与物理内存驻留量是不同指标。[测试方法、分项读数与复测脚本](docs/performance.md)

**原版为什么更重？** 在这次后台运行中，除了主程序，还有 7 个 Qt WebEngine 进程和 1 个独立的系统监控进程。原版还加载了 Qt 多媒体和 FFmpeg 组件。一次分项采样中，仅这 7 个网页引擎进程就分配了约 332 MiB 私有内存。主程序本身占的份额更大，不能把全部差异归给网页引擎。

**Luma 把工作集中在小屏上。** 3.4 版的单文件程序为 529.5 KiB，使用系统 WinForms 和 GDI+ 直接绘制 320 × 240 画面，无需常驻网页引擎。静态场景按设置刷新，GPU 监控按图层需要启用，USB 忙时只保留最新一帧等待发送。代价是支持的硬件范围较窄，也无法直接导入官方视频主题和插件。

## 三步点亮副屏

1. 下载 [LumaPocket-v3.4.0-win-x64.zip](https://github.com/whopxxx/LumaPocket/releases/download/v3.4.0/LumaPocket-v3.4.0-win-x64.zip)，解压到固定文件夹，运行 **Luma.exe**。源码压缩包供自行编译。程序在窗口和托盘里显示为 **Luma**。
2. 先在「工作台」选一个场景。拖动时钟，滚轮调大小，也可以把压缩包里 `scenes` 下的 JSON 拖进窗口。
3. 从系统托盘退出 **Coolleo Center Lite**，再点右上角「开始投屏」。关闭窗口默认收进托盘。要切回官方软件，请先右键花形托盘图标，选择「退出」。

**兼容范围**　Windows x64，使用系统 .NET Framework 4.x。已验证单台 **Coolleo SMP_V1_2_4** 横屏，USB HID `VID_1600 / PID_3006`、用途页 `0xFFA0`、用途 `0x01`，输入 513 字节，输出 1025 字节。其他同分辨率型号尚未验证。程序不修改固件或官方软件的开机设置。

![工作台的场景、图层和编辑工具](assets/studio.png)

## 选个场景，做成自己的

- **排版**　从 42 套场景、38 张壁纸和 52 张贴纸中挑选，或拖入 JPG、PNG、BMP。时间、专注计时、数据和伙伴都能独立放置。可以导出 PNG 或可编辑的场景 JSON。
- **监控**　支持 CPU、内存、系统盘、网速、开机时长等 15 项读数。GPU 指标依赖 NVIDIA NVML，温度显示的是显卡温度。当前不读取 CPU 封装温度。
- **桌宠**　50 位伙伴可选，也可以用 16 × 16 画板画一个。「随机搭配」提供 336 套配好的造型。试着输入「追蝴蝶」或「小剧场」。对话由本地规则和预写台词驱动。
- **游戏**　选中的伙伴可以接星星、跑酷和跳云朵。另有翻牌、数字合并、节奏敲击和打地鼠。按空格开始，按 P 暂停。操作在电脑上完成，副屏同步显示。

[精选场景](assets/showcase.png) · [角色图鉴](assets/cast.png) · [动作演示](assets/duet.gif) · [像素画板](assets/pixel-pad.png) · [更多壁纸](assets/art-series.png)

![伙伴小屋和七款小游戏](assets/arcade.png)

## 保存、升级与构建

设置和进度保存在 `%LOCALAPPDATA%\LumaPanel\studio.json`。升级前从托盘退出并备份该文件，再替换程序。场景导出会带上自定义文字和裁切后的壁纸，分享前请检查内容。

在 Windows x64 下打开项目根目录，在 PowerShell 执行以下命令。生成文件位于 `dist\Luma.exe`。

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

[完整指南与测试方法](docs/guide.zh-CN.md) · [可导入的示例](scenes/) · [反馈问题](https://github.com/whopxxx/LumaPocket/issues)

LumaPocket 是独立项目，与 Coolleo 官方无隶属关系。
