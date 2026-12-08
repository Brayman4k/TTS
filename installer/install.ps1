param([switch]$Silent, [string]$InstallDir)
$ErrorActionPreference = 'Stop'
if (!$InstallDir) { $InstallDir = Join-Path $env:LOCALAPPDATA 'Programs\TTS4K' }
$InstallDir = [IO.Path]::GetFullPath($InstallDir)
$legacyInstall = Join-Path $env:LOCALAPPDATA 'Programs\BrayaTTS'
$payload = Join-Path $PSScriptRoot 'payload.zip'
try {
    $framework = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full' -ErrorAction SilentlyContinue
    if (!$framework -or $framework.Release -lt 461808) {
        if (!$Silent) { Add-Type -AssemblyName System.Windows.Forms; [Windows.Forms.MessageBox]::Show('Instale o .NET Framework 4.7.2 ou superior pelo site oficial da Microsoft e execute este instalador novamente: https://dotnet.microsoft.com/download/dotnet-framework/net472','Requisito do TTS') | Out-Null }
        exit 2
    }
    if (!(Test-Path -LiteralPath $payload)) { throw 'Pacote de instalação ausente.' }
    $running = Get-Process -Name 'TTS 4K',TTS -ErrorAction SilentlyContinue | Where-Object { ($_.Path -eq (Join-Path $InstallDir 'TTS 4K.exe')) -or ($_.Path -eq (Join-Path $legacyInstall 'TTS.exe')) }
    if ($running) { throw 'Feche o TTS antes de instalar ou atualizar.' }
    New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null
    Expand-Archive -LiteralPath $payload -DestinationPath $InstallDir -Force
    $programs = [Environment]::GetFolderPath('Programs')
    $shortcut = Join-Path $programs 'TTS 4K.lnk'
    $shell = New-Object -ComObject WScript.Shell
    $link = $shell.CreateShortcut($shortcut)
    $link.TargetPath = Join-Path $InstallDir 'TTS 4K.exe'
    $link.WorkingDirectory = $InstallDir
    $link.Description = 'Texto em voz com Google Cloud ou ElevenLabs'
    $link.Save()
    # Remove only the previous shortcut belonging to this installation.
    $oldShortcut = Join-Path $programs 'TTS do Braya.lnk'
    if (Test-Path -LiteralPath $oldShortcut) {
        if ($shell.CreateShortcut($oldShortcut).TargetPath -in @((Join-Path $InstallDir 'TTS 4K.exe'), (Join-Path $legacyInstall 'TTS.exe'))) {
            Remove-Item -LiteralPath $oldShortcut
        }
    }
    $uninstall = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\TTS4K'
    New-Item -Path $uninstall -Force | Out-Null
    $properties = @{
        DisplayName='TTS 4K'; DisplayVersion='1.5.0'; Publisher='Brayman4k';
        InstallLocation=$InstallDir; DisplayIcon=(Join-Path $InstallDir 'TTS 4K.exe');
        URLInfoAbout='https://github.com/Brayman4k/TTS';
        UninstallString=('"{0}" -NoProfile -ExecutionPolicy Bypass -File "{1}"' -f "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe", (Join-Path $InstallDir 'uninstall.ps1'))
    }
    foreach ($item in $properties.GetEnumerator()) { New-ItemProperty -Path $uninstall -Name $item.Key -Value $item.Value -PropertyType String -Force | Out-Null }
    New-ItemProperty -Path $uninstall -Name NoModify -Value 1 -PropertyType DWord -Force | Out-Null
    New-ItemProperty -Path $uninstall -Name NoRepair -Value 1 -PropertyType DWord -Force | Out-Null
    $legacyRegistration = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\BrayaTTS'
    if ((Get-ItemProperty -LiteralPath $legacyRegistration -ErrorAction SilentlyContinue).InstallLocation -eq $legacyInstall) {
        Remove-Item -LiteralPath $legacyRegistration
    }
    if (!$Silent) {
        Add-Type -AssemblyName System.Windows.Forms
        [Windows.Forms.MessageBox]::Show("Instalação concluída! Abra TTS 4K pelo menu Iniciar e selecione Google Cloud ou ElevenLabs para configurar sua chave.`n`nTutorial: https://github.com/Brayman4k/TTS/blob/master/TUTORIAL.md",'TTS 4K') | Out-Null
    }
    exit 0
} catch {
    if (!$Silent) {
        Add-Type -AssemblyName System.Windows.Forms
        [Windows.Forms.MessageBox]::Show('Não foi possível instalar. Feche o TTS, confira as permissões da pasta e tente novamente.','TTS 4K') | Out-Null
    }
    exit 1
}
