param([string]$Folder)

Add-Type -AssemblyName System.Runtime.WindowsRuntime
Add-Type -AssemblyName System.Drawing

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

function Await-Action($act) {
    $t = $asTaskAction.Invoke($null, @($act))
    $t.Wait(-1) | Out-Null
}

[Windows.Storage.StorageFile, Windows.Storage, ContentType = WindowsRuntime] | Out-Null
[Windows.Data.Pdf.PdfDocument, Windows.Data.Pdf, ContentType = WindowsRuntime] | Out-Null
[Windows.Storage.Streams.InMemoryRandomAccessStream, Windows.Storage.Streams, ContentType = WindowsRuntime] | Out-Null

foreach ($pdf in (Get-ChildItem -Path $Folder -Filter *.pdf | Sort-Object Name)) {
    try {
        $file = Await-Op ([Windows.Storage.StorageFile]::GetFileFromPathAsync($pdf.FullName)) ([Windows.Storage.StorageFile])
        $doc = Await-Op ([Windows.Data.Pdf.PdfDocument]::LoadFromFileAsync($file)) ([Windows.Data.Pdf.PdfDocument])

        $line = $pdf.Name + " pages=" + $doc.PageCount + " ink="
        for ($i = 0; $i -lt $doc.PageCount; $i++) {
            $pg = $doc.GetPage($i)
            $ras = New-Object Windows.Storage.Streams.InMemoryRandomAccessStream
            Await-Action ($pg.RenderToStreamAsync($ras))

            $net = [System.IO.WindowsRuntimeStreamExtensions]::AsStreamForRead($ras)
            $ms = New-Object System.IO.MemoryStream
            $net.CopyTo($ms)
            $ms.Position = 0
            $pngBytes = $ms.Length
            $bmp = New-Object System.Drawing.Bitmap($ms)

            $tw = 120
            $th = [int](120.0 * $bmp.Height / $bmp.Width)
            $thumb = New-Object System.Drawing.Bitmap($tw, $th)
            $g = [System.Drawing.Graphics]::FromImage($thumb)
            $g.DrawImage($bmp, 0, 0, $tw, $th)
            $g.Dispose()

            $dark = 0
            $total = 0
            for ($y = 0; $y -lt $th; $y++) {
                for ($x = 0; $x -lt $tw; $x++) {
                    $c = $thumb.GetPixel($x, $y)
                    $total++
                    if (($c.R + $c.G + $c.B) -lt 705) { $dark++ }
                }
            }
            $pct = [math]::Round(100.0 * $dark / $total, 2)
            $line += ("p" + ($i + 1) + "=" + $pct + "%/" + $pngBytes + "B ")

            $thumb.Dispose()
            $bmp.Dispose()
            $ms.Dispose()
            $net.Dispose()
            $ras.Dispose()
            $pg.Dispose()
        }
        Write-Output $line
    }
    catch {
        Write-Output ($pdf.Name + "  RENDER-FAILED: " + $_.Exception.Message)
    }
}
