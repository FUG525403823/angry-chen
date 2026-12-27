[CmdletBinding()]
param(
    [string]$OnlineConfig = 'build/v3/config/online.cfg',
    [string]$Editor = $env:AC_UNITY,
    [ValidateSet('Release','RelWithDebInfo','Debug')][string]$Configuration = 'Release',
    [string]$Run = (Get-Date -Format 'yyyyMMdd-HHmmss'),
    [switch]$Development,
    [switch]$WorkingTree,
    [switch]$Release
)
$ErrorActionPreference = 'Stop'
if($Release -and ($WorkingTree -or $Development -or $Configuration -ne 'Release')) {
    throw 'A release requires a committed non-development Release build'
}
if ($Run -notmatch '^[A-Za-z0-9_-]+$') { throw 'Run must be a simple identifier' }
$repo=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$oldTemp=$env:TEMP
$oldTmp=$env:TMP
$oldPath=$env:Path
$oldEditor=$env:AC_UNITY
Push-Location $repo
try {
    $OnlineConfig=(Resolve-Path -LiteralPath $OnlineConfig).Path
    if((Split-Path -Leaf $OnlineConfig) -ne 'online.cfg'){throw 'Provide the public online.cfg'}
    if(!$Editor){$Editor=Join-Path $env:ProgramFiles 'Tuanjie/Hub/Editor/2022.3.62t16/Editor/Tuanjie.exe'}
    if(!(Test-Path -LiteralPath $Editor -PathType Leaf)) { throw 'Set AC_UNITY to the Tuanjie executable' }
    $env:AC_UNITY=(Resolve-Path -LiteralPath $Editor).Path
    $vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    if(!(Test-Path -LiteralPath $vswhere)) { throw 'Visual Studio 2022 and MSBuild are required' }
    $vs=& $vswhere -latest -products '*' -version '[17.0,18.0)' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 Microsoft.Component.MSBuild -property installationPath
    if(!$vs) { throw 'Install Visual Studio 2022, MSBuild and the x64 C++ tools' }
    $roslyn=Join-Path $vs 'MSBuild/Current/Bin/Roslyn'
    if(!(Test-Path -LiteralPath "$roslyn/csc.exe")) { throw 'Roslyn csc.exe not found' }
    $cmake=Join-Path $vs 'Common7/IDE/CommonExtensions/Microsoft/CMake/CMake/bin'
    if(!(Get-Command cmake.exe -ErrorAction SilentlyContinue)) { $env:Path="$cmake;"+$env:Path }
    foreach($tool in @('git.exe','cmake.exe','ctest.exe','node.exe')) {
        if(!(Get-Command $tool -ErrorAction SilentlyContinue)){throw "Missing $tool"}
    }
    $head=git rev-parse --verify HEAD
    if($LASTEXITCODE -or $head -notmatch '^[0-9a-f]{40}$'){throw 'No Git revision'}
    $folder = Join-Path $repo "build/v3/packages/$Run"
    if (Test-Path -LiteralPath $folder) { throw "Output already exists $folder" }
    $project = Join-Path $folder 'src/client'
    $stage = Join-Path $folder 'stage'
    $native = Join-Path $folder 'native'
    $env:TEMP = (New-Item -ItemType Directory -Force -Path "$folder/temp").FullName
    $env:TMP = $env:TEMP
    $source=$repo
    if($WorkingTree) {
        $head+='-local'
    } else {
        # The editor and compiler see one snapshot. Developer preferences,
        # ignored caches and generated scripts cannot drift into its archive.
        $source=Join-Path $folder 'snapshot'
        & git archive --format=zip "--output=$folder/source.zip" $head
        if($LASTEXITCODE){throw 'Unable to snapshot HEAD'}
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        [IO.Compression.ZipFile]::ExtractToDirectory("$folder/source.zip",$source)
    }
    Write-Host "Building $head in $folder"
    Set-Location -LiteralPath $source
    node tools/v3/content.mjs --check
    if ($LASTEXITCODE) { throw 'Regenerate content before building' }
    cmake -G 'Visual Studio 17 2022' -A x64 -S server -B $native -DAC_WERROR=ON '-DCMAKE_MSVC_RUNTIME_LIBRARY=MultiThreaded$<$<CONFIG:Debug>:Debug>'
    if ($LASTEXITCODE) { throw 'Configure failed' }
    cmake --build $native --config $Configuration --parallel 8 --target ac_server ac_tests ac_remix_trial ac_test_harness
    if ($LASTEXITCODE) { throw 'Native build failed' }
    ctest --test-dir $native -C $Configuration --output-on-failure
    if ($LASTEXITCODE) { throw 'Native tests failed' }
    $server=Join-Path $native "$Configuration/ac_server.exe"
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/v3/tests/smoke.ps1 -Server $server -RoslynDirectory $roslyn
    if ($LASTEXITCODE) { throw 'UDP smoke failed' }
    node tools/p0-project.mjs "out=$project"
    if ($LASTEXITCODE) { throw 'Projection failed' }
    $suiteLog=Join-Path $folder 'selftest.log'
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/p0-engine-local.ps1 -Project $project -Method Ac.Tests.SuiteRegistry.RunAll -Log $suiteLog
    $suiteExit=$LASTEXITCODE
    . ./client/tools/lib/selftest-result.ps1
    $lines=@(Get-Content -LiteralPath $suiteLog -Encoding utf8)
    $lines | Where-Object { $_ -match '^SELFTEST |^FAIL ' } | Write-Output
    if($suiteExit -ne 0 -or !(Test-SelfTestResult $lines)) { throw "Editor tests failed. See $suiteLog" }
    # The editor contract verifies the unchanged base project (0.1.0).
    # Stamp the isolated player projection after that assertion, before BuildPlayer.
    $edition=Get-Content "$project/Assets/Scripts/Boot/Remix/Profile/Edition.cs" -Raw -Encoding UTF8
    $version=[regex]::Match($edition,'Version = "([0-9]+\.[0-9]+\.[0-9]+)"').Groups[1].Value
    $settingsFile=Join-Path $project 'ProjectSettings/ProjectSettings.asset'
    $settings=[IO.File]::ReadAllText($settingsFile)
    $field=[regex]'(?m)^  bundleVersion: [^\r\n]+'
    if(!$version -or $field.Matches($settings).Count -ne 1){throw 'Missing engine version field'}
    [IO.File]::WriteAllText($settingsFile,$field.Replace($settings,"  bundleVersion: $version"),[Text.UTF8Encoding]::new($false))
    $buildTime=[DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ')
    $stamp='namespace Ac.Core { internal static class BuildInfo { internal const string Commit="'+$head.Substring(0,8)+'"; internal const string BuildTimeUtc="'+$buildTime+'"; } }'
    [IO.File]::WriteAllText("$project/Assets/Scripts/Core/BuildInfo.g.cs",$stamp)
    $options = @('-Project',$project,'-Method','Ac.Editor.BuildEntry.BuildWindows64',
                 '-Log',"$folder/build.log",'-Output',$stage)
    if ($Development) { $options += '-Development' }
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/p0-engine-local.ps1 @options
    if ($LASTEXITCODE) { throw "Player failed. See $folder/build.log" }
    & ./tools/v3/stage.ps1 -Folder $folder -OnlineConfig $OnlineConfig -Server $server -Commit $head -BuildTime $buildTime -Development:$Development -Release:$Release
    $admission=Get-Content -LiteralPath "$repo/tools/codely-admission.json" -Raw -Encoding utf8|ConvertFrom-Json
    $absent=@($admission.packages | Where-Object {!(Test-Path -LiteralPath (Join-Path $repo $_.path))})
    if($absent.Count -eq 0) {
        node tools/codely-dependencies.mjs audit-release $repo "$folder/player"
        if($LASTEXITCODE){throw 'Development package audit failed'}
    } else {
        if($Release){throw 'Release requires an independent runtime dependency audit'}
        Write-Warning 'Local preview only. Optional editor package sources unavailable for the separate release audit.'
    }
} finally {
    Pop-Location
    $env:TEMP=$oldTemp
    $env:TMP=$oldTmp
    $env:Path=$oldPath
    $env:AC_UNITY=$oldEditor
}
