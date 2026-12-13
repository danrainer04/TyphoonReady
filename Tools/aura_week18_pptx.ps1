param(
    [string]$Reference,
    [string]$Banners,
    [string]$Output
)

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Xml-Escape([string]$s) {
    return $s.Replace('&', '&amp;').Replace('<', '&lt;').Replace('>', '&gt;')
}

# slide id -> the full ordered list of <a:t> runs in the reference slide
$texts = @{
    1 = @(
        'Typhoon Ready',
        'Pack the survival kit before the storm arrives',
        'Dan Rainer P. Lebii, BSIT 4A',
        'MOBILE DEV 002, University of La Salette, Inc.',
        'Theme: Disaster preparedness - a typhoon survival kit'
    )
    2 = @(
        'The rules are the theme',
        'Six supplies from a typhoon bag, and two decoys that would cost you the run.',
        'Pack what keeps you alive',
        'Water, food, a flashlight, a first aid kit, a power bank and a radio are the six real supplies.',
        '45 seconds',
        'The clock is the storm arriving. Six picks before it lands, ten points each.',
        'The reason is on the card',
        'Every supply says why: water for three days per person, the radio because warnings keep coming.',
        'Still weaker: the art is generic typhoon imagery, and the teaching lines are text only with no voice.',
        '2'
    )
    3 = @(
        'One player, one phone, no internet',
        'Android 8.0 or newer, 64-bit ARM, about 40 MB',
        'A run lasts 45 seconds at most',
        'Tap a card to choose it, PAUSE to stop the clock',
        'Portrait, letterboxed on unusual screens',
        '3'
    )
    4 = @(
        'What playing looks like',
        'Eight cards, face down after the two-second preview',
        'SCORE, SUPPLIES and TIME always visible',
        'The feedback line names the item and why it matters',
        'The clock turns red under ten seconds',
        '4'
    )
    5 = @(
        'Three scenes, eight scripts, no managers',
        'Unity 6000.6.2f1, C#, URP 17.6.0, Input System 1.20.0',
        'All run state lives on GameManager, on the board',
        'A scene reload is the only reset the game needs',
        'Two static flags on CardFlip stop a double tap',
        'Start here in the code: GameManager.cs, CardFlip.cs, CardPreview.cs',
        '5'
    )
    6 = @(
        'No service; one integer stays on the device',
        'Player data',
        'No account, no network call, no analytics. The best score is an integer in PlayerPrefs under TR_BestScore.',
        'What is stored',
        'Score, supplies and time live in fields on GameManager and die with the scene. Only the best score survives.',
        'Accepted limits',
        'The best score is not validated. A rooted device can edit a number that means nothing to anyone else.',
        'Disclosed',
        'The font and the art have no recorded licence. That is named as a gap, not left out.',
        '6'
    )
    7 = @(
        'Two endings, and the defect found in one',
        'A win: the time bonus is added, and the best score is saved',
        'A loss: TIME was 1 on a finished run, before the fix',
        'GameManager.TimeUp() now refreshes the HUD itself before it shows the end screen. The suite caught it; nothing else did.',
        '7'
    )
    8 = @(
        'Tested in the editor, nine areas',
        '62',
        'checks in nine areas at the final commit',
        '3 to 0',
        'failures, from the baseline suite to the final one',
        '160',
        'pick calls in one frame flip exactly one card',
        'One real defect found: an end screen that read TIME: 1',
        'Not tested on a phone, and no participant playtesting',
        'Every capture and measurement came from editor play mode',
        '8'
    )
    9 = @(
        'One measured fix, stated honestly',
        '54-70 bytes to 0',
        'Allocated per HUD refresh. Three strings were built every frame for numbers that change once a second.',
        '11.6-13.6 ms to 4.0-4.1 ms',
        '10,000 HUD refreshes. The allocation is gone; the frame-time rows are noise.',
        '900 frames per run, three runs per pass, raw logs kept',
        'Trade-off checked: 5,440 of 2,073,600 pixels differ, largest channel delta 22',
        'Limit: measured on a desktop editor, not on a phone',
        '9'
    )
    10 = @(
        'What I will disclose',
        'One commit and no tag; the current code is uncommitted',
        'The APK is the 27 September build, older than the Week 15 and 16 fixes',
        'No phone test and no participant playtesting',
        'Debug-signed APK, arm64 only, no Android package name',
        'The cards are hand-duplicated; there is no prefab and no item list',
        'The font and the art have no recorded licence, and there is no credits screen',
        'AI wrote the tests, the harness, two fixes and these documents, and it is disclosed',
        '10'
    )
    11 = @(
        'Live demo',
        'Build 1.0, commit 9a3b2fc, APK of 27 September 2026'
    )
}

