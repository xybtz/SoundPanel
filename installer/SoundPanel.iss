#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif
#ifndef AppSource
  #define AppSource "..\build\publish"
#endif
#define ProductName "SoundPanel"
#define MainExecutable "SoundPanelUltra.exe"

[Setup]
AppId={{9027C728-6964-4C5F-A157-1468C6A56A92}
AppName={#ProductName}
AppVersion={#AppVersion}
AppVerName={#ProductName} {#AppVersion}
AppPublisher=SoundPanel contributors
AppPublisherURL=https://github.com/xybtz/SoundPanel
AppSupportURL=https://github.com/xybtz/SoundPanel/issues
AppUpdatesURL=https://github.com/xybtz/SoundPanel/releases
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
ArchiveExtraction=full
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

[Tasks]
Name: "vbcable"; Description: "Install VB-CABLE virtual audio driver (VB-Audio donationware; restart may be required)"; GroupDescription: "Optional audio driver:"; Flags: checkedonce
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "{#AppSource}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\SoundPanel"; Filename: "{app}\{#MainExecutable}"
Name: "{autodesktop}\SoundPanel"; Filename: "{app}\{#MainExecutable}"; Tasks: desktopicon

[Run]
Filename: "{tmp}\SoundPanel-VBCABLE\VBCABLE_Setup_x64.exe"; Description: "Install VB-CABLE virtual audio driver (published by VB-Audio; donationware)"; Flags: postinstall waituntilterminated skipifsilent runascurrentuser; Tasks: vbcable
Filename: "{app}\{#MainExecutable}"; Description: "Launch SoundPanel"; Flags: postinstall nowait skipifsilent

[Code]
const
  VBCableDownloadUrl = 'https://download.vb-audio.com/Download_CABLE/VBCABLE_Driver_Pack46.zip';
  VBCableExpectedSha256 = 'BC44E8974191A5A2427D6C979E2DAB08DBB09925F3F435DFA2F0BA3E45B6EB90';

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  DriverZip: String;
  DriverDirectory: String;
begin
  Result := '';
  if not WizardIsTaskSelected('vbcable') then
    Exit;

  try
    DriverZip := ExpandConstant('{tmp}\VBCABLE_Driver_Pack46.zip');
    DriverDirectory := ExpandConstant('{tmp}\SoundPanel-VBCABLE');
    DownloadTemporaryFile(VBCableDownloadUrl, 'VBCABLE_Driver_Pack46.zip', VBCableExpectedSha256, nil);
    if not ForceDirectories(DriverDirectory) then
      RaiseException('Could not create a temporary folder for VB-CABLE.');
    ExtractArchive(DriverZip, DriverDirectory, '', True, nil);
    if not FileExists(DriverDirectory + '\VBCABLE_Setup_x64.exe') then
      RaiseException('The downloaded VB-CABLE package does not contain its x64 installer.');
  except
    Result := 'VB-CABLE could not be downloaded or verified: ' + GetExceptionMessage;
  end;
end;
