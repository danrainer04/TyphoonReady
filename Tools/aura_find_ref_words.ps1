param([string]$Path)

Add-Type -AssemblyName System.IO.Compression.FileSystem
$z = [System.IO.Compression.ZipFile]::OpenRead($Path)
foreach ($e in $z.Entries) {
    if ($e.FullName -like 'ppt/media/*') { continue }
    $sr = New-Object System.IO.StreamReader($e.Open())
    $x = $sr.ReadToEnd()
    $sr.Close()
    if ($x -match 'Sili|Tubig') {
        Write-Output ('== ' + $e.FullName)
        foreach ($m in [regex]::Matches($x, '[^"<>]{0,60}(Sili|Tubig)[^"<>]{0,60}')) {
            Write-Output ('   [' + $m.Value + ']')
        }
    }
}
$z.Dispose()
