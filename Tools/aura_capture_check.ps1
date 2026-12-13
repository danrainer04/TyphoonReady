$ErrorActionPreference = 'Continue'
$ff   = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'
$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$mp4  = Join-Path $work 'capture.mp4'
$chk  = Join-Path $work 'check'
if (Test-Path $chk) { Remove-Item $chk -Recurse -Force }
New-Item -ItemType Directory -Path $chk | Out-Null

$probe = Join-Path $work 'cap_probe.txt'
& $ff -hide_banner -i $mp4 -f null - 2> $probe | Out-Null
Get-Content $probe | Where-Object { $_ -match 'Duration|Stream #|frame=' } | ForEach-Object { Write-Output $_.Trim() }

foreach ($t in 6, 15, 20, 25, 33, 43) {
    & $ff -y -hide_banner -loglevel error -ss $t -i $mp4 -frames:v 1 -q:v 3 (Join-Path $chk ("t{0:D2}.jpg" -f $t))
}
Write-Output '--- sampled frames ---'
Get-ChildItem $chk -Filter *.jpg | ForEach-Object { Write-Output ('  ' + $_.Name + '  ' + $_.Length + ' B') }
