[CmdletBinding()]
param(
    [string]$Editor = $env:AC_UNITY,
    [string]$Configuration = 'Release',
    [string]$Run = (Get-Date -Format 'yyyyMMdd-HHmmss'),
    [switch]$Development
)
$ErrorActionPreference = 'Stop'
if ($Run -notmatch '^[A-Za-z0-9_-]+$') { throw 'Run must be a simple identifier' }
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    if ($Editor) { $env:AC_UNITY = $Editor }
    $folder = Join-Path $root "build/v3/packages/$Run"
    if (Test-Path -LiteralPath $folder) { throw "Output already exists $folder" }
    $project = Join-Path $folder 'source/client'
    $player = Join-Path $folder 'player'
    $native = Join-Path $root 'build/v3/server'
    $env:TEMP = (New-Item -ItemType Directory -Force -Path "$folder/temp").FullName
    $env:TMP = $env:TEMP
    node tools/remix-content.mjs --check
    if ($LASTEXITCODE) { throw 'Regenerate content before building' }
    cmake -S server -B $native -DAC_WERROR=ON
    if ($LASTEXITCODE) { throw 'Configure failed' }
    cmake --build $native --config $Configuration --parallel 8
    if ($LASTEXITCODE) { throw 'Native build failed' }
    ctest --test-dir $native -C $Configuration --output-on-failure
    if ($LASTEXITCODE) { throw 'Native tests failed' }
    $server = Join-Path $native "$Configuration/ac_server.exe"
    if (!(Test-Path -LiteralPath $server)) { $server = Join-Path $native 'ac_server.exe' }
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/remix-smoke.ps1 -Server $server
    if ($LASTEXITCODE) { throw 'UDP smoke failed' }
    node tools/p0-project.mjs "out=$project"
    if ($LASTEXITCODE) { throw 'Projection failed' }
    $options = @('-Project',$project,'-Method','Ac.Editor.BuildEntry.BuildWindows64',
                 '-Log',"$folder/build.log",'-Output',$player)
    if ($Development) { $options += '-Development' }
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/p0-engine-local.ps1 @options
    if ($LASTEXITCODE) { throw "Player failed. See $folder/build.log" }
    Copy-Item -LiteralPath $server -Destination "$player/ac_server.exe"
    Copy-Item -LiteralPath client/server.txt.example -Destination $player
    Write-Output "Player $player/angry-chen.exe"
} finally {
    Pop-Location
}
