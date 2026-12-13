$ErrorActionPreference = 'Stop'

$root   = 'C:\Users\lebii\TyphoonReady'
$sub    = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$ev     = Join-Path $sub 'Week_14\Evidence'
$fig    = Join-Path $sub 'Week_18\Figures'
$work   = Join-Path $root 'Tools\demo_build'
$outDir = Join-Path $sub 'Week_18\Demo'
$outName = 'Danrainer_Lebii_PA2_Demo.mp4'

if (-not (Test-Path $work))   { New-Item -ItemType Directory -Path $work | Out-Null }
if (-not (Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir | Out-Null }

Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Speech
Add-Type -AssemblyName System.Runtime.WindowsRuntime

$asTaskGeneric = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
    $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]
$asTaskAction = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
    $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncAction' })[0]

function Await-Op($op, $type) {
    $m = $asTaskGeneric.MakeGenericMethod($type)
    $t = $m.Invoke($null, @($op))
    $t.Wait(-1) | Out-Null
    return $t.Result
}

# =====================================================================
# Scene script
# =====================================================================
$scenes = @(
    [pscustomobject]@{
        Say      = "Typhoon Ready is a memory card game that teaches typhoon preparedness. The title screen gives two choices: how to play, or play. It is built in Unity, for Android, and it runs in portrait."
        Headline = 'Typhoon Ready'
        Lines    = @('Android  |  portrait  |  Unity', 'A memory card game about typhoon preparedness')
        Image    = (Join-Path $ev 'E1_main_menu.png')
    },
    [pscustomobject]@{
        Say      = "The how to play screen explains the round before it starts. Eight cards are dealt, six of them are real supplies, and the player has forty five seconds to find all six."
        Headline = 'How to Play'
        Lines    = @('8 cards  |  6 supplies  |  45 seconds', 'The rules screen, reachable from the menu')
        Image    = (Join-Path $ev 'E2_how_to_play.png')
    },
    [pscustomobject]@{
        Say      = "A round deals eight cards in a two by four grid. They are shown for two seconds, then flipped face down, and the clock starts at forty five."
        Headline = 'The deal'
        Lines    = @('Two second preview, then the clock runs', 'HUD: score, supplies found, time left, pause')
        Image    = (Join-Path $ev 'E3_board_start.png')
    },
    [pscustomobject]@{
        Say      = "Tap a supply and it stays revealed. Each correct pick scores ten points, and a banner explains what the item is for. Here, water: three days per person."
        Headline = 'A correct pick'
        Lines    = @('+10 points per supply found', 'One line on why the item matters in an evacuation')
        Image    = (Join-Path $ev 'E4_correct_pick.png')
    },
    [pscustomobject]@{
        Say      = "Two of the eight cards are decoys: a toy, and a television. Pick either one and the card turns red, and the run ends on the spot."
        Headline = 'The decoys'
        Lines    = @('Toy and television are the wrong picks', 'One wrong card ends the run outright')
        Image    = (Join-Path $ev 'E3_board_start.png')
        Dim      = $true
    },
    [pscustomobject]@{
        Say      = "Pause freezes the board and the clock. The run carries on exactly where it stopped."
        Headline = 'Pause'
        Lines    = @('Clock and board freeze', 'Resume puts the player back on the same card')
        Image    = (Join-Path $ev 'E5_pause_overlay.png')
    },
    [pscustomobject]@{
        Say      = "Collect all six supplies and the round is won. Every second left on the clock is worth two bonus points, and the best score is kept on the device."
        Headline = 'Winning a round'
        Lines    = @('+2 points for every second left', 'BEST score is stored on the phone')
        Image    = (Join-Path $ev 'E6_win_screen.png')
    },
    [pscustomobject]@{
        Say      = "Run out of time and the round ends there. Both endings offer the same two choices: main menu, or restart."
        Headline = 'Running out of time'
        Lines    = @('Time up ends the round', 'Main menu, or restart')
        Image    = (Join-Path $ev 'E7_time_up.png')
    },
    [pscustomobject]@{
        Say      = "Under the hood it is Unity six thousand, with the Universal Render Pipeline, and C sharp throughout. Eight scripts and three scenes cover the whole game."
        Headline = 'Under the hood'
        Lines    = @('Unity 6000.6.2f1  |  URP 17.6.0  |  C#', '8 scripts  |  main menu, instructions, gameplay')
        Image    = (Join-Path $fig 'fig1_scene_flow.png')
    },
    [pscustomobject]@{
        Say      = "The build targets Android eight and up, on sixty four bit ARM. The APK, the reports and the evidence are all in the submission folder."
        Headline = 'The build'
        Lines    = @('Android 8.0+ (minSdk 26)  |  ARM64  |  debug signed', 'APK, reports and evidence ship with the package')
        Image    = (Join-Path $ev 'E6_win_screen.png')
        Dim      = $true
    }
)

