$ErrorActionPreference = 'Stop'

$root  = 'C:\Users\lebii\TyphoonReady'
$sub   = Join-Path $root 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$exe   = Join-Path $root 'Tools\pdf\PdfGen.exe'
$old   = 'Castillo_Janelle_Ann'
$new   = 'Danrainer_Lebii'
$latin = [System.Text.Encoding]::GetEncoding(28591)

function Get-WeekDir([int]$w) { Join-Path $sub ('Week_{0}' -f $w) }

# =====================================================================
# 1. Text replacement inside markdown / text sources (idempotent)
# =====================================================================
Write-Output '--- PHASE 1: text sources ---'
foreach ($wk in 13..18) {
    $dir = Get-WeekDir $wk
    if (-not (Test-Path $dir)) { continue }
    Get-ChildItem -Path $dir -Recurse -File -Include *.md, *.txt | ForEach-Object {
        $t = [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8)
        if ($t.Contains($old)) {
            $t2 = $t.Replace($old, $new)
            [System.IO.File]::WriteAllText($_.FullName, $t2, (New-Object System.Text.UTF8Encoding($false)))
            Write-Output ('TEXT   ' + $_.Name)
        }
    }
}

# =====================================================================
# 2. Rename every file whose name carries the old token
# =====================================================================
Write-Output '--- PHASE 2: rename files ---'
foreach ($wk in 13..18) {
    $dir = Get-WeekDir $wk
    if (-not (Test-Path $dir)) { continue }
    Get-ChildItem -Path $dir -Recurse -File -Include *.apk, *.md, *.pdf, *.pptx | ForEach-Object {
        if ($_.Name.Contains($old)) {
            $target = $_.Name.Replace($old, $new)
            Rename-Item -LiteralPath $_.FullName -NewName $target
            Write-Output ('RENAME ' + $_.Name + '  ->  ' + $target)
        }
    }
}

# =====================================================================
# 3. Regenerate Week 13 and Week 18 PDFs with the current PdfGen
#    (these were produced by it, so the look is reproduced exactly)
# =====================================================================
Write-Output '--- PHASE 3: regenerate Week 13 + Week 18 ---'
$regen = @(
    @(13, ($new + '_PT5'),                        'PT5',                            'contents'),
    @(13, ($new + '_SA5'),                        'SA5',                            'contents'),
    @(13, ($new + '_Week13_Reflection'),          'Week 13 Reflection',             'nocontents'),
    @(18, ($new + '_PA2'),                        'PA2',                            'nocontents'),
    @(18, ($new + '_PA2_Technical_Report'),       'PA2 Technical Report',           'contents'),
    @(18, ($new + '_PA2_User_Guide'),             'PA2 User Guide',                 'nocontents'),
    @(18, ($new + '_PA2_Evidence_Portfolio'),     'PA2 Evidence Portfolio Index',   'nocontents'),
    @(18, ($new + '_PA2_Originality_Declaration'),'PA2 Originality Declaration',    'nocontents'),
    @(18, ($new + '_Week18_Reflection'),          'Week 18 Reflection',             'nocontents')
)
foreach ($j in $regen) {
    $dir = Get-WeekDir $j[0]
    $md  = Join-Path $dir ($j[1] + '.md')
    $pdf = Join-Path $dir ($j[1] + '.pdf')
    if (-not (Test-Path $md)) { throw ('missing markdown: ' + $md) }
    $out = & $exe $md $pdf $j[2] $j[3]
    Write-Output (('{0,-46} ' -f $j[1]) + (($out | Out-String).Trim()))
}