$src = [System.IO.Compression.ZipFile]::OpenRead($Reference)
if (Test-Path $Output) { Remove-Item $Output -Force }
$dst = [System.IO.Compression.ZipFile]::Open($Output, [System.IO.Compression.ZipArchiveMode]::Create)
$utf8 = New-Object System.Text.UTF8Encoding($false)

function Write-Entry([string]$name, [byte[]]$bytes) {
    $e = $dst.CreateEntry($name, [System.IO.Compression.CompressionLevel]::Optimal)
    $s = $e.Open()
    $s.Write($bytes, 0, $bytes.Length)
    $s.Close()
}

$problems = @()

foreach ($entry in $src.Entries) {
    $name = $entry.FullName

    $sr = New-Object System.IO.StreamReader($entry.Open())
    $sr.Close()

    if ($name -like 'ppt/media/*.png') {
        $jpg = Join-Path $Banners ([System.IO.Path]::GetFileNameWithoutExtension($name) + '.jpg')
        if (-not (Test-Path $jpg)) { $problems += 'missing banner ' + $jpg; continue }
        Write-Entry ([System.IO.Path]::ChangeExtension($name, '.jpg')) ([System.IO.File]::ReadAllBytes($jpg))
        continue
    }

    $raw = New-Object byte[] $entry.Length
    $st = $entry.Open()
    $st.Read($raw, 0, $raw.Length) | Out-Null
    $st.Close()

    if ($name -eq '[Content_Types].xml') {
        $x = $utf8.GetString($raw)
        if ($x -notmatch 'Extension="jpg"') {
            $t = $x.IndexOf('<Types')
            $idx = $x.IndexOf('>', $t) + 1
            $x = $x.Substring(0, $idx) + '<Default Extension="jpg" ContentType="image/jpeg"/>' + $x.Substring($idx)
        }
        Write-Entry $name ($utf8.GetBytes($x))
        continue
    }

    if ($name -like 'ppt/slides/_rels/*.rels') {
        $x = $utf8.GetString($raw)
        $x = [regex]::Replace($x, '(media/image-\d+-\d+)\.png', '$1.jpg')
        Write-Entry $name ($utf8.GetBytes($x))
        continue
    }

    if ($name -match '^ppt/slides/slide(\d+)\.xml$') {
        $id = [int]$Matches[1]
        $arr = $texts[$id]
        $x = $utf8.GetString($raw)
        $count = ([regex]::Matches($x, '<a:t>')).Count
        if ($arr.Count -ne $count) {
            $problems += ('slide ' + $id + ': reference has ' + $count + ' text runs, script has ' + $arr.Count)
            Write-Entry $name $raw
            continue
        }
        $script:idx = 0
        $ev = [System.Text.RegularExpressions.MatchEvaluator] {
            param($m)
            $v = $script:arrOut[$script:idx]
            $script:idx++
            return '<a:t>' + (Xml-Escape $v) + '</a:t>'
        }
        $script:arrOut = $arr
        $x = [regex]::Replace($x, '<a:t>.*?</a:t>', $ev)
        Write-Entry $name ($utf8.GetBytes($x))
        continue
    }

    if ($name -like 'ppt/theme/*' -or $name -like 'ppt/slideLayouts/*' -or $name -like 'ppt/slideMasters/*' -or $name -like 'ppt/notesMasters/*') {
        $x = $utf8.GetString($raw)
        $x = $x.Replace('Sili-Tubig Clash  |  v0.9.1', 'Typhoon Ready  |  v1.0')
        $x = $x.Replace('Sili-Tubig Clash', 'Typhoon Ready')
        $x = $x.Replace('Sili Tubig', 'Typhoon Ready')
        Write-Entry $name ($utf8.GetBytes($x))
        continue
    }

    if ($name -eq 'docProps/core.xml') {
        $x = $utf8.GetString($raw)
        $x = [regex]::Replace($x, '<dc:title>.*?</dc:title>', '<dc:title>Typhoon Ready</dc:title>')
        Write-Entry $name ($utf8.GetBytes($x))
        continue
    }

    Write-Entry $name $raw
}

$src.Dispose()
$dst.Dispose()

if ($problems.Count -gt 0) {
    Write-Output 'PROBLEMS:'
    $problems | ForEach-Object { Write-Output ('  ' + $_) }
} else {
    Write-Output 'pptx written with no problems'
}
Write-Output ('output: ' + $Output + '  ' + (Get-Item $Output).Length + ' bytes')
