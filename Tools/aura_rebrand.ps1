$ErrorActionPreference = 'Stop'

$root = 'C:\Users\lebii\TyphoonReady'
$sub  = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$exe  = Join-Path $root 'Tools\pdf\PdfGen.exe'
$old  = 'Castillo_Janelle_Ann'
$new  = 'Danrainer_Lebii'
$latin = [System.Text.Encoding]::GetEncoding(28591)

# ---------------------------------------------------------------
# 1. Text replacement inside the markdown / text sources
# ---------------------------------------------------------------
Write-Output '--- PHASE 1: text sources ---'
foreach ($wk in 13..18) {
    $dir = Join-Path $sub ('Week_{0}' -f $wk)
    if (-not (Test-Path $dir)) { continue }
    Get-ChildItem -Path $dir -Recurse -File -Include *.md, *.txt | ForEach-Object {
        $t = [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8)
        if ($t.Contains($old)) {
            $t2 = $t.Replace($old, $new)                       # ordinal, case sensitive
            [System.IO.File]::WriteAllText($_.FullName, $t2, (New-Object System.Text.UTF8Encoding($false)))
            Write-Output ('TEXT   ' + $_.FullName)
        }
    }
}

# ---------------------------------------------------------------
# 2. Read the footer label + contents flag out of each existing PDF
#    (content streams are uncompressed, so raw latin1 search works)
# ---------------------------------------------------------------
Write-Output '--- PHASE 2: read existing PDF footers ---'
$jobs = @{}                                     # newBaseName -> @(label, contentsFlag)
foreach ($wk in 13..18) {
    $dir = Join-Path $sub ('Week_{0}' -f $wk)
    if (-not (Test-Path $dir)) { continue }
    Get-ChildItem -Path $dir -File -Filter *.pdf | ForEach-Object {
        $bytes = [System.IO.File]::ReadAllBytes($_.FullName)
        $raw   = $latin.GetString($bytes)
        $key   = 'Typhoon Ready  |  '
        $i     = $raw.IndexOf($key)
        if ($i -lt 0) { throw ('no footer label found in ' + $_.Name) }
        $rest  = $raw.Substring($i + $key.Length)
        $j     = $rest.IndexOf('  |  Page ')
        if ($j -lt 0) { throw ('unterminated footer label in ' + $_.Name) }
        $label = $rest.Substring(0, $j)
        $hasContents = $raw.Contains('(Contents) Tj')
        $newBase = $_.BaseName.Replace($old, $new)
        $jobs[$newBase] = @($label, $hasContents)
        Write-Output ('LABEL  {0} -> "{1}" contents={2}' -f $_.BaseName, $label, $hasContents)
    }
}

# ---------------------------------------------------------------
# 3. Rename the files themselves
# ---------------------------------------------------------------
Write-Output '--- PHASE 3: rename files ---'
foreach ($wk in 13..18) {
    $dir = Join-Path $sub ('Week_{0}' -f $wk)
    if (-not (Test-Path $dir)) { continue }
    Get-ChildItem -Path $dir -Recurse -File -Include *.apk, *.md, *.pdf, *.pptx | ForEach-Object {
        if ($_.Name.Contains($old)) {
            $target = $_.Name.Replace($old, $new)
            Rename-Item -LiteralPath $_.FullName -NewName $target
            Write-Output ('RENAME ' + $_.Name + '  ->  ' + $target)
        }
    }
}

# ---------------------------------------------------------------
# 4. Regenerate every PDF from the renamed markdown
# ---------------------------------------------------------------
Write-Output '--- PHASE 4: regenerate PDFs ---'
foreach ($wk in 13..18) {
    $dir = Join-Path $sub ('Week_{0}' -f $wk)
    if (-not (Test-Path $dir)) { continue }
    Get-ChildItem -Path $dir -File -Filter *.md | ForEach-Object {
        $base = $_.BaseName
        if (-not $jobs.ContainsKey($base)) { Write-Output ('SKIP   ' + $base); return }
        $label   = $jobs[$base][0]
        $flag    = $jobs[$base][1]
        $pdfPath = Join-Path $dir ($base + '.pdf')
        if ($flag) { $out = & $exe $_.FullName $pdfPath $label }
        else       { $out = & $exe $_.FullName $pdfPath $label 'nocontents' }
        Write-Output (('{0,-46} ' -f $base) + (($out | Out-String).Trim()))
    }
}
Write-Output 'DONE'
