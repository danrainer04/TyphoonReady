param([string]$Root)

Add-Type -AssemblyName System.Drawing

$fig = Join-Path $Root 'Figures'
$evd = Join-Path $Root 'Evidence'
if (-not (Test-Path $fig)) { New-Item -ItemType Directory -Path $fig | Out-Null }
if (-not (Test-Path $evd)) { New-Item -ItemType Directory -Path $evd | Out-Null }

$navy  = [System.Drawing.Color]::FromArgb(23, 50, 77)
$mid   = [System.Drawing.Color]::FromArgb(69, 104, 140)
$line  = [System.Drawing.Color]::FromArgb(47, 93, 140)
$fill  = [System.Drawing.Color]::FromArgb(234, 241, 248)
$white = [System.Drawing.Color]::White

function RoundedBox($g, [double]$x, [double]$y, [double]$w, [double]$h, [string]$title, [string]$sub) {
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $r = 10
    $path.AddArc($x, $y, $r * 2, $r * 2, 180, 90)
    $path.AddArc($x + $w - $r * 2, $y, $r * 2, $r * 2, 270, 90)
    $path.AddArc($x + $w - $r * 2, $y + $h - $r * 2, $r * 2, $r * 2, 0, 90)
    $path.AddArc($x, $y + $h - $r * 2, $r * 2, $r * 2, 90, 90)
    $path.CloseFigure()
    $brush = New-Object System.Drawing.SolidBrush($fill)
    $pen = New-Object System.Drawing.Pen($line, 2)
    $g.FillPath($brush, $path)
    $g.DrawPath($pen, $path)
    $brush.Dispose(); $pen.Dispose(); $path.Dispose()

    $fTitle = New-Object System.Drawing.Font('Arial', 12, [System.Drawing.FontStyle]::Bold)
    $fSub = New-Object System.Drawing.Font('Arial', 9)
    $bTitle = New-Object System.Drawing.SolidBrush($navy)
    $bSub = New-Object System.Drawing.SolidBrush($mid)
    $g.DrawString($title, $fTitle, $bTitle, ($x + 12), ($y + 10))
    if ($sub -ne '') { $g.DrawString($sub, $fSub, $bSub, (New-Object System.Drawing.RectangleF(($x + 12), ($y + 34), ($w - 24), ($h - 40)))) }
    $fTitle.Dispose(); $fSub.Dispose(); $bTitle.Dispose(); $bSub.Dispose()
}

function Arrow($g, [double[]]$pts) {
    $pen = New-Object System.Drawing.Pen($line, 2)
    $pen.CustomEndCap = New-Object System.Drawing.Drawing2D.AdjustableArrowCap(5, 6, $true)
    for ($i = 0; $i -lt $pts.Count - 2; $i += 2) {
        $g.DrawLine($pen, [float]$pts[$i], [float]$pts[$i + 1], [float]$pts[$i + 2], [float]$pts[$i + 3])
    }
    $pen.Dispose()
}

function Label($g, [string]$text, [double]$x, [double]$y) {
    $f = New-Object System.Drawing.Font('Arial', 9, [System.Drawing.FontStyle]::Bold)
    $b = New-Object System.Drawing.SolidBrush($navy)
    $g.DrawString($text, $f, $b, $x, $y)
    $f.Dispose(); $b.Dispose()
}

# ------------------------------------------------- figure 1: the gameplay loop
$bmp = New-Object System.Drawing.Bitmap(1200, 770)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$g.Clear($white)

RoundedBox $g 360 20  480 64 '1. Main menu'  'PLAY opens LevelSelect; the chosen level loads Gameplay.unity'
RoundedBox $g 360 104 480 64 '2. The deal'   'ItemShuffler throws eight cards from the centre into shuffled slots'
RoundedBox $g 360 188 480 64 '3. The preview' 'CardPreview turns every card up for two seconds, then all eight turn down'
RoundedBox $g 360 272 480 64 '4. One tap'    'CardFlip.FlipCard() - ignored if the board is locked or a pick is already running'
RoundedBox $g 80  372 480 80 '5a. A supply' 'Green tint, ten points plus +5 per combo link, one more supply, and the reason in the banner'
RoundedBox $g 640 372 480 80 '5b. A decoy'  'Red tint, 1.8 seconds to read the reason, then the run ends'
RoundedBox $g 80  480 480 80 '6a. The sixth supply: win' 'Ten points for the pick, then two points for every whole second left'
RoundedBox $g 640 480 480 80 '6b. The clock reaches zero: time up' 'No bonus; the banner reports how many supplies were packed'
RoundedBox $g 360 596 480 64 '7. End screen, BEST: n' 'LevelProgress keeps a per-level best and a top-five board'

Arrow $g @(600, 84, 600, 102)
Arrow $g @(600, 168, 600, 186)
Arrow $g @(600, 252, 600, 270)

$pen = New-Object System.Drawing.Pen($line, 2)
$g.DrawLine($pen, [float]600, [float]336, [float]600, [float]352)
$g.DrawLine($pen, [float]320, [float]352, [float]880, [float]352)
$pen.Dispose()
Arrow $g @(320, 352, 320, 370)
Arrow $g @(880, 352, 880, 370)
Label $g 'a supply card' 180 356
Label $g 'a decoy card' 740 356

Arrow $g @(320, 452, 320, 478)
Arrow $g @(880, 452, 880, 478)
Arrow $g @(320, 560, 320, 580, 500, 580, 500, 594)
Arrow $g @(880, 560, 880, 580, 700, 580, 700, 594)

