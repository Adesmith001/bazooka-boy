param([string]$UnityEditor = '')
$ErrorActionPreference = 'Stop'
$project = Join-Path (Split-Path -Parent $PSScriptRoot) 'UnityGame'
$version = ((Get-Content (Join-Path $project 'ProjectSettings/ProjectVersion.txt') | Select-Object -First 1).Split(':',2)[1]).Trim()
if (-not $UnityEditor) { $UnityEditor = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe" }
$logPath = Join-Path $project 'Logs/web-build.log'
New-Item -ItemType Directory -Force (Split-Path -Parent $logPath) | Out-Null
$process = Start-Process -FilePath $UnityEditor -ArgumentList @('-batchmode','-nographics','-quit','-projectPath',('"'+$project+'"'),'-buildTarget','WebGL','-logFile',('"'+$logPath+'"'),'-executeMethod','BlastPuzzle.Editor.PrepareProject.BuildWeb') -WindowStyle Hidden -Wait -PassThru
if ($process.ExitCode -ne 0) { Get-Content -LiteralPath $logPath -Tail 70; throw "Unity web export failed: $($process.ExitCode)" }
python (Join-Path $PSScriptRoot 'prepare_unity_web.py')
if ($LASTEXITCODE -ne 0) { throw 'Unity phone packaging failed' }
