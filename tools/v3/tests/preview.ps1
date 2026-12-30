[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Folder,
    [string]$Screenshot=''
)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $Folder).Path
$meta=Get-Content -LiteralPath "$root/manifest.json" -Raw -Encoding UTF8 | ConvertFrom-Json
if($meta.launcher.name -cne '启动对战预览.exe' -or $meta.build.channel -notmatch '^(dev|preview)(-local)?$'){throw 'Not a preview'}
function Assert-FileDigest([string]$File,[string]$Expected){
    if($Expected -notmatch '^[a-f0-9]{64}$' -or (Get-FileHash -LiteralPath $File -Algorithm SHA256).Hash -ne $Expected){throw "Digest failed $File"}
}
$exe=Join-Path $root $meta.launcher.name
Assert-FileDigest $exe $meta.launcher.sha256
Assert-FileDigest "$root/操作与联机说明.txt" $meta.instructions
$player=Join-Path $root 'player'
$files=@(Get-ChildItem -LiteralPath $player -File -Force -Recurse)
if($files.Count -ne @($meta.files.PSObject.Properties).Count){throw 'Unexpected runtime file count'}
foreach($file in $files){
    $name=$file.FullName.Substring($player.Length+1).Replace('\','/')
    Assert-FileDigest $file.FullName $meta.files.$name
}
Add-Type -AssemblyName System.Windows.Forms,System.Drawing
[Windows.Forms.Application]::EnableVisualStyles()
$type=[Reflection.Assembly]::LoadFrom($exe).GetType('Ac.Preview.Lobby',$true)
$instance=[Reflection.BindingFlags]'Instance,NonPublic'
$window=[Activator]::CreateInstance($type,$instance,$null,@($root),$null)
try {
    $game=$type.GetMethod('Game',[Reflection.BindingFlags]'Static,NonPublic')
    $binary=[IO.Path]::Combine($player,'陈sir Vs 羊问界.exe')
    foreach($ip in '127.0.0.1','192.168.1.2','10.1.2.3','172.25.1.4'){
        $launch=$game.Invoke($null,@($binary,$ip))
        if($launch.WorkingDirectory -ne $player -or $launch.FileName -ne $binary -or
            $launch.Arguments -cne "-acserver $($ip):8788"){throw "Bad launch $ip"}
    }
    foreach($bad in '0.0.0.0','203.0.113.7','127.0.0.1:1234','127.1','::1','localhost','127.0.0.1 -foo'){
        $rejected=$false
        try{$null=$game.Invoke($null,@($binary,$bad))}
        catch {if($_.Exception.GetBaseException() -is [ArgumentException]){$rejected=$true}else{throw}}
        if(!$rejected){throw "Accepted invalid address $bad"}
    }
    $window.CreateControl()
    $window.PerformLayout()
    if($Screenshot){
        if(Test-Path -LiteralPath $Screenshot){throw 'Screenshot already exists'}
        $window.ShowInTaskbar=$false
        $window.StartPosition='Manual'
        $window.Location=[Drawing.Point]::new(-2500,-2500)
        $window.Show()
        $window.Controls|Where-Object {$_ -is [Windows.Forms.ComboBox]}|ForEach-Object {$_.SelectedItem='127.0.0.1'}
        [Windows.Forms.Application]::DoEvents()
        $bitmap=[Drawing.Bitmap]::new($window.Width,$window.Height)
        try {
            $window.DrawToBitmap($bitmap,[Drawing.Rectangle]::new(0,0,$window.Width,$window.Height))
            $bitmap.Save($Screenshot,[Drawing.Imaging.ImageFormat]::Png)
        } finally {$bitmap.Dispose()}
    }
    $started=$type.GetMethod('StartServer',$instance).Invoke($window,@($true))
    $deadline=[DateTime]::UtcNow.AddSeconds(9)
    while(!$started.IsCompleted -and [DateTime]::UtcNow -lt $deadline) {
        [Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 20
    }
    if(!$started.IsCompleted){throw 'Launcher timeout'}
    $null=$started.GetAwaiter().GetResult()
    $server=$type.GetField('service',$instance).GetValue($window)
    if($server.HasExited -or $server.MainModule.FileName -ne "$player\ac_server.exe"){throw 'Wrong server'}
    $port=Get-NetUDPEndpoint -LocalPort 8788 -OwningProcess $server.Id
    if($port.LocalAddress -ne '127.0.0.1'){throw 'Launcher proof must be loopback only'}
    Write-Output "PREVIEW PASS $($meta.build.version) $($meta.build.content) files=$($files.Count) launcher, addresses, loopback server"
} finally {
    $window.Dispose()
}
