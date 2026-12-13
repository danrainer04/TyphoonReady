$ErrorActionPreference = 'Stop'

$root   = 'C:\Users\lebii\TyphoonReady'
$sub    = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$work   = Join-Path $root 'Tools\demo_build'
$outDir = Join-Path $sub 'Week_18\Demo'
$outMp4 = Join-Path $outDir 'Danrainer_Lebii_PA2_Demo.mp4'
$ff     = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'

if (-not (Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir | Out-Null }

function Read-Wav([string]$path) {
    $b = [System.IO.File]::ReadAllBytes($path)
    $pos = 12; $fmt = $null; $dat = 0
    while ($pos -lt ($b.Length - 8)) {
        $id = [System.Text.Encoding]::ASCII.GetString($b, $pos, 4)
        $sz = [BitConverter]::ToInt32($b, $pos + 4)
        if ($id -eq 'fmt ') {
            $fmt = @{
                Channels   = [BitConverter]::ToUInt16($b, $pos + 10)
                SampleRate = [BitConverter]::ToInt32($b, $pos + 12)
                Bits       = [BitConverter]::ToUInt16($b, $pos + 22)
            }
        }
        elseif ($id -eq 'data') { $dat = $sz }
        $pos += 8 + $sz + ($sz % 2)
    }
    return @{ Fmt = $fmt; Bytes = $dat }
}

$lead = 0.35; $tail = 0.75
$list = New-Object System.Collections.Generic.List[string]
$list.Add('ffconcat version 1.0')
$total = 0.0

for ($i = 1; $i -le 10; $i++) {
    $r = Read-Wav (Join-Path $work ('s{0:D2}.wav' -f $i))
    $blockAlign = $r.Fmt.Channels * ($r.Fmt.Bits / 8)
    $bps = $r.Fmt.SampleRate * $blockAlign
    $sec = ($lead + $tail) + ($r.Bytes / $bps)
    $total += $sec
    $list.Add(("file 'f{0:D2}.jpg'" -f $i))
    $list.Add(('duration {0:F4}' -f $sec))
}
$list.Add("file 'f10.jpg'")
$listPath = Join-Path $work 'frames.txt'
[System.IO.File]::WriteAllLines($listPath, $list.ToArray(), (New-Object System.Text.UTF8Encoding($false)))
Write-Output ('timeline total = {0:N2}s' -f $total)

function Try-Encode([string[]]$vcodecArgs, [string]$tag) {
    Write-Output ('TRY ' + $tag)
    if (Test-Path $outMp4) { Remove-Item $outMp4 -Force }
    $a = @('-y', '-hide_banner', '-loglevel', 'error',
           '-f', 'concat', '-safe', '0', '-i', $listPath,
           '-i', (Join-Path $work 'narration2.wav'),
           '-map', '0:v', '-map', '1:a', '-af', 'volume=-4dB') + $vcodecArgs + @(
           '-pix_fmt', 'yuv420p', '-r', '30',
           '-c:a', 'aac', '-b:a', '192k',
           '-movflags', '+faststart', '-shortest', $outMp4)
    $log = & $ff @a 2>&1
    $code = $LASTEXITCODE
    $bytes = 0
    if (Test-Path $outMp4) { $bytes = (Get-Item $outMp4).Length }
    $ok = ($bytes -gt 100000)
    Write-Output ('  exit=' + $code + '  bytes=' + $bytes + '  ok=' + $ok)
    if (-not $ok) { Write-Output (($log | Select-Object -Last 10) -join "`n") }
    return $ok
}

$ok = Try-Encode (@('-c:v', 'h264_mf', '-b:v', '8M')) 'h264_mf'
if (-not $ok) { $ok = Try-Encode (@('-c:v', 'h264_nvenc', '-preset', 'p5', '-b:v', '8M')) 'h264_nvenc' }
if (-not $ok) { $ok = Try-Encode (@('-c:v', 'mpeg4', '-q:v', '3')) 'mpeg4' }
if (-not $ok) { throw 'all encoders failed' }

Write-Output '--- OUTPUT ---'
Write-Output ($outMp4 + '  ' + (Get-Item $outMp4).Length + ' bytes')
Write-Output '--- PROBE ---'
$probe = & $ff -hide_banner -i $outMp4 2>&1
$probe | Where-Object { $_ -match 'Duration|Stream #' } | ForEach-Object { Write-Output ('  ' + $_.Trim()) }
