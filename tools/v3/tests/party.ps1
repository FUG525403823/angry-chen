[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Player,
    [Parameter(Mandatory=$true)][string]$Output,
    [ValidateSet('Endless','Tour','Ranch','Challenge')][string]$Mode = 'Endless',
    [ValidateRange(0,14)][int]$Boss = 12,
    [ValidateRange(0,7)][int]$Route = 7,
    [ValidateRange(0,5)][int]$Map = 0,
    [ValidateRange(0,3)][int]$Difficulty = 0,
    [ValidateRange(2,4)][int]$Players = 4,
    [switch]$MixedRoles,
    [switch]$Shop,
    [ValidateRange(1,10)][int]$Waves=1,
    [switch]$HostLeaves,
    [switch]$Circuit,
    [switch]$Reconnect,
    [switch]$Online
)
$ErrorActionPreference='Stop'
if($Circuit -and ($Players -ne 2 -or $HostLeaves -or $Mode -eq 'Tour')){
    throw 'Circuit needs two players, no host departure and Ranch or Endless mode'
}
$folder=(Resolve-Path -LiteralPath $Player).Path
if(Test-Path -LiteralPath (Join-Path $folder '游戏文件') -PathType Container){ $folder=Join-Path $folder '游戏文件' }
$exe=Join-Path $folder '陈sir Vs 羊问界.exe'
if(!(Test-Path -LiteralPath $exe -PathType Leaf)){ $exe=Join-Path $folder 'angry-chen.exe' }
$server=Join-Path $folder 'ac_server.exe'
foreach($path in @($exe,$server)) {
    if(!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "File not found $path" }
}
if(Test-Path -LiteralPath $Output) { throw "Output already exists $Output" }
$root=(New-Item -ItemType Directory -Path $Output -Force).FullName
$processes=@()
$service=$null
$modeId=@{ Endless=6; Tour=1; Ranch=0; Challenge=7 }[$Mode]
$again=if($Mode -in 'Endless','Challenge' -or $Circuit){1}else{0}
$cut=if($Mode -eq 'Tour' -or $Reconnect){1}else{0}
$limit=if($Mode -eq 'Endless'){265}elseif($Mode -eq 'Ranch'){485}else{1350}
if($Mode -eq 'Endless') { $limit+=($Waves-1)*260 }
if($Circuit){$limit=4*$limit}
function Wait-RoomFile([string]$Path, [Diagnostics.Process]$Owner) {
    $timeout=[datetime]::UtcNow.AddSeconds(32)
    do {
        if($Owner.HasExited -or [datetime]::UtcNow -gt $timeout){ throw "No room announcement at $Path" }
        Start-Sleep -Milliseconds 100
        if(Test-Path -LiteralPath $Path) {
            $value=Get-Content -LiteralPath $Path -Encoding utf8 -TotalCount 1
            if($value){ return $value }
        }
    } while($true)
}
. (Join-Path $PSScriptRoot 'display.ps1')
$screenTest=Enter-RemixScreenTest
$until=[datetime]::UtcNow.AddSeconds($limit)
try {
    if($Online) {
        if(!(Test-Path -LiteralPath "$folder/online.cfg" -PathType Leaf)){throw 'Missing public server configuration'}
        $port=0
    } else {
        $hello=Join-Path $root 'server.log'
        $service=Start-Process -FilePath $server -ArgumentList @('--v3','--loopback','--udp-port=0') -WindowStyle Hidden -WorkingDirectory $folder -PassThru -RedirectStandardOutput $hello
        $line=Wait-RoomFile $hello $service
        if($line -notmatch '^AC4 (\d+) [0-9a-f]{8}$') { throw "Bad server greeting $line" }
        $port=$Matches[1]
    }
    $code='0'
    for($i=0;$i -lt $Players;$i++) {
        $target=(New-Item -ItemType Directory -Path (Join-Path $root "seat-$i")).FullName
        $log=Join-Path $target 'player.log'
        $drop=if($i -eq ($Players-1)){$cut}else{0}
        $role=if($MixedRoles){$i}else{0}
        $mods=@(61,18,24,4)[$i]
        $tool=@(2,0,1,2)[$i]
        $options=@('-screen-fullscreen','0','-screen-width','1280','-screen-height','720',
            '-force-d3d11','-logFile',('"'+$log+'"'),'-remixProof',('"'+$target+'"'),
            '-proofCircuit',[int]$Circuit.IsPresent,'-proofLeaveHost',[int]$HostLeaves.IsPresent,'-proofParty',$port,'-proofSize',$Players,'-proofOnline',[int]$Online.IsPresent,'-proofRoom',$code,'-proofSeat',$i,'-proofMute','1',
            '-proofMode',$modeId,'-proofBoss',$Boss,'-proofMap',$Map,'-proofRoute',$Route,'-proofDifficulty',$Difficulty,
            '-proofMods',$mods,'-proofTool',$tool,'-proofRole',$role,'-proofWaves',$Waves,'-proofAgain',$again,'-proofDrop',$drop)
        if($Shop){$options+=@('-proofPartyShop','1')}
        $p=Start-Process -FilePath $exe -WorkingDirectory $folder -ArgumentList $options -WindowStyle Hidden -PassThru
        $null=$p.Handle
        $processes+=$p
        $joined=Wait-RoomFile (Join-Path $target 'room.txt') $p
        if($joined -notmatch '^[1-9]\d{3}$' -or ($i -gt 0 -and $joined -ne $code)) { throw "Invalid room $joined" }
        $code=$joined
        Write-Host "Seat $i joined, child $($p.Id)"
    }
    do {
        if(($service -and $service.HasExited) -or [datetime]::UtcNow -gt $until) { throw 'Service stopped or proof timeout' }
        $playing=0
        foreach($p in $processes) {
            if(!$p.HasExited){$playing++}
            elseif($p.ExitCode -ne 0) { throw "Player $($p.Id) failed with $($p.ExitCode). See $root" }
        }
        if($playing){Start-Sleep -Milliseconds 500}
    } while($playing)
    $score=$null
    $finalRun=if($Circuit){1}else{1+$again}
    $runs=if($Circuit){4}else{1+$again}
    $finalSize=if($HostLeaves -and $again){$Players-1}else{$Players}
    for($i=0;$i -lt $Players;$i++) {
        $log=Get-Content -LiteralPath (Join-Path $root "seat-$i/player.log") -Encoding utf8
        if(!($log -match "online server=$($Online.IsPresent)") -or !($log -match '\[remix\] audio gain=0 ') -or
            ($log -match 'Exception:|Shader error|ERROR')) { throw "Seat $i client failed" }
        if($HostLeaves -and $i -eq 0) {
            if(!($log -match 'host leaving fight played=')){throw 'Expected host to leave in battle'}
            Write-Output 'Original host left in battle'
            continue
        }
        if($HostLeaves -and (!($log -match 'host handed over in fight to slot=1 ') -or
            !(Test-Path -LiteralPath "$root/seat-$i/handover.png"))) { throw "Seat $i missed host transfer" }
        $row=$log|Where-Object {$_ -match "\[proof\] party=True slot=$i team=$finalSize run=$finalRun "}
        if(!$row -or !($log -match '\[proof\] career readback=True')) { throw "Seat $i proof incomplete" }
        foreach($shot in @('network','lobby','squad','result')) {
            if(!(Test-Path -LiteralPath "$root/seat-$i/$shot.png" -PathType Leaf)){throw "Seat $i missing $shot"}
        }
        if($again -and (!($log -match 'unanimous replay requested') -or
            !(Test-Path -LiteralPath "$root/seat-$i/result-2.png" -PathType Leaf))) {throw "Seat $i replay failed"}
        if($i -eq ($Players-1) -and $cut) {
            $instance=if($Mode -eq 'Tour'){3}else{1}
            if(!($log -match "\[proof\] caught up instance=$instance .*slot=$i")){throw 'Session resume failed'}
        }
        $profile=Get-Content -LiteralPath (Join-Path $root "seat-$i/career-v1.json") -Encoding utf8 -Raw|ConvertFrom-Json
        if($null -eq $score){$score=$profile.highScore}
        if($Circuit){
            if(!($log -match 'left after three matches') -or ($log -match 'recovering=True|offlineMask=[1-9]') -or
               @($log -match 'settings synced mode=').Count -ne 3 -or @($log -match 'career readback=True').Count -ne 4){
                throw "Seat $i failed lobby/recreate continuity"
            }
            foreach($shot in @('lobby-changed','result-3','lobby-new')){
                if(!(Test-Path -LiteralPath "$root/seat-$i/$shot.png")){throw "Seat $i missing $shot"}
            }
        }
        $role=if($MixedRoles){$i}else{0}
        $prior=if($role -eq 3){1}else{0}
        if($Shop -and (@($log -match 'shop team verified run=').Count -ne $runs -or
            !$profile.kits[$role] -or !$profile.gadgets -or !$profile.weapons -or !$profile.suits)){
            throw "Seat $i missing equipment, gadget refill or teammate replication"
        }
        if($profile.role -ne $role -or !($log -match "loadout=True role=$role ")){throw "Missing hero $role"}
        if($Mode -eq 'Challenge' -and !$Circuit) {
            if($profile.defeated[$Boss] -ne $runs){throw "Seat $i challenge rewards"}
            if($Boss -ge 12 -and !($log -match 'chains=[234] links=24')){throw "Seat $i never saw the split"}
        }
        if($Mode -eq 'Endless' -and $Waves -ge 5 -and ($profile.defeated[$Map] -lt 1 -or
            !(Test-Path -LiteralPath "$root/seat-$i/shield-4.png"))){throw "Seat $i missed the boss"}
        if($profile.runs -ne ($runs+$prior) -or $profile.wins -ne ($runs+$prior) -or $profile.highScore -ne $score) { throw "Seat $i career mismatch" }
        Write-Output $row
    }
    Write-Output "REMIX party PASS $Mode, $Players players, high score $score. Evidence $root"
} finally {
    try {
        foreach($p in $processes + @($service)) {
            if($null -ne $p) {
                if(!$p.HasExited){$p.Kill();$null=$p.WaitForExit(5000)}
                $p.Dispose()
            }
        }
    } finally { Exit-RemixScreenTest $screenTest }
}
