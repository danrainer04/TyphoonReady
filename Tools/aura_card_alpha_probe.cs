using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraCardAlphaProbe
{
    public static void Execute()
    {
        var sb = new StringBuilder();
        var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);

        if (gm == null) { File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "cardalpha.txt")), "no gm"); return; }

        foreach (var btn in gm.cardButtons)
        {
            if (btn == null) continue;

            var flip = btn.GetComponent<CardFlip>();
            var img = btn.GetComponent<Image>();
            var cr = btn.GetComponent<CanvasRenderer>();
            var group = btn.GetComponent<CanvasGroup>();

            sb.AppendLine("== " + btn.name + " backActive=" + (flip != null && flip.cardBack != null && flip.cardBack.activeSelf));

            // Walk all Graphics under the card and report their real render alpha.
            foreach (var g in btn.GetComponentsInChildren<Graphic>(true))
            {
                var gcr = g.GetComponent<CanvasRenderer>();
                string grp = "";

                for (Transform t = g.transform; t != null && t != btn.transform.parent; t = t.parent)
                {
                    var cg = t.GetComponent<CanvasGroup>();

                    if (cg != null)
                        grp += " [" + t.name + ".CanvasGroup alpha=" + cg.alpha.ToString("0.00") + "]";
                }

                sb.AppendLine("   " + g.name + " active=" + g.gameObject.activeInHierarchy +
                              " canvasRendererAlpha=" + (gcr == null ? -1f : gcr.GetAlpha()).ToString("0.00") +
                              " imageAlpha=" + g.color.a.ToString("0.00") +
                              " sprite=" + (g is Image && ((Image)g).sprite != null ? ((Image)g).sprite.name : "-") +
                              grp);
            }

            if (group != null)
                sb.AppendLine("   ROOT CanvasGroup alpha=" + group.alpha);
        }

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "cardalpha.txt")), sb.ToString());
    }
}
