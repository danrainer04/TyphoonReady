$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$w    = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady\Week_13'
$exe  = Join-Path $root 'Tools\pdf\PdfGen.exe'

$jobs = @(
  @('Castillo_Janelle_Ann_PT5',                'PT5',               'contents'),
  @('Castillo_Janelle_Ann_SA5',                'SA5',               'contents'),
  @('Castillo_Janelle_Ann_Week13_Reflection',  'Week 13 Reflection','nocontents')
)

foreach ($j in $jobs) {
  $md  = Join-Path $w ($j[0] + '.md')
  $pdf = Join-Path $w ($j[0] + '.pdf')
  $out = & $exe $md $pdf $j[1] $j[2]
  Write-Output (($out | Out-String).Trim())
}
