$ErrorActionPreference = 'Stop'

$ff   = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'
$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$out  = Join-Path $work 'capture.mp4'

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class W2 {
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, IntPtr p);
    [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint a, uint b, bool f);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr h);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
}
"@

$unity = Get-Process Unity -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
if (-not $unity) { throw 'Unity window not found' }
$h = $unity.MainWindowHandle

[W2]::ShowWindow($h, 3) | Out-Null

$ws = New-Object -ComObject WScript.Shell
[void]$ws.AppActivate($unity.Id)
Start-Sleep -Milliseconds 600

for ($i = 0; $i -lt 5; $i++) {
    if ([W2]::GetForegroundWindow() -eq $h) { break }
    $fgThread = [W2]::GetWindowThreadProcessId([W2]::GetForegroundWindow(), [IntPtr]::Zero)
    $myThread = [W2]::GetCurrentThreadId()
    [W2]::AttachThreadInput($myThread, $fgThread, $true) | Out-Null
    [W2]::BringWindowToTop($h) | Out-Null
    [W2]::SetForegroundWindow($h) | Out-Null
    [W2]::AttachThreadInput($myThread, $fgThread, $false) | Out-Null
    Start-Sleep -Milliseconds 500
}

if ([W2]::GetForegroundWindow() -ne $h) {
    throw 'could not bring Unity to the foreground - aborting instead of recording the wrong window'
}
Write-Output 'unity is foreground'

Get-Process ffmpeg -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $ff } | Stop-Process -Force -ErrorAction SilentlyContinue
if (Test-Path $out) { Remove-Item $out -Force }

$ffargs = @(
    '-y','-hide_banner','-loglevel','error',
    '-f','gdigrab','-framerate','30','-draw_mouse','0',
    '-offset_x','0','-offset_y','96','-video_size','1920x940',
    '-i','desktop',
    '-t','62',
    '-c:v','h264_mf','-b:v','12M','-pix_fmt','yuv420p',
    $out
)

$started = Get-Date
$p = Start-Process -FilePath $ff -ArgumentList $ffargs -PassThru -WindowStyle Hidden
@{ Pid = $p.Id; Start = $started.ToString('yyyy-MM-ddTHH:mm:ss.fff') } | ConvertTo-Json |
    Set-Content -Path (Join-Path $work 'capture.json') -Encoding ASCII
Write-Output ('recording started ' + $started.ToString('HH:mm:ss.fff'))

Start-Sleep -Seconds 64

if (-not $p.HasExited) { $p.WaitForExit(5000) | Out-Null }
Write-Output ('ffmpeg exited=' + $p.HasExited + ' size=' + (Get-Item $out).Length)
