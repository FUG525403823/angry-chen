param([Parameter(Mandatory=$true)][string]$Server,[string]$RoslynDirectory = '',
      [string]$NetworkReport = '', [string]$OnlineConfig = '', [switch]$HostTimeout)
$ErrorActionPreference = 'Stop'
if (-not $RoslynDirectory) {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $install = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
    $RoslynDirectory = Join-Path $install 'MSBuild/Current/Bin/Roslyn'
}
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../../..')).Path
$src = Join-Path $root 'client/Assets/Scripts/Boot/Remix'
$fixture = if ($NetworkReport) { 'network' } else { 'smoke' }
$exe = Join-Path $root "build/scratch/remix-$fixture-$PID.exe"
if ($NetworkReport) {
    if ($OnlineConfig -or $HostTimeout) { throw 'Network simulation uses an isolated server and its own lifecycle tests' }
    $NetworkReport = [IO.Path]::GetFullPath($NetworkReport)
    New-Item -ItemType Directory -Force -Path (Split-Path $NetworkReport) | Out-Null
}
New-Item -ItemType Directory -Force -Path (Split-Path $exe) | Out-Null
$files = @('Data/Gun.cs','Data/MapData.cs','Data/Contacts.cs','Data/Content.g.cs','Network/InputStream.cs','Network/Replication.cs','Network/Session.cs','Network/OnlineChannel.cs') | ForEach-Object { Join-Path $src $_ }
& (Join-Path $RoslynDirectory 'csc.exe') /nologo /warnaserror /langversion:latest /out:$exe $files (Join-Path $PSScriptRoot "$fixture.cs")
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$options = @((Resolve-Path -LiteralPath $Server).Path)
if ($OnlineConfig) { $options += (Resolve-Path -LiteralPath $OnlineConfig).Path }
if ($NetworkReport) { $options += $NetworkReport }
if ($HostTimeout) { $options += '--host-timeout' }
try {
    & $exe @options
    $result=$LASTEXITCODE
} finally {
    Remove-Item -LiteralPath $exe -Force -ErrorAction SilentlyContinue
}
exit $result
