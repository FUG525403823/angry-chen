# Only the local build command invokes this path. Published updates continue
# through the signed Windows updater and installer.
function Get-RemixInstallRoot {
    $title='陈sir Vs 羊问界'
    $key='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{196ED0C8-E9BF-4DC4-ADEC-5A67304375B2}_is1'
    $app=Get-ItemProperty -LiteralPath $key
    $root=(Resolve-Path -LiteralPath $app.InstallLocation).Path.TrimEnd('\')
    $game=Join-Path $root '游戏文件'
    $desktop=Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) "$title.lnk"
    if(!(Test-Path -LiteralPath $desktop -PathType Leaf)){throw "Missing desktop shortcut $desktop"}
    $link=(New-Object -ComObject WScript.Shell).CreateShortcut($desktop)
    if($app.DisplayName -cne $title -or $app.UninstallString.Trim('"') -ne "$game\维护\unins000.exe" -or
       $link.TargetPath -ne "$game\$title.exe" -or $link.WorkingDirectory -ne $game -or $link.Arguments -or
       !(Test-Path -LiteralPath $link.TargetPath -PathType Leaf) -or
       !(Test-Path -LiteralPath "$game\维护\unins000.exe" -PathType Leaf) -or
       (Get-Content -LiteralPath "$game\version.json" -Raw -Encoding UTF8 | ConvertFrom-Json).game -cne $title){
        throw 'Desktop shortcut and registered game installation must agree'
    }
    if(Get-Process -Name $title,'ac_server','ac_update','unins000' -ErrorAction SilentlyContinue |
        Where-Object {$_.Path -and $_.Path.StartsWith($root+'\',[StringComparison]::OrdinalIgnoreCase)}){
        throw 'Close the installed game and its local server before updating'
    }
    return $root
}

function Install-RemixLocalPlayer {
    param([string]$Root,[string]$Package,[scriptblock]$Check)
    $ErrorActionPreference='Stop'
    $game=Join-Path $Root '游戏文件'
    $meta=Get-Content -LiteralPath "$Package/manifest.json" -Raw -Encoding UTF8 | ConvertFrom-Json
    if($meta.build.game -cne '陈sir Vs 羊问界' -or $meta.build.channel -notin 'preview','preview-local' -or
       $meta.build.commit -notmatch '^[a-f0-9]{40}(-local)?$' -or !$Check){throw 'Invalid local build'}
    if(((Get-Item -LiteralPath $Root -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) -or
       (Get-ChildItem -LiteralPath $Root -Force -Recurse -Attributes ReparsePoint)){
        throw 'Refusing redirected installation files'
    }
    # Limit in-place replacements to the existing installer index. Unindexed
    # files, shortcuts, the icon, the illustrated guide and uninstaller stay put.
    $managed=@(Get-Content -LiteralPath "$game/managed-files.txt" -Encoding UTF8 |
        Where-Object {$_ -notin '游戏文件/chen.ico','游戏说明/联机图解.png'})
    $files=[ordered]@{}
    foreach($item in $meta.files.PSObject.Properties){
        if($item.Name -match '(^|/)\.{0,2}(/|$)|[\\:]|^维护/|\.lnk$'){throw 'Invalid player path'}
        $files["游戏文件/$($item.Name)"]=@{source=(Join-Path "$Package/player" $item.Name); hash=$item.Value}
    }
    $files['游戏说明/操作与联机说明.txt']=@{source="$Package/操作与联机说明.txt"; hash=$meta.instructions}
    if(!$files.Contains('游戏文件/陈sir Vs 羊问界.exe') -or !$files.Contains('游戏文件/version.json') -or
       !$files.Contains('游戏文件/ac_server.exe') -or (Compare-Object $managed @($files.Keys))){
        throw 'Runtime layout changed. Use a full installer to update the file index.'
    }
    $changed=@()
    foreach($relative in $files.Keys){
        $entry=$files[$relative]
        $entry.live=Join-Path $Root $relative
        if((Get-FileHash -LiteralPath $entry.source).Hash -ne $entry.hash){throw "Bad build file $relative"}
        if((Get-FileHash -LiteralPath $entry.live).Hash -ne $entry.hash){$changed+=$entry}
    }
    $work=New-Item -ItemType Directory -Path (Join-Path $Root ('.local-'+[guid]::NewGuid().ToString('N')))
    $safeToClean=$true
    try {
        for($i=0;$i -lt $changed.Count;$i++){
            $entry=$changed[$i]
            $entry.next=Join-Path $work.FullName "$i.new"
            $entry.old=Join-Path $work.FullName "$i.old"
            [IO.File]::Copy($entry.source,$entry.next)
            if((Get-FileHash -LiteralPath $entry.next).Hash -ne $entry.hash){throw 'Staged file mismatch'}
        }
        foreach($entry in $changed){
            [IO.File]::Replace($entry.next,$entry.live,$entry.old)
        }
        foreach($entry in $files.Values){
            if((Get-FileHash -LiteralPath $entry.live).Hash -ne $entry.hash){throw "Installed file mismatch $($entry.live)"}
        }
        & $Check $Root
        $key='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{196ED0C8-E9BF-4DC4-ADEC-5A67304375B2}_is1'
        if((Get-ItemProperty -LiteralPath $key).InstallLocation.TrimEnd('\') -eq $Root){
            $version=$meta.build.version+'-'+$meta.build.commit.Substring(0,8)
            Set-ItemProperty -LiteralPath $key -Name DisplayVersion -Value $version
        }
    } catch {
        $safeToClean=$false
        for($i=$changed.Count-1;$i -ge 0;$i--){
            $entry=$changed[$i]
            if(!$entry.old -or ![IO.File]::Exists($entry.old)){continue}
            if([IO.File]::Exists($entry.live)){[IO.File]::Replace($entry.old,$entry.live,$entry.next)}
            else {[IO.File]::Move($entry.old,$entry.live)}
        }
        $safeToClean=$true
        throw
    } finally {
        if($safeToClean){
            foreach($entry in $changed){
                if($entry.old){[IO.File]::Delete($entry.old)}
                if($entry.next){[IO.File]::Delete($entry.next)}
            }
            [IO.Directory]::Delete($work.FullName,$false)
        } else { Write-Warning "Rollback incomplete. Retained recovery files in $($work.FullName)" }
    }
}
