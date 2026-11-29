param([string]$GodotPath)
$ErrorActionPreference = 'Stop'
if (-not $GodotPath) {
    $candidate = Get-Command godot -ErrorAction SilentlyContinue
    if ($candidate) { $GodotPath = $candidate.Source }
    else {
        $candidate = Get-ChildItem "$env:USERPROFILE/.codex/tools/godot" -Filter '*win64.exe' -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($candidate) { $GodotPath = $candidate.FullName }
    }
}
if (-not $GodotPath) { throw 'Supply -GodotPath with the Godot 4 executable from https://godotengine.org/download/windows/' }
Start-Process -FilePath $GodotPath -ArgumentList @('--path', ('"' + $PSScriptRoot + '"')) -WindowStyle Normal
