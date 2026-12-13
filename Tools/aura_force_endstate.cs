using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraForceEndState
{
    public static void Execute()
    {
        var sb = new StringBuilder();

        var gm = Object.FindFirstObjectByType<GameManager>();

        if (gm == null)
        {
            sb.AppendLine("no GameManager");
            File.WriteAllText(Out(), sb.ToString());
            return;
        }

        var method = typeof(GameManager).GetMethod("TimeUp", BindingFlags.NonPublic | BindingFlags.Instance);

        if (method == null)
        {
            sb.AppendLine("no TimeUp");
        }
        else
        {
            method.Invoke(gm, null);
            sb.AppendLine("TimeUp invoked");
        }

        var plate = GameObject.Find("Main Camera/Canvas/GameBackground/BoardRoot/RequestPlate");
        sb.AppendLine("RequestPlate active=" + (plate != null ? plate.activeSelf.ToString() : "not found"));

        foreach (string n in new[] { "MainMenuButton", "RestartButton", "FeedbackPanel", "Pill_Score" })
        {
            var go = GameObject.Find("Main Camera/Canvas/GameBackground/BoardRoot/" + n);

            if (go == null)
            {
                sb.AppendLine(n + " not found");
                continue;
            }

            var img = go.GetComponent<Image>();
            var cr = go.GetComponent<CanvasRenderer>();

            sb.AppendLine(n + " active=" + go.activeSelf +
                          " color=" + (img != null ? img.color.ToString() : "-") +
                          " canvasAlpha=" + (cr != null ? cr.GetAlpha().ToString("F2") : "-") +
                          " raycast=" + (img != null ? img.raycastTarget.ToString() : "-"));
        }

        File.WriteAllText(Out(), sb.ToString());
    }

    static string Out()
    {
        return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "endstate2.txt"));
    }
}
