param(
    [Parameter(Mandatory=$true)][string]$Path
)

Add-Type -AssemblyName System.IO.Compression | Out-Null

$bytes = [System.IO.File]::ReadAllBytes($Path)
$latin = [System.Text.Encoding]::GetEncoding(28591).GetString($bytes)

# self-test: compress then decompress a known string through the same code path
function Inflate-Range {
    param([byte[]]$Src, [int]$Start, [int]$Len)
    $chunk = New-Object 'byte[]' $Len
    [Array]::Copy($Src, $Start, $chunk, 0, $Len)
    $ms = New-Object System.IO.MemoryStream
    $ms.Write($chunk, 0, $chunk.Length)
    $ms.Position = 0
    $ds = New-Object System.IO.Compression.DeflateStream -ArgumentList $ms, ([System.IO.Compression.CompressionMode]::Decompress)
    $outMs = New-Object System.IO.MemoryStream
    $buf = New-Object 'byte[]' 8192
    while (($read = $ds.Read($buf, 0, $buf.Length)) -gt 0) { $outMs.Write($buf, 0, $read) }
    $ds.Close(); $ms.Close()
    return $outMs.ToArray()
}

$test = [System.Text.Encoding]::ASCII.GetBytes("hello world hello world")
$msT = New-Object System.IO.MemoryStream
$dsT = New-Object System.IO.Compression.DeflateStream -ArgumentList $msT, ([System.IO.Compression.CompressionMode]::Compress)
$dsT.Write($test, 0, $test.Length); $dsT.Close()
$compressed = $msT.ToArray()
$back = Inflate-Range -Src $compressed -Start 0 -Len $compressed.Length
Write-Output ("selftest compressed=" + $compressed.Length + " back=" + $back.Length + " text=" + [System.Text.Encoding]::ASCII.GetString($back))

# now the real first content stream
$s = $latin.IndexOf("stream", 0)
$e = $latin.IndexOf("endstream", $s)
$dataStart = $s + 6
while ($dataStart -lt $latin.Length -and ([int]$latin[$dataStart] -eq 13 -or [int]$latin[$dataStart] -eq 10)) { $dataStart++ }
$len = $e - $dataStart
$raw = Inflate-Range -Src $bytes -Start ($dataStart + 2) -Len ($len - 2)
Write-Output ("content stream raw len=" + $raw.Length)
Write-Output ($latin.Substring($dataStart, [Math]::Min(4, $len)))
$text = [System.Text.Encoding]::GetEncoding(28591).GetString($raw)
Write-Output ("text head: " + $text.Substring(0, [Math]::Min(1200, $text.Length)).Replace("`r", " ").Replace("`n", " | "))
