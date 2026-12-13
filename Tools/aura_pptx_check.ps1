param([string]$Path)

Add-Type -AssemblyName System.IO.Compression.FileSystem

$z = [System.IO.Compression.ZipFile]::OpenRead($Path)
$names = @{}
foreach ($e in $z.Entries) { $names[$e.FullName] = $e.Length }
Write-Output ('entries=' + $z.Entries.Count)

$bad = New-Object System.Collections.ArrayList
foreach ($e in ($z.Entries | Where-Object { $_.FullName -like '*.rels' })) {
    $sr = New-Object System.IO.StreamReader($e.Open())
    $x = $sr.ReadToEnd()
    $sr.Close()
    $base = ($e.FullName -replace '_rels/', '') -replace '\.rels$', ''
    if ($base -eq '') { continue }
    $dir = [System.IO.Path]::GetDirectoryName($base)
    foreach ($m in [regex]::Matches($x, 'Target="([^"]+)"')) {
        $t = $m.Groups[1].Value
        if ($t -like 'http*') { continue }
        if ($dir) { $full = $dir + '/' + $t } else { $full = $t }
        $full = $full -replace '/\./', '/'
        while ($full -match '[^/]+/\.\./') { $full = $full -replace '[^/]+/\.\./', '' }
        if (-not $names.ContainsKey($full)) { [void]$bad.Add($e.FullName + ' -> ' + $t) }
    }
}
Write-Output ('broken rels: ' + $bad.Count)
$bad | ForEach-Object { Write-Output ('  ' + $_) }

Write-Output '--- media ---'
foreach ($e in ($z.Entries | Where-Object { $_.FullName -like 'ppt/media/*' })) {
    Write-Output ('  ' + $e.FullName + '  ' + $e.Length)
}

$ctEntry = $z.Entries | Where-Object { $_.FullName -eq '[Content_Types].xml' }
$sr = New-Object System.IO.StreamReader($ctEntry.Open())
$ct = $sr.ReadToEnd()
$sr.Close()
Write-Output ('jpg default present: ' + $ct.Contains('Extension="jpg"'))

Write-Output '--- slide text ---'
$slides = $z.Entries | Where-Object { $_.FullName -match '^ppt/slides/slide(\d+)\.xml$' } |
    Sort-Object { [int]([regex]::Match($_.FullName, 'slide(\d+)\.xml').Groups[1].Value) }
foreach ($e in $slides) {
    $sr = New-Object System.IO.StreamReader($e.Open())
    $x = $sr.ReadToEnd()
    $sr.Close()
    $n = [regex]::Match($e.FullName, 'slide(\d+)').Groups[1].Value
    Write-Output ('SLIDE ' + $n)
    foreach ($m in [regex]::Matches($x, '<a:t>(.*?)</a:t>')) { Write-Output ('  ' + $m.Groups[1].Value) }
}

Write-Output '--- leftover reference words ---'
$hits = 0
foreach ($e in $z.Entries) {
    if ($e.FullName -like 'ppt/media/*') { continue }
    $sr = New-Object System.IO.StreamReader($e.Open())
    $x = $sr.ReadToEnd()
    $sr.Close()
    foreach ($w in @('Sili', 'Tubig', 'Godot', 'GDScript', 'chili', 'playground')) {
        if ($x.Contains($w)) { Write-Output ('  ' + $e.FullName + ' contains ' + $w); $hits++ }
    }
}
Write-Output ('leftover hits: ' + $hits)
$z.Dispose()
