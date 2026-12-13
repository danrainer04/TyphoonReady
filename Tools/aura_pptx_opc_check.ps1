param([string]$Path)

Add-Type -AssemblyName WindowsBase

try {
    $pkg = [System.IO.Packaging.Package]::Open($Path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read)
} catch {
    Write-Output ('PACKAGE OPEN FAILED: ' + $_.Exception.Message)
    exit 1
}

$parts = @($pkg.GetParts())
Write-Output ('parts=' + $parts.Count)

$unresolved = 0
$total = 0
foreach ($p in $parts) {
    $rels = @($p.GetRelationships())
    foreach ($r in $rels) {
        $total++
        if ($r.TargetMode.ToString() -eq 'External') { continue }
        $abs = [System.IO.Packaging.PackUriHelper]::ResolvePartUri($p.Uri, $r.TargetUri)
        $found = $pkg.GetPart($abs)
        if ($found -eq $null) {
            $unresolved++
            Write-Output ('  unresolved: ' + $p.Uri + ' -> ' + $r.TargetUri)
        }
    }
}
Write-Output ('relationships=' + $total + '  unresolved=' + $unresolved)
Write-Output ('core title: ' + $pkg.PackageProperties.Title)
Write-Output ('creator: ' + $pkg.PackageProperties.Creator)

$xmlParts = @($parts | Where-Object { $_.Uri.ToString() -like '*.xml' })
Write-Output ('xml parts=' + $xmlParts.Count)
$pkg.Close()
Write-Output 'PACKAGE OK'
