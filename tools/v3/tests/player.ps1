[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Player,
    [Parameter(Mandatory=$true)][string]$Output,
    [ValidateSet('Bosses','Challenge','Signature','Inspect','Arsenal','Strikes','Volley','Powers','Skills','Clip','Showroom','Shop','Menus','Display','Pause','Music','Ranch','Tour','Endless','Field','FrameTime','Startup','Movement')][string]$Case='Field',
    [ValidateRange(0,5)][int]$Map=0,
    [ValidateRange(0,14)][int]$Boss=12,
    [ValidateRange(0,3)][int]$Role=0,
    [ValidateRange(0,7)][int]$Route=7,
    [ValidateRange(0,3)][int]$School=0,
    [ValidateRange(0,2)][int]$Tool=2,
    [ValidateRange(0,3)][int]$Difficulty=0,
    [ValidateRange(0,63)][int]$Mods=61,
    [ValidateRange(1,120)][int]$Seconds=20,
    [ValidateRange(1,99)][int]$Waves=1,
    [string]$Career='',
    [switch]$RecoverBackup,
    [switch]$PreferTactic,
    [switch]$ReleaseCheck,
    [switch]$Silent
)
$ErrorActionPreference='Stop'
$folder=(Resolve-Path -LiteralPath $Player).Path
if(Test-Path -LiteralPath (Join-Path $folder '游戏文件') -PathType Container){ $folder=Join-Path $folder '游戏文件' }
$exe=Join-Path $folder '陈sir Vs 羊问界.exe'
if(!(Test-Path -LiteralPath $exe -PathType Leaf)){ $exe=Join-Path $folder 'angry-chen.exe' }
if(!(Test-Path -LiteralPath $exe -PathType Leaf)){ throw "Missing player $exe" }
if(Test-Path -LiteralPath $Output){throw "Output already exists $Output"}
$target=(New-Item -ItemType Directory -Path $Output -Force).FullName
$log=Join-Path $target 'player.log'
$profile=Join-Path $target 'career-v1.json'
$meta=$null
if(Test-Path -LiteralPath "$folder/version.json") {
    $meta=Get-Content -LiteralPath "$folder/version.json" -Raw -Encoding UTF8 | ConvertFrom-Json
}
$previewProfile=$Case -eq 'Menus' -and !$RecoverBackup -and $meta.channel -like 'preview*' -and
    (Split-Path -Leaf $folder) -ne '游戏文件'
