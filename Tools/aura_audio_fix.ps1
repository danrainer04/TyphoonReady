$ErrorActionPreference = 'Stop'

$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$ff   = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'
$rate = 22050

# exact-length silence, produced by ffmpeg so all PCM maths stays in ffmpeg
& $ff -y -hide_banner -loglevel error -f lavfi -i ("anullsrc=r={0}:cl=mono" -f $rate) -t 0.35 (Join-Path $work 'sil_lead.wav')
& $ff -y -hide_banner -loglevel error -f lavfi -i ("anullsrc=r={0}:cl=mono" -f $rate) -t 0.75 (Join-Path $work 'sil_tail.wav')

$list = New-Object System.Collections.Generic.List[string]
$list.Add('ffconcat version 1.0')
for ($i = 1; $i -le 10; $i++) {
    $list.Add("file 'sil_lead.wav'")
    $list.Add(("file 's{0:D2}.wav'" -f $i))
    $list.Add("file 'sil_tail.wav'")
}
$alist = Join-Path $work 'audio.txt'
[System.IO.File]::WriteAllLines($alist, $list.ToArray(), (New-Object System.Text.UTF8Encoding($false)))

$narration = Join-Path $work 'narration2.wav'
& $ff -y -hide_banner -loglevel error -f concat -safe 0 -i $alist -c:a pcm_s16le $narration
Write-Output ('built ' + $narration + '  ' + (Get-Item $narration).Length + ' bytes')

Write-Output '--- CLIP + MIX CHECK ---'
& $ff -hide_banner -i $narration -af volumedetect -f null - 2>&1 |
    Select-String -Pattern 'Duration|mean_volume|max_volume|Stream #' | ForEach-Object { Write-Output ('  ' + $_.Line.Trim()) }
