using System.IO;
using UnityEngine;

public static class AuraLiveShot
{
    public static void Execute()
    {
        var tex = ScreenCapture.CaptureScreenshotAsTexture();
        var path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "live.png"));
        File.WriteAllBytes(path, tex.EncodeToPNG());

        var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("shot " + path + " " + tex.width + "x" + tex.height);

        if (gm != null)
        {
            foreach (var btn in gm.cardButtons)
            {
                if (btn == null) continue;
                var rect = (RectTransform)btn.transform;
                var flip = btn.GetComponent<CardFlip>();
                sb.AppendLine(btn.name + " pos=" + rect.anchoredPosition + " scale=" + rect.localScale.ToString("0.00") +
                              " back=" + (flip != null && flip.cardBack != null && flip.cardBack.activeSelf));
            }
        }

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "live.txt")), sb.ToString());
    }
}
