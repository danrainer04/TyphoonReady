using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraEndStateCheck
{
    static StringBuilder sb = new StringBuilder();
    static string Out() { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "endstate.txt")); }

    public static void Execute()
    {
        sb = new StringBuilder();
        var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
        if (gm == null) { File.WriteAllText(Out(), "no gm"); return; }
        File.WriteAllText(Out(), "started");
        gm.StartCoroutine(Drive(gm));
    }

    static IEnumerator Drive(GameManager gm)
    {
        var gameOver = typeof(GameManager).GetField("gameOver", BindingFlags.NonPublic | BindingFlags.Instance);

        yield return new WaitForSeconds(9f);

        CardFlip wrong = null;

        foreach (var b in gm.cardButtons)
        {
            var f = b != null ? b.GetComponent<CardFlip>() : null;
            if (f != null && f.isWrongItem) { wrong = f; break; }
        }

        if (wrong == null) { File.WriteAllText(Out(), "no wrong card"); yield break; }

        sb.AppendLine("picking wrong item " + wrong.displayName);
        wrong.FlipCard();

        float t = 0f;
        while (t < 8f && !(bool)gameOver.GetValue(gm))
        {
            yield return null;
            t += Time.deltaTime;
        }

        yield return new WaitForSeconds(0.4f);

        sb.AppendLine("gameOver=" + gameOver.GetValue(gm) + " after " + t.ToString("0.0") + "s");

        foreach (var b in gm.cardButtons)
        {
            if (b == null) continue;

            var f = b.GetComponent<CardFlip>();
            var cr = b.GetComponent<CanvasRenderer>();

            sb.AppendLine("  " + b.name + " interactable=" + b.interactable +
                          " rendererAlpha=" + cr.GetAlpha().ToString("0.00") +
                          " backActive=" + (f != null && f.cardBack != null && f.cardBack.activeSelf));
        }

        File.WriteAllText(Out(), sb.ToString());

        var tex = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "endstate.png")), tex.EncodeToPNG());
        sb.AppendLine("shot saved");
        File.WriteAllText(Out(), sb.ToString());
    }
}
