[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Player,
    [Parameter(Mandatory=$true)][string]$Output,
    [ValidateSet('Arsenal','Showroom','Menus','Pause','Music','Ranch','Tour','Endless','Soak')][string]$Case='Arsenal',
    [ValidateRange(0,5)][int]$Map=0,
    [ValidateRange(0,7)][int]$Route=7,
    [ValidateRange(0,3)][int]$Difficulty=0,
    [ValidateRange(0,63)][int]$Mods=61,
    [ValidateRange(1,7200)][int]$Seconds=3600,
    [ValidateRange(1,99)][int]$Waves=1
)
$ErrorActionPreference='Stop'
$folder=(Resolve-Path -LiteralPath $Player).Path
$exe=Join-Path $folder 'angry-chen.exe'
if(!(Test-Path -LiteralPath $exe -PathType Leaf)){ throw "Missing player $exe" }
if(Test-Path -LiteralPath $Output){throw "Output already exists $Output"}
$target=(New-Item -ItemType Directory -Path $Output -Force).FullName
$log=Join-Path $target 'player.log'
$limit=110
$expected=@()
$extra=switch($Case) {
    'Arsenal' {
        $expected=foreach($g in 0..2){foreach($shot in 'hip','aim','fire','view','load'){"$shot-$g"}}
        @('-proofMode','2','-proofArsenal','1')
    }
    'Showroom' {
        $expected=foreach($g in 0..2){foreach($m in 0..3){"mod-$g-$m"}}
        @('-proofShowroom','1')
    }
    'Menus' {
        $expected=@('gear-5','book-6','scene-5','config-3','swapped')
        @('-proofMenus','1')
    }
    'Pause' {
        $expected=@('paused','paused-sound','result')
        @('-proofMode','6','-proofPause','1','-proofWaves','1')
    }
    'Music' { @('-proofMusic','1') }
    'Ranch' {
        $limit=430
        $expected=@('battle-0','draft-0','battle-1','result')
        @('-proofMode','0')
    }
    'Tour' {
        $limit=1360
        $expected=@('vote-0','vote-1','vote-2','delivery','battle-5','result')
        @('-proofMode','1','-proofRoute',$Route)
    }
    'Endless' {
        $limit=150*$Waves+60
        $expected=@('result')
        @('-proofMode','6','-proofWaves',$Waves)
    }
    'Soak' {
        $limit=$Seconds+320
        @('-proofMode','6','-proofDuration',$Seconds)
    }
}
$options=@('-screen-fullscreen','0','-screen-width','1920','-screen-height','1080','-force-d3d11',
    '-logFile',('"'+$log+'"'),'-remixProof',('"'+$target+'"'),'-proofMap',$Map,
    '-proofDifficulty',$Difficulty,'-proofTool','2','-proofMods',$Mods) + @($extra)
$p=Start-Process -FilePath $exe -WorkingDirectory $folder -ArgumentList $options -PassThru -WindowStyle Hidden
$null=$p.Handle
try {
    Write-Host "Running $Case in $target (pid $($p.Id))"
    $end=[DateTime]::UtcNow.AddSeconds($limit)
    $trace=Join-Path $target 'process.csv'
    $columns='utc,pid,rss,private,peakRss,handles,threads'
    [IO.File]::WriteAllText($trace,$columns+[Environment]::NewLine)
    do {
        if([DateTime]::UtcNow -gt $end) {throw "Timeout after $limit seconds"}
        $p.Refresh()
        if(!$p.HasExited) {
            $row=([DateTime]::UtcNow.ToString('o'),$p.Id,$p.WorkingSet64,$p.PrivateMemorySize64,$p.PeakWorkingSet64,$p.HandleCount,$p.Threads.Count) -join ','
            [IO.File]::AppendAllText($trace,$row+[Environment]::NewLine)
        }
    } while(!$p.WaitForExit(30000))
    $lines=Get-Content -LiteralPath $log -Encoding utf8
    if($p.ExitCode -ne 0 -or ($lines -match 'Exception:|Shader error|ERROR') -or
        !($lines -match '\[remix\] audio gain=(0|0[.,]01) .*proof=True')) {
        $lines|Select-Object -Last 18
        throw "Player proof failed with $($p.ExitCode)"
    }
    foreach($item in $expected) {
        if(!(Test-Path -LiteralPath "$target/$item.png" -PathType Leaf)){throw "Missing frame $item"}
    }
    if($Case -eq 'Music' -and @($lines -match 'two stems started').Count -ne 6){throw 'Missing music test'}
    if($Case -eq 'Arsenal' -and !($lines -match 'arsenal complete shells=3')){throw 'Ejection count'}
    if($Case -eq 'Pause' -and !($lines -match 'pause freeze ticks=')){throw 'Pause clock'}
    if($Case -eq 'Soak') {
        $frames=Import-Csv -LiteralPath "$target/playback.csv"
        $last=$frames[-1]
        if(!($lines -match 'screen=1920x1080 .*screenshotRenders=0') -or
            !($lines -match 'result=Evacuated') -or [long]$last.playedTicks -lt 50*$Seconds -or
            [long]$last.rssBytes -le 0 -or [long]$last.peakPacket -gt 1200 -or
            [long]$last.reconnects -ne 0 -or [long]$last.fightFrames -le 0 -or
            @(Get-ChildItem -LiteralPath $target -Filter '*.png').Count) { throw 'Incomplete soak metrics' }
        $last|ConvertTo-Json|Write-Output
        if([long]$last.p95us -gt 20000 -or [long]$last.p99us -gt 33000){throw 'Frame budget missed'}
    }
    $lines|Where-Object {$_ -match '\[proof\]|\[metrics\] result='}|Select-Object -Last 4
    Write-Output "REMIX $Case PASS"
} finally {
    if(!$p.HasExited) { $p.Kill(); $null=$p.WaitForExit(5000) }
    $p.Dispose()
}
