using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraRevealCards
{
    public static void Execute()
    {
        var sb = new StringBuilder();

        var roots = new[] { "WaterItem", "FoodItem", "FirstAidItem", "FlashlightItem", "PowerBankItem", "RadioItem", "ToyItem", "TVItem" };

        foreach (string r in roots)
        {
            var go = GameObject.Find(r);

            if (go == null)
            {
                sb.AppendLine("missing root " + r);
                continue;
            }

            var t = go.transform;

            for (int i = 0; i < t.childCount; i++)
            {
                var c = t.GetChild(i);

                if (c.name.ToLower().Contains("cardback") || c.name.ToLower().Contains("swirl"))
                    c.gameObject.SetActive(false);
            }

            var img = go.transform.Find("TVImage");
            sb.AppendLine(r + " children=" + t.childCount);
        }

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "reveal.txt")), sb.ToString());
    }
}
