$ErrorActionPreference = 'Stop'

# Read the GitHub credential already stored by Git Credential Manager.
# The token is never printed, only used for the two API calls below.
$cred = ("protocol=https`nhost=github.com`n`n" | & git credential fill)
$tok = ($cred | Where-Object { $_ -like 'password=*' }) -replace '^password=', ''
if (-not $tok) { throw 'no stored github.com credential found' }

$headers = @{
  Authorization = "token $tok"
  Accept        = 'application/vnd.github+json'
  'User-Agent'  = 'TyphoonReady-release'
}

$me = Invoke-RestMethod -Uri 'https://api.github.com/user' -Headers $headers
Write-Output "authenticated as: $($me.login)"

$body = @{ private = $false } | ConvertTo-Json
$repo = Invoke-RestMethod -Uri 'https://api.github.com/repos/danrainer04/TyphoonReady' `
  -Method Patch -Headers $headers -Body $body -ContentType 'application/json'

Write-Output "private   : $($repo.private)"
Write-Output "visibility: $($repo.visibility)"
Write-Output "html_url  : $($repo.html_url)"
