$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$sub  = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady'

& (Join-Path $root 'Tools\aura_docs_regen.ps1') | Out-Null

Write-Output 'file / pages / bytes / text runs  (a body-less PDF shows a handful of runs)'
foreach ($pdf in (Get-ChildItem -LiteralPath $sub -Recurse -Filter *.pdf)) {
  $t     = [System.IO.File]::ReadAllText($pdf.FullName)
  $runs  = ([regex]::Matches($t, '\)\s*Tj')).Count
  $pages = ([regex]::Matches($t, '/Type /Page [^s]')).Count
  if ($pages -eq 0) { $pages = ([regex]::Matches($t, '/Type /Pages')).Count }
  $md = [System.IO.Path]::ChangeExtension($pdf.FullName, '.md')
  $mdChars = if (Test-Path -LiteralPath $md) { [System.IO.File]::ReadAllText($md).Length } else { 0 }
  $flag = if ($mdChars -gt 1500 -and $runs -lt 20) { '  <== BODY MISSING' } else { '' }
  '{0,-46} {1,3} {2,8:N0} {3,5}{4}' -f $pdf.Name, $pages, $pdf.Length, $runs, $flag
}
