[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Build,
    [Parameter(Mandatory=$true)][string]$Output,
    [string]$Previous=''
)
$ErrorActionPreference='Stop'
$Build=(Resolve-Path -LiteralPath $Build).Path
$Output=[IO.Path]::GetFullPath($Output)
if(Test-Path -LiteralPath $Output){throw 'Use a fresh directory for installer acceptance'}
$source=Join-Path $Output 'distribution'
& "$PSScriptRoot/verify.ps1" -Build $Build -Prepare -OutputDirectory $source
$setup=(Get-ChildItem -LiteralPath $source -Filter '*.exe' -File).FullName
$registration='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{196ED0C8-E9BF-4DC4-ADEC-5A67304375B2}_is1'
function Get-AngryChenRegistration {
    Get-ItemProperty -LiteralPath $registration -ErrorAction SilentlyContinue |
        Select-Object DisplayVersion,InstallLocation,UninstallString | ConvertTo-Json -Compress
}
$original=Get-AngryChenRegistration
function Install-IsolatedPlayer {
    param([string]$Folder,[string]$Log)
    $arguments='/ACLOCAL=1 /SP- /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /DIR="'+$Folder+'" /LOG="'+$Log+'"'
    $run=Start-Process -FilePath $setup -WorkingDirectory $source -WindowStyle Hidden -ArgumentList $arguments -PassThru
    try {
        if(!$run.WaitForExit(300000)){throw "Installer timeout. See $Log"}
        if($run.ExitCode -ne 0 -or !(Test-Path -LiteralPath $Log)){throw "Installer exited $($run.ExitCode). See $Log"}
    } finally { $run.Dispose() }
    if((Get-AngryChenRegistration) -cne $original){throw 'Registration changed during isolated install'}
    & "$PSScriptRoot/verify.ps1" -Build $Build -Installation $Folder
}
$clean=Join-Path $Output 'clean 安装'
Install-IsolatedPlayer $clean "$Output/clean.log"
$initial=(Get-FileHash -LiteralPath "$clean/陈sir Vs 羊问界.lnk").Hash
Install-IsolatedPlayer $clean "$Output/reinstall.log"
if(!(Test-Path -LiteralPath "$clean/陈sir Vs 羊问界.lnk")){throw 'Missing shortcut after reinstall'}
Write-Output "Clean install and reinstall passed. Initial shortcut $initial"
if($Previous) {
    $old=(Resolve-Path -LiteralPath $Previous).Path
    $prior=Get-Content -LiteralPath "$old/installed.json" -Encoding UTF8 -Raw | ConvertFrom-Json
    $target=Join-Path $Output 'upgrade 原目录'
    foreach($row in $prior.files.psobject.Properties){
        if($row.Name -cnotmatch '^游戏(文件|说明)/' -or $row.Name -match '\\|(^|/)\.\.(/|$)|:'){throw 'Invalid previous path'}
        $from=Join-Path $old $row.Name
        $to=Join-Path $target $row.Name
        if((Get-FileHash -LiteralPath $from).Hash -ne $row.Value){throw 'Previous package changed'}
        $null=[IO.Directory]::CreateDirectory((Split-Path -Parent $to))
        [IO.File]::Copy($from,$to,$false)
    }
    Install-IsolatedPlayer $target "$Output/upgrade.log"
    Write-Output "Verified overwrite of player from $($prior.commit)"
}
