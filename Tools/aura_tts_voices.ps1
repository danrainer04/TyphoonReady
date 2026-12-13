try {
    Add-Type -AssemblyName System.Speech
    $s = New-Object System.Speech.Synthesis.SpeechSynthesizer
    foreach ($v in $s.GetInstalledVoices()) {
        Write-Output ($v.VoiceInfo.Name + ' | ' + $v.VoiceInfo.Culture.Name + ' | ' + $v.VoiceInfo.Gender + ' | enabled=' + $v.Enabled)
    }
    Write-Output ('DEFAULT=' + $s.Voice.VoiceInfo.Name)
    $s.Dispose()
} catch {
    Write-Output ('SPEECH-FAIL: ' + $_.Exception.Message)
}
