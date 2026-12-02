# 猫猫Windows指针 🐾

一套适用于 Windows 10 / 11 的微像素鼠标指针。灰白猫会趴着守住箭头、蹭一蹭文本光标，也会在拉扯缩放箭头时露出小尖牙。15 种系统指针状态各有一幅独立的静态图案。

**[下载最新版猫猫Windows指针（Windows EXE）](https://github.com/riverstarli/gray-white-cat-cursor/releases/latest/download/CatWindowsCursor.exe)**

## 15 种指针设计

![猫猫Windows指针全套设计图](https://raw.githubusercontent.com/riverstarli/gray-white-cat-cursor/main/docs/cursor-designs.png)

[查看大图](https://raw.githubusercontent.com/riverstarli/gray-white-cat-cursor/main/docs/cursor-designs.png) · [逐张查看 15 张设计稿](./猫猫指针设计稿/)

## 使用方法

1. 下载并双击 `CatWindowsCursor.exe`。
2. 点击「应用猫猫Windows指针」。程序将指针保存到当前账户的本地应用数据目录，无需管理员权限。
3. 关闭窗口后，指针仍然有效。需要换回去时，重新打开程序即可。

「使用 Windows 默认指针」切换到系统自带的方案。「恢复首次切换前的方案」会读回程序首次切换时保存的配置。如果以前用的是自定义指针，请保留原方案的资源文件。

最小化后，双击托盘里的猫猫头可重新打开窗口。更新时运行新版 EXE，再点一次「应用猫猫Windows指针」。发行文件未经代码签名，Windows 可能提示未知发布者。

## 项目由来

这是对 **奶蛙 Windows 指针** 的猫猫主题复刻。原项目把系统指针变成角色可以扶、推、拉的道具。这一版沿用了这套互动思路，以一只灰白猫为原型重新设计了动作，并制作了带方案备份、恢复和托盘入口的 Windows 小程序。感谢原作者 qinggusenyi。[查看奶蛙原项目](https://github.com/qinggusenyi/naiwa-cursor-windows)

## 从源码构建

在装有 .NET Framework 4.x 编译器的 64 位 Windows 上，从仓库根目录用 PowerShell 运行：

```powershell
& ".\猫猫指针程序\build.ps1"
```

生成的 `猫猫Windows指针.exe` 位于仓库根目录。构建会使用已有的指针和图标资源。如需从设计稿重新生成指针，可在装有 Pillow 和 NumPy 的 Python 环境中先运行 `猫猫指针程序/build_assets.py`。
