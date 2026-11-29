param(
    [string]$UnityCli = 'unity',
    [int]$InstallWaitSeconds = 600
)
$ErrorActionPreference = 'Stop'
$project = Join-Path (Split-Path -Parent $PSScriptRoot) 'UnityGame'
$versionLine = Get-Content -LiteralPath (Join-Path $project 'ProjectSettings/ProjectVersion.txt') | Select-Object -First 1
$version = $versionLine.Split(':',2)[1].Trim()
$deadline = (Get-Date).AddSeconds($InstallWaitSeconds)
Write-Output "Waiting for Unity $version to finish its existing installation..."
do {
    $state = & $UnityCli editors --installed --json | ConvertFrom-Json
    $editorInfo = $state.data.items | Where-Object version -EQ $version | Select-Object -First 1
    $ready = $false
    if ($editorInfo) {
        $editorDirectory = Split-Path -Parent $editorInfo.location
        $packageManager = Join-Path $editorDirectory 'Data/Resources/PackageManager/Server/UnityPackageManager.exe'
        $sdk = Join-Path $editorDirectory 'Data/DotNetSdk/sdk'
        $installing = [bool](Get-Process -Name "UnitySetup64-$version" -ErrorAction SilentlyContinue)
        $ready = (Test-Path -LiteralPath $packageManager) -and (Test-Path -LiteralPath $sdk) -and -not $installing
    }
    if ($ready) { break }
    if ((Get-Date) -ge $deadline) { throw 'The editor is not installed yet. Finish the Hub installation and rerun this command.' }
    Start-Sleep -Seconds 5
} while ($true)
$logs = Join-Path $project 'Logs'
New-Item -ItemType Directory -Force $logs | Out-Null
$logPath = Join-Path $logs 'checkpoint-validation.log'
Write-Output 'Editor installed; importing and running native Unity physics replays.'
& $UnityCli run $project --no-tail --timeout 600 --log-file $logPath -- -executeMethod BlastPuzzle.Editor.ValidateProject.Run
$result = $LASTEXITCODE
if (Test-Path -LiteralPath $logPath) {
    Select-String -LiteralPath $logPath -Pattern 'error CS\d+|UNITY REPLAY|PASS:|solution needs|unstable before|Exception:' | ForEach-Object Line
}
if ($result -ne 0) { throw "Unity validation failed (exit $result); inspect $logPath" }
$finalLog = Get-Content -LiteralPath $logPath -Raw
if ($finalLog -notmatch 'PASS: Unity ten-level checkpoint replays') { throw 'The editor exited without completing all ten replays.' }
Write-Output 'PASS: native Unity compilation and ten-level physics replays'
