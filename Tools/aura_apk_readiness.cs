using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public class AuraApkReadiness
{
    public static void Execute()
    {
        var contents = EditorApplication.applicationContentsPath; // .../Editor/Data
        var android = Path.Combine(contents, "PlaybackEngines", "AndroidPlayer");
        foreach (var sub in new[] { "SDK", "NDK", "OpenJDK" })
        {
            var p = Path.Combine(android, sub);
            Debug.Log("READY " + sub + " exists=" + Directory.Exists(p) + " path=" + p);
        }

        var sdk = Path.Combine(android, "SDK");
        if (Directory.Exists(sdk))
        {
            Debug.Log("READY SDK children=" + string.Join(",", Directory.GetDirectories(sdk).Select(Path.GetFileName).Take(12)));
            var adb = Path.Combine(sdk, "platform-tools", "adb.exe");
            Debug.Log("READY adb=" + File.Exists(adb));
        }

        Debug.Log("READY productName=" + PlayerSettings.productName);
        Debug.Log("READY companyName=" + PlayerSettings.companyName);
        Debug.Log("READY bundleVersion=" + PlayerSettings.bundleVersion);
        Debug.Log("READY androidVersionCode=" + PlayerSettings.Android.bundleVersionCode);
        Debug.Log("READY androidIdentifier=" + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android));
        Debug.Log("READY minSdk=" + (int)PlayerSettings.Android.minSdkVersion);
        Debug.Log("READY targetArch=" + PlayerSettings.Android.targetArchitectures);
        Debug.Log("READY scriptingBackend=" + PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android));
        Debug.Log("READY keystore=" + (string.IsNullOrEmpty(PlayerSettings.Android.keystoreName) ? "<debug default>" : PlayerSettings.Android.keystoreName));
        Debug.Log("READY il2cppArgs=" + PlayerSettings.GetIl2CppCompilerConfiguration(NamedBuildTarget.Android));

        foreach (var s in EditorBuildSettings.scenes)
            Debug.Log("READY scene enabled=" + s.enabled + " path=" + s.path);
    }
}
