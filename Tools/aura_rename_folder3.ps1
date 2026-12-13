$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$old  = 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$new  = 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$enc  = New-Object System.Text.UTF8Encoding($false)

$oldPath = Join-Path $root $old
$newPath = Join-Path $root $new

# 1. drop the now-empty old folder
if (Test-Path -LiteralPath $oldPath) {
  $left = Get-ChildItem -LiteralPath $oldPath -Force
  if ($left.Count -eq 0) {
    try {
      [System.IO.Directory]::Delete($oldPath)
      Write-Output 'OLDFOLDER_DELETED'
    } catch {
      Write-Output ('OLDFOLDER_DELETE_FAILED' + "`t" + $_.Exception.Message.Split("`n")[0])
    }
  } else {
    Write-Output ('OLDFOLDER_NOT_EMPTY' + "`t" + $left.Count)
  }
}

# 2. repoint every tooling script
foreach ($f in (Get-ChildItem -LiteralPath (Join-Path $root 'Tools') -Recurse -File |
                 Where-Object { $_.Extension -in '.ps1', '.cs' })) {
  $t = [System.IO.File]::ReadAllText($f.FullName)
  if ($t.Contains($old)) {
    [System.IO.File]::WriteAllText($f.FullName, $t.Replace($old, $new), $enc)
    Write-Output ('TOOL' + "`t" + $f.Name)
  }
}

# 3. the one document that quotes the folder path
$md = Join-Path $newPath 'Week_17\Danrainer_Lebii_PT7_Evidence_Index.md'
$t = [System.IO.File]::ReadAllText($md)
if ($t.Contains($old)) {
  [System.IO.File]::WriteAllText($md, $t.Replace($old, $new), $enc)
  Write-Output 'DOC	Danrainer_Lebii_PT7_Evidence_Index.md'
}

# 4. verify
Write-Output '--- new tree:'
Get-ChildItem -LiteralPath $newPath | ForEach-Object { '{0}`t{1}' -f $_.Name, $_.LastWriteTime }
Write-Output '--- residual old-name references:'
$hits = Get-ChildItem -LiteralPath (Join-Path $root 'Tools') -Recurse -File |
  Where-Object { $_.Extension -in '.ps1', '.cs' } |
  Select-String -Pattern $old -List
$docHit = Select-String -LiteralPath $md -Pattern $old -List
if (-not $hits -and -not $docHit) { Write-Output 'NONE' } else { $hits.Path; $docHit.Path }
Write-Output '--- new path line in the evidence index:'
Select-String -LiteralPath $md -Pattern 'LEBII_Dan_Rainer' | ForEach-Object { $_.Line.Trim() }
