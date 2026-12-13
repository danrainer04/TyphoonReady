using System.IO;
using System.Text;
using UnityEngine;

public static class AuraSpriteProbe
{
    public static void Execute()
    {
        var sb = new StringBuilder();
        string[] paths =
        {
            "Assets/Sprites/Items/Tv.png.png",
            "Assets/Sprites/Items/water_bottle.png.png",
            "Assets/Sprites/Items/toy.png.png",
            "Assets/Sprites/Items/first_aid.png.png"
        };

        foreach (string p in paths)
        {
            var importer = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(p);

            var sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(p);
            var tex = sprite != null ? sprite.texture : null;

            sb.AppendLine("== " + p);
            sb.AppendLine("   sprite=" + (sprite == null ? "none" : sprite.name + " rect=" + sprite.rect.size) +
                          " alphaIsTransparency=" + (importer == null ? "?" : importer.alphaIsTransparency.ToString()) +
                          " readable=" + (tex != null && tex.isReadable) +
                          " tex=" + (tex == null ? "null" : tex.width + "x" + tex.height));

            if (tex == null) continue;

            var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prev = RenderTexture.active;
            Graphics.Blit(tex, rt);
            RenderTexture.active = rt;

            var copy = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
            copy.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);

            int w = copy.width, h = copy.height;
            sb.AppendLine("   corner=" + copy.GetPixel(2, 2) +
                          " centre=" + copy.GetPixel(w / 2, h / 2) +
                          " topMid=" + copy.GetPixel(w / 2, h - 3));

            Object.DestroyImmediate(copy);
        }

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "sprite_probe.txt")), sb.ToString());
    }
}
