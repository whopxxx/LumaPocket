![LumaPocket with a mountain dashboard and a cat-eared companion](assets/hero.png)

<p align="center">
  <a href="README.md">简体中文</a> · <strong>English</strong>　｜　
  <a href="https://github.com/whopxxx/LumaPocket/releases/download/v3.4.0/LumaPocket-v3.4.0-win-x64.zip"><strong>Download for Windows x64</strong></a> ·
  <a href="docs/guide.en.md">User guide</a> ·
  <a href="https://github.com/whopxxx/LumaPocket/releases/latest">Release notes</a>
</p>

**LumaPocket** is an independent Windows editor for 320 × 240 Coolleo USB displays. Start with a clock and a few live readings, then draw a pixel cat and let it walk across your wallpaper. Press **Ctrl + Alt + B** to move the cat onto your desktop while the dashboard stays on the panel.

| Performance monitor | Pocket Buddy | Dessert Run |
| :---: | :---: | :---: |
| ![CPU history and GPU readings](assets/pulse.gif) | ![A companion walks and waves](assets/fullbody.gif) | ![A character jumping over obstacles and collecting doughnuts](assets/runner.gif) |

The app rendered all three demos. The dashboard uses sample readings. You can try the editor, desktop companions and games without a panel. **The app UI and dialogue are in Simplified Chinese.** The [English guide](docs/guide.en.md) pairs each action with its Chinese label.

## New companions in 3.4

Open **游乐场 → 口袋伙伴 → 形象 → Q 版 10** (Playground → Pocket Buddy → Appearance → Chibi). In the third row, meet **潮汐泡芙** (Tide Puff) and **白露小龙** (Dew Dragon). Open **换装** to give another character the jellyfish hat or jade horns. The dragon tail comes with the magnolia coat.

![Tide Puff and Dew Dragon waving, tilting their heads and dancing](assets/duet.gif)

All 48 existing companions have new artwork. Your saved character, wardrobe slots and favorites carry over. [All 50 companions](assets/cast.png) · [Chibi lineup](assets/chibi.png) · [Full-body lineup](assets/portraits.png) · [Art notes](docs/character-art.md)

## Why LumaPocket?

We wanted a clock, GPU temperature and system load on a small screen all day. How much software needs to stay running for that? We measured Coolleo Center Lite and LumaPocket separately on one Windows 11 PC with the same panel connected.

| Background run on the same PC | LumaPocket 3.3 | Coolleo Center Lite 5.1.013.1030 |
| --- | ---: | ---: |
| Processes | **1** | 9 |
| Median private memory, process tree | **52.47 MiB** | 1,227.82 MiB |
| Average CPU share of the whole PC | **< 0.01%** | 2.81% |

**Tested version**　These measurements are from 3.3. Version 3.4 has yet to be benchmarked. Each app ran alone for a 20-second warm-up and a 30-second sample. Luma showed its mountain dashboard with a one-second refresh. Center Lite used its saved configuration. The scenes and refresh policies differed. Editing, animation and games have different costs. Private bytes and resident physical memory measure different things. [Method, breakdown and reproduction script](docs/performance.md#english)

**Where did the extra load come from?** Center Lite ran its main app, seven Qt WebEngine processes and a separate system monitor in the background. It also loaded Qt multimedia and FFmpeg components. In one snapshot the seven web engine processes accounted for about 332 MiB of private memory. The main app accounted for more, so the web engine explains only part of the gap.

**What Luma does differently**　The 529.5 KiB executable in 3.4 draws at 320 × 240 using Windows Forms and GDI+. It runs without a browser engine, refreshes static scenes on a timer, enables GPU monitoring on demand and keeps only the latest pending USB frame. The trade-offs are narrower hardware support and no importer for the vendor’s video themes or plugins.

## Get the panel running

1. Download [LumaPocket-v3.4.0-win-x64.zip](https://github.com/whopxxx/LumaPocket/releases/download/v3.4.0/LumaPocket-v3.4.0-win-x64.zip), extract it to a permanent folder and open **Luma.exe**. Windows shows the app as **Luma**. GitHub’s source archives are for building it yourself.
2. Open **工作台** (Studio). Choose a scene, drag the clock and resize it with the mouse wheel. Try dropping a JSON file from the included `scenes` folder into the window.
3. Quit **Coolleo Center Lite** from the Windows tray. Click **开始投屏** (Start output). Closing the window normally leaves Luma in the tray. Before going back to the vendor app, right-click the flower icon and choose **退出** (Quit).

**Compatibility**　Windows x64 with .NET Framework 4.x. Tested with one **Coolleo SMP_V1_2_4** landscape panel. USB HID `VID_1600 / PID_3006`, usage page `0xFFA0`, usage `0x01`, 513-byte input and 1,025-byte output reports. Other models with the same resolution remain unverified. Luma leaves the firmware and the vendor app’s startup settings alone.

![Studio showing a mountain scene with editable clocks, layers and data](assets/studio.png)

## Make a scene your own

- **Layout**　Start with 42 scenes, 38 wallpapers and 52 stickers, or drop in a JPG, PNG or BMP. Position clocks, a focus timer, sensor readings and companions on separate layers. Export a PNG or editable scene JSON.
- **Monitoring**　Choose from 15 readings including CPU load, RAM, disk usage, network traffic and uptime. GPU metrics use NVIDIA NVML. The temperature reading is for the GPU. CPU package temperature is unavailable.
- **Companions**　Pick one of 50 characters or draw your own on a 16 × 16 canvas. Shuffle among 336 coordinated looks. Type **追蝴蝶** (chase a butterfly) or **小剧场** (start a branching story). Dialogue uses offline rules and scripted responses.
- **Arcade**　Catch stars, jump over obstacles or climb clouds with your chosen buddy. There are also memory cards, number merging, rhythm and whack-a-mole. Press Space to start and P to pause. Play on the PC and watch the panel mirror the action.

[Scenes](assets/showcase.png) · [Meet the cast](assets/cast.png) · [Movement demo](assets/duet.gif) · [Pixel editor](assets/pixel-pad.png) · [Wallpaper gallery](assets/art-series.png)

![One companion room and all seven mini-games](assets/arcade.png)

## Save, upgrade and build

Settings and progress live in `%LOCALAPPDATA%\LumaPanel\studio.json`. Quit Luma from the tray and back up that file before replacing the executable. Scene exports include custom text and cropped wallpaper images. Review them before sharing.

To build on Windows x64, open PowerShell at the repository root and run the command below. It produces `dist\Luma.exe`.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

[Full guide and tests](docs/guide.en.md) · [Importable scenes](scenes/) · [Report a problem](https://github.com/whopxxx/LumaPocket/issues)

LumaPocket is an independent project unaffiliated with Coolleo.
