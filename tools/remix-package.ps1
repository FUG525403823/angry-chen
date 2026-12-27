[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Folder,
    [Parameter(Mandatory=$true)][string]$Server,
    [Parameter(Mandatory=$true)][string]$Commit,
    [Parameter(Mandatory=$true)][string]$BuildTime,
    [switch]$Development
)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root=Split-Path -Parent $PSScriptRoot
$folder=(Resolve-Path -LiteralPath $Folder).Path
$stage=Join-Path $folder 'stage'
$player=Join-Path $folder 'player'
$data=Join-Path $stage 'angry-chen_Data'
$source=Join-Path $folder 'src/client'
$contents=Get-Content -LiteralPath "$source/Assets/Scripts/Boot/Remix/Content.g.cs" -Raw -Encoding utf8
$id=([regex]'Content = 0x([0-9a-f]{8})u').Match($contents).Groups[1].Value
$protocol=([regex]'Protocol = (\d+)').Match($contents).Groups[1].Value
$engine=([regex]'m_EditorVersion:\s*(\S+)').Match((Get-Content "$source/ProjectSettings/ProjectVersion.txt" -Raw)).Groups[1].Value
if(!$id -or $protocol -ne '4' -or !$engine -or $Commit -notmatch '^[0-9a-f]{40}(-local)?$') {throw 'Bad build metadata'}
$short=$Commit.Substring(0,8)
$kind=if($Development){'dev'}else{'preview'}
if($Commit.EndsWith('-local')){$kind+='-local'}
$name="Angry-Chen-v3-$kind-$short-win64.zip"
$zip=Join-Path $folder $name
if((Test-Path -LiteralPath $player) -or (Test-Path -LiteralPath $zip)) { throw 'Refusing to overwrite an earlier build' }
$null=New-Item -ItemType Directory -Path $player
# Select the runtime directories explicitly. Editor output, symbols and the
# unshippable Burst directory always stay outside the archive.
$runtime=@('angry-chen.exe','angry-chen_Data','MonoBleedingEdge','TuanjiePlayer.dll','TuanjieCrashHandler64.exe')
foreach($item in $runtime) {
    $file=Join-Path $stage $item
    if(!(Test-Path -LiteralPath $file)){throw "Missing runtime component $item"}
    Copy-Item -LiteralPath $file -Destination $player -Recurse
}
Copy-Item -LiteralPath $Server -Destination (Join-Path $player 'ac_server.exe')
Copy-Item -LiteralPath "$source/server.txt.example" -Destination $player
$lan=[IO.File]::ReadAllLines("$root/tools/remix-lan.cmd")
[IO.File]::WriteAllLines("$player/start-lan.cmd",$lan,[Text.Encoding]::ASCII)
$intro=[IO.File]::ReadAllText("$root/docs/v3-start.md")
$plain=($intro -replace '(?m)^#+ ','') -replace '\r?\n',[Environment]::NewLine
[IO.File]::WriteAllText("$player/README.txt",$plain,[Text.UTF8Encoding]::new($true))
$title=[IO.File]::ReadAllLines("$data/app.info",[Text.Encoding]::UTF8)[1].Trim()
if(!$title -or !$intro.StartsWith("# $title")) { throw 'Unexpected player title' }
$meta=[ordered]@{
    game=$title; channel=$kind; platform='win64'; backend='mono'; engine=$engine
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
    if($relative -match '(?i)(^|/)(server\.txt|.*_DoNotShip|.*\.(log|zip|cs|tmp))(/|$)' -or
       (!$Development -and $relative -match '\.(pdb|mdb)$')) { throw "Non-runtime file $relative" }
    $hashes[$relative]=(Get-FileHash -LiteralPath $item.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
}
foreach($required in @('angry-chen_Data/Managed/Ac.Boot.dll','angry-chen_Data/level0','ac_server.exe','server.txt.example','start-lan.cmd','README.txt','version.json')) {
    if(!$hashes.Contains($required)){throw "Package is missing $required"}
}
[IO.Compression.ZipFile]::CreateFromDirectory($player,$zip,[IO.Compression.CompressionLevel]::Optimal,$false)
$handle=[IO.Compression.ZipFile]::OpenRead($zip)
$seen=@{}
try {
    foreach($entry in $handle.Entries) {
        $path=$entry.FullName.Replace('\','/')
        if($path.EndsWith('/')){continue}
        if(!$hashes.Contains($path) -or $seen[$path]) { throw "Unexpected zip entry $path" }
        $stream=$entry.Open()
        try { $value=(Get-FileHash -InputStream $stream -Algorithm SHA256).Hash.ToLowerInvariant() }
        finally { $stream.Dispose() }
        if($value -ne $hashes[$path]) { throw "Damaged zip entry $path" }
        $seen[$path]=$true
    }
    if($seen.Count -ne $hashes.Count){ throw 'Incomplete ZIP' }
} finally { $handle.Dispose() }
$digest=(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText("$zip.sha256","$digest  $name"+[Environment]::NewLine,[Text.Encoding]::ASCII)
[ordered]@{build=$meta;archive=$name;sha256=$digest;bytes=(Get-Item -LiteralPath $zip).Length;files=$hashes} |
    ConvertTo-Json -Depth 4 | Set-Content -LiteralPath "$folder/manifest.json" -Encoding UTF8
Write-Output "Player $player/angry-chen.exe"
Write-Output "Verified $($seen.Count) files. SHA256 $digest"
Write-Output "Package $zip"
