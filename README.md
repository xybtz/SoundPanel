# SoundPanel

SoundPanel is a Windows desktop audio panel for controlling playback, routing audio to a virtual microphone, playing named soundboard clips, and reducing microphone noise.

[Türkçe](README.tr.md) · [Русский](README.ru.md) · [简体中文](README.zh-CN.md)

## Features

- Independent left and right playback levels and software volume boost
- Microphone level control and live audio routing
- Soundboard clips with names, persistent storage, and global shortcuts
- RNNoise microphone noise reduction with light, medium, and ultra levels
- Turkish, English, Russian, and Simplified Chinese interface
- Windows installer with an optional VB-CABLE driver installation

## Download and install

Download the latest `SoundPanelSetup-*.zip` from [GitHub Releases](https://github.com/xybtz/SoundPanel/releases), extract it, and run the included setup. The installer is self-contained and does not require a separate .NET runtime. During setup, you can choose whether to install VB-CABLE. If selected, the installer downloads the driver from VB-Audio's official host and verifies its SHA-256 before running it. Internet access is required for this optional step; the driver installer may ask for administrator permission and Windows may ask for a restart.

VB-CABLE is published by VB-Audio and is donationware. The installer downloads the vendor package only when you select the driver option and shows the VB-Audio source and licensing links. You can also install it separately from [vb-audio.com/Cable](https://vb-audio.com/Cable/).

New Windows downloads may show a SmartScreen reputation warning while the release builds reputation. Check that the file came from this repository's Releases page before proceeding.

## Build from source

Requirements: .NET 10 SDK, Windows, and Inno Setup 7.

```powershell
pwsh -File .\scripts\prepare-release.ps1
```

The script publishes a self-contained Windows x64 app and builds the installer. VB-CABLE Driver Pack 46 is downloaded by the installer from the official VB-Audio host only when selected, then checked against its pinned SHA-256 hash. The package is not committed to the source repository or embedded in the setup executable.

## Contributing

Issues and pull requests are welcome. Please include Windows version, app version, and clear steps to reproduce audio issues. Do not upload private recordings or personal audio files.

## License

SoundPanel source code is available under the [MIT License](LICENSE). Third-party components have their own licenses; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

## Code signing

Current installers are unsigned. The SignPath Foundation declined our application because SoundPanel has not yet built enough public adoption and visibility. We plan to reapply after the project has grown. Until then, download only from [GitHub Releases](https://github.com/xybtz/SoundPanel/releases) and verify the published SHA-256. New downloads may show a SmartScreen reputation warning. See the [code signing policy](CODE_SIGNING.md).
