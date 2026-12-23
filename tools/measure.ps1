# Read-only. Start the app yourself and supply the main process ID.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][int]$ProcessId,
    [ValidateRange(0,600)][int]$WarmupSeconds=20,
    [ValidateRange(5,600)][int]$Seconds=30
)
$ErrorActionPreference='Stop'
$root=Get-Process -Id $ProcessId
$start=$root.StartTime
$processors=[Environment]::ProcessorCount

function Get-PanelProcessTree {
    $items=Get-CimInstance -ClassName Win32_Process -Property ProcessId,ParentProcessId,CreationDate
    $ids=@($ProcessId)
    do {
        $more=@($items | Where-Object {
            $_.ParentProcessId -in $ids -and $_.ProcessId -notin $ids -and $_.CreationDate -ge $start.AddSeconds(-1)
        } | Select-Object -ExpandProperty ProcessId)
        $ids+=$more
    } while($more.Count -gt 0)
    return ($ids | Sort-Object)
}
function Get-Midpoint([double[]]$Data) {
    $ordered=@($Data|Sort-Object)
    $n=$ordered.Count
    return ($ordered[[math]::Floor(($n-1)/2)]+$ordered[[math]::Floor($n/2)])/2.0
}

if($WarmupSeconds){Start-Sleep -Seconds $WarmupSeconds}
if($root.HasExited){throw 'The selected process exited during warm-up.'}
$ids=@(Get-PanelProcessTree)
$names=@(Get-Process -Id $ids | ForEach-Object {$_.ProcessName})
$clock=[Diagnostics.Stopwatch]::StartNew()
$observations=for($i=0;$i -le $Seconds;$i++){
    $wait=$i*1000-$clock.ElapsedMilliseconds
    if($wait -gt 0){Start-Sleep -Milliseconds $wait}
    $apps=@(Get-Process -Id $ids)
    $cpu=0.0
    $private=0.0
    $ws=0.0
    foreach($app in $apps){
        $cpu+=$app.TotalProcessorTime.TotalSeconds
        $private+=$app.PrivateMemorySize64
        $ws+=$app.WorkingSet64
    }
    [pscustomobject]@{Time=$clock.Elapsed.TotalSeconds;CPU=$cpu;PrivateMiB=$private/1MB;WorkingSetMiB=$ws/1MB}
}
$clock.Stop()
if($root.HasExited -or (Compare-Object $ids @(Get-PanelProcessTree))){throw 'The process tree changed. Repeat the measurement after it stabilizes.'}
$elapsed=$observations[-1].Time-$observations[0].Time
[pscustomobject]@{
    App=$root.ProcessName
    Processes=$names
    LogicalProcessors=$processors
    WarmupSeconds=$WarmupSeconds
    Samples=$observations.Count
    ElapsedSeconds=[math]::Round($elapsed,2)
    PrivateMiBMedian=[math]::Round((Get-Midpoint $observations.PrivateMiB),2)
    WorkingSetMiBMedian=[math]::Round((Get-Midpoint $observations.WorkingSetMiB),2)
    CpuPercent=[math]::Round(($observations[-1].CPU-$observations[0].CPU)*100.0/$elapsed/$processors,3)
}
