$ErrorActionPreference = 'Stop'
$root = 'C:\Users\lebii\TyphoonReady'
$old  = 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$new  = 'LEBII_Dan_Rainer_23-10260_TyphoonReady'
$enc  = New-Object System.Text.UTF8Encoding($false)

$oldPath = Join-Path $root $old
$newPath = Join-Path $root $new

# attempt 1: plain rename
if (Test-Path -LiteralPath $oldPath) {
  try {
    Rename-Item -LiteralPath $oldPath -NewName $new -ErrorAction Stop
    Write-Output "RENAMED`tplain"
  } catch {
    Write-Output ("RENAME_FAILED`t" + $_.Exception.Message.Split("`n")[0])
    Write-Output 'MOVE_MODE'
    if (-not (Test-Path -LiteralPath $newPath)) { New-Item -ItemType Directory -Path $newPath | Out-Null }
    $fails = @()
    foreach ($item in (Get-ChildItem -LiteralPath $oldPath -Force)) {
      $dest = Join-Path $newPath $item.Name
      try {
        Move-Item -LiteralPath $item.FullName -Destination $dest -ErrorAction Stop
        Write-Output ("MOVED`t" + $item.Name)
      } catch {
        Write-Output ("LOCKED`t" + $item.Name + "`t" + $_.Exception.Message.Split("`n")[0])
        $fails += $item.Name
      }
    }
    Write-Output ("locked_count=" + $fails.Count)
  }
} elseif (Test-Path -LiteralPath $newPath) {
  Write-Output "ALREADY_RENAMED"
} else {
  throw 'Neither folder found'
}
