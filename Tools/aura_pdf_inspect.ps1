param([string]$Path)
$latin = [System.Text.Encoding]::GetEncoding(28591)
$raw = $latin.GetString([System.IO.File]::ReadAllBytes($Path))
Write-Output "=== LENGTH $($raw.Length) ==="
Write-Output "=== HEAD 1200 ==="
Write-Output $raw.Substring(0, [Math]::Min(1200, $raw.Length))
Write-Output "=== TAIL 1200 ==="
Write-Output $raw.Substring([Math]::Max(0, $raw.Length - 1200))
Write-Output "=== OBJECT HEADERS ==="
$m = [regex]::Matches($raw, '(?m)^(\d+) 0 obj')
Write-Output ("count=" + $m.Count)
foreach ($x in $m) { Write-Output ($x.Groups[1].Value + " @ " + $x.Index) }
Write-Output "=== XREF/TRAILER ==="
$xi = $raw.LastIndexOf('xref')
Write-Output ("xrefIndex=" + $xi)
if ($xi -ge 0) { Write-Output $raw.Substring($xi, [Math]::Min(600, $raw.Length - $xi)) }
Write-Output "=== FILTERS ==="
foreach ($f in [regex]::Matches($raw, '/Filter\s*/\w+')) { Write-Output $f.Value }
Write-Output "=== STREAMS ==="
Write-Output ([regex]::Matches($raw, 'stream').Count)
