param([string]$GodotPath = 'godot')
$ErrorActionPreference = 'Stop'
$projectPath = Split-Path -Parent $PSScriptRoot
foreach ($suite in @('run','fidelity','simulation','playthrough')) {
    $output = & $GodotPath --headless --fixed-fps 120 --path $projectPath --script "tests/$suite.gd" --quit-after 40000 2>&1
    $code = $LASTEXITCODE
    $output | Write-Output
    if ($code -ne 0 -or ($output -join "`n") -match 'SCRIPT ERROR:|ERROR:|Assertion failed') {
        throw "Suite failed: $suite"
    }
}
