# The Windows player persists -screen-* even when gameplay uses a separate
# proof profile. One snapshot covers every client of a party, including exits
# on a failed assertion. Only engine display values are in scope.
function Get-RemixScreenValues {
    param([string]$Path)
    $values=@{}
    if(Test-Path -LiteralPath $Path) {
        $key=Get-Item -LiteralPath $Path
        foreach($name in $key.GetValueNames()){
            if($name -match '^Screenmanager (Resolution (Window )?(Width|Height|Use Native)|Fullscreen mode|Window Position [XY])_h[0-9]+$' -and
               $key.GetValueKind($name) -eq 'DWord'){
                $values[$name]=$key.GetValue($name)
            }
        }
    }
    return $values
}

function Enter-RemixScreenTest {
    $path='HKCU:\Software\AngryChen\陈sir Vs 羊问界'
    $lock=[Threading.Mutex]::new($false,'Local\AngryChenRemixScreenTest')
    try { $null=$lock.WaitOne() } catch [Threading.AbandonedMutexException] { }
    try {
        return @{Path=$path; Before=(Get-RemixScreenValues $path); Lock=$lock}
    } catch {
        $lock.ReleaseMutex()
        $lock.Dispose()
        throw
    }
}

function Exit-RemixScreenTest {
    param($Snapshot)
    try {
        $path=$Snapshot.Path
        $before=$Snapshot.Before
        $after=Get-RemixScreenValues $path
        foreach($name in $after.Keys){
            if(!$before.ContainsKey($name)){
                Remove-ItemProperty -LiteralPath $path -Name $name
            } elseif($before[$name] -ne $after[$name]){
                Set-ItemProperty -LiteralPath $path -Name $name -Value $before[$name] -Type DWord
            }
        }
        $current=Get-RemixScreenValues $path
        foreach($name in $before.Keys){
            if($before[$name] -ne $current[$name]){throw "Display restore failed for $name"}
        }
        Write-Output 'Player screen preferences verified'
    } finally {
        $Snapshot.Lock.ReleaseMutex()
        $Snapshot.Lock.Dispose()
    }
}
