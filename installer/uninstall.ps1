param([switch]$Silent)
$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath($PSScriptRoot)
$manifest = Join-Path $root 'installed-files.txt'
if (!(Test-Path -LiteralPath $manifest)) { throw 'Manifesto de instalação ausente. Nenhum arquivo foi removido.' }
$files = Get-Content -LiteralPath $manifest
# Validate every target before deleting anything. Never recursively remove a user folder.
$targets = foreach ($relative in $files) {
    $target = [IO.Path]::GetFullPath((Join-Path $root $relative))
    if (!$target.StartsWith($root + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Caminho inválido no manifesto.' }
    $target
}
if (Get-Process -Name 'TTS 4K' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq (Join-Path $root 'TTS 4K.exe') }) {
    if (!$Silent) { Add-Type -AssemblyName System.Windows.Forms; [Windows.Forms.MessageBox]::Show('Feche o TTS antes de desinstalar.','TTS 4K') | Out-Null }
    exit 1
}
$startupKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
$startupCommand = '"' + (Join-Path $root 'TTS 4K.exe') + '"'
if ((Get-ItemProperty -LiteralPath $startupKey -Name TTS4K -ErrorAction SilentlyContinue).TTS4K -eq $startupCommand) {
    Remove-ItemProperty -LiteralPath $startupKey -Name TTS4K
}
foreach ($target in $targets) { if (Test-Path -LiteralPath $target -PathType Leaf) { Remove-Item -LiteralPath $target -Force } }
$shortcut = Join-Path ([Environment]::GetFolderPath('Programs')) 'TTS 4K.lnk'
if (Test-Path -LiteralPath $shortcut) {
    $shell = New-Object -ComObject WScript.Shell
    if ($shell.CreateShortcut($shortcut).TargetPath -eq (Join-Path $root 'TTS 4K.exe')) { Remove-Item -LiteralPath $shortcut }
}
$reg = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\TTS4K'
if ((Get-ItemProperty -Path $reg -ErrorAction SilentlyContinue).InstallLocation -eq $root) { Remove-Item -LiteralPath $reg }
if (!$Silent) { Add-Type -AssemblyName System.Windows.Forms; [Windows.Forms.MessageBox]::Show('Aplicativo removido. As credenciais e preferências foram preservadas em %LOCALAPPDATA%\TTS4K. Use Remover chave no aplicativo antes de desinstalar se desejar apagá-la.','TTS 4K') | Out-Null }
