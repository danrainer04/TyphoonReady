using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

public static class AuraCardPixelProbe
{
    static StringBuilder sb = new StringBuilder();

    public static void Execute()
    {
        var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
        sb = new StringBuilder();

        if (gm == null) { Write("no gm"); return; }

        gm.StartCoroutine(Run());
    }

    static void Write(string s)
    {
        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "cardpix.txt")), s);
    }

    static IEnumerator Run()
    {
        yield return new WaitForEndOfFrame();

        var tex = ScreenCapture.CaptureScreenshotAsTexture();
        var readable = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
        var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var prev = RenderTexture.active;
        Graphics.Blit(tex, rt);
        RenderTexture.active = rt;
        readable.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
        readable.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        // Sample a revealed card (WATER at 735..904 x 422..546) and a hidden one next to it.
        Sample(readable, "WATER plate corner", 750, 530);
        Sample(readable, "WATER plate mid-left", 770, 484);
        Sample(readable, "WATER icon centre", 819, 495);
        Sample(readable, "WATER plate lower-left", 750, 440);
        Sample(readable, "outside card (bg)", 700, 484);
        Sample(readable, "hidden card back", 790, 90);

        var crop = new Texture2D(260, 180, TextureFormat.RGBA32, false);
        crop.SetPixels(readable.GetPixels(690, 400, 260, 180));
        crop.Apply();
        File.WriteAllBytes(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "card_crop.png")), crop.EncodeToPNG());

        Write(sb.ToString());
    }

    static void Sample(Texture2D tex, string label, int x, int y)
    {
        sb.AppendLine(label + " (" + x + "," + y + ") = " + tex.GetPixel(x, y));
    }
}
