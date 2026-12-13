$ErrorActionPreference = 'Stop'

$ff   = 'C:\Users\lebii\AppData\Local\CapCut\Apps\9.3.0.3970\ffmpeg.exe'
$work = 'C:\Users\lebii\TyphoonReady\Tools\demo_build'
$out  = Join-Path $work 'capture.mp4'

Add-Type @"
using System;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class W3 {
    public delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] public static extern int GetWindowTextLength(IntPtr h);
    [DllImport("user32.dll")] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr h);
    [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint a, uint b, bool f);
    [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();

    public static uint ThreadOf(IntPtr h) {
        uint pid;
        return GetWindowThreadProcessId(h, out pid);
    }

    public static List<IntPtr> HideOthers(uint keepPid) {
        var hidden = new List<IntPtr>();
        EnumWindows((h, l) => {
            if (!IsWindowVisible(h) || IsIconic(h)) return true;
            if (GetWindowTextLength(h) == 0) return true;
            uint pid;
            GetWindowThreadProcessId(h, out pid);
            if (pid == keepPid) return true;
            string name;
            try { name = System.Diagnostics.Process.GetProcessById((int)pid).ProcessName; }
            catch { return true; }
            if (name.Equals("explorer", StringComparison.OrdinalIgnoreCase)) return true;
            ShowWindow(h, 6); // SW_MINIMIZE
            hidden.Add(h);
            return true;
        }, IntPtr.Zero);
        return hidden;
    }
}
"@

$unity = Get-Process Unity -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
if (-not $unity) { throw 'Unity window not found' }
$h = $unity.MainWindowHandle
[W3]::ShowWindow($h, 3) | Out-Null   # SW_MAXIMIZE

$hidden = [W3]::HideOthers([uint32]$unity.Id)
Write-Output ('minimized ' + $hidden.Count + ' other window(s)')
Start-Sleep -Milliseconds 400

for ($i = 0; $i -lt 6; $i++) {
    if ([W3]::GetForegroundWindow() -eq $h) { break }
    $fgThread = [W3]::ThreadOf([W3]::GetForegroundWindow())
    $myThread = [W3]::GetCurrentThreadId()
    if ($fgThread -ne 0) { [W3]::AttachThreadInput($myThread, $fgThread, $true) | Out-Null }
    [W3]::BringWindowToTop($h) | Out-Null
    [W3]::SetForegroundWindow($h) | Out-Null
    if ($fgThread -ne 0) { [W3]::AttachThreadInput($myThread, $fgThread, $false) | Out-Null }
    Start-Sleep -Milliseconds 400
}
if ([W3]::GetForegroundWindow() -ne $h) { throw 'Unity is not foreground - aborting' }
Write-Output 'unity is foreground'

Get-Process ffmpeg -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $ff } | Stop-Process -Force -ErrorAction SilentlyContinue
if (Test-Path $out) { Remove-Item $out -Force }

$ffargs = @(
    '-y','-hide_banner','-loglevel','error',
    '-f','gdigrab','-framerate','30','-draw_mouse','0',
    '-offset_x','0','-offset_y','96','-video_size','1920x940',
    '-i','desktop',
    '-t','62',
    '-c:v','h264_mf','-b:v','14M','-pix_fmt','yuv420p',
    $out
)

$started = Get-Date
$p = Start-Process -FilePath $ff -ArgumentList $ffargs -PassThru -WindowStyle Hidden
@{ Pid = $p.Id; Start = $started.ToString('yyyy-MM-ddTHH:mm:ss.fff') } | ConvertTo-Json |
    Set-Content -Path (Join-Path $work 'capture.json') -Encoding ASCII
Write-Output ('recording started ' + $started.ToString('HH:mm:ss.fff'))

Start-Sleep -Seconds 64
if (-not $p.HasExited) { $p.WaitForExit(5000) | Out-Null }

foreach ($w in $hidden) { [W3]::ShowWindow($w, 9) | Out-Null }   # SW_RESTORE
Write-Output ('restored ' + $hidden.Count + ' window(s); size=' + (Get-Item $out).Length)
