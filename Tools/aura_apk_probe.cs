using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class AuraApkProbe
{
    public static void Execute()
    {
        Debug.Log("APKPROBE unity=" + Application.unityVersion);
        Debug.Log("APKPROBE editorPath=" + EditorApplication.applicationPath);
        Debug.Log("APKPROBE editorContentsPath=" + EditorApplication.applicationContentsPath);

        var root = Path.GetDirectoryName(EditorApplication.applicationPath);
        var playback = Path.Combine(root, "Data", "PlaybackEngines");
        Debug.Log("APKPROBE dataPlaybackEnginesExists=" + Directory.Exists(playback));
        if (Directory.Exists(playback))
        {
            foreach (var d in Directory.GetDirectories(playback))
                Debug.Log("APKPROBE module=" + Path.GetFileName(d));
        }

        Debug.Log("APKPROBE androidSupported=" +
                  BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android));
        Debug.Log("APKPROBE activeTarget=" + EditorUserBuildSettings.activeBuildTarget);

        // Unity keeps the SDK/NDK/JDK roots in editor prefs
        Debug.Log("APKPROBE AndroidSdkRoot=" + EditorPrefs.GetString("AndroidSdkRoot", "<unset>"));
        Debug.Log("APKPROBE AndroidNdkRoot=" + EditorPrefs.GetString("AndroidNdkRoot", "<unset>"));
        Debug.Log("APKPROBE JdkPath=" + EditorPrefs.GetString("JdkPath", "<unset>"));

        // UnityEditor.Android.AndroidExternalToolsSettings is internal; read it if it is loaded
        var t = Type.GetType("UnityEditor.Android.AndroidExternalToolsSettings, UnityEditor.Android.Extensions");
        if (t != null)
        {
            foreach (var m in t.GetProperties(BindingFlags.Public | BindingFlags.Static))
            {
                if (m.Name.Contains("Sdk") || m.Name.Contains("Ndk") || m.Name.Contains("Jdk"))
                    Debug.Log("APKPROBE tools." + m.Name + "=" + m.GetValue(null));
            }
        }
        else
        {
            Debug.Log("APKPROBE Android.Extensions assembly not loaded (no Android build support)");
        }
    }
}