if($RecoverBackup -and !$Career){throw 'Provide a known good -Career file for backup recovery'}
if($Career) {
    if($Case -ne 'Menus'){throw '-Career is only supported with -Case Menus'}
    $inputProfile=(Resolve-Path -LiteralPath $Career).Path
    $known=(Get-FileHash -LiteralPath $inputProfile).Hash
    if($RecoverBackup) {
        Copy-Item -LiteralPath $inputProfile -Destination "$profile.bak"
        # Simulate a torn write only inside the new test directory.
        [IO.File]::WriteAllText($profile,'{"format":1,"runs":')
    } else {
        Copy-Item -LiteralPath $inputProfile -Destination $profile
    }
}
$limit=110
$expected=@()
$extra=switch($Case) {
    'Bosses' {
        $expected=foreach($i in 0..14){"boss-guide-$i";if($i -lt 6){"scene-$i"};foreach($j in 0..2){"boss-$i-$j"}}
        @('-proofBosses','1')
    }
    'Inspect' {
        $expected=if($Role -eq 0){'rest-1','rest-2','rest-0'}else{"rest-$($Role*2+1)";"rest-$($Role*2+2)"}
        @('-proofMode','2','-proofInspect','1')
    }
    'Arsenal' {
        $expected=foreach($g in 0..2){foreach($shot in 'hip','aim','fire','case','view','load','out','in'){"$shot-$g"}}
        if($Role -eq 2){
            $expected=@('hip-1','guard','stagger','fire-1','view-1','hip-2','fire-2','view-2','hip-0','case-0','in-0')
        }
        @('-proofMode','2','-proofArsenal','1')
    }
    'Volley' {
        if($Role -eq 2){ throw 'Volley requires a role with an automatic weapon' }
        $expected=@('loaded','volley','half','low','empty','refilled')
        @('-proofMode','2','-proofVolley','1')
    }
    'Skills' {
        $expected=@('opening','energy','style','ready','skill','skill-late','follow')
        @('-proofMode','2','-proofSkill','1')
    }
    'Powers' {
        $expected=@('opening','core','utility','incoming')
        @('-proofMode','2','-proofSchool',$School)
    }
    'Strikes' {
        $Role=2
        $expected=foreach($step in 0..3){"strike-$step";"follow-$step"}
        @('-proofMode','2','-proofStrikes','1')
    }
    'Clip' {
        @('-proofMode','2','-proofArsenal','1','-proofClip','1','-proofMute','1')
    }
    'Showroom' {
        $expected=foreach($g in 0..2){foreach($m in 0..3){"mod-$g-$m"}}
        $expected+=@('contract-1','contract-2','contract-6')
        $expected+=@(foreach($g in 0..2){foreach($frame in 'shot','eject','tilt','zoom','pan'){"bench-$frame-$g"}})
        @('-proofShowroom','1')
    }
    'Shop' {
        $limit=170
        $expected=@('home','suit-0','suit-1','suit-2','weapon-0','weapon-1','weapon-2','original',
            'gadget-0','gadget-1','gadget-2','confirm','equipped','insufficient','shop-gear','shop-fight','result')
        $expected+=@('suit-3','suit-4','suit-5','back-3','back-4','back-5','alternative','current',
            'weapon-3','weapon-4','weapon-5','gadget-3','gadget-4','gadget-5')
        @('-proofMode','6','-proofShop','1','-proofWaves','1')
    }
    'Menus' {
        $expected=@('gear-5','book-6','book-8','scene-5','config-3','swapped')
        $expected+=@('feedback-0','feedback-5','updates')
        if($ReleaseCheck){$expected+='live-release'}else{$expected+='progress'}
        $expected+=@(0..3 | ForEach-Object {"hero-$_"})
        $expected+=@(0..5 | ForEach-Object {"boss-guide-$_"})
        @('-proofMenus','1')
    }
    'Display' {
        $expected=@('native','confirm','lower','window','restored','home-native')
        @('-proofDisplay','1')
    }
    'Pause' {
        $expected=@('paused','paused-guide','paused-sound','paused-feedback','result','result-feedback')
        @('-proofMode','6','-proofPause','1','-proofWaves','1')
    }
    'Music' { @('-proofMusic','1') }
    'Challenge' {
        $limit=205
        $expected=@('challenge','opening','battle-0','result')
        @('-proofMode','7','-proofBoss',$Boss)
    }
    'Signature' {
        $expected=@('tell','signature','impact')
        if($Boss -eq 0){$expected+=@('gaze','bound')}
        @('-proofMode','7','-proofBoss',$Boss,'-proofSignature','1')
    }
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
    'Movement' { @('-proofMode','2','-proofMotion','1') }
    'Field' {
        $expected=@('battle-0',"field-$Map")
        @('-proofMode','2','-proofShort','1')
    }
    {$_ -in 'FrameTime','Startup'} {
        if($Case -eq 'Startup'){$Seconds=4}
        $limit=$Seconds+50
        @('-proofMode','6','-proofDuration',$Seconds)
    }
}
$width,$height=if($Case -in 'Clip','Inspect'){1280,720}elseif($Case -eq 'Display'){800,450}else{1920,1080}
$options=@('-screen-fullscreen','0','-screen-width',$width,'-screen-height',$height,'-force-d3d11',
    '-logFile',('"'+$log+'"'),'-remixProof',('"'+$target+'"'),'-proofMap',$Map,
    '-proofDifficulty',$Difficulty) + @($extra)
