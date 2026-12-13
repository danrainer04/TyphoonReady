param([string]$Path)

Add-Type -AssemblyName System.IO.Compression.FileSystem
$z = [System.IO.Compression.ZipFile]::OpenRead($Path)
$e = $z.Entries | Where-Object { $_.FullName -eq '[Content_Types].xml' }
$sr = New-Object System.IO.StreamReader($e.Open())
$ct = $sr.ReadToEnd()
$sr.Close()
$z.Dispose()
Write-Output $ct
Write-Output '--- default count for jpg ---'
Write-Output ([regex]::Matches($ct, 'Extension="jpg"')).Count
Write-Output '--- default count for png ---'
Write-Output ([regex]::Matches($ct, 'Extension="png"')).Count
