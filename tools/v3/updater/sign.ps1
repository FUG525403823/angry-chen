[CmdletBinding(DefaultParameterSetName='Sign')]
param(
    [Parameter(Mandatory=$true,ParameterSetName='Init')][switch]$Initialize,
    [Parameter(Mandatory=$true,ParameterSetName='Sign')][string]$Build,
    [Parameter(Mandatory=$true,ParameterSetName='Sign')][string]$Notes,
    [Parameter(Mandatory=$true,ParameterSetName='Sign')][string]$Output
)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Security
$private=Join-Path $env:LOCALAPPDATA 'AngryChen\ReleaseSigning\release-rsa.dpapi'
$public=Join-Path $PSScriptRoot 'public.xml'
$utf8=[Text.UTF8Encoding]::new($false)
$provider=[Security.Cryptography.CspParameters]::new(24)
$provider.Flags=[Security.Cryptography.CspProviderFlags]::CreateEphemeralKey
$rsa=[Security.Cryptography.RSACryptoServiceProvider]::new(3072,$provider)
$scope=[Security.Cryptography.DataProtectionScope]::CurrentUser
try {
    if($Initialize) {
        if((Test-Path -LiteralPath $public) -or (Test-Path -LiteralPath $private)) {
            throw 'Key already exists. Keep the existing release identity.'
        }
        $null=[IO.Directory]::CreateDirectory((Split-Path $private))
        $blob=$rsa.ExportCspBlob($true)
        try {
            $sealed=[Security.Cryptography.ProtectedData]::Protect($blob,$null,$scope)
            [IO.File]::WriteAllBytes($private,$sealed)
        } finally {[Array]::Clear($blob,0,$blob.Length)}
        [IO.File]::WriteAllText($public,$rsa.ToXmlString($false),$utf8)
        Write-Output 'Created a Windows account-protected release key and public verification key.'
        return
    }
    $blob=[Security.Cryptography.ProtectedData]::Unprotect([IO.File]::ReadAllBytes($private),$null,$scope)
    try { $rsa.ImportCspBlob($blob) } finally { [Array]::Clear($blob,0,$blob.Length) }
    if($rsa.ToXmlString($false) -cne [IO.File]::ReadAllText($public).Trim()){throw 'Incorrect signing identity'}
    $dir=(Resolve-Path -LiteralPath $Build).Path
    $meta=Get-Content "$dir/installed.json" -Encoding UTF8 -Raw|ConvertFrom-Json
    $version=Get-Content "$dir/游戏文件/version.json" -Encoding UTF8 -Raw|ConvertFrom-Json
    $setup=Get-Item -LiteralPath (Join-Path $dir '陈sir Vs 羊问界-安装包.exe')
    if($version.game -cne '陈sir Vs 羊问界' -or $version.channel -cne 'release' -or $version.version -notmatch '^\d+\.\d+\.\d+$' -or
       $version.commit -cne $meta.commit -or $meta.commit -cnotmatch '^[0-9a-f]{40}$' -or
       $meta.name -cne $setup.Name -or $meta.sha256 -ne (Get-FileHash -LiteralPath $setup.FullName).Hash){
        throw 'Unverified installer'
    }
    $log=[IO.File]::ReadAllText((Resolve-Path -LiteralPath $Notes).Path).Trim().Replace("`r","")
    if(!$log -or $log.Length -gt 520 -or $log.Split("`n").Count -gt 7){throw 'Release notes must fit the in-game panel'}
    $files=@(foreach($f in $meta.files.psobject.Properties){
        if($f.Name -cnotmatch '^游戏(文件|说明)/' -or $f.Name -match '\\|(^|/)\.\.(/|$)|:' -or
           $f.Value -ne (Get-FileHash -LiteralPath (Join-Path $dir $f.Name)).Hash){throw 'Installed inventory changed'}
        [ordered]@{path=$f.Name;sha256=$f.Value}
    })
    $message=[ordered]@{format=1;version=$version.version;commit=$meta.commit;size=$setup.Length
        sha256=$meta.sha256;notes=$log;files=$files}|ConvertTo-Json -Depth 5 -Compress
    $payload=$utf8.GetBytes($message)
    $signature=[Convert]::ToBase64String($rsa.SignData($payload,'SHA256'))
    if(Test-Path -LiteralPath $Output){throw 'Provide a new release directory'}
    $out=(New-Item -ItemType Directory -Path $Output -Force).FullName
    [IO.File]::WriteAllText("$out/angry-chen.manifest",$signature+"`n"+$message,$utf8)
    Copy-Item -LiteralPath $setup.FullName -Destination "$out/AngryChen-Setup.exe"
    Write-Output "Signed v$($version.version), $($files.Count) files, SHA256 $($meta.sha256)"
} finally { $rsa.Dispose() }
