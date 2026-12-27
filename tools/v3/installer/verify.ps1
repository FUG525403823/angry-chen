[CmdletBinding(DefaultParameterSetName='Verify')]
param(
    [Parameter(Mandatory=$true)][string]$Build,
    [Parameter(Mandatory=$true,ParameterSetName='Verify')]
    [Parameter(Mandatory=$true,ParameterSetName='Publish')][string]$Installation,
    [Parameter(Mandatory=$true,ParameterSetName='Prepare')][switch]$Prepare,
    [Parameter(Mandatory=$true,ParameterSetName='Publish')][switch]$Publish,
    [Parameter(Mandatory=$true,ParameterSetName='Prepare')]
    [Parameter(Mandatory=$true,ParameterSetName='Publish')][string]$OutputDirectory
)
$ErrorActionPreference='Stop'
$repo=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../../..')).Path
$build=(Resolve-Path -LiteralPath $Build).Path
$title='陈sir Vs 羊问界'
$name="$title-安装包.exe"
$manifest=Get-Content -LiteralPath "$build/installed.json" -Encoding utf8 -Raw|ConvertFrom-Json
$setup=Join-Path $build $name
if($manifest.name -cne $name -or (Get-FileHash -LiteralPath $setup).Hash -ne $manifest.sha256) {
    throw 'Unexpected installer or incorrect digest'
}
# An installer built in a low-integrity workspace may fail before the wizard
# can start. Test the actual distribution copy with the user's normal TEMP.
if($Prepare -or $Publish){
    $out=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
    if($out.TrimEnd('\') -eq $repo -or $out.StartsWith($repo+'\',[StringComparison]::OrdinalIgnoreCase)){
        throw 'Choose a dedicated distribution directory outside the build workspace.'
    }
    if($Prepare -and !(Test-Path -LiteralPath $out)){
        $null=[IO.Directory]::CreateDirectory($out)
    }
    $place=Get-Item -LiteralPath $out -Force
    if(!$place.PSIsContainer -or $place.PSProvider.Name -ne 'FileSystem' -or
       ($place.Attributes -band [IO.FileAttributes]::ReparsePoint)){
        throw 'Expected a distribution directory'
    }
    $dest=Join-Path $place.FullName $name
    $existing=@(Get-ChildItem -LiteralPath $place.FullName -Force)
    if($Prepare -and $existing.Count -eq 0){
        [IO.File]::Copy($setup,$dest,$false)
    } elseif($existing.Count -ne 1 -or $existing[0].FullName -cne $dest -or $existing[0].PSIsContainer -or
             ($existing[0].Attributes -band [IO.FileAttributes]::ReparsePoint)){
        throw 'Use an empty directory or the existing single installer. No files were overwritten.'
    }
    if((Get-FileHash -LiteralPath $dest).Hash -ne $manifest.sha256){
        throw 'Distribution digest mismatch. No existing installer was overwritten.'
    }
    if($Prepare){
        Write-Output "Prepared $dest"
        return
    }
}
$installed=(Resolve-Path -LiteralPath $Installation).Path
$game=Join-Path $installed '游戏文件'
$version=Get-Content -LiteralPath "$game/version.json" -Encoding utf8 -Raw|ConvertFrom-Json
if($version.game -cne $title -or $version.commit -ne $manifest.commit -or $version.channel -notin @('preview','release')){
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
    $key='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{196ED0C8-E9BF-4DC4-ADEC-5A67304375B2}_is1'
    $registration=Get-ItemProperty -LiteralPath $key -ErrorAction SilentlyContinue
    if($registration){
        if(!$registration.InstallLocation -or $registration.InstallLocation.TrimEnd('\') -ne $installed -or
           $registration.DisplayName -cne $title -or
           $registration.UninstallString.Trim('"') -ne "$game\维护\unins000.exe"){
            throw 'Registered uninstall target differs from verified player'
        }
        $desktop=[Environment]::GetFolderPath('DesktopDirectory')
        $group=Join-Path ([Environment]::GetFolderPath('Programs')) $title
        foreach($entry in @(@("$desktop\$title.lnk","$game\$title.exe"),
                           @("$group\$title.lnk","$game\$title.exe"),
                           @("$group\联机图解.lnk","$installed\游戏说明\联机图解.png"),
                           @("$group\操作说明.lnk","$installed\游戏说明\操作与联机说明.txt"))){
            if(!(Test-Path -LiteralPath $entry[0] -PathType Leaf) -or
               $links.CreateShortcut($entry[0]).TargetPath -ne $entry[1]){
                throw "Unexpected Windows shortcut $($entry[0])"
            }
        }
        Write-Output 'Verified desktop, Start menu and uninstall registration.'
    }else{
        Write-Warning 'This is a folder-only installation. Windows registration and shell shortcuts were not verified.'
    }
    Write-Output "Verified $dest"
}
