$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$sub  = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$enc  = New-Object System.Text.UTF8Encoding($false)

# PdfGen writes anything outside ASCII as '?', so the sources stay ASCII by convention.
$map = [ordered]@{
  ([string][char]0x2014) = '-'      # em dash
  ([string][char]0x2013) = '-'      # en dash
  ([string][char]0x00D7) = 'x'      # multiplication sign
  ([string][char]0x2192) = '->'     # right arrow
  ([string][char]0x2018) = "'"
  ([string][char]0x2019) = "'"
  ([string][char]0x201C) = '"'
  ([string][char]0x201D) = '"'
}

$files = @()
$files += Get-ChildItem -LiteralPath $sub -Recurse -Filter *.md
$files += Get-ChildItem -LiteralPath $root -File -Filter *.md

foreach ($f in $files) {
  $t = [System.IO.File]::ReadAllText($f.FullName)
  $before = ([regex]::Matches($t, '[^\x00-\x7F]')).Count
  if ($before -eq 0) { continue }
  $n = $t
  foreach ($k in $map.Keys) { $n = $n.Replace($k, $map[$k]) }
  $after = ([regex]::Matches($n, '[^\x00-\x7F]')).Count
  [System.IO.File]::WriteAllText($f.FullName, $n, $enc)
  '{0,-46} {1,3} -> {2}' -f $f.Name, $before, $after
}
Write-Output '--- normalised'
