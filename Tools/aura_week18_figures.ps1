param([string]$Root)

Add-Type -AssemblyName System.Drawing

$sub   = Split-Path $Root -Parent
$proj  = Split-Path $sub -Parent
$shots = Join-Path $proj 'Tools\shots2'

$fig = Join-Path $Root 'Figures'
if (-not (Test-Path $fig)) { New-Item -ItemType Directory -Path $fig | Out-Null }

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

# ---------------------------------------------------------------- figure 1
$bmp = New-Object System.Drawing.Bitmap(1200, 700)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$g.Clear($white)

RoundedBox $g 120 40 420 90 'MainMenu.unity' 'MainMenu.cs - PLAY, HOW TO PLAY and the SCOREBOARD panel'
RoundedBox $g 120 170 420 90 'Instructions.unity' 'InstructionsMenu.cs - PLAY and BACK'
RoundedBox $g 120 300 420 110 'LevelSelect.unity' 'LevelSelectMenu.cs - one row per rung, CLEARED and its best score. LevelProgress.cs is the ladder, the unlocks, the per-level bests and the top five'
RoundedBox $g 120 450 420 140 'Gameplay.unity' 'GameManager.cs, ItemShuffler.cs, CardPreview.cs, CardFlip.cs (x8), AspectFitBoard.cs, ButtonClickSfx.cs; LevelProgress.cs records the result'

Arrow $g @(300, 130, 300, 165)
Label $g 'HOW TO PLAY' 312 142

Arrow $g @(540, 85, 640, 85, 640, 355, 545, 355)
Label $g 'PLAY' 648 130

Arrow $g @(540, 215, 680, 215, 680, 330, 545, 330)
Label $g 'PLAY' 688 232

Arrow $g @(300, 410, 300, 445)
Label $g 'CHOOSE A LEVEL' 312 420

Arrow $g @(40, 355, 20, 355, 20, 85, 115, 85)
Label $g 'BACK' 26 205

Arrow $g @(540, 520, 760, 520, 760, 60, 545, 60)
Label $g 'MENU' 700 470

Label $g 'Arrows are SceneManager.LoadScene calls by scene name. RETRY and NEXT reload Gameplay itself.' 120 640

$bmp.Save((Join-Path $fig 'fig1_scene_flow.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()

# ---------------------------------------------------------------- figure 2
$bmp = New-Object System.Drawing.Bitmap(1200, 860)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$g.Clear($white)

RoundedBox $g 60 30 320 70 'Card tap' 'The Button on one card'
RoundedBox $g 480 30 420 70 'CardFlip.FlipCard()' 'Returns early if cardsLocked, if playerChoosingCard, or if the card was used'
RoundedBox $g 480 150 420 70 'RevealCard()' 'Closes, swaps the back, opens; about half a second'
RoundedBox $g 480 270 420 80 'GameManager.AnnouncePick()' 'Writes the item name and its one-line reason into the banner'
RoundedBox $g 60 410 380 90 'CollectCorrectItem()' '10 points plus the combo step, one supply, collect sound, score punch, then the next request'
RoundedBox $g 480 410 420 90 'CollectWrongItem()' 'Red tint, 1.8 s to read, then the run ends'
RoundedBox $g 60 570 380 100 'Win() or TimeUp()' 'Time bonus on a win, board locked, then LevelProgress.CompleteLevel or RecordFailedRun'
RoundedBox $g 480 570 420 100 'UpdateUI() then the end screen' 'HUD text compared before it is written; no string built when nothing changed'
RoundedBox $g 60 720 380 100 'PlayerPrefs' 'TR_Scoreboard, TR_UnlockedLevel, TR_SelectedLevel, TR_LevelBest_1..3, TR_BestScore'

Arrow $g @(380, 65, 475, 65)
Arrow $g @(690, 100, 690, 145)
Arrow $g @(690, 220, 690, 265)

# split into the two outcomes
$pen = New-Object System.Drawing.Pen($line, 2)
$g.DrawLine($pen, [float]250, [float]385, [float]690, [float]385)
$pen.Dispose()
Arrow $g @(690, 350, 690, 385)
Arrow $g @(250, 385, 250, 405)
Arrow $g @(690, 385, 690, 405)
Label $g 'correct card' 260 360
Label $g 'wrong card' 700 360

Arrow $g @(250, 500, 250, 565)
Label $g 'the level target reached' 262 522
Arrow $g @(690, 500, 690, 565)
Label $g 'run ends' 702 522
Arrow $g @(250, 670, 250, 715)
Arrow $g @(440, 620, 475, 620)
Label $g 'win' 446 596

$bmp.Save((Join-Path $fig 'fig2_data_flow.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()

# ---------------------------------------------------------------- user guide shots
function Resize-Shot([string]$src, [string]$dst, [int]$width) {
    $img = [System.Drawing.Image]::FromFile($src)
    $h = [int]($img.Height * $width / $img.Width)
    $out = New-Object System.Drawing.Bitmap($width, $h)
    $g2 = [System.Drawing.Graphics]::FromImage($out)
    $g2.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g2.DrawImage($img, 0, 0, $width, $h)
    $out.Save($dst, [System.Drawing.Imaging.ImageFormat]::Png)
    $g2.Dispose(); $out.Dispose(); $img.Dispose()
    Write-Output ($dst + '  ' + $width + 'x' + $h)
}

Resize-Shot (Join-Path $shots 'main_menu.png')    (Join-Path $fig 'ug1_main_menu.png')   560
Resize-Shot (Join-Path $shots 'board_start.png')  (Join-Path $fig 'ug2_board.png')       560
Resize-Shot (Join-Path $shots 'level_select.png') (Join-Path $fig 'ug3_level_select.png') 560
Resize-Shot (Join-Path $shots 'scoreboard.png')   (Join-Path $fig 'ug4_scoreboard.png')  560

Get-ChildItem $fig | ForEach-Object { Write-Output ($_.Name + '  ' + $_.Length + ' bytes') }
