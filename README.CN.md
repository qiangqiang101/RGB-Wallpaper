# RGB Wallpaper

[English README](README.md)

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

让桌面也成为您 RGB 灯效的一部分。RGB Wallpaper 将 **SignalRGB** 或 **OpenRGB** 的灯光效果显示为实时、硬件加速的动态桌面壁纸，在 Windows 上通过 **Lively Wallpaper** 或 **Wallpaper Engine（小红车）** 运行，也可直接在 Linux 上运行。

![预览](packaging/assets/preview.gif)

---

## ✨ 特性

- **实时 RGB 壁纸**：桌面会跟随 SignalRGB 或 OpenRGB 中正在播放的灯效变化。
- **一个壁纸适用于所有显示器**：每个显示器自动获得各自的端口，每台显示器都可以显示不同的灯效。
- **内置灯效**：火焰、极光、日落/霓虹渐变、呼吸、彩虹，以及随电脑播放的声音律动的音乐可视化效果，在 RGB 软件未发送数据时使用。
- **遮罩图片**：可在 LED 上方叠加一张图片（例如 Logo 或扩散板图案）。
- **轻量**：硬件加速渲染，Windows 版本为原生程序，无需安装 .NET 运行时。

---

## 🚀 快速上手（Windows）

1. **安装 RGB 软件及其壁纸插件：**

   | RGB 软件 | 壁纸插件 |
   |---|---|
   | [SignalRGB](https://signalrgb.com/) | [SignalRGB 壁纸插件](https://github.com/qiangqiang101/SignalRGB-Wallpaper-Engine) |
   | [OpenRGB](https://openrgb.org/) | [OpenRGB 壁纸插件](https://github.com/qiangqiang101/OpenRGB-Wallpaper-Engine) |

2. **安装壁纸软件：** [Lively Wallpaper](https://github.com/rocksdanister/lively/releases/latest)（推荐，免费）或 [Wallpaper Engine](https://store.steampowered.com/app/431960/Wallpaper_Engine/)（仅 `windows_7_support` 分支仍可运行本壁纸，详见 [Wallpaper Engine 指南](WPE.CN.md)）。
3. **运行安装程序** `RGB-Wallpaper-Setup-x.y.z.exe`（见[下载](#-下载)）。安装程序会自动找到 Lively 和 Wallpaper Engine，勾选您使用的即可。
4. 在 Lively 或 Wallpaper Engine 中**将 "RGB Wallpaper" 应用到每个显示器**。
5. **连接插件：** 每个显示器的屏幕中央会显示 **"Port 8133"**、**"Port 8134"**……。在 RGB 软件的壁纸插件中，为每个显示器添加一个壁纸设备并填写对应端口。收到灯光数据后端口提示会自动消失。

详细指南：[Lively Wallpaper](LIVELY.CN.md) | [Wallpaper Engine](WPE.CN.md) | [Linux](LINUX.CN.md)

---

## 💾 下载

从 [GitHub Releases](https://github.com/qiangqiang101/RGB-Wallpaper/releases) 或 [GitLab Releases](https://gitlab.com/nollie/RGB-Wallpaper/-/releases) 下载。

| 平台 | 文件 | 指南 |
|---|---|---|
| Windows（Lively Wallpaper / Wallpaper Engine） | `RGB-Wallpaper-Setup-x.y.z.exe` | [Lively Wallpaper](LIVELY.CN.md) / [Wallpaper Engine](WPE.CN.md) |
| Linux（X11） | `RGB-Wallpaper-linux-amd64-x.y.z.tar.gz`、`…-arm64-…`、`…-armhf-…` | [Linux](LINUX.CN.md) |

无需安装其他组件：Windows 版本为原生程序（无需 .NET 运行时），Linux 安装包为自包含版本。

---

## 🖥️ 端口与多显示器

只需安装一次壁纸，然后应用到每个显示器。每个显示器监听各自的 UDP 端口，从主显示器开始，然后从左到右编号：

| 显示器 | 端口 |
|---|---|
| 主显示器 | 8133 |
| 第 2 个显示器 | 8134 |
| 第 3 个显示器 | 8135 |
| ... | 每多一个显示器加一 |

- 在收到 RGB 数据之前，每个显示器会在屏幕中央显示其端口号。请在插件中为对应的壁纸设备填写该端口（插件的主机/IP 保持 `127.0.0.1`）。
- Wallpaper Engine 的显示器分组（或 Lively 的"跨屏"模式）视为一个显示器，使用其中第一个显示器的端口。请在插件中选择相应的宽高比，例如两台 16:9 显示器选择 `32:9 Landscape`。
- 端口取决于显示器布局：新增显示器、调整显示器排列或更改主显示器都可能改变各显示器使用的端口。
- 在 Linux 上，壁纸运行在主屏幕上，使用固定端口 `8133`。

---

## 💡 提示与故障排除

- **不使用遮罩图片：** 当 Cover Image 留空时，插件会自动使用默认的 Razer 图片。请在 Cover Image 中填写 `none`。
- **显示器一直显示 "Port XXXX · waiting for RGB data"：** 请确认 RGB 软件正在运行，并且插件中有一个壁纸设备使用的正是该端口。
- **"Port XXXX is in use by another program"：** 已有其他程序占用了该端口。请关闭该程序或为其更换端口。壁纸会持续重试，端口一旦空闲就会自动连接。
- **安装后 Lively 中看不到壁纸：** 从托盘图标退出 Lively，然后重新打开。
- **Wallpaper Engine 中看不到壁纸：** 新版 Wallpaper Engine 已不再支持应用程序壁纸，请切换到 `windows_7_support` 分支（详见 [Wallpaper Engine 指南](WPE.CN.md)）。

---

## ⚙️ 配置 (`config.json`)

`config.json` 位于 `Wallpaper-UI.exe` 同一目录，通常无需修改。

```json
{
  "BasePort": 8133
}
```

- `BasePort`：主显示器的端口，其他显示器依次递增。
- `Port`（可选）：如果设置，所有显示器都使用这一个固定端口（Linux 安装包使用 `"Port": 8133`）。

---

## 🛠️ 从源码构建

### 前提条件
- **.NET 10.0 SDK**（或更高版本）。
- **仅 Windows 发布构建需要：** Visual Studio 2022（或 Build Tools）及 **使用 C++ 的桌面开发** 工作负载，NativeAOT 需要用它来链接原生 exe。
- **仅构建 Windows 安装程序需要：** [Inno Setup 6](https://jrsoftware.org/isinfo.php)。

### 🪟 Windows

在 Windows 上，当由 Lively Wallpaper 或 Wallpaper Engine 托管时，程序会使用 Win32 API 嵌入桌面（`WorkerW`/`Progman`）。请在 `Wallpaper-UI` 文件夹中，使用 PowerShell 或开发者命令提示符运行：

- **调试**（窗口带边框，用于本地测试）：
  ```bash
  dotnet run
  ```

- **发布**（NativeAOT，即安装程序所使用的版本：原生 `Wallpaper-UI.exe` 及 Avalonia 的原生库）：
  ```bash
  dotnet publish -c Release -r win-x64
  ```

- **安装程序**（在仓库根目录，先发布到 `publish` 文件夹）：
  ```powershell
  ./packaging/windows/stage.ps1 -PublishDir publish -OutDir staging -Version 2.3.0
  iscc /DAppVersion=2.3.0 /DStageDir=staging packaging/windows/installer.iss
  ```
  安装程序会输出到 `dist/`。

> 在 Git Bash 中进行 NativeAOT 发布会失败（"'vswhere.exe' is not recognized"），请使用 PowerShell 或开发者命令提示符。

### 🐧 Linux

Avalonia 可在 Linux（X11 和 Wayland）上原生运行，Windows 专用的桌面嵌入逻辑会自动跳过。在 `Wallpaper-UI` 文件夹中运行：

- **调试：**
  ```bash
  dotnet run
  ```

- **发布**（自包含单文件可执行程序）：
  ```bash
  dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
  ./bin/Release/net10.0/linux-x64/publish/Wallpaper-UI
  ```

如需将其作为桌面背景运行，请参阅 [Linux 指南](LINUX.CN.md)。
