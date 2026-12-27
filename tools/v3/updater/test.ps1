[CmdletBinding(DefaultParameterSetName='Unit')]
param(
    [Parameter(Mandatory=$true,ParameterSetName='Package')][string]$Release,
    [Parameter(Mandatory=$true,ParameterSetName='Package')][string]$Output
)
$ErrorActionPreference='Stop'
$bin=Join-Path $PSScriptRoot '../../../build/v3/updater'
$tests="$bin/updater-tests.exe"
& "$PSScriptRoot/build.ps1" -Output "$bin/ac_update.exe"
& "$PSScriptRoot/build.ps1" -Tests -Output $tests
$oldTemp=$env:TEMP
$oldTmp=$env:TMP
try {
    $env:TEMP=[IO.Directory]::CreateDirectory("$bin/temp").FullName
    $env:TMP=$env:TEMP
    & $tests
    if($LASTEXITCODE){throw 'Updater contract failed'}
} finally {
    $env:TEMP=$oldTemp
    $env:TMP=$oldTmp
}
if($Release) {
    $dir=(Resolve-Path -LiteralPath $Release).Path
    $manifest=Join-Path $dir 'angry-chen.manifest'
    $installer=Join-Path $dir 'AngryChen-Setup.exe'
    if(Test-Path -LiteralPath $Output){throw 'Use a fresh installation test directory'}
    & "$bin/ac_update.exe" verify $manifest $installer
    if($LASTEXITCODE){throw 'Manifest or installer failed production verification'}
    . (Join-Path $PSScriptRoot '../tests/display.ps1')
    # Match the integrity level of the test installation, even when the
    # compiler runs inside a low-integrity development workspace.
    $parent=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName([IO.Path]::GetFullPath($Output)))
    $harness=Join-Path $parent.FullName ('ac-rehearse-'+[guid]::NewGuid().ToString('N')+'.exe')
    [IO.File]::Copy($tests,$harness,$false)
    $screen=Enter-RemixScreenTest
    try {
        & $harness $manifest $installer $Output
        if($LASTEXITCODE){throw 'Real installer rollback and restart failed'}
    } finally {
        Exit-RemixScreenTest $screen
        [IO.File]::Delete($harness)
    }
}
