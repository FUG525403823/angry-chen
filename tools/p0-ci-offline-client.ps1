[CmdletBinding()]
param([string]$RoslynDirectory = '')
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (-not $RoslynDirectory) {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    if (-not (Test-Path -LiteralPath $vswhere)) { throw 'Visual Studio discovery unavailable' }
    $install = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
    if ($LASTEXITCODE -ne 0 -or -not $install) { throw 'MSBuild installation not found' }
    $RoslynDirectory = Join-Path $install 'MSBuild/Current/Bin/Roslyn'
}
if (-not (Test-Path -LiteralPath (Join-Path $RoslynDirectory 'csc.exe'))) { throw 'Roslyn compiler unavailable' }
New-Item -ItemType Directory -Force -Path (Join-Path $root 'build/scratch/client-baseline') | Out-Null
$remix = Join-Path $root 'client/Assets/Scripts/Boot/Remix'
$exe = Join-Path $root 'build/scratch/client-baseline/RemixCheck.exe'
$sources = @('Data/Gun.cs','Data/MapData.cs','Data/Court.cs','Data/Contacts.cs','Data/Content.g.cs','Network/InputStream.cs','Network/Replication.cs','Network/Session.cs','Network/Versus.cs','Network/OnlineChannel.cs','Proof/DuelPath.cs','Profile/DisplayModes.cs') | ForEach-Object { Join-Path $remix $_ }
& (Join-Path $RoslynDirectory 'csc.exe') /nologo /warnaserror /langversion:latest /out:$exe $sources (Join-Path $root 'tools/v3/tests/client-check.cs')
if ($LASTEXITCODE) { exit $LASTEXITCODE }
& $exe
exit $LASTEXITCODE
