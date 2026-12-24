# SoundPanel

[English](README.md) · [Türkçe](README.tr.md) · [Русский](README.ru.md) · **简体中文**

SoundPanel 是一款 Windows 桌面音频控制应用，可调节播放和麦克风音量、将声音路由到虚拟麦克风、播放音效面板中的音频片段，并降低麦克风噪声。

## 功能

- 分别调节左右声道，并支持软件音量增强
- 调节麦克风音量并实时路由音频
- 音效面板支持为音频命名、保存和设置全局快捷键
- RNNoise 麦克风降噪，提供轻度、中度和超强三档
- 支持土耳其语、英语、俄语和简体中文界面
- Windows 安装程序可选择安装 VB-CABLE 驱动

## 下载与安装

请从 [GitHub Releases](https://github.com/xybtz/SoundPanel/releases) 下载最新的 `SoundPanelSetup-*.zip`，解压后运行其中的安装程序。安装程序已包含所需的 .NET 组件，无需另外安装 .NET Runtime。安装过程中可以选择是否安装 VB-CABLE。驱动安装程序可能会请求管理员权限，Windows 也可能提示重新启动。

VB-CABLE 由 VB-Audio 发布，采用 donationware（捐赠支持）模式。安装程序使用未经修改的厂商软件包，并在安装向导中提供来源和许可信息。你也可以从 [vb-audio.com/Cable](https://vb-audio.com/Cable/) 单独获取驱动。

Windows 对新发布的下载文件可能显示 SmartScreen 信誉提示。运行前请确认文件来自本项目的 [Releases](https://github.com/xybtz/SoundPanel/releases) 页面。

## 从源代码构建

需要：Windows、.NET 10 SDK，以及 Inno Setup 6 或 7。

```powershell
pwsh -File .\scripts\prepare-release.ps1
```

脚本会发布适用于 Windows x64 的独立应用，从 VB-Audio 官方服务器下载 VB-CABLE Driver Pack 46、验证其 SHA-256，并生成安装程序。驱动包保存在 Git 忽略的 `build` 目录中，不会提交到源代码仓库。

## 参与贡献

欢迎提交问题报告和 pull request。反馈音频问题时，请提供 Windows 和应用版本，以及复现步骤。请勿上传私人录音或个人音频文件。

## 许可证

SoundPanel 源代码采用 [MIT 许可证](LICENSE)。第三方组件可能使用各自的许可协议，详情请参阅 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)。
