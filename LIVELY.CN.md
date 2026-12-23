# 在 Lively Wallpaper 中使用 RGB Wallpaper

[English](LIVELY.md) | [返回 README](README.CN.md)

[Lively Wallpaper](https://github.com/rocksdanister/lively/releases/latest) 免费，是在 Windows 上运行 RGB Wallpaper 的推荐方式。

## ⬇️ 下载

从 [GitHub Releases](https://github.com/qiangqiang101/RGB-Wallpaper/releases) 或 [GitLab Releases](https://gitlab.com/nollie/RGB-Wallpaper/-/releases) 下载 `RGB-Wallpaper-Setup-x.y.z.exe`。

## 🚀 安装步骤

1. 安装 [Lively Wallpaper](https://github.com/rocksdanister/lively/releases/latest) 并打开一次，让它创建壁纸库。
2. 运行 `RGB-Wallpaper-Setup-x.y.z.exe` 并勾选 **Lively Wallpaper**。安装程序会自动找到 Lively 壁纸库；如果找不到，请手动选择壁纸库文件夹。
3. 如果安装时 Lively 正在运行，请从托盘图标退出 Lively 并重新打开，以加载新壁纸。
4. 在 Lively 中选择显示器并应用 **RGB Wallpaper**。对每个需要的显示器重复此操作。

更新：运行新版本的安装程序即可，它会替换旧版本。

## 🔌 连接 RGB 软件

在收到灯光数据之前，每个显示器的屏幕中央会显示其端口（主显示器 **8133**，然后从左到右依次为 **8134**、**8135**……）。

在 RGB 软件的壁纸插件中，为每个显示器添加一个壁纸设备，并填写该显示器的端口（主机 `127.0.0.1`）。显示器收到灯光数据后，端口提示会自动消失。

更多说明：[端口与多显示器](README.CN.md#%EF%B8%8F-端口与多显示器) | [提示与故障排除](README.CN.md#-提示与故障排除)
