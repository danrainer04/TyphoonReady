$ErrorActionPreference = 'Continue'
Add-Type -AssemblyName System.Runtime.WindowsRuntime

$asTaskGeneric = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
    $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]
function Await-Op($op, $type) {
    $m = $asTaskGeneric.MakeGenericMethod($type)
    $t = $m.Invoke($null, @($op))
    $t.Wait(-1) | Out-Null
    return $t.Result
}

[Windows.Media.Editing.MediaComposition,     Windows.Media.Editing, ContentType = WindowsRuntime] | Out-Null
[Windows.Media.Editing.MediaClip,            Windows.Media.Editing, ContentType = WindowsRuntime] | Out-Null
[Windows.Storage.StorageFile,   Windows.Storage, ContentType = WindowsRuntime] | Out-Null

$frame = 'C:\Users\lebii\TyphoonReady\Tools\demo_build\f01.jpg'
$file = Await-Op ([Windows.Storage.StorageFile]::GetFileFromPathAsync($frame)) ([Windows.Storage.StorageFile])
$clip = Await-Op ([Windows.Media.Editing.MediaClip]::CreateFromImageFileAsync($file, [TimeSpan]::FromSeconds(2))) ([Windows.Media.Editing.MediaClip])
Write-Output ('clip type = ' + $clip.GetType().FullName + '   len=' + $clip.OriginalDuration.TotalSeconds)

$comp = New-Object Windows.Media.Editing.MediaComposition
Write-Output ('clips type = ' + $comp.Clips.GetType().FullName)

Write-Output '--- TRY 1: IVector<T> cast ---'
try {
    $vecType = [Windows.Foundation.Collections.IVector`1].MakeGenericType([Windows.Media.Editing.MediaClip])
    $vec = [System.Management.Automation.LanguagePrimitives]::ConvertTo($comp.Clips, $vecType)
    $vec.Add($clip)
    Write-Output ('OK 1 -> count ' + $comp.Clips.Count)
} catch { Write-Output ('FAIL 1: ' + $_.Exception.Message) }

Write-Output '--- TRY 2: IList cast ---'
try {
    $l = [System.Collections.Generic.IList[Windows.Media.Editing.MediaClip]]$comp.Clips
    $l.Add($clip)
    Write-Output ('OK 2 -> count ' + $comp.Clips.Count)
} catch { Write-Output ('FAIL 2: ' + $_.Exception.Message) }

Write-Output '--- TRY 3: InvokeMember ---'
try {
    $t = $comp.Clips.GetType()
    Write-Output ('  type = ' + $t.FullName)
    $null = $t.InvokeMember('Add', [System.Reflection.BindingFlags]::InvokeMethod, $null, $comp.Clips, @($clip))
    Write-Output ('OK 3 -> count ' + $comp.Clips.Count)
} catch { Write-Output ('FAIL 3: ' + $_.Exception.Message) }

Write-Output '--- TRY 4: IList non generic ---'
try {
    $l2 = [System.Collections.IList]$comp.Clips
    $l2.Add($clip)
    Write-Output ('OK 4 -> count ' + $comp.Clips.Count)
} catch { Write-Output ('FAIL 4: ' + $_.Exception.Message) }
