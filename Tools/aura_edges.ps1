$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$img = [System.Drawing.Bitmap]::FromFile('C:\Users\lebii\TyphoonReady\Tools\demo_build\check\t15.jpg')
function Get-Lum($c) { return [int](0.299 * $c.R + 0.587 * $c.G + 0.114 * $c.B) }

# horizontal edges: sample several bright rows, take the widest run of non-bar pixels
$minX = 9999; $maxX = -1
foreach ($y in 380, 420, 450, 480, 700, 760) {
    for ($x = 0; $x -lt $img.Width; $x++) {
        if ((Get-Lum $img.GetPixel($x, $y)) -gt 70) { if ($x -lt $minX) { $minX = $x }; break }
    }
    for ($x = $img.Width - 1; $x -ge 0; $x--) {
        if ((Get-Lum $img.GetPixel($x, $y)) -gt 70) { if ($x -gt $maxX) { $maxX = $x }; break }
    }
}

# vertical edges: sample several columns, ignore the editor status bar at the very bottom
$minY = 9999; $maxY = -1
foreach ($x in 300, 500, 960, 1300, 1600) {
    for ($y = 2; $y -lt ($img.Height - 30); $y++) {
        if ((Get-Lum $img.GetPixel($x, $y)) -gt 70) { if ($y -lt $minY) { $minY = $y }; break }
    }
    for ($y = ($img.Height - 31); $y -ge 2; $y--) {
        if ((Get-Lum $img.GetPixel($x, $y)) -gt 70) { if ($y -gt $maxY) { $maxY = $y }; break }
    }
}

Write-Output ("edges  left=" + $minX + " right=" + $maxX + " top=" + $minY + " bottom=" + $maxY)
Write-Output ("crop=" + ($maxX - $minX + 1) + ":" + ($maxY - $minY + 1) + ":" + $minX + ":" + $minY)
Write-Output ("aspect=" + [Math]::Round(($maxX - $minX + 1) / ($maxY - $minY + 1), 4) + "  (16:9 = 1.7778)")
$img.Dispose()