Write-Output ('scenes = ' + $scenes.Count)

# =====================================================================
# 1. Narration -> one WAV per scene
# =====================================================================
$synth = New-Object System.Speech.Synthesis.SpeechSynthesizer
$synth.SelectVoice('Microsoft David Desktop')
$synth.Rate   = -1
$synth.Volume = 100

for ($i = 0; $i -lt $scenes.Count; $i++) {
    $wav = Join-Path $work ('s{0:D2}.wav' -f ($i + 1))
    $synth.SetOutputToWaveFile($wav)
    $synth.Speak($scenes[$i].Say)
    Write-Output ('VOICE  s{0:D2}  {1}' -f ($i + 1), $scenes[$i].Say.Substring(0, 40))
}
$synth.SetOutputToNull()
$synth.Dispose()

# =====================================================================
# 2. Read the WAVs, add a lead-in / tail, and join them into one track
#    so the audio timeline and the video timeline are identical
# =====================================================================
function Read-Wav([string]$path) {
    $b   = [System.IO.File]::ReadAllBytes($path)
    $pos = 12
    $fmt = $null
    $dat = $null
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
        elseif ($id -eq 'data') {
            $dat = New-Object 'byte[]' $sz
            [Array]::Copy($b, $pos + 8, $dat, 0, $sz)
        }
        $pos += 8 + $sz + ($sz % 2)
    }
    return @{ Fmt = $fmt; Data = $dat }
}

$lead = 0.35
$tail = 0.75
$timeline = New-Object System.IO.MemoryStream
$fmt0 = $null
$durations = @()

for ($i = 0; $i -lt $scenes.Count; $i++) {
    $r = Read-Wav (Join-Path $work ('s{0:D2}.wav' -f ($i + 1)))
    if ($null -eq $fmt0) { $fmt0 = $r.Fmt }
    $blockAlign = $fmt0.Channels * ($fmt0.Bits / 8)
    $bytesPerSec = $fmt0.SampleRate * $blockAlign
    $leadBytes = [int]($lead * $bytesPerSec)
    $tailBytes = [int]($tail * $bytesPerSec)
    $silence = New-Object 'byte[]' ([Math]::Max($leadBytes, $tailBytes))

    $timeline.Write($silence, 0, $leadBytes)
    $timeline.Write($r.Data, 0, $r.Data.Length)
    $timeline.Write($silence, 0, $tailBytes)

    $sec = ($leadBytes + $r.Data.Length + $tailBytes) / $bytesPerSec
    $durations += $sec
    Write-Output ('AUDIO  s{0:D2}  {1:N2}s' -f ($i + 1), $sec)
}

$pcm = $timeline.ToArray()
$wavOut = Join-Path $work 'narration.wav'
$blockAlign = $fmt0.Channels * ($fmt0.Bits / 8)
$ms = New-Object System.IO.MemoryStream
$bw = New-Object System.IO.BinaryWriter $ms
$bw.Write([System.Text.Encoding]::ASCII.GetBytes('RIFF'))
$bw.Write([int](36 + $pcm.Length))
$bw.Write([System.Text.Encoding]::ASCII.GetBytes('WAVE'))
$bw.Write([System.Text.Encoding]::ASCII.GetBytes('fmt '))
$bw.Write([int]16)
$bw.Write([int16]1)
$bw.Write([int16]$fmt0.Channels)
$bw.Write([int]$fmt0.SampleRate)
$bw.Write([int]($fmt0.SampleRate * $blockAlign))
$bw.Write([int16]$blockAlign)
$bw.Write([int16]$fmt0.Bits)
$bw.Write([System.Text.Encoding]::ASCII.GetBytes('data'))
$bw.Write([int]$pcm.Length)
$bw.Write($pcm)
$bw.Flush()
[System.IO.File]::WriteAllBytes($wavOut, $ms.ToArray())
$bw.Close(); $ms.Close()
Write-Output ('narration.wav  {0} bytes  total {1:N2}s' -f $pcm.Length, (($durations | Measure-Object -Sum).Sum))

# =====================================================================
# 3. Compose one 1920x1080 frame per scene
# =====================================================================
$W = 1920; $H = 1080
$panelX = 742; $panelW = 1110
$accent = [System.Drawing.Color]::FromArgb(240, 166, 75)
$ink    = [System.Drawing.Color]::FromArgb(242, 246, 249)
$dimInk = [System.Drawing.Color]::FromArgb(169, 188, 201)

