$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$pptx = 'C:\Users\lebii\TyphoonReady\LEBII_Dan_Rainer_23-10260_TyphoonReady\Week_18\Danrainer_Lebii_PA2_Presentation.pptx'
$tmp  = Join-Path $env:TEMP ('deck_' + [guid]::NewGuid().ToString('N') + '.pptx')
$old  = 'Janelle Ann F. Castillo'
$new  = 'Dan Rainer P. Lebii'
$enc  = New-Object System.Text.UTF8Encoding($false)
$patched = @()

$src = [System.IO.Compression.ZipFile]::OpenRead($pptx)
try {
  $dst = [System.IO.Compression.ZipFile]::Open($tmp, 'Create')
  try {
    foreach ($e in $src.Entries) {
      $entry = $dst.CreateEntry($e.FullName, [System.IO.Compression.CompressionLevel]::Optimal)
      $entry.LastWriteTime = $e.LastWriteTime
      $inS = $e.Open()
      $outS = $entry.Open()
      try {
        if ($e.FullName -like '*.xml') {
          $sr = New-Object System.IO.StreamReader($inS, [System.Text.Encoding]::UTF8)
          $text = $sr.ReadToEnd()
          $sr.Dispose()
          if ($text.Contains($old)) {
            $text = $text.Replace($old, $new)
            $patched += $e.FullName
          }
          $bytes = $enc.GetBytes($text)
          $outS.Write($bytes, 0, $bytes.Length)
        } else {
          $inS.CopyTo($outS)
        }
      } finally {
        $outS.Dispose()
        if ($inS.CanRead) { $inS.Dispose() }
      }
    }
  } finally { $dst.Dispose() }
} finally { $src.Dispose() }

Copy-Item -LiteralPath $tmp -Destination $pptx -Force
Remove-Item -LiteralPath $tmp -Force

Write-Output '--- entries patched:'
$patched | ForEach-Object { Write-Output $_ }

Write-Output '--- verify:'
$z = [System.IO.Compression.ZipFile]::OpenRead($pptx)
try {
  foreach ($n in @('ppt/slides/slide1.xml', 'docProps/core.xml')) {
    $e = $z.GetEntry($n)
    $sr = New-Object System.IO.StreamReader($e.Open(), [System.Text.Encoding]::UTF8)
    $t = $sr.ReadToEnd(); $sr.Dispose()
    $bad = ([regex]::Matches($t, 'Janelle|Castillo')).Count
    $good = ([regex]::Matches($t, 'Dan Rainer P\. Lebii')).Count
    Write-Output ("{0}`tleftover_name={1}`tnew_name={2}" -f $n, $bad, $good)
  }
} finally { $z.Dispose() }
Write-Output ('bytes=' + (Get-Item -LiteralPath $pptx).Length)
