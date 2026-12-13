$ErrorActionPreference = 'Continue'

$ff   = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'
$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$demo = 'C:\Users\lebii\TyphoonReady\LEBII_Dan_Rainer_23-10260_TyphoonReady\Week_18\Demo'

if (-not (Test-Path $demo)) { throw ('demo folder not found: ' + $demo) }

$intro  = Join-Path $work 'f01.jpg'
$cap    = Join-Path $work 'capture.mp4'
$nar    = Join-Path $work 'narration3.wav'
$out    = Join-Path $demo 'Danrainer_Lebii_PA2_Demo.mp4'

foreach ($p in @($intro, $cap, $nar)) { if (-not (Test-Path $p)) { throw ('missing ' + $p) } }

# narration length drives the outro hold so picture and sound end together
$b = [System.IO.File]::ReadAllBytes($nar)
$pos = 12; $dataLen = 0; $rate = 0; $ch = 0; $bits = 0
while ($pos -lt ($b.Length - 8)) {
    $id = [System.Text.Encoding]::ASCII.GetString($b, $pos, 4)
    $sz = [BitConverter]::ToInt32($b, $pos + 4)
    if ($id -eq 'fmt ') {
        $ch = [BitConverter]::ToUInt16($b, $pos + 10)
        $rate = [BitConverter]::ToInt32($b, $pos + 12)
        $bits = [BitConverter]::ToUInt16($b, $pos + 22)
    }
    elseif ($id -eq 'data') { $dataLen = $sz }
    $pos += 8 + $sz + ($sz % 2)
}
$narDur = [Math]::Round($dataLen / ($rate * $ch * ($bits / 8)), 3)

$introDur = 5.0
$gameDur  = 42.5
$outroDur = [Math]::Round($narDur - ($introDur + $gameDur), 3)
Write-Output ("narration=" + $narDur + "s  intro=" + $introDur + "s  gameplay=" + $gameDur + "s  outro=" + $outroDur + "s")

# last clean gameplay frame, used as the closing hold
$hold = Join-Path $work 'hold.jpg'
& $ff -y -hide_banner -loglevel error -ss 42.40 -i $cap -frames:v 1 -vf 'crop=1552:872:180:34' -q:v 2 $hold

$filters = @(
    '[0:v]scale=1920:1080:flags=lanczos,setsar=1,fps=30,format=yuv420p[v0]',
    ('[1:v]crop=1552:872:180:34,scale=1920:1080:flags=lanczos,setsar=1,fps=30,format=yuv420p,' +
     'trim=0:' + $gameDur + ',setpts=PTS-STARTPTS[v1]'),
    '[2:v]scale=1920:1080:flags=lanczos,setsar=1,fps=30,format=yuv420p[v2]',
    '[v0][v1][v2]concat=n=3:v=1:a=0[v]'
) -join ';'

$ffargs = @(
    '-y','-hide_banner','-loglevel','error',
    '-loop','1','-t',$introDur.ToString(),'-i',$intro,
    '-ss','0','-t',$gameDur.ToString(),'-i',$cap,
    '-loop','1','-t',$outroDur.ToString(),'-i',$hold,
    '-i',$nar,
    '-filter_complex',$filters,
    '-map','[v]','-map','3:a','-af','volume=2dB',
    '-c:v','h264_mf','-b:v','10M','-pix_fmt','yuv420p','-r','30',
    '-c:a','aac','-b:a','128k','-ar','44100',
    '-movflags','+faststart','-shortest',
    $out
)

if (Test-Path $out) { Remove-Item $out -Force }
& $ff @ffargs
if (-not (Test-Path $out)) { throw 'encode produced no file' }

$probe = Join-Path $work 'final_probe.txt'
& $ff -hide_banner -i $out -af volumedetect -f null - 2> $probe | Out-Null
Get-Content $probe | Where-Object { $_ -match 'Duration|Stream #|mean_volume|max_volume' } | ForEach-Object { Write-Output ('  ' + $_.Trim()) }
Write-Output ('size=' + (Get-Item $out).Length)

$chk = Join-Path $work 'final'
if (Test-Path $chk) { Remove-Item $chk -Recurse -Force }
New-Item -ItemType Directory -Path $chk | Out-Null
foreach ($t in 2, 9, 17, 23, 30, 39, 50) {
    & $ff -y -hide_banner -loglevel error -ss $t -i $out -frames:v 1 -q:v 3 (Join-Path $chk ("v{0:D2}.jpg" -f $t))
}
Get-ChildItem $chk -Filter *.jpg | ForEach-Object { Write-Output ('  frame ' + $_.Name) }
