param([string]$UnityEditor = '', [string]$ProjectPath = '')
$ErrorActionPreference = 'Stop'
$project = Join-Path (Split-Path -Parent $PSScriptRoot) 'UnityGame'
if ($ProjectPath) { $project = (Resolve-Path -LiteralPath $ProjectPath).Path }
$version = ((Get-Content (Join-Path $project 'ProjectSettings/ProjectVersion.txt') | Select-Object -First 1).Split(':',2)[1]).Trim()
if (-not $UnityEditor) { $UnityEditor = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe" }
$logPath = Join-Path $project 'Logs/ios-export.log'
New-Item -ItemType Directory -Force (Split-Path -Parent $logPath) | Out-Null
$process = Start-Process -FilePath $UnityEditor -ArgumentList @('-batchmode','-nographics','-quit','-projectPath',('"'+$project+'"'),'-buildTarget','iOS','-logFile',('"'+$logPath+'"'),'-executeMethod','BlastPuzzle.Editor.PrepareProject.BuildIOS') -WindowStyle Hidden -Wait -PassThru
if ($process.ExitCode -ne 0) { Get-Content -LiteralPath $logPath -Tail 70; throw "Unity iOS export failed: $($process.ExitCode)" }
if (-not (Test-Path -LiteralPath (Join-Path $project 'Builds/iOS/Unity-iPhone.xcodeproj/project.pbxproj'))) { throw 'Xcode project was not produced' }
Write-Output 'PASS: exported native iOS Xcode project'
