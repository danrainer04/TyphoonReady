using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraOverlayProbe
{
    public static void Execute()
    {
        var sb = new StringBuilder();
        var canvas = GameObject.Find("Main Camera/Canvas");

        if (canvas == null)
        {
            File.WriteAllText(Out(), "no canvas");
            return;
        }

        var targets = new List<RectTransform>();

        foreach (string n in new[] { "MainMenuButton", "RestartButton", "NextLevelButton" })
        {
            var go = GameObject.Find("Main Camera/Canvas/GameBackground/BoardRoot/" + n);

            if (go != null) targets.Add((RectTransform)go.transform);
        }

        sb.AppendLine("targets=" + targets.Count);

        for (int t = 0; t < targets.Count; t++)
        {
            sb.AppendLine("== " + PathOf(targets[t]) + " rect=" + targets[t].rect);

            bool b;
            Bounds tb = BoundsOf(targets[t], out b);
            sb.AppendLine("   bounds=" + tb.center + " size=" + tb.size);

            var all = canvas.GetComponentsInChildren<Graphic>(true);

            for (int i = 0; i < all.Length; i++)
            {
                var g = all[i];

                if (!g.gameObject.activeInHierarchy) continue;
                if (g.transform == targets[t] || g.transform.IsChildOf(targets[t])) continue;

                var rt = (RectTransform)g.transform;
                bool bb;
                Bounds gb = BoundsOf(rt, out bb);

                if (!tb.Intersects(gb)) continue;

                var cr = g.GetComponent<CanvasRenderer>();
                float crAlpha = cr != null ? cr.GetAlpha() : -1f;

                sb.AppendLine("   OVERLAP '" + PathOf(rt) + "' " + g.GetType().Name +
                              " color.a=" + g.color.a.ToString("F2") +
                              " canvasAlpha=" + crAlpha.ToString("F2") +
                              " sprite=" + (g is Image && ((Image)g).sprite != null ? ((Image)g).sprite.name : "-") +
                              " size=" + rt.rect.size +
                              " pos=" + rt.anchoredPosition);
            }
        }

        File.WriteAllText(Out(), sb.ToString());
    }

    static string Out()
    {
        return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "overlay_probe.txt"));
    }

    static Bounds BoundsOf(RectTransform rt, out bool ok)
    {
        var c = new Vector3[4];
        rt.GetWorldCorners(c);

        var b = new Bounds(c[0], Vector3.zero);

        for (int i = 1; i < 4; i++) b.Encapsulate(c[i]);

        // give it thickness so Intersects works on a flat z
        var s = b.size;
        b.size = new Vector3(s.x, s.y, 1f);

        ok = true;
        return b;
    }

    static string PathOf(Transform t)
    {
        string p = t.name;

        while (t.parent != null)
        {
            t = t.parent;
            p = t.name + "/" + p;
        }

        return p;
    }
}