# the loop closes: RESTART reloads the gameplay scene, MAIN MENU goes back to the menu
Arrow $g @(360, 628, 40, 628, 40, 136, 355, 136)
Label $g 'RESTART' 58 300
Label $g 'reloads the scene,' 58 318
Label $g 'so board, clock' 58 336
Label $g 'and score reset' 58 354

Arrow $g @(840, 628, 1145, 628, 1145, 52, 845, 52)
Label $g 'MAIN MENU' 1046 300
Label $g 'back to 1' 1046 318

Label $g 'Every step is a rule of the game: the request plate names the supply that pays the combo bonus, the clock' 80 682
Label $g 'forbids dawdling, and the reason on each card is the lesson.' 80 700

$bmp.Save((Join-Path $fig 'fig1_gameplay_loop.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()

# ------------------------------------------------- figure 2: the record's data flow
$bmp = New-Object System.Drawing.Bitmap(1200, 580)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$g.Clear($white)

RoundedBox $g 60  30  380 70 'The run ends' 'Win(), TimeUp() or CollectWrongItem()'
RoundedBox $g 520 30  600 70 'LevelProgress.CompleteLevel(level, score)' 'LevelProgress.cs - per-level best, unlock of the next level, board entry'
RoundedBox $g 520 150 600 70 'PlayerPrefs: TR_LevelBest_n, TR_UnlockedLevel, TR_Scoreboard' 'The board is kept as "score,level|score,level", top five, highest first'
RoundedBox $g 520 270 600 70 'SetInt / SetString, then PlayerPrefs.Save()' 'Three integers and one string, on this device only'
RoundedBox $g 60  400 460 80 'The end-screen banner' 'BEST: n - printed with the score and the reason'
RoundedBox $g 600 400 520 80 'Nothing leaves the device' 'No name, no account, no network call, no analytics and no ad SDK'

Arrow $g @(440, 65, 515, 65)
Arrow $g @(820, 100, 820, 148)
Arrow $g @(820, 220, 820, 268)
Arrow $g @(520, 305, 290, 305, 290, 398)
Label $g 'printed at the end of every run' 300 316

Label $g 'The record is a handful of PlayerPrefs keys: each level best, the unlock state and a top-five board.' 80 510

$bmp.Save((Join-Path $fig 'fig2_data_flow.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()

# ------------------------------------------------- evidence copies
$w14 = Join-Path (Split-Path $Root -Parent) 'Week_14\Evidence'

Copy-Item (Join-Path $w14 'E3_board_start.png')  (Join-Path $evd 'E1_gameplay_loop.png')        -Force
Copy-Item (Join-Path $fig 'fig2_data_flow.png')  (Join-Path $evd 'E2_data_flow.png')            -Force
Copy-Item (Join-Path $w14 'E6_win_screen.png')   (Join-Path $evd 'E3_win_best_score.png')       -Force
Copy-Item (Join-Path $w14 'E7_time_up.png')      (Join-Path $evd 'E4_time_up_best_score.png')   -Force

# PDF-sized copies of the two end screens, so both documents embed the same images
function Resize-Shot([string]$src, [string]$dst, [int]$width) {
    $img = [System.Drawing.Image]::FromFile($src)
    $h = [int]($img.Height * $width / $img.Width)
    $out = New-Object System.Drawing.Bitmap($width, $h)
    $g2 = [System.Drawing.Graphics]::FromImage($out)
    $g2.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g2.DrawImage($img, 0, 0, $width, $h)
    $codec = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
    $prm = New-Object System.Drawing.Imaging.EncoderParameters(1)
    $prm.Param[0] = New-Object System.Drawing.Imaging.EncoderParameter([System.Drawing.Imaging.Encoder]::Quality, [long]88)
    $out.Save($dst, $codec, $prm)
    $g2.Dispose(); $out.Dispose(); $img.Dispose()
    Write-Output ($dst + '  ' + $width + 'x' + $h)
}

# PDF figures: the top band of each end screen - HUD, headline, result banner with BEST, buttons
function Crop-Shot([string]$src, [string]$dst, [int]$width, [int]$keepTop, [int]$srcTop) {
    $img = [System.Drawing.Image]::FromFile($src)
    $h = [int]($img.Height * $width / $img.Width)
    $out = New-Object System.Drawing.Bitmap($width, $keepTop)
    $g2 = [System.Drawing.Graphics]::FromImage($out)
    $g2.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $srcRect = New-Object System.Drawing.Rectangle(0, $srcTop, $img.Width, [int]($img.Height * $keepTop / $h))
    $dstRect = New-Object System.Drawing.Rectangle(0, 0, $width, $keepTop)
    $g2.DrawImage($img, $dstRect, $srcRect, [System.Drawing.GraphicsUnit]::Pixel)
    $codec = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
    $prm = New-Object System.Drawing.Imaging.EncoderParameters(1)
    $prm.Param[0] = New-Object System.Drawing.Imaging.EncoderParameter([System.Drawing.Imaging.Encoder]::Quality, [long]88)
    $out.Save($dst, $codec, $prm)
    $g2.Dispose(); $out.Dispose(); $img.Dispose()
    Write-Output ($dst + '  ' + $width + 'x' + $keepTop)
}

Crop-Shot (Join-Path $evd 'E3_win_best_score.png')     (Join-Path $fig 'pt5_fig1_win.jpg')     640 360 520
Crop-Shot (Join-Path $evd 'E4_time_up_best_score.png') (Join-Path $fig 'pt5_fig2_time_up.jpg') 640 360 520

Write-Output '---'
Get-ChildItem $fig | ForEach-Object { Write-Output ($_.Name + '  ' + $_.Length + ' bytes') }
Get-ChildItem $evd | ForEach-Object { Write-Output ($_.Name + '  ' + $_.Length + ' bytes') }
