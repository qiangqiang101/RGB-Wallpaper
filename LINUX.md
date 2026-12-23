# RGB Wallpaper on Linux

[中文](LINUX.CN.md) | [Back to README](README.md)

Runs the wallpaper full screen behind your desktop icons and panels on Linux with X11 (tested on GNOME / Zorin OS).

## ⬇️ Download

Download the package for your CPU from [GitHub Releases](https://github.com/qiangqiang101/RGB-Wallpaper/releases) or [GitLab Releases](https://gitlab.com/nollie/RGB-Wallpaper/-/releases):

| CPU | File |
|---|---|
| 64-bit PC (x86_64) | `RGB-Wallpaper-linux-amd64-x.y.z.tar.gz` |
| 64-bit ARM (e.g. Raspberry Pi 4/5 with a 64-bit OS) | `RGB-Wallpaper-linux-arm64-x.y.z.tar.gz` |
| 32-bit ARM | `RGB-Wallpaper-linux-armhf-x.y.z.tar.gz` |

Each package contains the app (`Wallpaper-UI`), `config.json`, and the launch scripts (`start.sh`, `set_wallpaper_window.py`). No .NET runtime is needed.

## 🚀 Setup

### Step 1: Extract the package
```bash
mkdir -p ~/Applications
tar -xzf RGB-Wallpaper-linux-amd64-x.y.z.tar.gz -C ~/Applications
mv ~/Applications/RGB-Wallpaper-linux-amd64-x.y.z ~/Applications/RGBWallpaper
```

### Step 2: Install dependencies
```bash
sudo apt update
sudo apt install -y wmctrl x11-utils python3
```

### Step 3: Run the wallpaper
```bash
cd ~/Applications/RGBWallpaper
./start.sh
```

This launches the app, removes its title bar and borders, resizes it to full screen, and places it in the desktop background layer beneath desktop icons and panels.

### Step 4: Connect your RGB software
On Linux the wallpaper runs on the main screen and listens on port **8133** (set by `"Port"` in `config.json`). Point your RGB software's wallpaper plugin at `127.0.0.1:8133`.

### Step 5: Start on login (optional)
1. Create the autostart folder:
   ```bash
   mkdir -p ~/.config/autostart
   ```

2. Create the file `~/.config/autostart/rgbwallpaper.desktop` (replace `username` with your user name):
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

3. Make it executable:
   ```bash
   chmod +x ~/.config/autostart/rgbwallpaper.desktop
   ```
