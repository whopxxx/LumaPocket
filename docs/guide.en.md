# LumaPocket user guide

[English overview](../README.en.md) · [中文指南](guide.zh-CN.md) · [Download for Windows x64](https://github.com/whopxxx/LumaPocket/releases/latest)

The app appears as **Luma** in Windows. This guide covers **Luma 3.4**. The interface and built-in dialogue are in Simplified Chinese. Look for the Chinese labels in bold when following the steps below.

[Quick start](#quick-start) · [USB compatibility](#usb-compatibility) · [Studio](#studio) · [Library](#library) · [Pocket Buddy](#pocket-buddy) · [Games](#games) · [Backups and privacy](#backups-and-privacy) · [Troubleshooting](#troubleshooting) · [Build and tests](#build-and-tests)

## Quick start

1. Extract `LumaPocket-v3.4.0-win-x64.zip` to a folder you plan to keep. Double-click `Luma.exe`. Luma uses Windows Forms, GDI+ and the system .NET Framework. You can edit, play and use a desktop companion without a panel or an internet connection.
2. Choose **工作台** (Studio). Select one of the six starter scenes under **我的场景** (My scenes). Drag the clock in the preview. Select **图层** (Layers) to change a reading or its color. Changes save automatically.
3. To use a compatible panel, quit Coolleo Center Lite from its notification area icon. Click **开始投屏** (Start output) at the upper right. Check for **投屏中** (Sending) and verify the picture on the panel.
4. Closing the window normally keeps Luma running in the notification area. Left-click the flower icon to restore the window. Right-click for scene, output and companion controls. Choose **退出** (Quit) before replacing the executable or switching back to Coolleo Center Lite.

**Try a companion first** — Open **游乐场 → 口袋伙伴 → 形象** (Playground → Pocket Buddy → Appearance). Pick a character. Press **Ctrl + Alt + B** to bring it onto your desktop. Press again to bring it back.

![Studio with the scene list on the left, editable preview in the middle and properties on the right](../assets/studio.png)

## USB compatibility

Luma targets the **320 × 240 landscape** display identified by Coolleo Center Lite as **SMP_V1_2_4**. A matching brand or resolution alone is insufficient. Windows must expose one compatible USB HID interface.

| Property | Expected value |
| --- | --- |
| Vendor and product IDs | `VID_1600` and `PID_3006` (hexadecimal) |
| HID usage page and usage | `0xFFA0` and `0x0001` |
| Input and output report lengths | 513 bytes in, 1,025 bytes out, including report IDs |

In Windows Device Manager, open the HID device's **Properties → Details → Hardware Ids** to check the vendor and product IDs. Luma checks the HID reports as well. It refuses ambiguous matches and blocks output while `Coolleo_Center_Lite.exe` is running. It uses the Windows HID driver and leaves the vendor app's settings, startup entry, panel firmware and boot image unchanged.

### Output and startup

- A fresh profile starts in **仅预览** (Preview only), with 25% brightness and a one-second refresh interval. **开始投屏** changes the status to **连接中** (Connecting), then **投屏中**. **暂停投屏** (Pause output) stops writing and releases the device. The output setting carries over to the next launch.
- **等待连接** (Waiting for connection) means Luma will retry. Open **设置 → 设备连接** (Settings → Device connection) for the error and **已发送** (Frames sent). This counts complete frames written through Windows. Verify the display itself to confirm reception.
- Use **设置 → 翻转 180°** for an upside-down panel. This only rotates the output. Adjust **样式 → 屏幕亮度** (Style → Screen brightness) separately from the picture's background dimming.
- **设置 → 关闭窗口时收进托盘** controls closing to the tray. Launching Luma again brings the existing window forward.
- **设置 → 登录 Windows 后启动** (Start at Windows sign-in) is off by default. Enabling it creates the current user's `LumaPanel` Run entry with `--tray`. Disable it before moving or removing Luma. Re-enable it from the new location if needed. Avoid starting both panel apps at sign-in.

## Studio

### Build a custom scene

1. Use **+** by **我的场景** to duplicate the current design, start blank or use a preset. You can keep up to 24 scenes, each with up to 32 layers. Right-click a scene to rename, duplicate, restore its preset or delete it. Deletion is permanent. Keep at least one scene.
2. Pick **壁纸** (Wallpaper) or drag a JPEG, PNG or BMP into the preview. Luma center-crops the picture to 320 × 240 and leaves the source untouched. In **样式**, try **背景压暗** (Dim background) to make light text legible. The same panel offers the accent color, number font, 12/24-hour format and effect intensity.
3. Add **文字** (Text), **时钟** (Clock), **日期** (Date), **数据** (Metric) or **伙伴** (Buddy). The clock menu offers digital, analog and focus clocks. Metric styles include **简洁** (Compact), **刻度** (Bar), **曲线** (48-sample trend) and **圆环** (Ring).
4. Drag to move a layer. Resize with the lower-right handle, mouse wheel or **大小** (Size) slider. Use the eye icon to hide a layer. **上移一层** and **下移一层** move it forward and back. Layers higher in the list appear in front.

**Try a ready-made file** — Open the bundled [scenes folder](../scenes/) or download the raw [minimal clock](../scenes/留白时钟.luma.json), [network overview](../scenes/网络速览.luma.json) or [GPU dashboard](../scenes/显卡仪表.luma.json). Drag the saved `.luma.json` into Studio or choose **导入** (Import). It opens as a new scene. For a quick first edit, double-click the caption in the minimal clock and replace it with your own text.

### Studio shortcuts

| Keys | Action |
| --- | --- |
| Arrow keys / Shift + arrow keys | Nudge the selected layer by 1 / 10 pixels |
| Alt while dragging | Temporarily disable center snapping |
| Enter / double-click | Edit a text layer |
| Esc / Delete | Clear the selection / delete the selected layer |
| Ctrl + D | Duplicate the selection, or the scene if nothing is selected |
| F2 | Rename the scene |
| Ctrl + Z / Ctrl + Y | Undo / redo up to 35 scene edits. Switching scenes clears history. |
| Ctrl + S | Save immediately |
| Space | Start or pause a visible focus timer |

### Readings, refresh and focus

Windows supplies CPU load, memory, uptime, traffic on physical network adapters and system drive usage or free space. The first CPU and traffic readings need two samples. Disk data refreshes roughly every 15 seconds. GPU readings come from the first NVIDIA GPU via the driver's NVML library. Unsupported values show a dash. The temperature readout measures the GPU in °C. CPU package temperature is unavailable.

Traffic labels `K/s` and `M/s` use KiB/s and MiB/s. Storage and memory sizes marked `G` use GiB. GPU fan readings are percentages, clocks are MHz and power is watts. Network rings use 125,000,000 bytes/s as full scale. Uptime rings use 24 hours.

For a lighter setup, choose a static scene, set **设置 → 刷新间隔** (Refresh interval) to 2 or 5 seconds and enable **动效跟随刷新间隔** (Match animation to refresh interval). Ordinary animated scenes otherwise update about four times per second. Games, spins and character actions can update faster.

**专注计时** (Focus timer) defaults to 25 minutes. Set **设置 → 专注时长** to 1–120 minutes. Press Space to start or pause and use **重置** to reset. The running timer updates every second. Completing a session earns five buddy points and triggers a tray notification. **托盘自动轮播** (Tray slideshow) can switch scenes every 15 seconds, 30 seconds, one minute or five minutes while Studio is hidden and output is on. Showing the window or running a focus session pauses rotation.

## Library

In **素材库** (Library), use the wheel or left/right arrows to change pages. Click a card to preview it and its star to add it to **我的收藏** (Favorites). With output enabled, **副屏试播 8 秒** previews it on the panel for eight seconds. **结束试播** ends the preview early. Your design returns automatically.

| Category | What you can do |
| --- | --- |
| **精选场景** · 42 | Start from a complete editable layout. The first 18 include comic panels, newsprint, a turntable, a watch and an aircraft display. |
| **插画壁纸** · 38 | Swap just the background. Choose from 12 landscapes, 18 postcards and eight rooms. |
| **像素贴纸** · 16 and **插画贴纸** · 36 | Stack independent decorations. Pixel moods include automatic, happy, sleepy and energetic. |
| **像素角色** · 12 and **动漫角色** · 22 | Add a separate character layer or choose **设为口袋伙伴** (Set as Pocket Buddy). |
| **动态特效** · 10 | Add weather, sparkles, bubbles and other effects. **无特效** switches them off. |
| **主题配色** · 12 | Change accent and text colors. Solid backgrounds also take the palette's base color. |

These make 189 entries including the off switch. **新建为独立场景** creates a separate scene. **应用到当前场景** applies the selection in place. To experiment, try **灵感盲盒** (Surprise mix) and **再来一次** (Roll again). Undo an applied change with Ctrl + Z before switching scenes.

[Library layout](../assets/gallery.png) · [18 featured layouts](../assets/showcase.png) · [Illustrated stickers](../assets/decals.png)

## Pocket Buddy

Open **游乐场 → 口袋伙伴**. Use the PC to interact. If output is enabled, the panel mirrors the activity. Press Esc or choose **回到工作台** (Back to Studio) to restore your scene.

### Choose a look and room

**New in 3.4**　Find **潮汐泡芙** (Tide Puff) and **白露小龙** (Dew Dragon) in row three of **形象 → Q 版 10**. Mix their hats, hairstyles and clothes with other chibi outfits. The tail is part of **玉兰云衫** (Magnolia coat). Upgrading preserves your previous selections, wardrobe slots and library favorites.

In **形象** (Appearance), use the pencil to rename your buddy. **换装** opens the wardrobe. **随机搭配** keeps the selected character and picks a coordinated look. There are 240 combinations for the chibi cast and 96 for the full-body cast. Manual controls let you mix parts freely. **重置** or **还原** restores the original design.

| Picker | Customization |
| --- | --- |
| **全身 12** · Full-body | Six faces, 12 hair colors, 12 clothing colors and a character-specific prop toggle |
| **Q 版 10** · Chibi | Ten faces, ten hairstyles, ten outfits, 13 headwear choices including none and 12 colors each for hair and clothes |
| **像素 12** · Pixel characters | Hair and clothing colors |
| **萌物 16** · Pixel creatures | Pick one of the 16 little mascots |
| **自己画一个** · Draw your own | Transparent 16 × 16 canvas with 15 colors |

In the [pixel editor](../assets/pixel-pad.png), left-click to draw, right-click to erase and middle-click or Alt + left-click to sample a color. **M** toggles mirror drawing, **G** toggles the grid and **E** selects the eraser. Use Ctrl + Z and Ctrl + Y to undo and redo. Ctrl + S or Enter saves the drawing as your active buddy. Save an older drawing to one of the four **我的搭配** (My looks) slots before replacing it.

Under **小屋** (Room), choose among eight illustrations, the classic night view or **工作台壁纸** (Studio wallpaper). The last choice follows the current scene's image and dimming while keeping the dialogue area. Try adding a **小跟班** (Sidekick).

In **动作** (Motion), select **自然散步** (Stroll), **活泼** (Lively) or **定点** (Stay put). Dragging the character inside the room pins it in place. Resume strolling to release it. **散步范围** sets the walking distance within the available space. **闲时隐藏小屋信息栏** hides the information bar when dialogue ends.

[Wardrobe](../assets/wardrobe.png) · [Rooms](../assets/fullbody-rooms.png) · [Walking and waving](../assets/duet.gif)

### Chat and discoveries

Click the chat field, paste a phrase and press Enter. Replies use local keyword matching and prewritten lines. Choose **元气** (Cheerful), **慢热** (Shy), **嘴硬** (Playfully stubborn) or **脑洞** (Imaginative).

| Try this | Action | Try this | Action |
| --- | --- | --- | --- |
| `挥挥手` | Wave | `歪歪头` | Tilt head |
| `跳个舞` | Dance | `蹦一下` | Hop |
| `追蝴蝶` | Chase a butterfly | `打个盹` | Nap |

Send `小剧场` or click **听个故事** (Tell a story). Click a choice or send `1` or `2` to explore four stories with 16 endings. **专属暗号** (Custom phrases) supports five exact matches with up to 12 characters per trigger and 30 per reply.

Look under **彩蛋** (Discoveries) for 12 badge hints. Try three quick pats or a snack followed by a nap. Each first discovery awards three points. Every 20 points raises your companion level. Progress carries across looks.

### Move between the panel and desktop

- Choose **带到桌面** (Bring to desktop), drag the buddy out of the preview or press **Ctrl + Alt + B**. This global shortcut also works from the tray. In **形象 → 桌面快捷键**, switch to Ctrl + Alt + P, Ctrl + Shift + F9 or turn the shortcut off.
- The desktop companion stays on top. Drag it to move, click to pat or right-click for snacks, chat and size controls. Double-click, drag back into the preview or use **召回副屏** (Recall) to return. Luma remembers size and position.
- **加到当前场景** (Add to current scene) creates a [buddy layer](../assets/overlay.png) that follows wardrobe changes. It hides while the buddy is on your desktop. A standalone character from the Library stays in the scene.
- **托盘陪伴** keeps the room on the connected panel when the app is hidden. Use the tray's **恢复工作台画面** (Restore Studio view) to return. **登录后默认显示伙伴** selects the opening view. Windows sign-in startup has its own switch in Studio settings.

## Games

Open **游乐场 → 迷你游戏厅** (Playground → Mini arcade). Choose a game and press **Space** to start. **P** pauses or resumes. Losing window focus pauses play. Switching games resets the round. High scores and clear records are saved per game.

| Game | Controls and goal |
| --- | --- |
| **星际快递** · Star Courier | Left/right, A/D or click a lane. Catch stars and dodge red spikes to reach 30 points. |
| **甜点跑酷** · Dessert Dash | Space, Up or click to jump. Jump again in midair. Reach 300 m. |
| **云朵弹跳** · Cloud Hop | Jumping is automatic. Steer with left/right, A/D or a click. Climb 18 platforms to 108 m. |
| **萌宠翻牌** · Pet Pairs | Click cards or move with the arrows and flip with Space. Match six pairs in 20 attempts. |
| **数字合并** · Number Merge | Use arrows, WASD or the on-screen arrows to slide and combine equal tiles. Make a 256 tile. |
| **节奏敲击** · Rhythm Tap | Watch the timing line. Use D / F / J / K or click a lane as a dot reaches the line. Get 260 points in 24 seconds. |
| **欢乐打地鼠** · Mole Pop | Click the grid or use QWE / ASD / ZXC. Avoid bombs. Get 150 points in 24 seconds. |

**灵感转盘** (Decision wheel) has lunch, activity, coin and dice presets. Use **编辑选项** (Edit choices) for 2–8 distinct comma-separated choices of up to 10 characters each. Press Space to spin. Choices persist. The four most recent results last for the current session.

[Arcade preview](../assets/arcade.png) · [Decision wheel](../assets/wheel.png)

## Backups and privacy

**Back up before updating.** Quit via the tray, open `%LOCALAPPDATA%\LumaPanel` in File Explorer and copy `studio.json` somewhere safe. Replace `Luma.exe` after quitting. To restore a profile, keep Luma closed, preserve a copy of the current file, then put your backup back as `studio.json`. If a profile fails to load, look for `studio.json.<ticks>.bak` in the same folder before making further edits.

Luma stores your designs, cropped images, looks, custom phrases, preferences and game progress locally. It does not upload your scenes or photos. Ordinary chat messages are not saved to disk. The last 12 buddy replies are available during the current session. Custom triggers and replies are part of your profile. Keep your full profile private.

| To share | Use | Included |
| --- | --- | --- |
| A finished image | Camera button | A 320 × 240 PNG of the visible picture |
| An editable scene | **导出** / **导入** (Export / Import) | `.luma.json` includes cropped wallpaper, text and hidden layers. Import limit 700,000 bytes. A buddy layer uses the recipient's active buddy. |
| A buddy design | **我的搭配 → 导出当前搭配** / **导入搭配** | `.buddy.json` includes the look, drawing, room, effects, motion and sidekick. Chat and progress stay private. Import limit 10,000 bytes. |

Review hidden layers and images before sharing. Send both scene and look files if you want someone to reproduce your companion setup.

To remove Luma, turn off Windows sign-in startup, quit from the tray and remove the extracted folder. Your profile remains under Local AppData unless you remove it separately.

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| **等待连接** persists | Quit the vendor app from the tray. Check that only one matching panel is attached and use a USB data cable. Reconnect it, allow a few seconds for retry and read the error under **设置 → 设备连接**. |
| The panel shows an unexpected design | End a Library preview, exit the Playground or select **恢复工作台画面** from the tray. Check tray rotation and the active scene. |
| GPU values are missing | Check for an NVIDIA GPU and a driver with NVML support. Some devices omit individual sensors. To avoid loading GPU monitoring, restart in a scene without GPU metrics and avoid GPU previews. |
| Desktop shortcut does nothing | Choose a different combination under **形象 → 桌面快捷键** or use **带到桌面**. |
| Text appears as squares | Check Windows Simplified Chinese font support, including Microsoft YaHei UI. |
| Luma stopped starting after a move | Open `Luma.exe` from its new folder. Switch sign-in startup off and on to refresh the stored path. |

When [reporting a problem](https://github.com/whopxxx/LumaPocket/issues), include your Windows version, Luma version, panel model, steps and exact error text. Omit your personal profile.

## Build and tests

Run these commands at the repository root on Windows x64. The build uses the system .NET Framework 4.x C# compiler, C# 5, WinForms and GDI+. The repository includes the icon. Quit any copy running from `dist` first.

### Build the app

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

The executable is `dist\Luma.exe`. The following flags apply on a fresh launch.

| Option | Behavior |
| --- | --- |
| `--buddy` / `--library` | Open Pocket Buddy / Library. |
| `--tray` | Start in the tray with saved settings. |
| `--connect` | Enable output and save that choice. Can be combined with `--tray`. |
| `--snapshot` | Write an offline Studio example to `assets\studio.png` in the working directory. Create the `assets` folder first. |

### Optional checks without panel writes

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

Run in an interactive Windows desktop session. This builds `dist\Check.exe` and regenerates demo files in [assets](../assets/) and [scenes](../scenes/), overwriting matching names. It exercises the overlay, temporarily tries registering shortcuts and probes HID devices read-only. It can pass without any panel connected. A passing check does not establish physical display compatibility.

For an additional startup check with your local settings, run `.\dist\Check.exe --preflight`. This disables output in memory for the check.

### Optional tests that write to a real panel

> [!WARNING]
> The options below send frames to a connected display. Quit Luma and all other panel software first. Use only with the matching hardware.

| Command | Effect on the panel |
| --- | --- |
| `.\dist\Check.exe --live-test` | Sends 18 mountain sunrise frames at 25% brightness without rotation. Leaves the final frame displayed. |
| `.\dist\Check.exe --motion-test` | Sends 70 animation frames using saved brightness and orientation, then attempts to redraw the Studio scene. |
| `.\dist\Check.exe --buddy-test` | Sends 66 frames covering buddies, actions, the runner and featured layouts, then attempts to redraw the Studio scene. |

The motion and buddy tests require output enabled in the saved profile. For these tests, start output in Luma and quit from the tray without pausing output. After testing, launch Luma to resume normal use.
