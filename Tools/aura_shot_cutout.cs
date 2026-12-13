using System.IO;
using System.Text;
using UnityEngine;

public static class AuraShotCutout
{
    public static void Execute()
    {
        var sb = new StringBuilder();

        var tex = ScreenCapture.CaptureScreenshotAsTexture();
        var png = tex.EncodeToPNG();
        string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "cutout_check.png"));
        File.WriteAllBytes(path, png);
        sb.AppendLine("captured " + tex.width + "x" + tex.height + " -> " + path);
        Object.DestroyImmediate(tex);

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "shotcutout.txt")), sb.ToString());
    }
}
