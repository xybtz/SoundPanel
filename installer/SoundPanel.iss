#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif
#ifndef AppSource
  #define AppSource "..\build\publish"
#endif
#ifndef DriverSource
  #define DriverSource "..\build\redist\VBCABLE"
#endif

#define ProductName "SoundPanel"
#define MainExecutable "SoundPanelUltra.exe"

[Setup]
AppId={{9027C728-6964-4C5F-A157-1468C6A56A92}
AppName={#ProductName}
AppVersion={#AppVersion}
AppVerName={#ProductName} {#AppVersion}
AppPublisher=SoundPanel contributors
AppPublisherURL=https://github.com/xybtzali/SoundPanel
AppSupportURL=https://github.com/xybtzali/SoundPanel/issues
AppUpdatesURL=https://github.com/xybtzali/SoundPanel/releases
DefaultDirName={autopf}\SoundPanel
DefaultGroupName=SoundPanel
DisableProgramGroupPage=yes
LicenseFile=..\LICENSE
InfoAfterFile=..\THIRD-PARTY-NOTICES.md
OutputDir=..\build\installer
OutputBaseFilename=SoundPanelSetup-{#AppVersion}
SetupIconFile=..\Assets\SoundPanelMark.ico
UninstallDisplayIcon={app}\{#MainExecutable}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
VersionInfoVersion={#AppVersion}
VersionInfoProductName={#ProductName}
VersionInfoDescription=SoundPanel Windows audio control panel
CloseApplications=force
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "chinesesimp"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Tasks]
Name: "vbcable"; Description: "Install VB-CABLE virtual audio driver (VB-Audio donationware; restart may be required)"; GroupDescription: "Optional audio driver:"; Flags: checkedonce
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "{#AppSource}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#DriverSource}\*"; DestDir: "{tmp}\SoundPanel-VBCABLE"; Flags: ignoreversion recursesubdirs deleteafterinstall; Tasks: vbcable

[Icons]
Name: "{autoprograms}\SoundPanel"; Filename: "{app}\{#MainExecutable}"
Name: "{autodesktop}\SoundPanel"; Filename: "{app}\{#MainExecutable}"; Tasks: desktopicon

[Run]
Filename: "{tmp}\SoundPanel-VBCABLE\VBCABLE_Setup_x64.exe"; Description: "Install VB-CABLE virtual audio driver (published by VB-Audio; donationware)"; Flags: postinstall waituntilterminated skipifsilent; Tasks: vbcable
Filename: "{app}\{#MainExecutable}"; Description: "Launch SoundPanel"; Flags: postinstall nowait skipifsilent
