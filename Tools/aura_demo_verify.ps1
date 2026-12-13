$ErrorActionPreference = 'Continue'
$mp4 = 'C:\Users\lebii\TyphoonReady\LEBII_Dan_Rainer_23-10260_TyphoonReady\Week_18\Demo\Danrainer_Lebii_PA2_Demo.mp4'
$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$ff = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'

Write-Output '=== CONTAINER / STREAMS ==='
$p = Join-Path $work 'probe.txt'
& $ff -hide_banner -i $mp4 2> $p | Out-Null
Get-Content $p | Where-Object { $_ -match 'Duration|Stream #' } | ForEach-Object { Write-Output ('  ' + $_.Trim()) }

Write-Output '=== AUDIO LEVEL ==='
$p2 = Join-Path $work 'vol.txt'
& $ff -hide_banner -i $mp4 -af volumedetect -f null - 2> $p2 | Out-Null
Get-Content $p2 | Where-Object { $_ -match 'mean_volume|max_volume|Audio:' } | ForEach-Object { Write-Output ('  ' + $_.Trim()) }

Write-Output '=== SAMPLE FRAMES ==='
foreach ($t in 3, 20, 45, 78, 105, 119) {
    $png = Join-Path $work ('check_{0:D3}.png' -f $t)
    & $ff -y -hide_banner -loglevel error -ss $t -i $mp4 -frames:v 1 $png 2>&1 | Out-Null
    if (Test-Path $png) {
        Add-Type -AssemblyName System.Drawing
        $i = [System.Drawing.Image]::FromFile($png)
        Write-Output ('  t={0,3}s -> {1}  {2}x{3}  {4} bytes' -f $t, (Split-Path $png -Leaf), $i.Width, $i.Height, (Get-Item $png).Length)
        $i.Dispose()
    } else {
        Write-Output ('  t=' + $t + ' FRAME EXTRACT FAILED')
    }
}
Write-Output '=== DONE ==='
