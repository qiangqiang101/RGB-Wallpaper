# 在 Wallpaper Engine 中使用 RGB Wallpaper

[English](WPE.md) | [返回 README](README.CN.md)

## ⚠️ Wallpaper Engine 已不再支持应用程序壁纸

> 在近期的安全更新中，Wallpaper Engine **已完全移除应用程序壁纸（`.exe`）功能**，包括本地安装的壁纸。最新版本的 Wallpaper Engine 已无法运行本壁纸。
>
> - **推荐：** 请改用 [Lively Wallpaper](LIVELY.CN.md)，免费且完整支持。
> - **如必须使用 Wallpaper Engine：** 请切换到官方永久保留但**不再维护**的 `windows_7_support` 分支，该分支仍支持应用程序壁纸。在 Steam 库中右键点击 Wallpaper Engine → **属性** → **游戏版本和测试版**，选择 **windows_7_support**。
>
>   ![在 Steam 中选择 windows_7_support 分支](docs/images/wpe-windows7-branch.png)
>
> 自 [小红车 2.8.42 版本更新](https://store.steampowered.com/news/app/431960/view/699894448411116924) 起，应用程序壁纸已从 Steam 创意工坊移除，因此本壁纸仅提供手动下载。

## ⬇️ 下载

从 [GitHub Releases](https://github.com/qiangqiang101/RGB-Wallpaper/releases) 或 [GitLab Releases](https://gitlab.com/nollie/RGB-Wallpaper/-/releases) 下载 `RGB-Wallpaper-Setup-x.y.z.exe`。

## 🚀 安装步骤

1. 将 Wallpaper Engine 切换到 `windows_7_support` 分支（见上文），并等待 Steam 完成更新。
2. 运行 `RGB-Wallpaper-Setup-x.y.z.exe` 并勾选 **Wallpaper Engine**。安装程序会在您所有的 Steam 库中查找 Wallpaper Engine；如果找不到，请手动选择其 `projects\myprojects` 文件夹。
3. 打开 Wallpaper Engine，**RGB Wallpaper** 会出现在 **已安装** 选项卡中。
4. 将其应用到每个显示器。也可以应用到显示器分组，分组会作为一个宽屏显示器使用。

更新：运行新版本的安装程序即可，它会替换旧版本。

## 🔌 连接 RGB 软件

在收到灯光数据之前，每个显示器的屏幕中央会显示其端口（主显示器 **8133**，然后从左到右依次为 **8134**、**8135**……）。显示器分组使用其中第一个显示器的端口。

在 RGB 软件的壁纸插件中，为每个显示器添加一个壁纸设备，并填写该显示器的端口（主机 `127.0.0.1`）。如果使用显示器分组，还需选择相应的宽高比，例如两台 16:9 显示器选择 `32:9 Landscape`。

更多说明：[端口与多显示器](README.CN.md#%EF%B8%8F-端口与多显示器) | [提示与故障排除](README.CN.md#-提示与故障排除)
