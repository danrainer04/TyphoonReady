using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraCardDump2
{
    public static void Execute()
    {
        var sb = new StringBuilder();
        var root = GameObject.Find("WaterItem");

        if (root == null)
        {
            sb.AppendLine("no WaterItem");
        }
        else
        {
            Dump(root.transform, sb, "");
        }

        // also hide every descendant named like back, then re-dump active flags
        if (root != null)
        {
            foreach (var tr in root.GetComponentsInChildren<Transform>(true))
            {
                if (tr.name.ToLower().Contains("back")) tr.gameObject.SetActive(false);
            }

            sb.AppendLine("--- after hide ---");
            Dump(root.transform, sb, "");
        }

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "carddump2.txt")), sb.ToString());
    }

    static void Dump(Transform t, StringBuilder sb, string indent)
    {
        var img = t.GetComponent<Image>();
        string info = "";

        if (img != null)
        {
            info = " sprite=" + (img.sprite == null ? "null" : img.sprite.name) +
                   " color=" + img.color +
                   " type=" + img.type +
                   " preserve=" + img.preserveAspect +
                   " rect=" + ((RectTransform)t).sizeDelta +
                   " alpha=" + t.GetComponent<CanvasRenderer>().GetAlpha();
        }

        var text = t.GetComponent<Text>();

        if (text != null)
            info += " TEXT='" + text.text + "'";

        sb.AppendLine(indent + t.name + " active=" + t.gameObject.activeSelf + info);

        for (int i = 0; i < t.childCount; i++)
            Dump(t.GetChild(i), sb, indent + "  ");
    }
}
