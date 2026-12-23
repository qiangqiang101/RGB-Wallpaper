# RGB Wallpaper for Lively Wallpaper

[中文](LIVELY.CN.md) | [Back to README](README.md)

[Lively Wallpaper](https://github.com/rocksdanister/lively/releases/latest) is free and is the recommended way to run RGB Wallpaper on Windows.

## ⬇️ Download

Download `RGB-Wallpaper-Setup-x.y.z.exe` from [GitHub Releases](https://github.com/qiangqiang101/RGB-Wallpaper/releases) or [GitLab Releases](https://gitlab.com/nollie/RGB-Wallpaper/-/releases).

## 🚀 How to Install

1. Install [Lively Wallpaper](https://github.com/rocksdanister/lively/releases/latest) and open it once, so it creates its wallpaper library.
2. Run `RGB-Wallpaper-Setup-x.y.z.exe` and tick **Lively Wallpaper**. The installer finds your Lively library automatically; if it can't, choose the library folder yourself.
3. If Lively was open during the install, close it from the tray icon and open it again so it picks up the new wallpaper.
4. In Lively, select a display and apply **RGB Wallpaper**. Repeat for every display you want it on.

Updating: run the installer of the new version; it replaces the previous one.

## 🔌 Connect Your RGB Software

Each display shows its port in the middle of the screen (primary display **8133**, then **8134**, **8135**, … left to right) until lighting arrives.

In your RGB software's wallpaper plugin, add one wallpaper device per display and give it that display's port (host `127.0.0.1`). The port label disappears as soon as the display receives lighting.

More details: [Ports & Multiple Displays](README.md#%EF%B8%8F-ports--multiple-displays) | [Tips & Troubleshooting](README.md#-tips--troubleshooting)
