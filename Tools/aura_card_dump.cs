using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class AuraCardDump
{
    public static void Execute()
    {
        var sb = new StringBuilder();
        var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);

        if (gm == null)
        {
            File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "carddump.txt")), "no gm");
            return;
        }

        var field = typeof(GameManager).GetField("gameOver", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        sb.AppendLine("gameOver=" + (field == null ? "?" : field.GetValue(gm)));

        foreach (var btn in gm.cardButtons)
        {
            if (btn == null) { sb.AppendLine("card=null"); continue; }

            var flip = btn.GetComponent<CardFlip>();
            var img = btn.GetComponent<Image>();
            var rect = (RectTransform)btn.transform;
            var back = flip != null ? flip.cardBack : null;

            sb.AppendLine("--- " + btn.name + " layer=" + btn.gameObject.layer +
                          " pos=" + rect.anchoredPosition + " localScale=" + rect.localScale);
            sb.AppendLine("    card Image sprite=" + (img == null ? "NULL" : (img.sprite == null ? "none" : img.sprite.name)) +
                          " color=" + (img == null ? "?" : img.color.ToString()) +
                          " enabled=" + (img == null ? "?" : img.enabled.ToString()));
            sb.AppendLine("    cardBack=" + (back == null ? "NULL" : back.name + " active=" + back.activeSelf) +
                          " display=" + (flip == null ? "?" : flip.displayName) +
                          " wrong=" + (flip == null ? "?" : flip.isWrongItem.ToString()));

            foreach (Transform child in btn.transform)
            {
                var ci = child.GetComponent<Image>();
                sb.AppendLine("    child " + child.name + " active=" + child.gameObject.activeSelf +
                              " sprite=" + (ci == null ? "no Image" : (ci.sprite == null ? "none" : ci.sprite.name)) +
                              " color=" + (ci == null ? "?" : ci.color.ToString()) +
                              " size=" + ((RectTransform)child).sizeDelta);
            }
        }

        // Anything else that could draw a pale plate near the cards.
        foreach (var img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var rect = (RectTransform)img.transform;

            if (Mathf.Abs(rect.lossyScale.x - 0.56f) > 0.05f) continue;
            if (img.sprite == null) continue;
            if (img.sprite.name != "ui_panel_cream" && img.sprite.name != "ui_btn_orange") continue;

            sb.AppendLine("PLATE " + rect.name + " sprite=" + img.sprite.name + " color=" + img.color +
                          " pos=" + rect.anchoredPosition + " size=" + rect.sizeDelta +
                          " active=" + img.gameObject.activeSelf + " parent=" + rect.parent.name);
        }

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "carddump.txt")), sb.ToString());
    }
}
