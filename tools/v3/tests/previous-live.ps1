# A real old player and updater. The test drives their documented pipe
# protocol in a fresh copy. No assembly, version, URL or receipt is patched.
[CmdletBinding(DefaultParameterSetName='Live')]
param(
    [Parameter(Mandatory=$true)][string]$Previous,
    [Parameter(Mandatory=$true)][string]$PreviousRelease,
    [Parameter(Mandatory=$true)][string]$Output,
    [Parameter(Mandatory=$true,ParameterSetName='Live')][string]$Release,
    [Parameter(Mandatory=$true,ParameterSetName='Boot')][switch]$BootOnly
)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/display.ps1"
$title='陈sir Vs 羊问界'
$Previous=(Resolve-Path -LiteralPath $Previous).Path
$PreviousRelease=(Resolve-Path -LiteralPath $PreviousRelease).Path
if(Test-Path -LiteralPath $Output){throw 'Use a fresh output directory'}
function Test-SignedPlayer([string]$Folder,[string]$Installation) {
    $arguments=@("$PSScriptRoot/../release.mjs",'quick',$Folder)
    if($Installation){$arguments+=$Installation}
    node @arguments --offline
    if($LASTEXITCODE){throw 'Signature, installer or file hashes failed'}
}
function Read-SignedRecord([string]$Folder) {
    $envelope=[IO.File]::ReadAllBytes((Join-Path $Folder 'angry-chen.manifest'))
    return [Text.Encoding]::UTF8.GetString($envelope,513,$envelope.Length-513) | ConvertFrom-Json
}
# Unity can own more than one top-level window. Only close the game
# window of the specified test process on this desktop.
if(!('AcTrialWindow' -as [type])){Add-Type -TypeDefinition @"
using System;
using System.Text;
using System.Runtime.InteropServices;
public static class AcTrialWindow {
    delegate bool Callback(IntPtr window, IntPtr data);
    [DllImport("user32.dll")] static extern bool EnumWindows(Callback callback, IntPtr data);
    [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr window, out int id);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr window, StringBuilder name, int size);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr window, uint msg, IntPtr a, IntPtr b);
    public static bool Close(int pid) {
        bool sent=false;
        EnumWindows(delegate(IntPtr hwnd, IntPtr data) {
            int owner;
            GetWindowThreadProcessId(hwnd, out owner);
            if(owner==pid) {
                var name=new StringBuilder(256);
                GetClassName(hwnd,name,name.Capacity);
                if(name.ToString()=="UnityWndClass") sent=PostMessage(hwnd,0x10,IntPtr.Zero,IntPtr.Zero);
            }
            return !sent;
        }, IntPtr.Zero);
        return sent;
    }
}
"@
}
function Stop-TrialPlayer([Diagnostics.Process]$Player,[string]$Expected) {
    if(!$Player -or $Player.HasExited){return}
    $Player.Refresh()
    if($Player.Path -ne $Expected){throw 'Unexpected player path'}
    $sent=[AcTrialWindow]::Close($Player.Id)
    if(!$sent -or !$Player.WaitForExit(20000)){
        if(!$Player.HasExited){$Player.Kill(); $Player.WaitForExit()}
        throw "Test player did not close normally. Window found=$sent"
    }
    if($Player.ExitCode){throw "Player exited $($Player.ExitCode)"}
}
# Include only files authenticated by the previous release. Never use an
# arbitrary game folder or local extras as the running installation.
Test-SignedPlayer $PreviousRelease $Previous
$old=Read-SignedRecord $PreviousRelease
if(!$BootOnly){
    $Release=(Resolve-Path -LiteralPath $Release).Path
    Test-SignedPlayer $Release
    $new=Read-SignedRecord $Release
    if([version]$new.version -le [version]$old.version){throw 'No forward upgrade'}
}
$Output=(New-Item -ItemType Directory -Path $Output).FullName
$install=Join-Path $Output '验收副本'
$game=Join-Path $install '游戏文件'
foreach($item in $old.files){
    $dest=Join-Path $install $item.path
    $null=[IO.Directory]::CreateDirectory((Split-Path $dest -Parent))
    [IO.File]::Copy((Join-Path $Previous $item.path),$dest,$false)
}
Test-SignedPlayer $PreviousRelease $install
$extras=@('游戏文件/保留设置.txt','游戏说明/卸载游戏.lnk','游戏文件/维护/保留维护信息.txt')
foreach($file in $extras){
    $dest=Join-Path $install $file
    $null=[IO.Directory]::CreateDirectory((Split-Path $dest -Parent))
    if(Test-Path -LiteralPath $dest){throw 'Fixture name collision'}
    [IO.File]::WriteAllText($dest,'unchanged')
}
$exe=Join-Path $game "$title.exe"
$helper=Join-Path $game 'ac_update.exe'
if(!$BootOnly) {
    & $helper verify "$Release/angry-chen.manifest" "$Release/AngryChen-Setup.exe"
    if($LASTEXITCODE){throw 'Old updater rejected new local release'}
    $line=& $helper check
    if($LASTEXITCODE){throw "Previous update check exited $LASTEXITCODE"}
    $parts=$line.Split(' ')
    $bytes=[IO.File]::ReadAllBytes("$Release/angry-chen.manifest")
    $digest=[Security.Cryptography.SHA256]::Create()
    try{$identity=[BitConverter]::ToString($digest.ComputeHash($bytes,513,$bytes.Length-513)).Replace('-','').ToLowerInvariant()}
    finally{$digest.Dispose()}
    if($parts.Count -ne 5 -or $parts[0] -cne 'RELEASE' -or $parts[1] -cne $new.version -or
        $parts[2] -ne [string]$new.size -or $parts[3] -cne $identity -or
        [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($parts[4])) -cne $new.notes){
        throw 'Latest online record disagrees with local signed release'
    }
    Write-Output "Original v$($old.version) accepted GitHub v$($new.version), $($new.size) bytes"
}
$screen=Enter-RemixScreenTest
$player=$null
$worker=$null
$settings=@{}
try {
    if(Get-Process -Name $title -ErrorAction SilentlyContinue){throw 'Close running players before testing'}
    # Neither normal player takes test-mode options. Temporarily mute these
    # launches and keep the restarted game windowed, then restore exact values.
    $key=Get-Item -LiteralPath $screen.Path
    foreach($entry in @{'ac4.mute_h3369456084'=1;'ac4.fullscreen_h384478306'=0}.GetEnumerator()){
        $name=$entry.Key
        if($key.GetValueNames() -contains $name -and $key.GetValueKind($name) -ne 'DWord'){throw 'Unexpected preference type'}
        $settings[$name]=$key.GetValue($name)
        New-ItemProperty -LiteralPath $screen.Path -Name $name -Value $entry.Value -PropertyType DWord -Force | Out-Null
    }
    $log=Join-Path $Output 'previous-player.log'
    $player=Start-Process -FilePath $exe -WindowStyle Hidden -WorkingDirectory $game -PassThru -ArgumentList @(
        '-screen-fullscreen','0','-screen-width','1280','-screen-height','720','-logFile',('"'+$log+'"'))
    $limit=[datetime]::UtcNow.AddSeconds(50)
    do {
        if($player.HasExited -or [datetime]::UtcNow -gt $limit){throw 'Old player did not reach startup'}
        Start-Sleep -Milliseconds 250
    } until((Test-Path -LiteralPath $log) -and
         (Select-String -LiteralPath $log -Pattern '\[remix\] audio gain=0 .*proof=False' -Quiet))
    Start-Sleep -Seconds 2
    if($player.HasExited -or (Select-String -LiteralPath $log -Pattern 'Exception:|Shader error' -Quiet)){
        throw 'Player startup failure'
    }
    Write-Output "Started unchanged v$($old.version) player and updater in the trial folder"
    if($BootOnly) {
        Stop-TrialPlayer $player $exe
        Write-Output 'PASS previous startup and clean exit'
        return
    }
    $work=Join-Path $install ('.ac-update-'+[guid]::NewGuid().ToString('N'))
    $null=[IO.Directory]::CreateDirectory($work)
    $copy=Join-Path $work 'ac_update.exe'
    [IO.File]::Copy($helper,$copy,$false)
    if((Get-FileHash -LiteralPath $copy).Hash -ne (Get-FileHash -LiteralPath $helper).Hash){throw 'Updater copy mismatch'}
    $info=[Diagnostics.ProcessStartInfo]::new($copy,"install $($player.Id) $identity")
    $info.WorkingDirectory=$work
    $info.UseShellExecute=$false
    $info.RedirectStandardInput=$true
    $info.RedirectStandardOutput=$true
    $info.CreateNoWindow=$true
    $worker=[Diagnostics.Process]::Start($info)
    $deadline=[datetime]::UtcNow.AddMinutes(16)
    $received=0
    $verified=$false
    $reported=-1
    while($true) {
        $read=$worker.StandardOutput.ReadLineAsync()
        if([datetime]::UtcNow -gt $deadline -or !$read.Wait(150000)){throw 'Updater timed out'}
        $reply=$read.Result
        if($null -eq $reply){$worker.WaitForExit(5000) | Out-Null;throw "Update exited $($worker.ExitCode)"}
        if($reply -cmatch '^PROGRESS (\d+)$'){
            $received=[long]$Matches[1]
            $bucket=[Math]::Floor(10*$received/$new.size)
            if($bucket -ne $reported){Write-Output "Progress $received / $($new.size)"; $reported=$bucket}
        } elseif($reply -ceq 'VERIFY' -and $received -eq $new.size) {
            $verified=$true
        } elseif($reply -ceq 'READY' -and $verified) {
            $worker.StandardInput.WriteLine('INSTALL')
            $worker.StandardInput.Flush()
            Stop-TrialPlayer $player $exe
            break
        } else { throw "Unexpected update message $reply" }
    }
    if(!$worker.WaitForExit(140000) -or $worker.ExitCode){throw "Update did not commit ($($worker.ExitCode))"}
    if(!(Test-Path -LiteralPath "$work/done") -or (Test-Path -LiteralPath "$work/original") -or
       [IO.File]::ReadAllText("$work/booted") -cne $new.version){throw 'Missing receipt or unresolved backup'}
    $restarted=@(Get-Process -Name $title | Where-Object {$_.Path -eq $exe})
    if($restarted.Count -ne 1 -or $restarted[0].Id -eq $player.Id){throw 'No replacement player'}
    Test-SignedPlayer $Release $install
    foreach($file in $extras){
        if([IO.File]::ReadAllText((Join-Path $install $file)) -cne 'unchanged'){throw "Changed extra file $file"}
    }
    Stop-TrialPlayer $restarted[0] $exe
    Write-Output "PASS v$($old.version) -> v$($new.version) live download, install, launch receipt, $($new.files.Count) files and extras"
} finally {
    try {
        if($worker){
            $worker.StandardInput.Close()
            if(!$worker.HasExited){$null=$worker.WaitForExit(150000)}
            $worker.Dispose()
        }
        foreach($p in Get-Process -Name $title -ErrorAction SilentlyContinue){
            if($p.Path -eq $exe){Stop-TrialPlayer $p $exe}
        }
    } finally {
        try {
            foreach($name in $settings.Keys) {
                if($null -eq $settings[$name]){Remove-ItemProperty -LiteralPath $screen.Path -Name $name}
                else{Set-ItemProperty -LiteralPath $screen.Path -Name $name -Value $settings[$name] -Type DWord}
                if((Get-Item -LiteralPath $screen.Path).GetValue($name) -ne $settings[$name]){throw 'Player preference restore failed'}
            }
        } finally {Exit-RemixScreenTest $screen}
    }
}
