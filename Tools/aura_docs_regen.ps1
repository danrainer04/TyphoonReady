$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$sub  = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$exe  = Join-Path $root 'Tools\pdf\PdfGen.exe'

# name, week folder, PDF title, contents
$jobs = @(
  @('Danrainer_Lebii_PT5',                        'Week_13', 'PT5 Player Profile and Local Record',   'contents'),
  @('Danrainer_Lebii_SA5',                        'Week_13', 'SA5 Theme and Integration Analysis',    'contents'),
  @('Danrainer_Lebii_Week13_Reflection',          'Week_13', 'Week 13 Reflection',                    'nocontents'),
  @('Danrainer_Lebii_PT6',                        'Week_14', 'PT6 Typhoon Ready',                     'contents'),
  @('Danrainer_Lebii_Week14_Reflection',          'Week_14', 'Week 14 Reflection',                    'nocontents'),
  @('Danrainer_Lebii_AS3_Milestone',              'Week_15', 'AS3 Milestone',                         'contents'),
  @('Danrainer_Lebii_Week15_Reflection',          'Week_15', 'Week 15 Reflection',                    'nocontents'),
  @('Danrainer_Lebii_AS3',                        'Week_16', 'AS3 Final Build',                       'contents'),
  @('Danrainer_Lebii_SA6',                        'Week_16', 'SA6 Profiling and One Measured Fix',     'contents'),
  @('Danrainer_Lebii_Week16_Reflection',          'Week_16', 'Week 16 Reflection',                    'nocontents'),
  @('Danrainer_Lebii_PT7',                        'Week_17', 'PT7 Release Candidate',                 'contents'),
  @('Danrainer_Lebii_PT7_Technical_Documentation','Week_17', 'PT7 Technical Documentation',           'contents'),
  @('Danrainer_Lebii_PT7_User_Guide',             'Week_17', 'PT7 User Guide',                        'nocontents'),
  @('Danrainer_Lebii_PT7_Evidence_Index',         'Week_17', 'PT7 Evidence Index',                    'nocontents'),
  @('Danrainer_Lebii_Week17_Reflection',          'Week_17', 'Week 17 Reflection',                    'nocontents'),
  @('Danrainer_Lebii_PA2',                        'Week_18', 'PA2 Package Index',                     'nocontents'),
  @('Danrainer_Lebii_PA2_Technical_Report',       'Week_18', 'PA2 Technical Report',                  'contents'),
  @('Danrainer_Lebii_PA2_User_Guide',             'Week_18', 'PA2 User Guide',                        'nocontents'),
  @('Danrainer_Lebii_PA2_Evidence_Portfolio',     'Week_18', 'PA2 Evidence Portfolio Index',          'nocontents'),
  @('Danrainer_Lebii_PA2_Originality_Declaration','Week_18', 'PA2 Originality Declaration',           'nocontents'),
  @('Danrainer_Lebii_Week18_Reflection',          'Week_18', 'Week 18 Reflection',                    'nocontents')
)

foreach ($j in $jobs) {
  $w   = Join-Path $sub $j[1]
  $md  = Join-Path $w ($j[0] + '.md')
  $pdf = Join-Path $w ($j[0] + '.pdf')
  if (-not (Test-Path -LiteralPath $md)) { Write-Output ("MISSING`t" + $j[0]); continue }
  try {
    $out = & $exe $md $pdf $j[2] $j[3] 2>&1
    $size = if (Test-Path -LiteralPath $pdf) { (Get-Item -LiteralPath $pdf).Length } else { 0 }
    Write-Output ("OK`t{0}`t{1}`t{2}" -f $j[0], $size, (($out | Out-String).Trim()))
  } catch {
    Write-Output ("FAIL`t{0}`t{1}" -f $j[0], $_.Exception.Message)
  }
}
