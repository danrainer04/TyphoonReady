$ErrorActionPreference = 'Stop'
Set-Location 'C:\Users\lebii\TyphoonReady'

# a zero-byte file named ' from a shell typo
$stray = Join-Path 'C:\Users\lebii\TyphoonReady' ([string][char]0x27)
if (Test-Path -LiteralPath $stray) {
  Remove-Item -LiteralPath $stray -Force
  Write-Output "removed stray file named '"
}

& git add -- Assets ProjectSettings Packages Tools README.md TyphoonReady_Technical_Documentation.md .gitignore .vsconfig .gitattributes 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
if ($LASTEXITCODE -ne 0) { throw 'git add failed' }

$staged = & git diff --cached --name-only
Write-Output ('staged files: ' + $staged.Count)
$staged | ForEach-Object { ($_ -split '/')[0] } | Group-Object | Sort-Object Count -Descending |
  ForEach-Object { '{0,-46} {1,4}' -f $_.Name, $_.Count }

Write-Output '--- excluded but present on disk (should be empty of surprises):'
& git status --porcelain --untracked-files=all | Where-Object { $_ -like '??*' } | ForEach-Object { $_ }
