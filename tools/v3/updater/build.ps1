[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Output,
    [string]$Compiler='',
    [switch]$Tests
)
$ErrorActionPreference='Stop'
if(!$Compiler){
    $vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $vs=& $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
    $Compiler=Join-Path $vs 'MSBuild/Current/Bin/Roslyn/csc.exe'
}
$root=(Resolve-Path "$PSScriptRoot/../../..").Path
$edition="$root/client/Assets/Scripts/Boot/Remix/Profile/Edition.cs"
$Output=[IO.Path]::GetFullPath($Output)
$null=[IO.Directory]::CreateDirectory((Split-Path $Output))
$entry=if($Tests){'UpdaterTests'}else{'Program'}
$files=@("$PSScriptRoot/Manifest.cs","$PSScriptRoot/Installer.cs","$PSScriptRoot/Program.cs",$edition)
if($Tests){$files+="$PSScriptRoot/Tests.cs"}
& $Compiler /nologo /warnaserror /deterministic /optimize+ /target:exe /langversion:latest /codepage:65001 /platform:x64 "/main:Ac.Distribution.$entry" /r:System.Runtime.Serialization.dll /r:System.Windows.Forms.dll "/resource:$PSScriptRoot/public.xml,release.pub" "/out:$Output" $files
if($LASTEXITCODE){throw 'Windows updater compilation failed'}
