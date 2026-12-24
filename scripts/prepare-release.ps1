$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$buildRoot = Join-Path $repoRoot 'build'
$publishDirectory = Join-Path $buildRoot 'publish'
$installerOutput = Join-Path $buildRoot 'installer'

New-Item -ItemType Directory -Force -Path $publishDirectory, $installerOutput | Out-Null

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
$scriptPath = Join-Path $repoRoot 'installer\SoundPanel.iss'

& $compilerPath "/DAppVersion=$appVersion" "/DAppSource=$appSource" $scriptPath
if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed with exit code $LASTEXITCODE." }

Write-Host "Installer ready in $installerOutput" -ForegroundColor Green
