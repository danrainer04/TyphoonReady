try {
    [Windows.Media.Editing.MediaComposition, Windows.Media.Editing, ContentType = WindowsRuntime] | Out-Null
    [Windows.Media.Editing.MediaClip,       Windows.Media.Editing, ContentType = WindowsRuntime] | Out-Null
    [Windows.Media.Editing.BackgroundAudioTrack, Windows.Media.Editing, ContentType = WindowsRuntime] | Out-Null
    [Windows.Media.MediaProperties.VideoEncodingProperties, Windows.Media, ContentType = WindowsRuntime] | Out-Null
    Write-Output 'MediaEditing: OK'
    $c = New-Object Windows.Media.Editing.MediaComposition
    Write-Output ('Clips=' + $c.Clips.Count)
} catch {
    Write-Output ('MEDIA-FAIL: ' + $_.Exception.Message)
}
try {
    Add-Type -AssemblyName System.Drawing
    Write-Output 'System.Drawing: OK'
} catch {
    Write-Output ('GDIPLUS-FAIL: ' + $_.Exception.Message)
}
