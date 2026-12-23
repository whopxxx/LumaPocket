# 后台占用实测 · Background resource use

[中文主页](../README.md) · [English overview](../README.en.md) · [English report](#english) · [采样脚本 / Script](../tools/measure.ps1) · [测量摘要 / Results](measurement.json)

| 指标 · Metric | LumaPocket 3.3 | Coolleo Center Lite 5.1.013.1030 |
| --- | ---: | ---: |
| 进程数 · Processes | 1 | 9 |
| 私有内存中位数 · Median private bytes | 52.47 MiB | 1,227.82 MiB |
| 工作集加总的中位数 · Median summed working sets | 70.92 MiB | 960.28 MiB |
| 整机 CPU 时间占比 · CPU share | 0.004% | 2.811% |
| 采样时长 · Measured interval | 30.01 s | 29.98 s |
| 样本数 · Samples | 31 | 31 |

## 这组数据能说明什么

在这台电脑的两套日常配置下，Luma 用一个进程就能让静态仪表盘持续刷新。原版同时运行主程序、网页引擎和独立监控程序。下表是原版采样期间的一次快照。主进程的分配量最大，网页组件和监控程序也有可见的额外开销。快照不等于上表中位数。

| 进程 · Process | 数量 · Count | 私有内存快照 · Private memory snapshot |
| --- | ---: | ---: |
| `Coolleo_Center_Lite.exe` | 1 | 655.2 MiB |
| `QtWebEngineProcess.exe` | 7 | 332.4 MiB |
| `SystemMonitor_Text.exe` | 1 | 114.0 MiB |

- **网页和多媒体组件**　[Qt WebEngine](https://doc.qt.io/qtwebengine/qtwebengine-overview.html) 基于 Chromium，会把网页渲染和 JavaScript 执行分到独立进程。实测确认原版同时加载了 Qt WebEngine、Qt Multimedia 和 `ffmpeg-6.dll`。加载模块本身不能证明它正在解码视频，也不足以判断主程序分配的内存各自用在哪里。
- **磁盘体积另算**　本机该版本安装目录共 1,752 个文件，约 687.78 MiB，包含安装辅助程序、字体、插件以及 20 个共 191.80 MiB 的预置 MP4 文件。原版主 EXE 为 41.49 MiB。Luma.exe 为 505.5 KiB，使用 Windows 提供的 .NET Framework 和系统字体。这些数字只描述文件，不代表进程内存。
- **实现差异**　Luma 用 [GDI+ 在目标分辨率绘图](../src/Renderer.cs)，[静态画面按设置定时更新](../src/Studio.cs)，[只在图层需要时请求 GPU 指标](../src/Model.cs)，[硬盘容量约每 15 秒采样一次](../src/Telemetry.cs)。[USB 输出](../src/Output.cs)保留一个待发帧，忙时由新帧替换。伙伴和游戏会主动提高刷新率。

## 测试条件与复测

2026 年 12 月 23 日，Windows 11 x64，14 个逻辑处理器，同一台 Coolleo SMP_V1_2_4。先后以 `--RunInBackground` 和 `--tray` 启动原版与 Luma，均在后台运行，期间不操作编辑器。原版沿用本机已有配置，没有记录具体主题或刷新频率。Luma 开启投屏，显示日照金山，每秒刷新，未开启轮播或伙伴动画。各自启动约 1.4 秒后调用脚本，另预热 20 秒，再每秒读取进程树一次。

这是每款各一次的日常使用观察。屏幕内容、刷新频率和功能覆盖范围没有对齐，不能据此保证其他电脑上的差距、判断内存泄漏或推算电量。Luma 的 CPU 数值接近计时精度下限，可以理解为本次低于 0.01%。开启编辑器、运行桌宠和游戏时应重新测量。

## English

On 23 December 2026, we ran each application separately on one 14-logical-processor Windows 11 x64 PC with the same Coolleo SMP_V1_2_4 panel. Center Lite started with `--RunInBackground` and its saved profile. The exact vendor theme and update rate were not recorded. Luma started with `--tray`, output enabled and its mountain dashboard refreshing once per second, without a scene cycle or animated companion. There was no editor interaction. About 1.4 seconds after each launch, the script began a 20-second warm-up followed by one sample per second for 30 seconds.

The second table captures one point during the vendor run. The main process accounted for the largest share of private allocations. Seven web engine processes and a monitoring process added overhead. [Qt WebEngine](https://doc.qt.io/qtwebengine/qtwebengine-overview.html) uses Chromium and separates page rendering and JavaScript from the GUI process. The main application also loaded Qt Multimedia and `ffmpeg-6.dll`. A loaded module alone cannot tell us whether video decoding was active or how memory inside the main process was used.

The local Center Lite directory contained 1,752 files totaling 687.78 MiB, including setup helpers, fonts, plugins and 20 bundled MP4s totaling 191.80 MiB. Its main executable was 41.49 MiB. Luma.exe was 505.5 KiB and relies on the system .NET Framework and fonts. Disk size and runtime memory are separate measurements.

Luma [draws at panel resolution](../src/Renderer.cs), [schedules static refreshes](../src/Studio.cs), [requests GPU telemetry on demand](../src/Model.cs), [spaces out disk queries](../src/Telemetry.cs) and [holds one pending frame](../src/Output.cs). Animation and games can raise the refresh rate.

Treat this as one observation per app under different workloads. It cannot establish a universal speedup, a memory leak or a battery-life difference. Luma's CPU reading is near the timer's resolution and is best read as **below 0.01%** in this run. Measure again for the editor, pets or mini-games.

## 复测命令 · Reproduce

每次只启动一个程序，先确认画面正在刷新。以下脚本只读进程统计，不启动、停止或配置任何应用。切换软件前先在托盘退出上一款。

Run one app at a time and verify that it is updating the panel. The script only reads process counters. Quit the first app from the tray before switching.

```powershell
# With Center Lite running
.\tools\measure.ps1 -ProcessId (Get-Process -Name Coolleo_Center_Lite).Id

# In a separate run with Luma running
.\tools\measure.ps1 -ProcessId (Get-Process -Name Luma).Id
```

[PrivateMemorySize64](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.privatememorysize64) 统计进程独占分配的字节，可能包含未驻留的页面。[WorkingSet64](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.workingset64) 包含驻留的共享页面，跨进程相加可能重复计数。每个时刻先求进程树总量，再取中位数。CPU 百分比按累计处理器时间增量除以实际经过秒数和逻辑处理器数，再乘 100。1 MiB = 1,048,576 bytes。

Private bytes count allocations that other processes cannot share. Some pages may be nonresident. Summing working sets can count shared resident pages more than once. We took the median of the per-sample tree totals. CPU share is the change in total processor time divided by elapsed time and logical processor count, multiplied by 100.
