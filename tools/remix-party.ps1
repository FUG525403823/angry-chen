[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Player,
    [Parameter(Mandatory=$true)][string]$Output,
    [ValidateSet('Endless','Tour','Ranch')][string]$Mode = 'Endless',
    [ValidateRange(0,7)][int]$Route = 7,
    [ValidateRange(0,5)][int]$Map = 0,
    [ValidateRange(0,3)][int]$Difficulty = 0,
    [ValidateRange(2,4)][int]$Players = 4,
    [switch]$Friends
)
$ErrorActionPreference='Stop'
$folder=(Resolve-Path -LiteralPath $Player).Path
$exe=Join-Path $folder 'angry-chen.exe'
$server=Join-Path $folder 'ac_server.exe'
foreach($path in @($exe,$server)) {
    if(!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "File not found $path" }
}
if(Test-Path -LiteralPath $Output) { throw "Output already exists $Output" }
$root=(New-Item -ItemType Directory -Path $Output -Force).FullName
$processes=@()
$service=$null
$modeId=@{ Endless=6; Tour=1; Ranch=0 }[$Mode]
$again=if($Mode -eq 'Endless'){1}else{0}
$cut=if($Mode -eq 'Tour'){1}else{0}
$limit=if($Mode -eq 'Endless'){265}elseif($Mode -eq 'Ranch'){485}else{1350}
$until=[datetime]::UtcNow.AddSeconds($limit)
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
try {
    if($Friends) {
        if(!(Test-Path -LiteralPath "$folder/friends.acinvite" -PathType Leaf)){throw 'Missing private invitation'}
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
        $mods=@(61,18,24,4)[$i]
        $tool=@(2,0,1,2)[$i]
        $options=@('-screen-fullscreen','0','-screen-width','1280','-screen-height','720',
            '-force-d3d11','-logFile',('"'+$log+'"'),'-remixProof',('"'+$target+'"'),
            '-proofParty',$port,'-proofSize',$Players,'-proofFriends',[int]$Friends.IsPresent,'-proofRoom',$code,'-proofSeat',$i,'-proofMute','1',
            '-proofMode',$modeId,'-proofMap',$Map,'-proofRoute',$Route,'-proofDifficulty',$Difficulty,
            '-proofMods',$mods,'-proofTool',$tool,'-proofWaves','1','-proofAgain',$again,'-proofDrop',$drop)
        $p=Start-Process -FilePath $exe -WorkingDirectory $folder -ArgumentList $options -WindowStyle Hidden -PassThru
        $null=$p.Handle
        $processes+=$p
        $joined=Wait-RoomFile (Join-Path $target 'room.txt') $p
        if($joined -notmatch '^[1-9]\d{3}$' -or ($i -gt 0 -and $joined -ne $code)) { throw "Invalid room $joined" }
        $code=$joined
        Write-Host "Seat $i room $joined child $($p.Id)"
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
    for($i=0;$i -lt $Players;$i++) {
        $log=Get-Content -LiteralPath (Join-Path $root "seat-$i/player.log") -Encoding utf8
        $row=$log|Where-Object {$_ -match "\[proof\] party=True slot=$i team=$Players run=$($again+1) "}
        if(!$row -or !($log -match '\[remix\] audio gain=0 ') -or ($log -match 'Exception:|Shader error|ERROR') -or
            !($log -match '\[proof\] career readback=True')) { throw "Seat $i proof incomplete" }
        if(!($log -match "friend server=$($Friends.IsPresent)")) {throw 'Unexpected transport'}
        foreach($shot in @('network','lobby','squad','result')) {
            if(!(Test-Path -LiteralPath "$root/seat-$i/$shot.png" -PathType Leaf)){throw "Seat $i missing $shot"}
        }
        if($again -and (!($log -match 'unanimous replay requested') -or
            !(Test-Path -LiteralPath "$root/seat-$i/result-2.png" -PathType Leaf))) {throw "Seat $i replay failed"}
        if($i -eq ($Players-1) -and $cut -and !($log -match '\[proof\] caught up instance=3 ')) { throw 'Map resume failed' }
        $profile=Get-Content -LiteralPath (Join-Path $root "seat-$i/career-v1.json") -Encoding utf8 -Raw|ConvertFrom-Json
        if($i -eq 0){$score=$profile.highScore}
        if($profile.runs -ne 1+$again -or $profile.wins -ne 1+$again -or $profile.highScore -ne $score) { throw "Seat $i career mismatch" }
        Write-Output $row
    }
    Write-Output "REMIX party PASS $Mode, $Players players, high score $score. Evidence $root"
} finally {
    foreach($p in $processes + @($service)) {
        if($null -ne $p) {
            if(!$p.HasExited){$p.Kill();$null=$p.WaitForExit(5000)}
            $p.Dispose()
        }
    }
}
