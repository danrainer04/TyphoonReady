$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$old  = 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$new  = 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$enc  = New-Object System.Text.UTF8Encoding($false)

$oldPath = Join-Path $root $old
$newPath = Join-Path $root $new

if (Test-Path -LiteralPath $oldPath) {
  if (Test-Path -LiteralPath $newPath) { throw "Destination already exists: $newPath" }
  Rename-Item -LiteralPath $oldPath -NewName $new
  Write-Output "RENAMED`t$old -> $new"
} elseif (Test-Path -LiteralPath $newPath) {
  Write-Output "ALREADY`t$new"
} else {
  throw "Neither folder found"
}

# patch every tooling script that hardcodes the folder name
$tools = Get-ChildItem -LiteralPath (Join-Path $root 'Tools') -Recurse -File |
  Where-Object { $_.Extension -in '.ps1', '.cs' }
foreach ($f in $tools) {
  $t = [System.IO.File]::ReadAllText($f.FullName)
  if ($t.Contains($old)) {
    [System.IO.File]::WriteAllText($f.FullName, $t.Replace($old, $new), $enc)
    Write-Output ("TOOL`t" + $f.Name)
  }
}

# patch the one document that quotes the folder in a path example
$md = Join-Path $newPath 'Week_17\Danrainer_Lebii_PT7_Evidence_Index.md'
$t = [System.IO.File]::ReadAllText($md)
if ($t.Contains($old)) {
  [System.IO.File]::WriteAllText($md, $t.Replace($old, $new), $enc)
  Write-Output "DOC`tDanrainer_Lebii_PT7_Evidence_Index.md"
}
