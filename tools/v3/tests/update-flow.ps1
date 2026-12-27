[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Package,
    [Parameter(Mandatory=$true)][string]$Release,
    [Parameter(Mandatory=$true)][string]$Output,
    [switch]$Live
)
$ErrorActionPreference='Stop'
if(Test-Path -LiteralPath $Output){throw 'Use a new updater trial directory'}
$vswhere=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
$compiler=Join-Path $vs 'MSBuild/Current/Bin/Roslyn/csc.exe'
. "$PSScriptRoot/display.ps1"
$screen=Enter-RemixScreenTest
try {
    $cases=if($Live){@('live')}else{@('offline','cancel','corrupt','rollback','install')}
    foreach($case in $cases) {
        $target=Join-Path $Output $case
        python -B -X utf8 "$PSScriptRoot/update-flow.py" $Package $Release $target $compiler $case
        if($LASTEXITCODE){throw "Update flow failed: $case"}
        $exe=Get-ChildItem -LiteralPath "$target/install" -Recurse -Filter '* Vs *.exe' | Select-Object -First 1
        foreach($player in Get-Process -Name $exe.BaseName -ErrorAction SilentlyContinue) {
            if($player.Path -eq $exe.FullName -and !$player.WaitForExit(20000)){throw 'Restarted proof player did not exit'}
        }
    }
} finally {Exit-RemixScreenTest $screen}
