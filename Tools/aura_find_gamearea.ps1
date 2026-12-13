$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$png = 'C:\Users\lebii\TyphoonReady\Tools\demo_build\desk.png'
$bmp = [System.Drawing.Bitmap]::FromFile($png)

function Get-Lum($c) { return [int](0.299 * $c.R + 0.587 * $c.G + 0.114 * $c.B) }
function Get-Delta($c) { return [Math]::Abs((Get-Lum $c) - $global:bgL) }

$bg  = $bmp.GetPixel(4, 500)
$bgL = Get-Lum $bg
Write-Output ("editor bg = " + $bg.R + "," + $bg.G + "," + $bg.B)

# horizontal extent, sampled across the middle of the game image
$midY  = 500
$left  = -1
$right = -1
for ($x = 0; $x -lt $bmp.Width; $x++) { if ((Get-Delta $bmp.GetPixel($x, $midY)) -gt 25) { $left = $x; break } }
for ($x = $bmp.Width - 1; $x -ge 0; $x--) { if ((Get-Delta $bmp.GetPixel($x, $midY)) -gt 25) { $right = $x; break } }

# vertical extent, sampled down the middle of the game image
# start below the Unity toolbar (100) and stop above the Windows taskbar (1030)
$midX   = [int](($left + $right) / 2)
$top    = -1
$bottom = -1
for ($y = 100; $y -lt 1030; $y++)    { if ((Get-Delta $bmp.GetPixel($midX, $y)) -gt 25) { $top = $y; break } }
for ($y = 1029; $y -ge 100; $y--)    { if ((Get-Delta $bmp.GetPixel($midX, $y)) -gt 25) { $bottom = $y; break } }

$bmp.Dispose()

$w = $right - $left + 1
$h = $bottom - $top + 1
Write-Output ("game rect x=" + $left + " y=" + $top + " w=" + $w + " h=" + $h + " aspect=" + [Math]::Round($w / $h, 4))
