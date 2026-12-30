[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Player,
    [Parameter(Mandatory=$true)][string]$Output,
    [ValidateSet(2,4,6,8)][int]$Players=8,
    [ValidateRange(0,1)][int]$Map=0,
    [switch]$Timing,
    [switch]$Draw,
    [switch]$Loss,
    [switch]$Traversal,
    [switch]$Images,
    [switch]$Online,
    [switch]$Reconnect
)
$ErrorActionPreference='Stop'
if($Online -and ($Timing -or $Loss -or $Traversal -or $Draw)){throw 'Online tests run regular matches only'}
if($Loss -and $Timing){throw 'Apply loss to a match with all Windows players'}
if($Draw -and ($Timing -or $Traversal)){throw 'Draw requires a normal two-round test'}
if($Traversal -and ($Players -ne 2 -or $Reconnect -or $Timing)){throw 'Traversal requires two clients'}
if($Timing -and ($Players -ne 8 -or $Images -or $Reconnect)){throw 'Timing requires 8 seats without screenshots or outages'}
$folder=(Resolve-Path -LiteralPath $Player).Path
$exe=Join-Path $folder '陈sir Vs 羊问界.exe'
$server=Join-Path $folder 'ac_server.exe'
if(Test-Path -LiteralPath $Output){throw "Existing output $Output"}
$root=(New-Item -ItemType Directory -Path $Output -Force).FullName
$processes=@()
$service=$null
$links=$null
$load=$null
function Wait-DuelFile([string]$File,[Diagnostics.Process]$Owner) {
    $until=[datetime]::UtcNow.AddSeconds(48)
    do {
        if($Owner.HasExited -or [datetime]::UtcNow -gt $until){throw "Missing $File"}
        if(Test-Path -LiteralPath $File) {
            $line=Get-Content -LiteralPath $File -TotalCount 1
            if($line){return $line}
        }
        Start-Sleep -Milliseconds 75
    } while($true)
}
. (Join-Path $PSScriptRoot 'display.ps1')
$screen=Enter-RemixScreenTest
try {
    $port=0
    if($Online) {
        if(!(Test-Path -LiteralPath "$folder/online.cfg" -PathType Leaf)){throw 'Missing public server configuration'}
    } else {
        $greeting=Join-Path $root 'server.log'
        $service=Start-Process -FilePath $server -ArgumentList '--v3 --loopback --udp-port=0' -WindowStyle Hidden -PassThru -WorkingDirectory $folder -RedirectStandardOutput $greeting
        $hello=Wait-DuelFile $greeting $service
        if($hello -notmatch '^AC4 (\d+) [0-9a-f]{8}$'){throw "Bad greeting $hello"}
        $port=$Matches[1]
    }
    if($Loss) {
        if(!('Ac.Tests.DuelLinks' -as [type])) {Add-Type -Path (Join-Path $PSScriptRoot 'DuelLink.cs')}
        $links=[Ac.Tests.DuelLinks]::new($port,$Players)
    }
    $code=0
    $renders=if($Timing){1}else{$Players}
    for($i=0;$i -lt $renders;$i++) {
        $path=(New-Item -ItemType Directory -Path (Join-Path $root "seat-$i")).FullName
        $connect=if($Loss){$links.Port($i)}else{$port}
        $width=if($Timing){1920}elseif($i -eq 0){1280}else{800}
        $height=[int]($width*9/16)
        $options=@('-screen-fullscreen','0','-screen-width',$width,'-screen-height',$height,
            '-force-d3d11','-logFile',('"'+$path+'\player.log"'),'-remixProof',('"'+$path+'"'),
            '-proofRoom',$code,'-proofSeat',$i,'-proofMap',$Map,
            '-proofSize',$Players,'-proofMute',1,'-proofDuel',1)
        if($Online){$options+=@('-proofOnline',1)}
        else{$options+=@('-acserver',"127.0.0.1:$connect",'-proofParty',$connect)}
        if($Images -and $i -eq 0){$options+=@('-proofImages',1)}
        if($Traversal){$options+=@('-proofTravel',1)}
        if($Draw){$options+=@('-proofDraw',1)}
        if($Timing){$options+=@('-proofTiming',1)}
        if($Reconnect -and $i -eq ($Players-1)){$options+=@('-proofDrop',1)}
        $p=Start-Process -FilePath $exe -ArgumentList $options -WindowStyle Hidden -WorkingDirectory $folder -PassThru
        $null=$p.Handle
        $processes+=$p
        $joined=Wait-DuelFile (Join-Path $path 'room.txt') $p
        if($joined -notmatch '^[1-9]\d{3}$' -or ($i -and $joined -ne $code)){throw 'Room mismatch'}
        $code=$joined
        Write-Output "Duel client $i joined with PID $($p.Id)"
    }
    if($Timing) {
        $run=Join-Path $PSScriptRoot 'versus.ps1'
        $opts=@('-NoProfile','-ExecutionPolicy','Bypass','-File',('"'+$run+'"'),'-Server',('"'+$server+'"'),'-Port',$port,'-Code',$code)
        $load=Start-Process -FilePath (Get-Process -Id $PID).Path -ArgumentList $opts -PassThru -WindowStyle Hidden -RedirectStandardOutput (Join-Path $root 'load.log') -RedirectStandardError (Join-Path $root 'load-error.log')
        $null=$load.Handle
    }
    $until=[datetime]::UtcNow.AddSeconds($(if($Timing){145}else{750}))
    do {
        if($links){$links.Check()}
        if(($service -and $service.HasExited) -or [datetime]::UtcNow -gt $until){throw 'Duel timeout or server stopped'}
        if($load -and $load.HasExited -and $load.ExitCode -ne 0){throw "Load clients failed. See $root"}
        $left=0
        foreach($p in $processes) {
            if(!$p.HasExited){$left++}
            elseif($p.ExitCode -ne 0){throw "Player $($p.Id) exit=$($p.ExitCode). See $root"}
        }
        Start-Sleep -Milliseconds 200
    } while($left)
    if($load -and (!$load.WaitForExit(6000) -or $load.ExitCode -ne 0)){ throw 'Load clients did not finish cleanly' }
    $first=$null
    for($i=0;$i -lt $renders;$i++) {
        $lines=Get-Content -LiteralPath "$root/seat-$i/player.log" -Encoding UTF8
        if(!($lines -match "\[duel\] online server=$($Online.IsPresent)")){throw "Unexpected transport for seat $i"}
        if(!($lines -match '\[duel\] PASS') -or $lines -match 'Exception:|Shader error|Failed to create|IndexOutOfRange'){throw "Bad player log $i"}
        if($Traversal){$lines|Where-Object {$_ -match '\[motion\]|PASS traversal'};continue}
        if($Timing){Get-Content "$root/seat-$i/timing.txt";continue}
        $scores=@($lines|ForEach-Object {if($_ -match '\[duel\] result (\d+-\d+ mvp=-?\d+ run=\d+)'){ $Matches[1] }})
        if($Draw -and !($lines -match '\[duel\] full draw seconds=')){throw "No verified draw $i"}
        if($scores.Count -ne 2){throw "Missing match $i"}
        if($i -eq 0){$first=$scores -join ' / '}
        elseif($first -ne ($scores -join ' / ')){throw "Scoreboard mismatch $i"}
    }
    if($links){Write-Output $links.Report()}
    Write-Output "PVP PLAYER PASS clients=$renders seats=$Players map=$Map $first online=$($Online.IsPresent)"
} finally {
    if($links){$links.Dispose()}
    foreach($p in $processes+@($load,$service)) {
        if($p -and !$p.HasExited){$p.Kill();$p.WaitForExit()}
        if($p){$p.Dispose()}
    }
    Exit-RemixScreenTest $screen
}
