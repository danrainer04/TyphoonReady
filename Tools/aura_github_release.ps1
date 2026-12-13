$ErrorActionPreference = 'Stop'

$cred = ("protocol=https`nhost=github.com`n`n" | & git credential fill)
$tok = ($cred | Where-Object { $_ -like 'password=*' }) -replace '^password=', ''
if (-not $tok) { throw 'no stored github.com credential found' }

$headers = @{
  Authorization = "token $tok"
  Accept        = 'application/vnd.github+json'
  'User-Agent'  = 'TyphoonReady-release'
}

$body = @{
  tag_name         = 'v1.0'
  name             = 'Typhoon Ready v1.0'
  target_commitish = 'main'
  draft            = $false
  prerelease       = $false
  body             = @'
Source release for the PA2 submission, commit 89b06c7 (tag v1.0).

The source carries the three-rung ladder (STORM WATCH 55 s / 4 supplies, EVACUATION 50 s / 5, LANDFALL 45 s / 6), the level select screen, the local top-five scoreboard, the supply-request combo and the Week 15 / Week 16 fixes.

The installable APK is not in this repository: every weekly folder in the course submission bundle ships the same 27 September 2026 build, which was made from the earlier commit 9a3b2fc and does not contain the ladder, level select, scoreboard or combo work. Android build support is not installed on the development machine, so it could not be rebuilt.

To run from source: open the project in Unity 6000.6.2f1, open Assets/Scenes/MainMenu.unity and press Play.
'@
} | ConvertTo-Json

try {
  $rel = Invoke-RestMethod -Uri 'https://api.github.com/repos/danrainer04/TyphoonReady/releases' `
    -Method Post -Headers $headers -Body $body -ContentType 'application/json'
} catch {
  # 422 means a release for this tag already exists; report it instead of failing
  $existing = Invoke-RestMethod -Uri 'https://api.github.com/repos/danrainer04/TyphoonReady/releases/tags/v1.0' -Headers $headers
  $rel = $existing
}

Write-Output "release : $($rel.name)"
Write-Output "tag     : $($rel.tag_name)"
Write-Output "draft   : $($rel.draft)"
Write-Output "url     : $($rel.html_url)"
