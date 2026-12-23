# 在 Linux 上使用 RGB Wallpaper

[English](LINUX.md) | [返回 README](README.CN.md)

在 Linux（X11，已在 GNOME / Zorin OS 上测试）上全屏运行壁纸，并将其置于桌面图标和面板下方。

## ⬇️ 下载

从 [GitHub Releases](https://github.com/qiangqiang101/RGB-Wallpaper/releases) 或 [GitLab Releases](https://gitlab.com/nollie/RGB-Wallpaper/-/releases) 下载适合您 CPU 的安装包：

| CPU | 文件 |
|---|---|
| 64 位 PC（x86_64） | `RGB-Wallpaper-linux-amd64-x.y.z.tar.gz` |
| 64 位 ARM（例如使用 64 位系统的树莓派 4/5） | `RGB-Wallpaper-linux-arm64-x.y.z.tar.gz` |
| 32 位 ARM | `RGB-Wallpaper-linux-armhf-x.y.z.tar.gz` |

每个安装包都包含程序（`Wallpaper-UI`）、`config.json` 和启动脚本（`start.sh`、`set_wallpaper_window.py`），无需安装 .NET 运行时。

## 🚀 设置

### 第一步：解压安装包
```bash
mkdir -p ~/Applications
tar -xzf RGB-Wallpaper-linux-amd64-x.y.z.tar.gz -C ~/Applications
mv ~/Applications/RGB-Wallpaper-linux-amd64-x.y.z ~/Applications/RGBWallpaper
```

### 第二步：安装依赖项
```bash
sudo apt update
sudo apt install -y wmctrl x11-utils python3
```

### 第三步：运行壁纸
```bash
cd ~/Applications/RGBWallpaper
./start.sh
```

该脚本会启动程序，去除标题栏和边框，将窗口调整为全屏，并将其置于桌面图标和面板下方的桌面背景层。

### 第四步：连接 RGB 软件
在 Linux 上，壁纸运行在主屏幕上并监听端口 **8133**（由 `config.json` 中的 `"Port"` 设置）。请将 RGB 软件的壁纸插件指向 `127.0.0.1:8133`。

### 第五步：开机自动启动（可选）
1. 创建自动启动文件夹：
   ```bash
   mkdir -p ~/.config/autostart
   ```

2. 创建文件 `~/.config/autostart/rgbwallpaper.desktop`（将 `username` 替换为您的用户名）：
   ```bash
   cat << 'EOF' > ~/.config/autostart/rgbwallpaper.desktop
   [Desktop Entry]
   Type=Application
   Name=RGB Wallpaper
   Comment=Launch RGB Live Wallpaper on login
   Exec=/home/username/Applications/RGBWallpaper/start.sh
   Icon=video-display
   Terminal=false
   Categories=Utility;
   X-GNOME-Autostart-enabled=true
   EOF
   ```

3. 赋予执行权限：
   ```bash
   chmod +x ~/.config/autostart/rgbwallpaper.desktop
   ```
