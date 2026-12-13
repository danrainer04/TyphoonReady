$ErrorActionPreference = 'Continue'
$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'

function Report([string]$path) {
    $b = [System.IO.File]::ReadAllBytes($path)
    # locate data chunk
    $pos = 12; $dataOff = 0; $dataLen = 0; $rate = 0; $ch = 0; $bits = 0
    while ($pos -lt ($b.Length - 8)) {
        $id = [System.Text.Encoding]::ASCII.GetString($b, $pos, 4)
        $sz = [BitConverter]::ToInt32($b, $pos + 4)
        if ($id -eq 'fmt ') {
            $ch   = [BitConverter]::ToUInt16($b, $pos + 10)
            $rate = [BitConverter]::ToInt32($b, $pos + 12)
            $bits = [BitConverter]::ToUInt16($b, $pos + 22)
        }
        elseif ($id -eq 'data') { $dataOff = $pos + 8; $dataLen = $sz }
        $pos += 8 + $sz + ($sz % 2)
    }
    $n = [int]($dataLen / 2)
    $peak = 0; $clip = 0; $sum = 0.0
    for ($i = 0; $i -lt $n; $i++) {
        $s = [BitConverter]::ToInt16($b, $dataOff + $i * 2)
        $a = [Math]::Abs([int]$s)
        if ($a -gt $peak) { $peak = $a }
        if ($a -ge 32700) { $clip++ }
        $sum += ([double]$s * $s)
    }
    $rms = if ($n -gt 0) { [Math]::Sqrt($sum / $n) } else { 0 }
    $sec = $dataLen / ($rate * $ch * ($bits / 8))
    Write-Output ('{0,-10} rate={1} ch={2} bits={3} dur={4:N2}s peak={5} ({6:N1} dBFS) clipped={7} rms={8:N0}' -f `
        (Split-Path $path -Leaf), $rate, $ch, $bits, $sec, $peak, (20 * [Math]::Log10([Math]::Max($peak,1) / 32768.0)), $clip, $rms)
}

foreach ($f in (Get-ChildItem -Path $work -Filter 's*.wav' | Sort-Object Name)) { Report $f.FullName }
Report (Join-Path $work 'narration.wav')
