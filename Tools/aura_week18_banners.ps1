param([string]$ProjectRoot, [string]$OutDir)

Add-Type -AssemblyName System.Drawing

if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir | Out-Null }

$ev = Join-Path $ProjectRoot 'LEBII_Dan_Rainer_23-10260_TyphoonReady\Week_14\Evidence'
$media = Join-Path $ProjectRoot 'Tools\pptx_media'

# reference banner name -> source screenshot
$map = @(
    @{ name = 'image-1-1.png';  shot = 'E1_main_menu.png' },
    @{ name = 'image-3-1.png';  shot = 'E3_board_start.png' },
    @{ name = 'image-4-1.png';  shot = 'E4_correct_pick.png' },
    @{ name = 'image-5-1.png';  shot = 'E5_pause_overlay.png' },
    @{ name = 'image-7-1.png';  shot = 'E6_win_screen.png' },
    @{ name = 'image-7-2.png';  shot = 'E7_time_up.png' },
    @{ name = 'image-10-1.png'; shot = 'E2_how_to_play.png' },
    @{ name = 'image-11-1.png'; shot = 'E3_board_start.png' }
)

foreach ($m in $map) {
    $ref = Join-Path $media $m.name
    $ri = [System.Drawing.Image]::FromFile($ref)
    $W = $ri.Width
    $H = $ri.Height
    $ri.Dispose()

    $shot = [System.Drawing.Image]::FromFile((Join-Path $ev $m.shot))

    $bmp = New-Object System.Drawing.Bitmap($W, $H)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.Clear([System.Drawing.Color]::FromArgb(11, 27, 43))

    # blurred backdrop: the same shot, cover-cropped, softened, then darkened
    $small = New-Object System.Drawing.Bitmap([int]($W / 28), [int]($H / 28))
    $gs = [System.Drawing.Graphics]::FromImage($small)
    $gs.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $scale = [Math]::Max($small.Width / $shot.Width, $small.Height / $shot.Height)
    $dw = $shot.Width * $scale
    $dh = $shot.Height * $scale
    $gs.DrawImage($shot, [float](($small.Width - $dw) / 2), [float](($small.Height - $dh) / 2), [float]$dw, [float]$dh)
    $gs.Dispose()
    $g.DrawImage($small, 0, 0, $W, $H)

    $overlay = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(168, 9, 22, 36))
    $g.FillRectangle($overlay, 0, 0, $W, $H)
    $overlay.Dispose()

    # the sharp portrait screenshot, full height
    $fh = $H * 0.92
    $fw = $fh * $shot.Width / $shot.Height
    $fx = ($W - $fw) / 2
    $fy = ($H - $fh) / 2
    $g.DrawImage($shot, [float]$fx, [float]$fy, [float]$fw, [float]$fh)

    $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(210, 226, 238, 250), 3)
    $g.DrawRectangle($pen, [float]$fx, [float]$fy, [float]$fw, [float]$fh)
    $pen.Dispose()

    $target = Join-Path $OutDir ([System.IO.Path]::GetFileNameWithoutExtension($m.name) + '.jpg')

    # keep the decks small: cap the width and store JPEG
    if ($W -gt 1800) {
        $saved = New-Object System.Drawing.Bitmap(1800, [int](1800 * $H / $W))
        $g2 = [System.Drawing.Graphics]::FromImage($saved)
        $g2.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        $g2.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
        $g2.DrawImage($bmp, 0, 0, $saved.Width, $saved.Height)
        $g2.Dispose()
        $bmp.Dispose()
        $bmp = $saved
    }

    $codec = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
    $prms = New-Object System.Drawing.Imaging.EncoderParameters(1)
    $prms.Param[0] = New-Object System.Drawing.Imaging.EncoderParameter([System.Drawing.Imaging.Encoder]::Quality, 84L)
    $bmp.Save($target, $codec, $prms)
    $g.Dispose(); $bmp.Dispose(); $small.Dispose(); $shot.Dispose()
    Write-Output ($m.name + ' -> ' + [System.IO.Path]::GetFileName($target) + '  ' + (Get-Item $target).Length + ' bytes')
}
