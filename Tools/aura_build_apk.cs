using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public class AuraBuildApk
{
    public static void Execute()
    {
        Debug.Log("BUILD activeSceneDirty=" + EditorSceneManager.GetActiveScene().isDirty);

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        Debug.Log("BUILD scenes=" + string.Join(",", scenes));

        var outDir = Path.Combine(Directory.GetCurrentDirectory(), "Build");
        Directory.CreateDirectory(outDir);
        var apk = Path.Combine(outDir, "TyphoonReady_v1.0.apk");
        if (File.Exists(apk)) File.Delete(apk);

        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apk,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        var started = DateTime.Now;
        var report = BuildPipeline.BuildPlayer(opts);
        var s = report.summary;

        Debug.Log("BUILD result=" + s.result +
                  " bytes=" + s.totalSize +
                  " errors=" + s.totalErrors +
                  " warnings=" + s.totalWarnings +
                  " duration=" + (DateTime.Now - started).TotalSeconds.ToString("F0") + "s");
        Debug.Log("BUILD apkExists=" + File.Exists(apk) + " path=" + apk);
        if (File.Exists(apk))
            Debug.Log("BUILD apkBytes=" + new FileInfo(apk).Length);

        if (s.result != BuildResult.Succeeded)
        {
            foreach (var step in report.steps)
                foreach (var msg in step.messages.Where(m => m.type == LogType.Error || m.type == LogType.Exception))
                    Debug.Log("BUILD err[" + step.name + "] " + msg.content);
        }
    }
}
