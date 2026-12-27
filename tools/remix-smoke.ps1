param([Parameter(Mandatory=$true)][string]$Server,[string]$RoslynDirectory = '',
      [string]$NetworkReport = '', [string]$OnlineConfig = '')
$ErrorActionPreference = 'Stop'
if (-not $RoslynDirectory) {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $install = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
    $RoslynDirectory = Join-Path $install 'MSBuild/Current/Bin/Roslyn'
}
$root = Split-Path -Parent $PSScriptRoot
$src = Join-Path $root 'client/Assets/Scripts/Boot/Remix'
$fixture = if ($NetworkReport) { 'remix-network' } else { 'remix-smoke' }
$exe = Join-Path $root "build/scratch/$fixture.exe"
if ($NetworkReport) {
    $NetworkReport = [IO.Path]::GetFullPath($NetworkReport)
    New-Item -ItemType Directory -Force -Path (Split-Path $NetworkReport) | Out-Null
}
New-Item -ItemType Directory -Force -Path (Split-Path $exe) | Out-Null
$files = @('Gun.cs','MapData.cs','Content.g.cs','InputStream.cs','Replication.cs','Session.cs','OnlineChannel.cs') | ForEach-Object { Join-Path $src $_ }
& (Join-Path $RoslynDirectory 'csc.exe') /nologo /warnaserror /langversion:latest /out:$exe $files (Join-Path $PSScriptRoot "$fixture.cs")
if ($LASTEXITCODE) { exit $LASTEXITCODE }
if($OnlineConfig) {
    if($NetworkReport){throw 'Network simulation uses an isolated server'}
    & $exe (Resolve-Path -LiteralPath $Server).Path (Resolve-Path -LiteralPath $OnlineConfig).Path
} else {
    & $exe (Resolve-Path -LiteralPath $Server).Path $NetworkReport
}
exit $LASTEXITCODE
