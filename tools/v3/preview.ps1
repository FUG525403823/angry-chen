[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Folder,
    [Parameter(Mandatory=$true)][string]$Compiler
)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $Folder).Path
$meta=Get-Content -LiteralPath "$root/manifest.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$id=$meta.build.content
if($id -notmatch '^[a-f0-9]{8}$' -or $meta.build.channel -notmatch '^(dev|preview)(-local)?$'){throw 'Invalid preview'}
$file='启动对战预览.exe'
$exe=Join-Path $root $file
if(Test-Path -LiteralPath $exe){throw 'Launcher already exists'}
$edition="$PSScriptRoot/../../client/Assets/Scripts/Boot/Remix/Profile/Edition.cs"
$tmp=Join-Path $root ('Package-'+[guid]::NewGuid().ToString('N')+'.cs')
try {
    [IO.File]::WriteAllText($tmp,('namespace Ac.Preview { static class Package { internal const string Content="'+$id+'"; } }'))
    & $Compiler /nologo /deterministic /warnaserror /optimize+ /target:winexe /langversion:latest /platform:x64 /codepage:65001 /r:System.Drawing.dll /r:System.Windows.Forms.dll "/out:$exe" "$PSScriptRoot/Preview.cs" $edition $tmp
    if($LASTEXITCODE){throw 'Failed to compile LAN launcher'}
} finally {
    if(Test-Path -LiteralPath $tmp){Remove-Item -LiteralPath $tmp}
}
$hash=(Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash.ToLowerInvariant()
$meta|Add-Member NoteProperty launcher ([ordered]@{name=$file; sha256=$hash})
$meta | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath "$root/manifest.json" -Encoding UTF8
Write-Output "LAN launcher $file ($id)"
