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

请从 [GitHub Releases](https://github.com/xybtz/SoundPanel/releases) 下载最新的 `SoundPanelSetup-*.zip`，解压后运行其中的安装程序。安装程序已包含所需的 .NET 组件，无需另外安装 .NET Runtime。安装过程中可以选择是否安装 VB-CABLE。选择安装后，安装程序会从 VB-Audio 官方服务器下载驱动，并在运行前验证其 SHA-256。此步骤需要联网。驱动安装程序可能会请求管理员权限，Windows 也可能提示重新启动。

VB-CABLE 由 VB-Audio 发布，采用 donationware（捐赠支持）模式。只有选择安装驱动时，安装程序才会下载厂商软件包；安装向导会提供来源和许可信息。你也可以从 [vb-audio.com/Cable](https://vb-audio.com/Cable/) 单独获取驱动。

Windows 对新发布的下载文件可能显示 SmartScreen 信誉提示。运行前请确认文件来自本项目的 [Releases](https://github.com/xybtz/SoundPanel/releases) 页面。

## 从源代码构建

需要：Windows、.NET 10 SDK，以及 Inno Setup 6 或 7。

```powershell
pwsh -File .\scripts\prepare-release.ps1
```

脚本会发布适用于 Windows x64 的独立应用并生成安装程序。只有用户选择安装驱动时，安装程序才会从 VB-Audio 官方服务器下载 VB-CABLE Driver Pack 46，并验证固定的 SHA-256。驱动包不会提交到源代码仓库或嵌入安装程序。

## 参与贡献

欢迎提交问题报告和 pull request。反馈音频问题时，请提供 Windows 和应用版本，以及复现步骤。请勿上传私人录音或个人音频文件。

## 许可证

SoundPanel 源代码采用 [MIT 许可证](LICENSE)。第三方组件可能使用各自的许可协议，详情请参阅 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)。

## 代码签名

目前发布的安装程序尚未签名。SignPath Foundation 因 SoundPanel 尚未建立足够的社区采用度和公众知名度而拒绝了我们的申请。项目发展壮大后，我们计划重新申请。在此之前，请只从 [GitHub Releases](https://github.com/xybtz/SoundPanel/releases) 下载，并核对发布的 SHA-256。Windows 对新下载文件可能显示 SmartScreen 信誉警告。详情请参阅[代码签名政策](CODE_SIGNING.md)。
