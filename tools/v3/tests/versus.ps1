[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$Server, [string]$OnlineConfig, [switch]$Loss,
      [ValidateSet(2,4,6,8)][int]$Players=8, [ValidateRange(0,1)][int]$Map=0,
      [switch]$Full,[switch]$Expiry,[string]$RoslynDirectory='', [int]$Port=0, [int]$Code=0)
$ErrorActionPreference='Stop'
if(!$RoslynDirectory) {
    $vswhere=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Microsoft Visual Studio/Installer/vswhere.exe'
    $install=& $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
    $RoslynDirectory=Join-Path $install 'MSBuild/Current/Bin/Roslyn'
}
$src=Join-Path $PSScriptRoot '../../../client/Assets/Scripts/Boot/Remix'
$exe=Join-Path ([IO.Path]::GetTempPath()) ('pvp-'+[guid]::NewGuid().ToString('N')+'.exe')
$files=@('Data/Gun.cs','Data/MapData.cs','Data/Court.cs','Data/Contacts.cs','Data/Content.g.cs',
'Network/InputStream.cs','Network/Replication.cs','Network/Session.cs','Network/Versus.cs','Network/OnlineChannel.cs','Proof/DuelPath.cs') |
    ForEach-Object {Join-Path $src $_}
if($Loss -and $OnlineConfig){throw 'Only loopback links use the impairment relay'}
$options=@((Resolve-Path -LiteralPath $Server).Path,$Players,$Map)
if($OnlineConfig){$options+=(Resolve-Path -LiteralPath $OnlineConfig).Path}else{$options+='-'}
if($Loss){$options+='--loss'}
if($Full){$options+='--full'}
if($Expiry){
    if($OnlineConfig -or $Full -or $Loss -or $Port){throw 'Seat expiry uses its own loopback match'}
    $options+='--expiry'
}
if($Port -gt 0){$options=@('--lineup',$Port,$Code)}
try {
    & (Join-Path $RoslynDirectory 'csc.exe') /nologo /warnaserror /langversion:latest /out:$exe $files (Join-Path $PSScriptRoot 'DuelLink.cs') (Join-Path $PSScriptRoot 'versus.cs')
    if($LASTEXITCODE){throw 'PvP fixture compilation failed'}
    & $exe @options
    if($LASTEXITCODE){throw 'PvP link test failed'}
} finally {Remove-Item -LiteralPath $exe -Force -ErrorAction SilentlyContinue}
