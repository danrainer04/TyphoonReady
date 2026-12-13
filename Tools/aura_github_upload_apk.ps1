$ErrorActionPreference = 'Stop'

$apk = 'C:\Users\lebii\TyphoonReady\Build\TyphoonReady_v1.0.apk'
if (-not (Test-Path $apk)) { throw "APK not found: $apk" }

$cred = ("protocol=https`nhost=github.com`n`n" | & git credential fill)
$tok = ($cred | Where-Object { $_ -like 'password=*' }) -replace '^password=', ''
if (-not $tok) { throw 'no stored github.com credential found' }

$headers = @{
  Authorization = "token $tok"
  Accept        = 'application/vnd.github+json'
  'User-Agent'  = 'TyphoonReady-release'
}

$release = Invoke-RestMethod -Uri 'https://api.github.com/repos/danrainer04/TyphoonReady/releases/tags/v1.0' -Headers $headers

# replace an asset of the same name if this is a re-run
foreach ($a in $release.assets) {
  if ($a.name -eq 'TyphoonReady_v1.0.apk') {
    Write-Output "deleting existing asset id $($a.id)"
    Invoke-RestMethod -Uri "https://api.github.com/repos/danrainer04/TyphoonReady/releases/assets/$($a.id)" -Method Delete -Headers $headers
  }
}

$upload = ($release.upload_url -replace '\{\?name,label\}', '') + '?name=TyphoonReady_v1.0.apk'
$bytes = [System.IO.File]::ReadAllBytes($apk)
Write-Output ("uploading {0:N0} bytes" -f $bytes.Length)

$asset = Invoke-RestMethod -Uri $upload -Method Post -Headers $headers `
  -ContentType 'application/vnd.android.package-archive' -Body $bytes -TimeoutSec 900

Write-Output "asset   : $($asset.name)"
Write-Output "state   : $($asset.state)"
Write-Output "bytes   : $($asset.size)"
Write-Output "url     : $($asset.browser_download_url)"

$sha = (Get-FileHash $apk -Algorithm SHA256).Hash

$body = @'
Source release for the PA2 submission, commit 89b06c7 (tag v1.0), plus the installable build.

**TyphoonReady_v1.0.apk** is built from this exact tag on 14 December 2026 with Unity 6000.6.2f1, IL2CPP, arm64-v8a, minSdk 26, version name 1.0, version code 1, debug-signed.

- Package: com.DefaultCompany.TyphoonReady
- Size: 63,207,274 bytes
- SHA-256: 82D9FE8933F84E7FB74827607ED6FBDDF4ECC5F28410DFD90DCC7BAFD045150B

Unlike the 27 September 2026 APK carried in the course submission bundle, which was built from the earlier commit 9a3b2fc, this build contains the three-rung ladder (STORM WATCH 55 s / 4 supplies, EVACUATION 50 s / 5, LANDFALL 45 s / 6), the level select screen, the local top-five scoreboard, the supply-request combo, and the Week 15 end-screen and Week 16 HUD fixes.

To install: allow installation from unknown sources, copy the APK to the phone and open it. It is debug-signed, so it is for demonstration, not for the Play Store.

To run from source: open the project in Unity 6000.6.2f1, open Assets/Scenes/MainMenu.unity and press Play.
'@

$patch = @{ body = $body } | ConvertTo-Json
$updated = Invoke-RestMethod -Uri "https://api.github.com/repos/danrainer04/TyphoonReady/releases/$($release.id)" `
  -Method Patch -Headers $headers -Body $patch -ContentType 'application/json'

Write-Output "release updated, assets now: $($updated.assets.Count)"
Write-Output "sha256  : $sha"