function New-Font([single]$size, [System.Drawing.FontStyle]$style) {
    return New-Object System.Drawing.Font('Segoe UI', $size, $style, [System.Drawing.GraphicsUnit]::Pixel)
}

function Wrap-Text($g, [string]$text, $font, [single]$maxW) {
    $words = $text -split ' '
    $lines = @()
    $cur = ''
    foreach ($wd in $words) {
        $try = if ($cur) { $cur + ' ' + $wd } else { $wd }
        if ($g.MeasureString($try, $font).Width -le $maxW) { $cur = $try }
        else { if ($cur) { $lines += $cur }; $cur = $wd }
    }
    if ($cur) { $lines += $cur }
    return $lines
}

$imgCache = @{}
for ($i = 0; $i -lt $scenes.Count; $i++) {
    $s = $scenes[$i]
    $bmp = New-Object System.Drawing.Bitmap($W, $H)
    $g   = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode     = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit

    $bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        (New-Object System.Drawing.Point(0, 0)),
        (New-Object System.Drawing.Point(0, $H)),
        [System.Drawing.Color]::FromArgb(10, 26, 38),
        [System.Drawing.Color]::FromArgb(5, 15, 23))
    $g.FillRectangle($bg, 0, 0, $W, $H)
    $bg.Dispose()

    # left stage
    $stageX = 70; $stageY = 60; $stageW = 620; $stageH = 960
    $stage = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 8, 20, 30))
    $g.FillRectangle($stage, $stageX, $stageY, $stageW, $stageH)
    $stage.Dispose()

    if ($s.Image -and (Test-Path $s.Image)) {
        if (-not $imgCache.ContainsKey($s.Image)) { $imgCache[$s.Image] = [System.Drawing.Image]::FromFile($s.Image) }
        $img = $imgCache[$s.Image]
        $scale = [Math]::Min($stageW / $img.Width, $stageH / $img.Height)
        $nw = [int]($img.Width * $scale)
        $nh = [int]($img.Height * $scale)
        $nx = $stageX + [int](($stageW - $nw) / 2)
        $ny = $stageY + [int](($stageH - $nh) / 2)
        $g.DrawImage($img, $nx, $ny, $nw, $nh)
        if ($s.Dim) {
            $shade = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(150, 4, 10, 16))
            $g.FillRectangle($shade, $nx, $ny, $nw, $nh)
            $shade.Dispose()
        }
        $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(70, 255, 255, 255)), 1.5
        $g.DrawRectangle($pen, $nx, $ny, $nw - 1, $nh - 1)
        $pen.Dispose()
    }

    # accent rule
    $bar = New-Object System.Drawing.SolidBrush $accent
    $g.FillRectangle($bar, $panelX - 40, $stageY, 4, $stageH)
    $bar.Dispose()

    # scene number
    $fNum = New-Font 26 ([System.Drawing.FontStyle]::Bold)
    $numBrush = New-Object System.Drawing.SolidBrush $accent
    $g.DrawString(('{0:D2} / {1:D2}' -f ($i + 1), $scenes.Count), $fNum, $numBrush, $panelX, 96)
    $numBrush.Dispose(); $fNum.Dispose()

    # headline
    $fHead = New-Font 62 ([System.Drawing.FontStyle]::Bold)
    $headBrush = New-Object System.Drawing.SolidBrush $ink
    $y = 150
    foreach ($ln in (Wrap-Text $g $s.Headline $fHead $panelW)) {
        $g.DrawString($ln, $fHead, $headBrush, $panelX, $y)
        $y += 74
    }
    $headBrush.Dispose(); $fHead.Dispose()

    # rule under headline
    $ruleBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(60, 255, 255, 255))
    $g.FillRectangle($ruleBrush, $panelX, ($y + 12), 260, 2)
    $ruleBrush.Dispose()
    $y += 54

    # body lines
    $fBody = New-Font 34 ([System.Drawing.FontStyle]::Regular)
    $bodyBrush = New-Object System.Drawing.SolidBrush $dimInk
    foreach ($line in $s.Lines) {
        foreach ($wl in (Wrap-Text $g $line $fBody ($panelW - 20))) {
            $g.DrawString($wl, $fBody, $bodyBrush, $panelX, $y)
            $y += 48
        }
        $y += 14
    }
    $bodyBrush.Dispose(); $fBody.Dispose()

    # footer
    $fFoot = New-Font 22 ([System.Drawing.FontStyle]::Regular)
    $footBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(120, 169, 188, 201))
    $g.DrawString('TYPHOON READY', $fFoot, $footBrush, $panelX, ($H - 96))
    $fRight = New-Font 22 ([System.Drawing.FontStyle]::Regular)
    $rightText = 'MOBILE DEV 002  |  Advanced Mobile Application Development'
    $rightW = $g.MeasureString($rightText, $fRight).Width
    $g.DrawString($rightText, $fRight, $footBrush, ($W - 70 - $rightW), ($H - 96))
    $footBrush.Dispose(); $fFoot.Dispose(); $fRight.Dispose()

    # progress bar
    $trackBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(40, 255, 255, 255))
    $g.FillRectangle($trackBrush, 70, ($H - 46), ($W - 140), 3)
    $trackBrush.Dispose()
    $doneBrush = New-Object System.Drawing.SolidBrush $accent
    $g.FillRectangle($doneBrush, 70, ($H - 46), [int](($W - 140) * ($i + 1) / $scenes.Count), 3)
    $doneBrush.Dispose()

    $g.Dispose()
    $frame = Join-Path $work ('f{0:D2}.jpg' -f ($i + 1))
    $codec = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
    $ep = New-Object System.Drawing.Imaging.EncoderParameters 1
    $ep.Param[0] = New-Object System.Drawing.Imaging.EncoderParameter ([System.Drawing.Imaging.Encoder]::Quality), ([int64]92)
    $bmp.Save($frame, $codec, $ep)
    $bmp.Dispose()
    Write-Output ('FRAME  f{0:D2}  {1}' -f ($i + 1), $s.Headline)
}

