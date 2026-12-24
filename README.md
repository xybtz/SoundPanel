# SoundPanel

SoundPanel is a Windows desktop audio panel for controlling playback, routing audio to a virtual microphone, playing named soundboard clips, and reducing microphone noise.

**Türkçe:** SoundPanel; çıkış sesini, mikrofon yönlendirmesini, ses panosunu ve gürültü azaltmayı tek ekrandan yönetir.

## Features

- Independent left and right playback levels and software volume boost
- Microphone level control and live audio routing
- Soundboard clips with names, persistent storage, and global shortcuts
- RNNoise microphone noise reduction with light, medium, and ultra levels
- Turkish, English, Russian, and Simplified Chinese interface
- Windows installer with an optional VB-CABLE driver installation

## Download and install

Download the latest `SoundPanelSetup-*.exe` from [GitHub Releases](https://github.com/xybtzali/SoundPanel/releases). The installer is self-contained and does not require a separate .NET runtime. During setup, you can choose whether to install VB-CABLE. The driver installer may ask for administrator permission and Windows may ask for a restart.

VB-CABLE is published by VB-Audio and is donationware. The installer keeps the vendor package intact and shows the VB-Audio source and licensing links. You can also install it separately from [vb-audio.com/Cable](https://vb-audio.com/Cable/).

New Windows downloads may show a SmartScreen reputation warning while the release builds reputation. Check that the file came from this repository's Releases page before proceeding.

## Build from source

Requirements: .NET 10 SDK, Windows, and Inno Setup 7.

```powershell
pwsh -File .\scripts\prepare-release.ps1
```

The script publishes a self-contained Windows x64 app, downloads VB-CABLE Driver Pack 46 from the official VB-Audio host, verifies its SHA-256 hash, and builds the installer. The driver package is kept in ignored build output and is not committed to the source repository.

## Contributing

Issues and pull requests are welcome. Please include Windows version, app version, and clear steps to reproduce audio issues. Do not upload private recordings or personal audio files.

## License

SoundPanel source code is available under the [MIT License](LICENSE). Third-party components have their own licenses; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
