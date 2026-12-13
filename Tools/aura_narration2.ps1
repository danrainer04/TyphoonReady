$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Speech

$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$nar  = Join-Path $work 'nar'
$ff   = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'
if (Test-Path $nar) { Remove-Item $nar -Recurse -Force }
New-Item -ItemType Directory -Path $nar | Out-Null

# cue, text, absolute start in the final video, latest allowed end
$cues = @(
    @{ Id = 'c1'; Start = 0.50; End = 5.00; Text = 'Typhoon Ready. Prepare before the storm.' },
    @{ Id = 'c2'; Start = 7.90; End = 12.90; Text = 'Each round deals eight cards face up, then hides them.' },
    @{ Id = 'c3'; Start = 13.10; End = 20.50; Text = 'Tap a card to flip it. Water, food, flashlight, first aid: each scores.' },
    @{ Id = 'c4'; Start = 21.00; End = 25.60; Text = 'Pack six supplies and you win, with a time bonus.' },
    @{ Id = 'c5'; Start = 26.10; End = 30.90; Text = 'Restart for a fresh deal, with different decoys mixed in.' },
    @{ Id = 'c6'; Start = 31.40; End = 35.90; Text = 'Pick a decoy and the round ends.' },
    @{ Id = 'c7'; Start = 36.90; End = 44.50; Text = 'How To Play walks through the rules and every survival item before you start.' },
    @{ Id = 'c8'; Start = 47.90; End = 51.40; Text = 'Pack the right supplies before the storm.' }
)

$synth = New-Object System.Speech.Synthesis.SpeechSynthesizer
$synth.SelectVoice('Microsoft David Desktop')
$synth.Rate = 0
$synth.Volume = 90

function Get-WavInfo([string]$path) {
    $b = [System.IO.File]::ReadAllBytes($path)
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
    return @{ Rate = $rate; Ch = $ch; Bits = $bits; Dur = $dataLen / ($rate * $ch * ($bits / 8)) }
}

$list = New-Object System.Collections.Generic.List[string]
$list.Add('ffconcat version 1.0')
$pos = 0.0
$ok = $true

foreach ($c in $cues) {
    $path = Join-Path $nar ($c.Id + '.wav')
    $synth.SetOutputToWaveFile($path)
    $synth.Speak($c.Text)
    $synth.SetOutputToNull()

    $info = Get-WavInfo $path
    $gap = [Math]::Round(($c.Start - $pos), 3)
    $fits = ($c.Start + $info.Dur) -le ($c.End + 0.15)

    Write-Output ('{0}  start={1,6:N2}  dur={2,5:N2}  slot={3,5:N2}  fits={4}  gap={5,6:N2}' -f `
        $c.Id, $c.Start, $info.Dur, ($c.End - $c.Start), $fits, $gap)

    if (-not $fits) { $ok = $false }

    if ($gap -gt 0.01) {
        $sil = Join-Path $nar ('sil_' + $c.Id + '.wav')
        & $ff -y -hide_banner -loglevel error -f lavfi -i ("anullsrc=r={0}:cl=mono" -f $info.Rate) -t $gap $sil
        $list.Add("file 'sil_" + $c.Id + ".wav'")
    }
    $list.Add("file '" + $c.Id + ".wav'")
    $pos = $c.Start + $info.Dur
}

$total = 51.9
if ($pos -lt $total) {
    $tail = [Math]::Round($total - $pos, 3)
    $sil = Join-Path $nar 'sil_tail.wav'
    & $ff -y -hide_banner -loglevel error -f lavfi -i 'anullsrc=r=22050:cl=mono' -t $tail $sil
    $list.Add("file 'sil_tail.wav'")
    Write-Output ('tail silence ' + $tail + 's')
}

$listPath = Join-Path $nar 'audio.txt'
[System.IO.File]::WriteAllLines($listPath, $list.ToArray(), (New-Object System.Text.UTF8Encoding($false)))

$outWav = Join-Path $work 'narration3.wav'
& $ff -y -hide_banner -loglevel error -f concat -safe 0 -i $listPath -c:a pcm_s16le $outWav

$probe = Join-Path $work 'nar3_probe.txt'
$ErrorActionPreference = 'Continue'
& $ff -hide_banner -i $outWav -af volumedetect -f null - 2> $probe | Out-Null
$ErrorActionPreference = 'Stop'
Get-Content $probe | Where-Object { $_ -match 'Duration|mean_volume|max_volume' } | ForEach-Object { Write-Output ('  ' + $_.Trim()) }
Write-Output ('ALL CUES FIT = ' + $ok)