# =====================================================================
# 4. Encoding is done by Tools/aura_demo_encode.ps1 (ffmpeg, H.264 + AAC).
#    The WinRT MediaComposition block below is kept only as a record of the
#    attempt: PowerShell cannot call Add() on the projected WinRT vector.
# =====================================================================
Write-Output 'FRAMES + NARRATION READY'
exit 0

[Windows.Media.Editing.MediaComposition,     Windows.Media.Editing, ContentType = WindowsRuntime] | Out-Null
[Windows.Media.Editing.MediaClip,            Windows.Media.Editing, ContentType = WindowsRuntime] | Out-Null
[Windows.Media.Editing.BackgroundAudioTrack, Windows.Media.Editing, ContentType = WindowsRuntime] | Out-Null
[Windows.Media.Transcoding.TranscodeFailureReason, Windows.Media, ContentType = WindowsRuntime] | Out-Null
[Windows.Storage.StorageFile,   Windows.Storage, ContentType = WindowsRuntime] | Out-Null
[Windows.Storage.StorageFolder, Windows.Storage, ContentType = WindowsRuntime] | Out-Null
[Windows.Storage.CreationCollisionOption, Windows.Storage, ContentType = WindowsRuntime] | Out-Null

$comp = New-Object Windows.Media.Editing.MediaComposition

for ($i = 0; $i -lt $scenes.Count; $i++) {
    $file = Await-Op ([Windows.Storage.StorageFile]::GetFileFromPathAsync((Join-Path $work ('f{0:D2}.jpg' -f ($i + 1))))) ([Windows.Storage.StorageFile])
    $clip = Await-Op ([Windows.Media.Editing.MediaClip]::CreateFromImageFileAsync($file, [TimeSpan]::FromSeconds([double]$durations[$i]))) ([Windows.Media.Editing.MediaClip])
    $comp.Clips.Add($clip)
    Write-Output ('CLIP   {0:D2}  {1:N2}s' -f ($i + 1), $durations[$i])
}

$audioFile = Await-Op ([Windows.Storage.StorageFile]::GetFileFromPathAsync($wavOut)) ([Windows.Storage.StorageFile])
$track = Await-Op ([Windows.Media.Editing.BackgroundAudioTrack]::CreateFromAudioFileAsync($audioFile, $false)) ([Windows.Media.Editing.BackgroundAudioTrack])
$comp.BackgroundAudioTracks.Add($track)

$destFolder = Await-Op ([Windows.Storage.StorageFolder]::GetFolderFromPathAsync($outDir)) ([Windows.Storage.StorageFolder])
$destFile   = Await-Op ($destFolder.CreateFileAsync($outName, [Windows.Storage.CreationCollisionOption]::ReplaceExisting)) ([Windows.Storage.StorageFile])

Write-Output 'RENDER start'
$reason = Await-Op ($comp.RenderToFileAsync($destFile)) ([Windows.Media.Transcoding.TranscodeFailureReason])
Write-Output ('RENDER reason=' + $reason)
Write-Output ('OUTPUT ' + (Join-Path $outDir $outName) + '  ' + (Get-Item (Join-Path $outDir $outName)).Length + ' bytes')
Write-Output 'DONE'
