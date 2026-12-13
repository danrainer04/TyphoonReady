using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraButtonRowProbe
{
    public static void Execute()
    {
        var sb = new StringBuilder();
        var tex = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "live2.png")), tex.EncodeToPNG());
        sb.AppendLine("shot " + tex.width + "x" + tex.height);

        var canvas = Object.FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
        sb.AppendLine("canvas=" + (canvas == null ? "none" : canvas.name + " scale=" + canvas.scaleFactor + " rect=" + ((RectTransform)canvas.transform).rect.size));

        foreach (var g in Object.FindObjectsByType<Graphic>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!g.isActiveAndEnabled) continue;

            var rect = (RectTransform)g.transform;
            Vector3[] corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
            Vector2 topRight = RectTransformUtility.WorldToScreenPoint(null, corners[2]);

            var img = g as Image;
            string spriteName = img == null ? "-" : (img.sprite == null ? "none" : img.sprite.name);

            sb.AppendLine(g.GetType().Name + " " + rect.name +
                          " parent=" + rect.parent.name +
                          " screenRect=(" + bottomLeft.x.ToString("0") + "," + bottomLeft.y.ToString("0") + ")..(" +
                          topRight.x.ToString("0") + "," + topRight.y.ToString("0") + ")" +
                          " color=" + g.color +
                          " sprite=" + spriteName +
                          " sizeDelta=" + rect.sizeDelta);
        }

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "buttonrow.txt")), sb.ToString());
    }
}
