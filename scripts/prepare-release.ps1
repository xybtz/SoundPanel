$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$buildRoot = Join-Path $repoRoot 'build'
$driverZip = Join-Path $buildRoot 'redist\VBCABLE_Driver_Pack46.zip'
$driverDirectory = Join-Path $buildRoot 'redist\VBCABLE'
$publishDirectory = Join-Path $buildRoot 'publish'
$installerOutput = Join-Path $buildRoot 'installer'
$driverUrl = 'https://download.vb-audio.com/Download_CABLE/VBCABLE_Driver_Pack46.zip'
$expectedHash = 'BC44E8974191A5A2427D6C979E2DAB08DBB09925F3F435DFA2F0BA3E45B6EB90'

New-Item -ItemType Directory -Force -Path (Split-Path -Parent $driverZip), $driverDirectory, $publishDirectory, $installerOutput | Out-Null

if (-not (Test-Path -LiteralPath $driverZip) -or (Get-FileHash -LiteralPath $driverZip -Algorithm SHA256).Hash -ne $expectedHash) {
    Invoke-WebRequest -Uri $driverUrl -OutFile $driverZip
}

$actualHash = (Get-FileHash -LiteralPath $driverZip -Algorithm SHA256).Hash
if ($actualHash -ne $expectedHash) {
    throw "VB-CABLE package hash mismatch. Expected $expectedHash but received $actualHash. Check the official package before updating the pinned hash."
}

Expand-Archive -LiteralPath $driverZip -DestinationPath $driverDirectory -Force
if (-not (Test-Path -LiteralPath (Join-Path $driverDirectory 'VBCABLE_Setup_x64.exe'))) {
    throw 'The official VB-CABLE package did not contain VBCABLE_Setup_x64.exe.'
}

dotnet publish (Join-Path $repoRoot 'SoundPanelUltra.csproj') `
    --configuration Release `
    --runtime win-x64 `
    --self-contained true `
    -p:PublishSingleFile=false `
    -p:UseAppHost=true `
    --output $publishDirectory
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE." }

Copy-Item -LiteralPath (Join-Path $repoRoot 'README.md') -Destination $publishDirectory -Force
Copy-Item -LiteralPath (Join-Path $repoRoot 'LICENSE') -Destination $publishDirectory -Force
Copy-Item -LiteralPath (Join-Path $repoRoot 'THIRD-PARTY-NOTICES.md') -Destination $publishDirectory -Force

$compiler = Get-Command ISCC.exe -ErrorAction SilentlyContinue
if ($compiler) {
    $compilerPath = $compiler.Source
} else {
    $compilerCandidates = @(
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 7\ISCC.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 7\ISCC.exe'),
        (Join-Path $env:ProgramFiles 'Inno Setup 7\ISCC.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
        (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
    )
    $compilerPath = $compilerCandidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}

if (-not $compilerPath) {
    throw 'Inno Setup 7 is required to build the installer. Install it from https://jrsoftware.org/isdl.php and rerun this script.'
}

$appVersion = (Get-Content (Join-Path $repoRoot 'SoundPanelUltra.csproj') -Raw | Select-String '<Version>([^<]+)</Version>').Matches.Groups[1].Value
if (-not $appVersion) { $appVersion = '0.1.0' }
$appSource = (Resolve-Path -LiteralPath $publishDirectory).Path
$driverSource = (Resolve-Path -LiteralPath $driverDirectory).Path
$scriptPath = Join-Path $repoRoot 'installer\SoundPanel.iss'

& $compilerPath "/DAppVersion=$appVersion" "/DAppSource=$appSource" "/DDriverSource=$driverSource" $scriptPath
if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed with exit code $LASTEXITCODE." }

Write-Host "Installer ready in $installerOutput" -ForegroundColor Green
