try {
    [Windows.Media.SpeechSynthesis.SpeechSynthesizer, Windows.Media, ContentType = WindowsRuntime] | Out-Null
    $all = [Windows.Media.SpeechSynthesis.SpeechSynthesizer]::AllVoices
    Write-Output ('WinRT voice count = ' + $all.Count)
    foreach ($v in $all) {
        Write-Output ('  ' + $v.DisplayName + ' | ' + $v.Language + ' | ' + $v.Gender)
    }
} catch {
    Write-Output ('WINRT-SPEECH-FAIL: ' + $_.Exception.Message)
}
