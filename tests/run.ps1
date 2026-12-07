$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$csc = Get-ChildItem "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\*\MSBuild\Current\Bin\Roslyn\csc.exe" | Select-Object -First 1 -ExpandProperty FullName
if (!$csc) { throw 'Instale Visual Studio 2022 ou Build Tools.' }
$bin = Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Force $bin | Out-Null
Copy-Item (Join-Path $root 'TTS\bin\Release\Newtonsoft.Json.dll') $bin -Force
& $csc /nologo /target:exe "/out:$bin\ApiTests.exe" /r:System.Net.Http.dll /r:System.Security.dll "/r:$bin\Newtonsoft.Json.dll" (Join-Path $PSScriptRoot 'ApiTests.cs') (Join-Path $root 'TTS\SpeechOptions.cs') (Join-Path $root 'TTS\ElevenLabsClient.cs') (Join-Path $root 'TTS\WavePlayer.cs') (Join-Path $root 'TTS\TwitchClient.cs') (Join-Path $PSScriptRoot 'StudioTests.cs')
if ($LASTEXITCODE -ne 0) { throw 'Compilação dos testes falhou.' }
& "$bin\ApiTests.exe"
if ($LASTEXITCODE -ne 0) { throw 'Testes falharam.' }
