# RGB Wallpaper for Wallpaper Engine

[中文](WPE.CN.md) | [Back to README](README.md)

## ⚠️ Wallpaper Engine No Longer Supports Application Wallpapers

> In a recent security update, Wallpaper Engine **removed Application wallpapers (`.exe`) completely**, including locally installed ones. The current version of Wallpaper Engine cannot run this wallpaper.
>
> - **Recommended:** use [Lively Wallpaper](LIVELY.md) instead. It is free and fully supported.
> - **If you must use Wallpaper Engine:** switch to the permanently available but **unmaintained** `windows_7_support` branch, which still supports Application wallpapers. In your Steam Library, right-click Wallpaper Engine → **Properties** → **Game Versions & Betas**, and select **windows_7_support**.
>
>   ![Selecting the windows_7_support branch in Steam](docs/images/wpe-windows7-branch.png)
>
> Application wallpapers were already removed from the Steam Workshop in the [Wallpaper Engine 2.8.42 update](https://store.steampowered.com/news/app/431960/view/699894448411116924), so this wallpaper is only available as a manual download.

## ⬇️ Download

Download `RGB-Wallpaper-Setup-x.y.z.exe` from [GitHub Releases](https://github.com/qiangqiang101/RGB-Wallpaper/releases) or [GitLab Releases](https://gitlab.com/nollie/RGB-Wallpaper/-/releases).

## 🚀 How to Install

1. Switch Wallpaper Engine to the `windows_7_support` branch (see above) and let Steam finish updating it.
2. Run `RGB-Wallpaper-Setup-x.y.z.exe` and tick **Wallpaper Engine**. The installer finds Wallpaper Engine in any of your Steam libraries; if it can't, choose its `projects\myprojects` folder yourself.
3. Open Wallpaper Engine. **RGB Wallpaper** appears in your library under the **Installed** tab.
4. Apply it to each display. You can also apply it to a monitor group: the group then acts as one wide display.

Updating: run the installer of the new version; it replaces the previous one.

## 🔌 Connect Your RGB Software

Each display shows its port in the middle of the screen (primary display **8133**, then **8134**, **8135**, … left to right) until lighting arrives. A monitor group uses the port of its first display.

In your RGB software's wallpaper plugin, add one wallpaper device per display and give it that display's port (host `127.0.0.1`). For a monitor group, also pick a matching aspect ratio, for example `32:9 Landscape` for two 16:9 monitors.

More details: [Ports & Multiple Displays](README.md#%EF%B8%8F-ports--multiple-displays) | [Tips & Troubleshooting](README.md#-tips--troubleshooting)
