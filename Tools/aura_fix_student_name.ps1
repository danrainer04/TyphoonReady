$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$enc  = New-Object System.Text.UTF8Encoding($false)

$files = Get-ChildItem -LiteralPath $root -Recurse -Filter *.md -File |
  Where-Object { $_.FullName -notmatch '\\Library\\' -and $_.FullName -notmatch '\\reference\\' }

$changed = @()
foreach ($f in $files) {
  $t = [System.IO.File]::ReadAllText($f.FullName)
  if ($t -notmatch 'Janelle') { continue }
  $hits = ([regex]::Matches($t, 'Janelle Ann F\. Castillo')).Count
  $n = $t -replace 'Janelle Ann F\. Castillo', 'Dan Rainer P. Lebii'
  if ($n -ne $t) {
    [System.IO.File]::WriteAllText($f.FullName, $n, $enc)
    $rel = $f.FullName.Substring($root.Length + 1)
    Write-Output ("FIXED`t{0}`t{1}" -f $hits, $rel)
    $changed += $rel
  } else {
    Write-Output ("LEFT `t{0}" -f $f.FullName.Substring($root.Length + 1))
  }
}
Write-Output ("total_files=" + $changed.Count)