# =====================================================================
# 4. Patch the Week 14-17 PDFs in place, preserving their exact layout
# =====================================================================
function Patch-Pdf {
    param([string]$Path)

    $raw  = $latin.GetString([System.IO.File]::ReadAllBytes($Path))
    if (-not $raw.Contains($old)) { return 'no change' }

    $objs = [regex]::Matches($raw, '(?m)^(\d+) 0 obj')
    if ($objs.Count -eq 0) { throw ('no objects in ' + $Path) }
    for ($k = 0; $k -lt $objs.Count; $k++) {
        if ([int]$objs[$k].Groups[1].Value -ne ($k + 1)) { throw ('unexpected object order in ' + $Path) }
    }

    $ti = $raw.LastIndexOf('trailer')
    $si = $raw.IndexOf('startxref', $ti)
    if ($ti -lt 0 -or $si -lt 0) { throw ('no trailer in ' + $Path) }
    $trailerDict = $raw.Substring($ti + 7, $si - $ti - 7).Trim()

    $sb = New-Object System.Text.StringBuilder
    [void]$sb.Append($raw.Substring(0, $objs[0].Index))

    $offsets = @{}
    for ($k = 0; $k -lt $objs.Count; $k++) {
        $m  = $objs[$k]
        $id = [int]$m.Groups[1].Value
        $bodyStart = $m.Index + $m.Length + 1

        $eo = $raw.IndexOf("`nendobj", $bodyStart)
        if ($eo -lt 0) { throw ('unterminated object ' + $id + ' in ' + $Path) }
        $body = $raw.Substring($bodyStart, $eo + 1 - $bodyStart)
        $body = $body.Replace($old, $new)

        $sIdx = $body.IndexOf("stream`n")
        if ($sIdx -ge 0) {
            $contentStart = $sIdx + 7
            $eIdx = $body.LastIndexOf("`nendstream")
            if ($eIdx -lt $contentStart) { throw ('bad stream in object ' + $id) }
            $len = $eIdx - $contentStart
            $rxLen = New-Object System.Text.RegularExpressions.Regex('/Length\s+\d+\s*>>')
            $body = $rxLen.Replace($body, ('/Length ' + $len + ' >>'), 1)
        }

        $offsets[$id] = $sb.Length
        [void]$sb.Append($id).Append(" 0 obj`n").Append($body).Append("endobj`n")
    }

    $xrefStart = $sb.Length
    [void]$sb.Append("xref`n")
    [void]$sb.Append('0 ' + ($objs.Count + 1) + "`n")
    [void]$sb.Append("0000000000 65535 f `n")
    for ($id = 1; $id -le $objs.Count; $id++) {
        [void]$sb.Append(('{0:D10} 00000 n ' -f $offsets[$id]) + "`n")
    }
    [void]$sb.Append("trailer`n").Append($trailerDict).Append("`n")
    [void]$sb.Append("startxref`n").Append($xrefStart).Append("`n%%EOF`n")

    [System.IO.File]::WriteAllBytes($Path, $latin.GetBytes($sb.ToString()))
    return ('patched, bytes ' + $sb.Length)
}

Write-Output '--- PHASE 4: patch Week 14-17 PDFs ---'
foreach ($wk in 14..17) {
    $dir = Get-WeekDir $wk
    if (-not (Test-Path $dir)) { continue }
    Get-ChildItem -Path $dir -File -Filter *.pdf | ForEach-Object {
        $r = Patch-Pdf -Path $_.FullName
        Write-Output (('{0,-52} {1}' -f $_.Name, $r))
    }
}

# =====================================================================
# 5. Verify
# =====================================================================
Write-Output '--- PHASE 5: verify ---'
foreach ($wk in 13..18) {
    $dir = Get-WeekDir $wk
    if (-not (Test-Path $dir)) { continue }
    Get-ChildItem -Path $dir -Recurse -File | ForEach-Object {
        if ($_.Extension -in @('.md', '.txt')) {
            $t = [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8)
            if ($t.Contains($old)) { Write-Output ('LEFTOVER TEXT ' + $_.FullName) }
        }
        if ($_.Extension -eq '.pdf') {
            $raw = $latin.GetString([System.IO.File]::ReadAllBytes($_.FullName))
            if ($raw.Contains($old)) { Write-Output ('LEFTOVER PDF  ' + $_.FullName) }
        }
        if ($_.Name.Contains($old)) { Write-Output ('LEFTOVER NAME ' + $_.FullName) }
    }
}
Write-Output 'DONE'
