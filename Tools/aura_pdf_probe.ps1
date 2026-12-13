$ErrorActionPreference = 'Stop'
$exe   = 'C:\Users\lebii\TyphoonReady\Tools\pdf\PdfGen.exe'
$probe = 'C:\Users\lebii\TyphoonReady\Tools\pdfprobe'
$src   = 'C:\Users\lebii\TyphoonReady\LEBII_Dan_Rainer_23-10260_TyphoonReady\Week_15\Danrainer_Lebii_Week15_Reflection.md'
$enc   = New-Object System.Text.UTF8Encoding($false)

if (Test-Path $probe) { Remove-Item $probe -Recurse -Force }
New-Item -ItemType Directory -Path $probe | Out-Null

$t = [System.IO.File]::ReadAllText($src)
$t = $t -replace "`r`n", "`n"

# split off the H1 line
$idx  = $t.IndexOf("`n")
$h1   = $t.Substring(0, $idx).TrimEnd()
$body = $t.Substring($idx + 1).TrimStart("`n")

$variants = [ordered]@{
  'a_orig'  = $t
  'e_rule'  = $h1 + "`n`n---`n`n" + $body
  'f_table' = $h1 + @"

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Week | 15 |
| Date | December 5, 2026 |

---

"@ + $body
  'g_h2'    = $h1 + "`n`n## Body`n`n" + $body
}

foreach ($k in $variants.Keys) {
  $md  = Join-Path $probe ($k + '.md')
  $pdf = Join-Path $probe ($k + '.pdf')
  [System.IO.File]::WriteAllText($md, $variants[$k], $enc)
  $out = & $exe $md $pdf 'Week 15 Reflection' nocontents 2>&1
  Write-Output ("$k`t" + (($out | Out-String).Trim()))
}
