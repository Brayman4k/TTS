param([switch]$Silent, [string]$InstallDir)
$ErrorActionPreference = 'Stop'
if (!$InstallDir) { $InstallDir = Join-Path $env:LOCALAPPDATA 'Programs\BrayaTTS' }
$InstallDir = [IO.Path]::GetFullPath($InstallDir)
$payload = Join-Path $PSScriptRoot 'payload.zip'
try {
    $framework = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full' -ErrorAction SilentlyContinue
    if (!$framework -or $framework.Release -lt 461808) {
        if (!$Silent) { Add-Type -AssemblyName System.Windows.Forms; [Windows.Forms.MessageBox]::Show('Instale o .NET Framework 4.7.2 ou superior pelo site oficial da Microsoft e execute este instalador novamente: https://dotnet.microsoft.com/download/dotnet-framework/net472','Requisito do TTS') | Out-Null }
        exit 2
    }
    if (!(Test-Path -LiteralPath $payload)) { throw 'Pacote de instalação ausente.' }
    $running = Get-Process -Name TTS -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq (Join-Path $InstallDir 'TTS.exe') }
    if ($running) { throw 'Feche o TTS antes de instalar ou atualizar.' }
    New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null
    Expand-Archive -LiteralPath $payload -DestinationPath $InstallDir -Force
    $programs = [Environment]::GetFolderPath('Programs')
    $shortcut = Join-Path $programs 'TTS do Braya.lnk'
    $shell = New-Object -ComObject WScript.Shell
    $link = $shell.CreateShortcut($shortcut)
    $link.TargetPath = Join-Path $InstallDir 'TTS.exe'
    $link.WorkingDirectory = $InstallDir
    $link.Description = 'Texto em voz com sua própria conta Google Cloud'
    $link.Save()
    $uninstall = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\BrayaTTS'
    New-Item -Path $uninstall -Force | Out-Null
    $properties = @{
        DisplayName='TTS do Braya'; DisplayVersion='1.1.0'; Publisher='Brayman4k';
        InstallLocation=$InstallDir; DisplayIcon=(Join-Path $InstallDir 'TTS.exe');
        URLInfoAbout='https://github.com/Brayman4k/TTS';
        UninstallString=('"{0}" -NoProfile -ExecutionPolicy Bypass -File "{1}"' -f "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe", (Join-Path $InstallDir 'uninstall.ps1'))
    }
    foreach ($item in $properties.GetEnumerator()) { New-ItemProperty -Path $uninstall -Name $item.Key -Value $item.Value -PropertyType String -Force | Out-Null }
    New-ItemProperty -Path $uninstall -Name NoModify -Value 1 -PropertyType DWord -Force | Out-Null
    New-ItemProperty -Path $uninstall -Name NoRepair -Value 1 -PropertyType DWord -Force | Out-Null
    if (!$Silent) {
        Add-Type -AssemblyName System.Windows.Forms
        [Windows.Forms.MessageBox]::Show("Instalação concluída! Abra TTS do Braya pelo menu Iniciar e clique em Configurar Google Cloud para selecionar sua chave JSON.`n`nTutorial: https://github.com/Brayman4k/TTS/blob/master/TUTORIAL.md",'TTS do Braya') | Out-Null
    }
    exit 0
} catch {
    if (!$Silent) {
        Add-Type -AssemblyName System.Windows.Forms
        [Windows.Forms.MessageBox]::Show('Não foi possível instalar. Feche o TTS, confira as permissões da pasta e tente novamente.','TTS do Braya') | Out-Null
    }
    exit 1
}
