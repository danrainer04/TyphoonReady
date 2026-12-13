$ErrorActionPreference = 'Stop'
$rb  = 'C:\$Recycle.Bin\S-1-5-21-3236254445-3128807136-3005082413-1001'
$w18 = 'C:\Users\lebii\TyphoonReady\LEBII_Dan_Rainer_23-10260_TyphoonReady\Week_18'
$enc = New-Object System.Text.UTF8Encoding($false)

$map = [ordered]@{
  '$RYSRSEK.md' = 'Danrainer_Lebii_PA2.md'
  '$R69VT5R.md' = 'Danrainer_Lebii_PA2_Technical_Report.md'
  '$R5N67JZ.md' = 'Danrainer_Lebii_PA2_User_Guide.md'
  '$R6TRPSU.md' = 'Danrainer_Lebii_PA2_Evidence_Portfolio.md'
  '$RLR3I60.md' = 'Danrainer_Lebii_PA2_Originality_Declaration.md'
  '$R0YP176.md' = 'Danrainer_Lebii_Week18_Reflection.md'
}

foreach ($k in $map.Keys) {
  $src = Join-Path $rb $k
  $dst = Join-Path $w18 $map[$k]
  if (-not (Test-Path -LiteralPath $src)) { Write-Output ("NORESTORE`t" + $k); continue }
  $t = [System.IO.File]::ReadAllText($src)
  $hits = ([regex]::Matches($t, 'Janelle Ann F\. Castillo')).Count
  $n = $t -replace 'Janelle Ann F\. Castillo', 'Dan Rainer P. Lebii'
  [System.IO.File]::WriteAllText($dst, $n, $enc)
  Write-Output ("RESTORED`t{0}`tname_hits={1}`tbytes={2}" -f $map[$k], $hits, $n.Length)
}

Write-Output '--- residual name check in restored files:'
Get-ChildItem -LiteralPath $w18 -Filter *.md | ForEach-Object {
  $t = [System.IO.File]::ReadAllText($_.FullName)
  if ($t -match 'Janelle|Castillo') { Write-Output ("STILL`t" + $_.Name) }
}
Write-Output '--- spot checks:'
Get-ChildItem -LiteralPath $w18 -Filter *.md | ForEach-Object {
  $t = [System.IO.File]::ReadAllText($_.FullName)
  $stu = if ($t -match '\| Student \| ([^|]+)\|') { $Matches[1].Trim() } else { '(no student row)' }
  $nxt = if ($t -match 'NEXT button') { 'has NEXT-button fix' } else { '' }
  Write-Output ("{0}`t{1}`t{2}" -f $_.Name, $stu, $nxt)
}