if($PreferTactic){
    if($Case -ne 'Endless' -or $Waves -lt 7){throw 'Use -PreferTactic with Endless and at least 7 waves'}
    $options+=@('-proofTactic','1')
}
if($ReleaseCheck){
    if($Case -ne 'Menus'){throw '-ReleaseCheck requires -Case Menus'}
    $options+=@('-proofCheck','1')
}
if(!$Career){$options+=@('-proofTool',$Tool,'-proofMods',$Mods,'-proofRole',$Role)}
if($previewProfile){$options+=@('-proofPreview','1')}
if($Silent -and $Case -ne 'Clip') {
    if($Case -eq 'Music'){throw 'The scheduled music check needs the 1% test mix'}
    $options+=@('-proofMute','1')
}
. (Join-Path $PSScriptRoot 'display.ps1')
$screenTest=Enter-RemixScreenTest
$p=$null
try {
    $p=Start-Process -FilePath $exe -WorkingDirectory $folder -ArgumentList $options -PassThru -WindowStyle Hidden
    $null=$p.Handle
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
    $issues=@($lines -match 'Exception:|Shader error|ERROR')
    if($RecoverBackup -and $issues.Count -eq 1 -and $issues[0] -match '^\[profile\] JSON parse error:') {
        $issues=@()
    }
    if($p.ExitCode -ne 0 -or $issues.Count -gt 0 -or
        !($lines -match '\[remix\] audio gain=(0|0[.,]01) .*proof=True')) {
        $issues | Select-Object -First 12
        $lines | Where-Object {$_ -match '\[remix\]|\[proof\]'} | Select-Object -Last 8
        throw "Player proof failed with $($p.ExitCode)"
    }
    if($meta -and !($lines -contains "[proof] engine version=$($meta.version) edition=$($meta.version)")) {
        throw 'Engine, compiled game and package versions must match'
    }
    if($previewProfile -and (!($lines -contains '[proof] standalone preview profile ready') -or
        !($lines -contains '[proof] preview import and separate wallet verified') -or
        !(Test-Path -LiteralPath "$target/preview-$($meta.version)/career-v1.json" -PathType Leaf))) {
        throw 'Standalone preview did not isolate the saved game'
    }
    if($Silent -and !($lines -match '\[remix\] audio gain=0 ')){throw 'Player is not muted'}
    foreach($item in $expected) {
        if(!(Test-Path -LiteralPath "$target/$item.png" -PathType Leaf)){throw "Missing frame $item"}
    }
    if($Career) {
        if((Get-FileHash -LiteralPath $profile).Hash -ne $known) {throw 'Profile changed on reload'}
        if($RecoverBackup -and (!($lines -match '\[profile\] recovered backup') -or
            (Get-FileHash -LiteralPath "$profile.bak").Hash -ne $known)) {throw 'Backup was lost'}
        Write-Output "Career roundtrip OK. Recovery=$RecoverBackup ($known)"
    }
    if($Case -eq 'Movement' -and !($lines -match "\[motion\] PASS map=$Map ")){throw 'Missing movement validation'}
    if($Case -eq 'Menus' -and !($lines -match 'rebind swap .* gain cap verified')) {throw 'Configuration checks'}
    if($Case -eq 'Display'){
        $entry=($lines -match '^\[remix\] display startup=800x450 desktop=(\d+x\d+)$')|Select-Object -First 1
        if(!$entry -or !($lines -match 'automatic display rollback seconds=') -or
            !($lines -match ('display confirmed, window, cancel, timeout, native '+$entry.Split('=')[-1]+'$'))){
            throw 'Display recovery or confirmation failed'
        }
    }
    if($Case -eq 'Showroom' -and @($lines -match 'bench action, drag, zoom and reset gun=').Count -ne 3) {
        throw 'Incomplete weapon controls'
    }
    if($Case -eq 'Skills' -and !($lines -match "skill verified role=$Role pulses=")){throw 'Missing skill expiry'}
    if($Case -eq 'Endless'){
        for($i=2;$i -le $Waves+1;$i++){
            if(!($lines -match "draft verified wave=$i ")){throw "Missing draft $i"}
        }
        if($PreferTactic -and !($lines -match 'draft verified wave=8 cards=6 tactic=[0-5]$')){throw 'Missing single wave tactic'}
    }
    if($Case -eq 'Signature' -and !($lines -match "signature complete id=$Boss ")) {throw 'Missing cast'}
    if($Case -eq 'Challenge') {
        $saved=Get-Content -LiteralPath $profile -Raw -Encoding UTF8 | ConvertFrom-Json
        if($saved.defeated[$Boss] -lt 1 -or !($lines -match "mode=Challenge .*boss=$Boss$")) {throw 'Challenge result missing'}
        if($Boss -ge 12 -and $Role -ne 2 -and !($lines -match 'chains=[234] links=24')) {throw 'No split observed'}
    }
    if($Case -in 'Challenge','Ranch','Tour','Endless','Pause','FrameTime','Startup','Shop' -and !($lines -match 'career readback=True')) {
        throw 'Missing career readback'
    }
    if($Case -eq 'Shop' -and (!($lines -match 'shop purchases and rollback verified') -or
        !($lines -match '1323 kits, 30 products and free switching verified') -or
        !($lines -match 'shop gadget activated id=[1456] remaining=1') -or
        !($lines -match 'shop playthrough passed') -or !($lines -match "loadout=True role=$Role "))) {
        throw 'Incomplete shop verification'
    }
    if($Case -eq 'Menus' -and !($lines -match 'feedback draft checked from Home')){throw 'Home feedback'}
    if($Case -eq 'Pause' -and (!($lines -match 'feedback draft checked from Pause') -or !($lines -match 'feedback draft checked from End'))){throw 'Pause and end feedback'}
    if($Case -eq 'Music' -and @($lines -match 'two stems started').Count -ne 6){throw 'Missing music test'}
    $shells=if($Role -eq 2){1}else{3}
    if($Case -eq 'Arsenal' -and !($lines -match "arsenal complete shells=$shells shots=3")){throw 'Ejection count'}
    if($Case -eq 'Menus' -and !($lines -match 'legacy gear, independent roles, unlock and backup verified')) {throw 'Career validation'}
    if(!$Career -and $Case -in 'Arsenal','Pause','Ranch','Tour','Endless','FrameTime' -and
        !($lines -match "loadout=True role=$Role ")){throw 'Role selection'}
    if($Case -eq 'Inspect') {
        foreach($item in $expected) {
            $id=$item.Split('-')[1]
            foreach($check in 'full','quick'){
                $frames=Get-ChildItem -LiteralPath $target -Filter "inspect-$id-$check-*.jpg"
                $quick=$check -eq 'quick'
                if($frames.Count -lt 9 -or !($lines -match "inspected weapon=$id quick=$quick ")){throw "Inspection $id $check incomplete"}
            }
            if(!($lines -match "interrupted weapon=$id$")){throw "Inspection $id was not interrupted"}
        }
    }
    if($Case -eq 'Volley' -and !($lines -match 'volley complete gun=[138] shots=[1-9]')){
        throw 'Missing automatic fire and reload cycle'
    }
    if($Case -eq 'Strikes' -and (!($lines -match 'three straight cuts and hammer complete hits=[1-9]') -or
        !($lines -match 'straight mesh frames=\d+,\d+,\d+ maxDriftMeters='))){
        throw 'Melee hit or swing missing'
    }
    if($Case -eq 'Clip') {
        $captured=@(Get-ChildItem -LiteralPath $target -Filter 'frame-*.jpg')
        $counts=if($Role -eq 2){'arsenal complete shells=1 shots=3$'}else{'arsenal complete shells=(\d+) shots=\1$'}
        if($captured.Count -lt 300 -or !($lines -match '\[remix\] audio gain=0 ') -or
            !($lines -match $counts)){throw 'Clip capture incomplete'}
        Write-Output "Captured $($captured.Count) frames at 30 Hz in $target"
    }
    if($Case -eq 'Menus' -and !($lines -match 'default slots, legacy upgrade and custom bindings verified')){throw 'Legacy keybindings'}
    if($Case -eq 'Pause' -and !($lines -match "current boss guide returned to pause map=$Map")){throw 'Pause guide'}
    if($Case -eq 'Pause' -and !($lines -match 'pause freeze ticks=')){throw 'Pause clock'}
    if($Case -in 'FrameTime','Startup') {
        $frames=Import-Csv -LiteralPath "$target/playback.csv"
        $last=$frames[-1]
        if(!($lines -match 'screen=1920x1080 .*screenshotRenders=0') -or
            !($lines -match 'result=Evacuated') -or [long]$last.playedTicks -lt 50*$Seconds -or
            [long]$last.rssBytes -le 0 -or [long]$last.peakPacket -gt 1200 -or
            [long]$last.reconnects -ne 0 -or [long]$last.fightFrames -le 0 -or
            @(Get-ChildItem -LiteralPath $target -Filter '*.png').Count) { throw 'Incomplete frame timing data' }
        $last|ConvertTo-Json|Write-Output
        if($Case -eq 'FrameTime' -and ([long]$last.p95us -gt 20000 -or [long]$last.p99us -gt 33000)){throw 'Frame budget missed'}
    }
    $lines|Where-Object {$_ -match '\[proof\]|\[metrics\] result='}|Select-Object -Last 4
    Write-Output "REMIX $Case PASS"
} finally {
    try {
        if($p) {
            if(!$p.HasExited) { $p.Kill(); $null=$p.WaitForExit(5000) }
            $p.Dispose()
        }
    } finally { Exit-RemixScreenTest $screenTest }
}
