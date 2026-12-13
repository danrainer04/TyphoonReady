$ErrorActionPreference = 'Continue'
$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$ff   = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'

foreach ($name in 'narration2.wav') {
    $path = Join-Path $work $name
    $b = [System.IO.File]::ReadAllBytes($path)
    $pos = 12; $dataOff = 0; $dataLen = 0; $rate = 0; $ch = 0; $bits = 0
    while ($pos -lt ($b.Length - 8)) {
        $id = [System.Text.Encoding]::ASCII.GetString($b, $pos, 4)
        $sz = [BitConverter]::ToInt32($b, $pos + 4)
        if ($id -eq 'fmt ') {
            $ch = [BitConverter]::ToUInt16($b, $pos + 10)
            $rate = [BitConverter]::ToInt32($b, $pos + 12)
            $bits = [BitConverter]::ToUInt16($b, $pos + 22)
        }
        elseif ($id -eq 'data') { $dataOff = $pos + 8; $dataLen = $sz }
        $pos += 8 + $sz + ($sz % 2)
    }
    $n = [int]($dataLen / 2); $peak = 0; $clip = 0; $sum = 0.0
    for ($i = 0; $i -lt $n; $i++) {
        $s = [BitConverter]::ToInt16($b, $dataOff + $i * 2)
        $a = [Math]::Abs([int]$s)
        if ($a -gt $peak) { $peak = $a }
        if ($a -ge 32700) { $clip++ }
        $sum += ([double]$s * $s)
    }
    $rms = [Math]::Sqrt($sum / [Math]::Max($n, 1))
    Write-Output ('{0}  rate={1} ch={2} bits={3} dur={4:N2}s  peak={5} ({6:N1} dBFS)  clipped={7}  rms={8:N0}' -f `
        $name, $rate, $ch, $bits, ($dataLen / ($rate * $ch * ($bits / 8))), $peak, (20 * [Math]::Log10([Math]::Max($peak, 1) / 32768.0)), $clip, $rms)
}

$p = Join-Path $work 'vol2.txt'
& $ff -hide_banner -i (Join-Path $work 'narration2.wav') -af volumedetect -f null - 2> $p | Out-Null
Get-Content $p | Where-Object { $_ -match 'mean_volume|max_volume|Duration' } | ForEach-Object { Write-Output ('  ' + $_.Trim()) }
