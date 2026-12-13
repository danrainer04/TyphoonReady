param(
    [Parameter(Mandatory=$true)][string]$Folder,
    [string]$OutDir = "Tools\pdftxt",
    [int]$MaxChars = 120000
)

Add-Type -AssemblyName System.IO.Compression | Out-Null

function Inflate-Range {
    param([byte[]]$Src, [int]$Start, [int]$Len)
    $chunk = New-Object 'byte[]' $Len
    [Array]::Copy($Src, $Start, $chunk, 0, $Len)
    $ms = New-Object System.IO.MemoryStream
    $ms.Write($chunk, 0, $chunk.Length)
    $ms.Position = 0
    $ds = New-Object System.IO.Compression.DeflateStream -ArgumentList $ms, ([System.IO.Compression.CompressionMode]::Decompress)
    $outMs = New-Object System.IO.MemoryStream
    $buf = New-Object 'byte[]' 16384
    while (($read = $ds.Read($buf, 0, $buf.Length)) -gt 0) { $outMs.Write($buf, 0, $read) }
    $ds.Close(); $ms.Close()
    return $outMs.ToArray()
}

function Get-PdfText {
    param([string]$Path, [int]$Cap)

    $bytes = [System.IO.File]::ReadAllBytes($Path)
    $latin = [System.Text.Encoding]::GetEncoding(28591).GetString($bytes)
    $out = New-Object System.Text.StringBuilder
    $idx = 0

    while ($true) {
        $s = $latin.IndexOf("stream", $idx)
        if ($s -lt 0) { break }
        if ($s -ge 3 -and $latin.Substring($s - 3, 3) -eq "end") { $idx = $s + 6; continue }
        $e = $latin.IndexOf("endstream", $s)
        if ($e -lt 0) { break }

        $dataStart = $s + 6
        while ($dataStart -lt $latin.Length -and ([int]$latin[$dataStart] -eq 13 -or [int]$latin[$dataStart] -eq 10)) { $dataStart++ }
        $len = $e - $dataStart
        while ($len -gt 0 -and ([int]$latin[$dataStart + $len - 1] -eq 13 -or [int]$latin[$dataStart + $len - 1] -eq 10)) { $len-- }

        $dictStart = [Math]::Max(0, $s - 900)
        $dict = $latin.Substring($dictStart, $s - $dictStart)

        $isContent = (-not $dict.Contains("Length1")) -and -not $dict.Contains("Subtype/Image") -and -not $dict.Contains("Subtype/XML") -and -not $dict.Contains("Type/ObjStm")

        if ($isContent -and $len -gt 4) {
            try {
                if ($dict.Contains("FlateDecode")) {
                    $raw = Inflate-Range -Src $bytes -Start ($dataStart + 2) -Len ($len - 2)
                    $content = [System.Text.Encoding]::GetEncoding(28591).GetString($raw)
                }
                else {
                    $content = $latin.Substring($dataStart, $len)
                }
                if ($content.Contains("BT") -and ($content.Contains("TJ") -or $content.Contains("Tj"))) {
                    foreach ($line in ($content -split "`n")) {
                        if (-not $line.Contains("(")) { continue }
                        $sb = New-Object System.Text.StringBuilder
                        $i = 0
                        while ($i -lt $line.Length) {
                            if ($line[$i] -eq '(') {
                                $depth = 1
                                $j = $i + 1
                                $start = $j
                                while ($j -lt $line.Length) {
                                    $ch = $line[$j]
                                    if ($ch -eq '\') { $j += 2; continue }
                                    if ($ch -eq '(') { $depth++ }
                                    elseif ($ch -eq ')') { $depth--; if ($depth -eq 0) { break } }
                                    $j++
                                }
                                $stop = [Math]::Min($j, $line.Length)
                                $body = $line.Substring($start, [Math]::Max(0, $stop - $start))
                                $body = $body -replace '\\\\', '\'
                                $body = $body -replace '\\\(', '('
                                $body = $body -replace '\\\)', ')'
                                [void]$sb.Append($body)
                                $i = $j
                            }
                            $i++
                        }
                        if ($sb.Length -gt 0) { [void]$out.Append($sb.ToString()); [void]$out.Append("`n") }
                    }
                    [void]$out.Append("`n=== end of content stream ===`n")
                }
            }
            catch { }
        }

        $idx = $e + 9
    }

    $text = $out.ToString()
    if ($text.Length -gt $Cap) { $text = $text.Substring(0, $Cap) + "`n...TRUNCATED ($($text.Length) chars total)" }
    return $text
}

if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir | Out-Null }

Get-ChildItem -Path $Folder -Filter *.pdf | ForEach-Object {
    $text = Get-PdfText -Path $_.FullName -Cap $MaxChars
    $target = Join-Path $OutDir ($_.BaseName + ".txt")
    [System.IO.File]::WriteAllText($target, $text, [System.Text.Encoding]::UTF8)
    Write-Output ("{0} -> {1} chars" -f $_.Name, $text.Length)
}
