param([string]$OutputDir)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
if (!$OutputDir) { $OutputDir=Join-Path $root 'dist' }
$OutputDir=[IO.Path]::GetFullPath($OutputDir)
$stage=Join-Path $OutputDir 'setup-work'
$payload=Join-Path $stage 'payload'
New-Item -ItemType Directory -Force -Path $payload | Out-Null
$bin=Join-Path $root 'TTS\bin\Release'
if (!(Test-Path (Join-Path $bin 'TTS 4K.exe'))) { throw 'Compile a solução em Release antes de gerar o instalador.' }
Get-ChildItem -LiteralPath $bin -File | Where-Object { $_.Extension -eq '.dll' -or $_.Name -in @('TTS 4K.exe','TTS 4K.exe.config') } | Copy-Item -Destination $payload -Force
Get-ChildItem -LiteralPath $root -Filter 'README*.md' -File | Copy-Item -Destination $payload -Force
Copy-Item -LiteralPath (Join-Path $root 'TUTORIAL.md') -Destination $payload -Force
Copy-Item -LiteralPath (Join-Path $root 'docs') -Destination $payload -Recurse -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'uninstall.ps1') -Destination $payload -Force
$manifest=@(Get-ChildItem -LiteralPath $payload -File -Recurse | ForEach-Object { $_.FullName.Substring($payload.Length+1) })
$manifest+= 'installed-files.txt'
$manifest | Set-Content -LiteralPath (Join-Path $payload 'installed-files.txt') -Encoding UTF8
Compress-Archive -Path (Join-Path $payload '*') -DestinationPath (Join-Path $stage 'payload.zip') -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'setup.cmd'),(Join-Path $PSScriptRoot 'install.ps1') -Destination $stage -Force
$target=Join-Path $OutputDir 'TTS-4K-1.5.0-Setup.exe'
$sed=@"
[Version]
Class=IEXPRESS
SEDVersion=3
[Options]
PackagePurpose=InstallApp
ShowInstallProgramWindow=0
HideExtractAnimation=1
UseLongFileName=1
InsideCompressed=0
CAB_FixedSize=0
CAB_ResvCodeSigning=0
RebootMode=N
InstallPrompt=Instalar TTS 4K 1.5.0 para este usuario do Windows?
DisplayLicense=
FinishMessage=
TargetName=$target
FriendlyName=TTS 4K 1.5.0
AppLaunched=cmd.exe /c setup.cmd
PostInstallCmd=<None>
AdminQuietInstCmd=cmd.exe /c powershell.exe -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Silent
UserQuietInstCmd=cmd.exe /c powershell.exe -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Silent
SourceFiles=SourceFiles
[Strings]
FILE0="setup.cmd"
FILE1="install.ps1"
FILE2="payload.zip"
[SourceFiles]
SourceFiles0=$stage\
[SourceFiles0]
%FILE0%=
%FILE1%=
%FILE2%=
"@
$sedPath=Join-Path $stage 'installer.sed'
[IO.File]::WriteAllText($sedPath, (($sed -replace "`r?`n", "`r`n") + "`r`n"), [Text.Encoding]::ASCII)
# IExpress /Q is already headless; WindowStyle Hidden makes it exit before building.
& "$env:SystemRoot\System32\iexpress.exe" /N /Q $sedPath | Out-Null
if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath $target)) { throw "Falha no empacotamento IExpress (codigo $LASTEXITCODE)." }
Write-Output $target

