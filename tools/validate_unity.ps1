param(
    [string]$UnityCli = 'unity',
    [int]$InstallWaitSeconds = 600,
    [int]$Level = 0,
    [string]$CapturePath = '',
    [switch]$Campaign,
    [int]$From = 1,
    [int]$To = 500,
    [int]$Seed = 47,
    [int]$Step = 1,
    [switch]$Solve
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
$failurePath = Join-Path $logs 'ReplayFailure.txt'
if (Test-Path -LiteralPath $failurePath) { Remove-Item -LiteralPath $failurePath }
Write-Output 'Editor installed; importing and running native Unity physics replays.'
# The CLI run wrapper adds -quit, which exits before asynchronous Play Mode tests.
# Launch the verified editor directly; the replay runner owns the exit code.
$stdoutPath = Join-Path $logs 'checkpoint-stdout.log'
$stderrPath = Join-Path $logs 'checkpoint-stderr.log'
$editorArguments = @('-batchmode','-projectPath',('"'+$project+'"'),'-logFile',('"'+$logPath+'"'),'-executeMethod','BlastPuzzle.Editor.ValidateProject.Run')
if ($CapturePath) { $editorArguments += @('-blastCapture',('"'+[System.IO.Path]::GetFullPath($CapturePath)+'"')) } else { $editorArguments += '-nographics' }
if ($Level -gt 0) { $editorArguments += @('-blastLevel',$Level) }
if ($Campaign) {
    $editorArguments += @('-blastCampaign','-blastFrom',$From,'-blastTo',$To,'-blastSeed',$Seed,'-blastStep',$Step)
    if ($Solve) { $editorArguments += '-blastSolve' }
}
$editorProcess = Start-Process -FilePath $editorInfo.location -ArgumentList $editorArguments -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput $stdoutPath -RedirectStandardError $stderrPath
$result = $editorProcess.ExitCode
if (Test-Path -LiteralPath $failurePath) { Get-Content -LiteralPath $failurePath }
if (Test-Path -LiteralPath $logPath) {
    Select-String -LiteralPath $logPath -Pattern 'error CS\d+|^UNITY REPLAY|^CAMPAIGN |^PASS:|solution needs|unstable before|Exception:' | ForEach-Object Line
}
if ($result -ne 0) { throw "Unity validation failed (exit $result); inspect $logPath" }
$finalLog = Get-Content -LiteralPath $logPath -Raw
$completion = if ($Level -gt 0) { 'PASS: selected Unity replay' } else { 'PASS: Unity ten-level checkpoint replays' }
if ($Campaign) { $completion = "PASS: Unity campaign range $From-$To" }
if ($finalLog -notmatch [regex]::Escape($completion)) { throw 'The editor exited without completing the requested replays.' }
Write-Output "PASS: native Unity compilation and requested physics replays (level=$Level; 0 means all)"
