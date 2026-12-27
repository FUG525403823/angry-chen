[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Build,
    [Parameter(Mandatory=$true)][string]$Installation,
    [switch]$Publish
)
$ErrorActionPreference='Stop'
$repo=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../../..')).Path
$build=(Resolve-Path -LiteralPath $Build).Path
$installed=(Resolve-Path -LiteralPath $Installation).Path
$title='陈sir Vs 羊问界'
$name="$title-安装包.exe"
$manifest=Get-Content -LiteralPath "$build/installed.json" -Encoding utf8 -Raw|ConvertFrom-Json
$setup=Join-Path $build $name
if($manifest.name -cne $name -or (Get-FileHash -LiteralPath $setup).Hash -ne $manifest.sha256) {
    throw 'Unexpected installer or incorrect digest'
}
$game=Join-Path $installed '游戏文件'
$version=Get-Content -LiteralPath "$game/version.json" -Encoding utf8 -Raw|ConvertFrom-Json
if($version.game -cne $title -or $version.commit -ne $manifest.commit -or $version.channel -ne 'preview'){
    throw 'Installed player version differs from installer'
}
$top=@(Get-ChildItem -LiteralPath $installed -Force)
if($top.Count -ne 3 -or (Compare-Object -ReferenceObject @('游戏文件','游戏说明',"$title.lnk") -DifferenceObject $top.Name)){
    throw 'Unexpected top-level files in a clean install'
}
$count=0
foreach($row in $manifest.files.psobject.Properties){
    $path=[IO.Path]::GetFullPath((Join-Path $installed $row.Name))
    if(!$path.StartsWith($installed+'\',[StringComparison]::OrdinalIgnoreCase) -or
       (Get-FileHash -LiteralPath $path).Hash -ne $row.Value){throw "Installed file mismatch $($row.Name)"}
    $count++
}
$entries=@(Get-ChildItem -LiteralPath $installed -Recurse -File -Force)
if($entries.Count -ne ($count+4) -or @($entries|Where-Object { $_.Extension -in @('.acinvite','.key','.pem','.pdb','.cmd') }).Count){
    throw 'Unexpected runtime files. Verify a clean install in a new folder.'
}
$links=New-Object -ComObject WScript.Shell
foreach($pair in @(@("$title.lnk","游戏文件\$title.exe"),@('游戏说明\卸载游戏.lnk','游戏文件\维护\unins000.exe'))){
    $shortcut=$links.CreateShortcut((Join-Path $installed $pair[0]))
    if($shortcut.TargetPath -ne (Join-Path $installed $pair[1]) -or !(Test-Path -LiteralPath $shortcut.TargetPath)){
        throw "Invalid shortcut $($pair[0])"
    }
}
node "$repo/tools/codely-dependencies.mjs" audit-release $repo $installed
if($LASTEXITCODE){throw 'Runtime dependency audit failed'}
Write-Output "Verified $count files, both shortcuts and the installed player version."
if($Publish){
    $publishDir=Join-Path $repo '发布'
    if(!(Test-Path -LiteralPath $publishDir)){
        $null=New-Item -ItemType Directory -Path $publishDir
    }
    $place=Get-Item -LiteralPath $publishDir
    if(!$place.PSIsContainer -or ($place.Attributes -band [IO.FileAttributes]::ReparsePoint)){
        throw 'Expected a local release directory'
    }
    $dest=Join-Path $publishDir $name
    $existing=@(Get-ChildItem -LiteralPath $publishDir -Force)
    if($existing.Count -eq 0){
        [IO.File]::Copy($setup,$dest,$false)
    } elseif($existing.Count -ne 1 -or $existing[0].FullName -cne $dest -or
             ($existing[0].Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw 'Archive the previous release first'
    }
    if((Get-FileHash -LiteralPath $dest).Hash -ne $manifest.sha256){
        throw 'Distribution digest mismatch. No existing installer was overwritten.'
    }
    Write-Output "Verified $dest"
}
