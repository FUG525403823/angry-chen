[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Folder,
    [Parameter(Mandatory=$true)][string]$OnlineConfig,
    [Parameter(Mandatory=$true)][string]$Server,
    [Parameter(Mandatory=$true)][string]$Commit,
    [Parameter(Mandatory=$true)][string]$BuildTime,
    [switch]$Development,
    [switch]$Release
)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$folder=(Resolve-Path -LiteralPath $Folder).Path
$stage=Join-Path $folder 'stage'
$player=Join-Path $folder 'player'
$data=Join-Path $stage 'angry-chen_Data'
$source=Join-Path $folder 'src/client'
$contents=Get-Content -LiteralPath "$source/Assets/Scripts/Boot/Remix/Data/Content.g.cs" -Raw -Encoding utf8
$id=([regex]'Content = 0x([0-9a-f]{8})u').Match($contents).Groups[1].Value
$protocol=([regex]'Protocol = (\d+)').Match($contents).Groups[1].Value
$engine=([regex]'m_EditorVersion:\s*(\S+)').Match((Get-Content "$source/ProjectSettings/ProjectVersion.txt" -Raw)).Groups[1].Value
if(!$id -or $protocol -ne '4' -or !$engine -or $Commit -notmatch '^[0-9a-f]{40}(-local)?$') {throw 'Bad build metadata'}
if($Release -and ($Development -or $Commit.EndsWith('-local'))){throw 'Release snapshot required'}
$kind=if($Release){'release'}elseif($Development){'dev'}else{'preview'}
if($Commit.EndsWith('-local')){$kind+='-local'}
if(Test-Path -LiteralPath $player){throw 'Refusing to overwrite an earlier build'}
$title=[IO.File]::ReadAllLines("$data/app.info",[Text.Encoding]::UTF8)[1].Trim()
$intro=[IO.File]::ReadAllText("$root/docs/v3/play.md")
if($title -cne '陈sir Vs 羊问界' -or !$intro.StartsWith("# $title")) { throw 'Unexpected player title' }
$settings=[IO.File]::ReadAllLines($OnlineConfig)
if((Split-Path -Leaf $OnlineConfig) -ne 'online.cfg' -or $settings.Count -ne 2 -or
    $settings[0] -notmatch '^(\d{1,3}\.){3}\d{1,3}:\d{1,5}$' -or
    [Convert]::FromBase64String($settings[1]).Length -ne 32) { throw 'Invalid online configuration' }
$parts=$settings[0].Split(':')
if([int]$parts[1] -lt 1 -or [int]$parts[1] -gt 65535 -or
    [Net.IPAddress]::Parse($parts[0]).AddressFamily -ne 'InterNetwork') { throw 'Invalid game endpoint' }
$null=New-Item -ItemType Directory -Path $player
# Copy only runtime components. Rename the engine executable and data directory together.
$runtime=[ordered]@{
    'angry-chen.exe'="$title.exe"; 'angry-chen_Data'="$($title)_Data"
    'MonoBleedingEdge'='MonoBleedingEdge'; 'TuanjiePlayer.dll'='TuanjiePlayer.dll'
    'TuanjieCrashHandler64.exe'='TuanjieCrashHandler64.exe'
}
foreach($item in $runtime.Keys) {
    $file=Join-Path $stage $item
    if(!(Test-Path -LiteralPath $file)){throw "Missing runtime component $item"}
    Copy-Item -LiteralPath $file -Destination (Join-Path $player $runtime[$item]) -Recurse
}
Copy-Item -LiteralPath $Server -Destination (Join-Path $player 'ac_server.exe')
& "$PSScriptRoot/updater/build.ps1" -Output "$player/ac_update.exe"
$edition=Get-Content "$source/Assets/Scripts/Boot/Remix/Profile/Edition.cs" -Raw -Encoding UTF8
$version=[regex]::Match($edition,'Version = "([0-9]+\.[0-9]+\.[0-9]+)"').Groups[1].Value
if(!$version){throw 'Release version missing'}
[IO.File]::WriteAllLines("$player/online.cfg",$settings,[Text.Encoding]::ASCII)
$plain=($intro -replace '(?m)^#+ ','') -replace '\r?\n',[Environment]::NewLine
[IO.File]::WriteAllText("$folder/操作与联机说明.txt",$plain,[Text.UTF8Encoding]::new($true))
$meta=[ordered]@{
    game=$title; version=$version; channel=$kind; platform='win64'; backend='mono'; engine=$engine
    protocol=[int]$protocol; content=$id; commit=$Commit; builtUtc=$BuildTime
}
$json=$meta|ConvertTo-Json
if($json -match 'PS(Path|Drive|Provider)|[A-Za-z]:\\\\' -or ($json|ConvertFrom-Json).game -isnot [string]) {
    throw 'Local path or provider details in preview metadata'
}
[IO.File]::WriteAllText("$player/version.json",$json,[Text.UTF8Encoding]::new($false))
$items=@(Get-ChildItem -LiteralPath $player -File -Force -Recurse|Sort-Object FullName)
$hashes=[ordered]@{}
foreach($item in $items) {
    $relative=$item.FullName.Substring($player.Length+1).Replace('\','/')
    if($relative -match '(?i)(^|/)(server\.txt|.*_DoNotShip|.*\.(log|zip|cs|tmp|acinvite|key|pem|cmd))(/|$)' -or
       (!$Development -and $relative -match '\.(pdb|mdb)$')) { throw "Non-runtime file $relative" }
    $hashes[$relative]=(Get-FileHash -LiteralPath $item.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
}
foreach($required in @("$title.exe","$($title)_Data/Managed/Ac.Boot.dll","$($title)_Data/level0",'ac_server.exe','ac_update.exe','online.cfg','version.json')) {
    if(!$hashes.Contains($required)){throw "Package is missing $required"}
}
$help=(Get-FileHash -LiteralPath "$folder/操作与联机说明.txt" -Algorithm SHA256).Hash.ToLowerInvariant()
[ordered]@{build=$meta;instructions=$help;files=$hashes} |
    ConvertTo-Json -Depth 4 | Set-Content -LiteralPath "$folder/manifest.json" -Encoding UTF8
Write-Output "Player $player/$title.exe"
Write-Output "Verified $($hashes.Count) runtime files."
