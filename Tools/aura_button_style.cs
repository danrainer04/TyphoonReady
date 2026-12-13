using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraButtonStyleProbe
{
    public static void Execute()
    {
        var sb = new StringBuilder();
        var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);

        if (gm == null || gm.cardButtons == null) { File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "buttonstyle.txt")), "no gm"); return; }

        foreach (var b in gm.cardButtons)
        {
            if (b == null) continue;

            var c = b.colors;
            sb.AppendLine(b.name + " interactable=" + b.interactable +
                          " transition=" + b.transition +
                          " targetGraphic=" + (b.targetGraphic == null ? "NULL" : b.targetGraphic.name) +
                          " colorMultiplier=" + b.colors.colorMultiplier);
            sb.AppendLine("   normal=" + c.normalColor + " highlighted=" + c.highlightedColor +
                          " pressed=" + c.pressedColor + " selected=" + c.selectedColor +
                          " disabled=" + c.disabledColor);
        }

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "buttonstyle.txt")), sb.ToString());
    }
}
