# RGB Wallpaper

[中文 README](README.CN.md)

![Github All Releases](https://img.shields.io/github/downloads/qiangqiang101/RGB-Wallpaper/total.svg)
![GitHub release (latest by date)](https://img.shields.io/github/v/release/qiangqiang101/RGB-Wallpaper)
![GitHub](https://img.shields.io/github/license/qiangqiang101/RGB-Wallpaper)
![GitHub branch checks state](https://img.shields.io/github/checks-status/qiangqiang101/RGB-Wallpaper/main)
![GitHub issues](https://img.shields.io/github/issues/qiangqiang101/RGB-Wallpaper)
![GitHub forks](https://img.shields.io/github/forks/qiangqiang101/RGB-Wallpaper?style=social)
![GitHub Repo stars](https://img.shields.io/github/stars/qiangqiang101/RGB-Wallpaper?style=social)
![YouTube Channel Subscribers](https://img.shields.io/youtube/channel/subscribers/UCAZlasvEy1euunP1M7nwj5Q?style=social)
[![Donate via PayPal](https://img.shields.io/badge/Donate-Paypal-brightgreen)](https://paypal.me/imnotmental)
[![Follow on Patreon](https://img.shields.io/badge/Donate-Patreon-orange)](https://www.patreon.com/imnotmental)

Turn your desktop into part of your RGB setup. RGB Wallpaper shows the lighting from **SignalRGB** or **OpenRGB** as a live, hardware-accelerated desktop wallpaper, running inside **Lively Wallpaper** or **Wallpaper Engine** on Windows, or directly on Linux.

![Preview](packaging/assets/preview.gif)

---

## ✨ Features

- **Live RGB wallpaper**: your desktop follows the effects playing in SignalRGB or OpenRGB.
- **One wallpaper for every display**: each display automatically gets its own port, so every monitor can show different lighting.
- **Built-in effects**: Fire, Aurora, sunset/neon gradients, breathing, rainbow, and a music visualizer that reacts to what your PC is playing, used when your RGB software isn't sending anything.
- **Cover images**: put an image (for example a logo or a diffuser pattern) on top of the LEDs.
- **Lightweight**: hardware-accelerated rendering, and the Windows build is native, so there's no .NET runtime to install.

---

## 🚀 Quick Start (Windows)

1. **Install your RGB software and its wallpaper plugin:**

   | RGB software | Wallpaper plugin |
   |---|---|
   | [SignalRGB](https://signalrgb.com/) | [SignalRGB Wallpaper Plugin](https://github.com/qiangqiang101/SignalRGB-Wallpaper-Engine) |
   | [OpenRGB](https://openrgb.org/) | [OpenRGB Wallpaper Plugin](https://github.com/qiangqiang101/OpenRGB-Wallpaper-Engine) |

2. **Install a wallpaper app:** [Lively Wallpaper](https://github.com/rocksdanister/lively/releases/latest) (recommended, free) or [Wallpaper Engine](https://store.steampowered.com/app/431960/Wallpaper_Engine/) (only its `windows_7_support` branch still runs this wallpaper, see the [Wallpaper Engine guide](WPE.md)).
3. **Run the installer** `RGB-Wallpaper-Setup-x.y.z.exe` from the [releases](#-download). It finds Lively and Wallpaper Engine automatically; tick the one(s) you use.
4. **Apply "RGB Wallpaper"** to each display in Lively or Wallpaper Engine.
5. **Connect the plugin:** each display shows **"Port 8133"**, **"Port 8134"**, … in the middle of the screen. In your RGB software's wallpaper plugin, add one wallpaper device per display with that port. The label disappears as soon as the lighting arrives.

Step-by-step guides: [Lively Wallpaper](LIVELY.md) | [Wallpaper Engine](WPE.md) | [Linux](LINUX.md)

---

## 💾 Download

Download from [GitHub Releases](https://github.com/qiangqiang101/RGB-Wallpaper/releases) or [GitLab Releases](https://gitlab.com/nollie/RGB-Wallpaper/-/releases).

| Platform | File | Guide |
|---|---|---|
| Windows (Lively Wallpaper / Wallpaper Engine) | `RGB-Wallpaper-Setup-x.y.z.exe` | [Lively Wallpaper](LIVELY.md) / [Wallpaper Engine](WPE.md) |
| Linux (X11) | `RGB-Wallpaper-linux-amd64-x.y.z.tar.gz`, `…-arm64-…`, `…-armhf-…` | [Linux](LINUX.md) |

Nothing else is required: the Windows build is native (no .NET runtime needed) and the Linux packages are self-contained.

---

## 🖥️ Ports & Multiple Displays

Install the wallpaper once and apply it to every display. Each display listens on its own UDP port, numbered from the primary display, then left to right:

| Display | Port |
|---|---|
| Primary display | 8133 |
| 2nd display | 8134 |
| 3rd display | 8135 |
| ... | one more per display |

- Until RGB data arrives, each display shows its port in the middle of the screen. Use that port for the matching wallpaper device in your plugin (the plugin's host/IP stays `127.0.0.1`).
- A Wallpaper Engine monitor group (or Lively's "span" mode) counts as one display and uses the port of its first display. Choose a matching aspect ratio in the plugin, for example `32:9 Landscape` for two 16:9 monitors.
- Ports follow the display layout: adding a monitor, rearranging monitors, or changing the primary display can change which port each display uses.
- On Linux the wallpaper runs on the main screen with the fixed port `8133`.

---

## 💡 Tips & Troubleshooting

- **No cover image:** the plugins fall back to the default Razer image when the Cover Image field is empty. Enter `none` in the Cover Image field instead.
- **A display keeps showing "Port XXXX · waiting for RGB data":** make sure your RGB software is running and that a wallpaper device in the plugin uses exactly that port.
- **"Port XXXX is in use by another program":** another app is already listening on that port. Close it, or give it a different port. The wallpaper keeps retrying and connects as soon as the port is free.
- **The wallpaper doesn't appear in Lively after installing:** close Lively from the tray icon and open it again.
- **Wallpaper Engine doesn't list the wallpaper:** current Wallpaper Engine versions no longer run Application wallpapers; switch to the `windows_7_support` branch (see the [Wallpaper Engine guide](WPE.md)).

---

## ⚙️ Configuration (`config.json`)

`config.json` sits next to `Wallpaper-UI.exe`. You normally don't need to change it.

```json
{
  "BasePort": 8133
}
```

- `BasePort`: port of the primary display; the other displays count up from it.
- `Port` (optional): if set, every display uses this one fixed port instead (the Linux packages use `"Port": 8133`).

---

## 🛠️ Building from Source

### Prerequisites
- **.NET 10.0 SDK** (or later).
- **Windows release builds only:** Visual Studio 2022 (or Build Tools) with the **Desktop development with C++** workload, which NativeAOT uses to link the native exe.
- **Windows installer only:** [Inno Setup 6](https://jrsoftware.org/isinfo.php).

### 🪟 Windows

On Windows the app uses Win32 APIs to embed itself into the desktop (`WorkerW`/`Progman`) when hosted by Lively Wallpaper or Wallpaper Engine. Run these from the `Wallpaper-UI` folder in PowerShell or the Developer Command Prompt:

- **Debug** (window has a border, for local testing):
  ```bash
  dotnet run
  ```

- **Release** (NativeAOT, what the installer ships: a native `Wallpaper-UI.exe` plus Avalonia's native libraries):
  ```bash
  dotnet publish -c Release -r win-x64
  ```

- **Installer** (from the repository root, after publishing to `publish`):
  ```powershell
  ./packaging/windows/stage.ps1 -PublishDir publish -OutDir staging -Version 2.3.0
  iscc /DAppVersion=2.3.0 /DStageDir=staging packaging/windows/installer.iss
  ```
  The installer is written to `dist/`.

> The NativeAOT publish fails from Git Bash ("'vswhere.exe' is not recognized"). Use PowerShell or the Developer Command Prompt.

### 🐧 Linux

Avalonia runs natively on Linux (X11 and Wayland); the Windows-only desktop integration is skipped. From the `Wallpaper-UI` folder:

- **Debug:**
  ```bash
  dotnet run
  ```

- **Release** (self-contained single executable):
  ```bash
  dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
  ./bin/Release/net10.0/linux-x64/publish/Wallpaper-UI
  ```

To run it as the desktop background, see the [Linux guide](LINUX.md).
