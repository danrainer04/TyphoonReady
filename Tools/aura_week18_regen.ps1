$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$w    = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady\Week_18'
$exe  = Join-Path $root 'Tools\pdf\PdfGen.exe'

$jobs = @(
  @('Castillo_Janelle_Ann_PA2',                      'PA2',                            'nocontents'),
  @('Castillo_Janelle_Ann_PA2_Technical_Report',     'PA2 Technical Report',           'contents'),
  @('Castillo_Janelle_Ann_PA2_User_Guide',           'PA2 User Guide',                 'nocontents'),
  @('Castillo_Janelle_Ann_PA2_Evidence_Portfolio',   'PA2 Evidence Portfolio Index',   'nocontents'),
  @('Castillo_Janelle_Ann_PA2_Originality_Declaration', 'PA2 Originality Declaration', 'nocontents'),
  @('Castillo_Janelle_Ann_Week18_Reflection',        'Week 18 Reflection',             'nocontents')
)

foreach ($j in $jobs) {
  $md  = Join-Path $w ($j[0] + '.md')
  $pdf = Join-Path $w ($j[0] + '.pdf')
  $out = & $exe $md $pdf $j[1] $j[2]
  $size = (Get-Item $pdf).Length
  Write-Output ("{0}`t{1}`t{2}`t{3}" -f $j[0], (($out | Out-String).Trim()), $size, (Get-Item $pdf).LastWriteTime.ToString('HH:mm:ss'))
}
