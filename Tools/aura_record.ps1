$ErrorActionPreference = 'Stop'

$ff   = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'
$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$out  = Join-Path $work 'capture.mp4'

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class Win {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
}
"@

$proc = Get-Process Unity | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
if (-not $proc) { throw 'Unity window not found' }
[Win]::ShowWindow($proc.MainWindowHandle, 3) | Out-Null   # maximize
[Win]::SetForegroundWindow($proc.MainWindowHandle) | Out-Null
Start-Sleep -Milliseconds 700

# kill any stale recorder
Get-Process ffmpeg -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $ff } | Stop-Process -Force -ErrorAction SilentlyContinue
if (Test-Path $out) { Remove-Item $out -Force }

# gdigrab region covering the maximized Game View (top strip above y=96 is the Unity toolbar)
$ffargs = @(
    '-y','-hide_banner','-loglevel','error',
    '-f','gdigrab','-framerate','30','-draw_mouse','0',
    '-offset_x','0','-offset_y','96','-video_size','1920x940',
    '-i','desktop',
    '-t','60',
    '-c:v','h264_mf','-b:v','12M','-pix_fmt','yuv420p',
    $out
)

$started = Get-Date
$p = Start-Process -FilePath $ff -ArgumentList $ffargs -PassThru -WindowStyle Hidden
@{ Pid = $p.Id; Start = $started.ToString('yyyy-MM-ddTHH:mm:ss.fff'); Out = $out } |
    ConvertTo-Json | Set-Content -Path (Join-Path $work 'capture.json') -Encoding ASCII

Write-Output ("recording pid=" + $p.Id + " start=" + $started.ToString('HH:mm:ss.fff') + " -> " + $out)
