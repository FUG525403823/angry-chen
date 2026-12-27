param([Parameter(Mandatory=$true)][string]$Server,[string]$RoslynDirectory = '')
$ErrorActionPreference = 'Stop'
if (-not $RoslynDirectory) {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $install = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
    $RoslynDirectory = Join-Path $install 'MSBuild/Current/Bin/Roslyn'
}
$root = Split-Path -Parent $PSScriptRoot
$src = Join-Path $root 'client/Assets/Scripts/Boot/Remix'
$exe = Join-Path $root 'build/scratch/remix-smoke.exe'
New-Item -ItemType Directory -Force -Path (Split-Path $exe) | Out-Null
$files = @('Gun.cs','MapData.cs','Content.g.cs','InputStream.cs','Replication.cs','Session.cs') | ForEach-Object { Join-Path $src $_ }
& (Join-Path $RoslynDirectory 'csc.exe') /nologo /warnaserror /langversion:latest /out:$exe $files (Join-Path $PSScriptRoot 'remix-smoke.cs')
if ($LASTEXITCODE) { exit $LASTEXITCODE }
& $exe (Resolve-Path -LiteralPath $Server).Path
exit $LASTEXITCODE
