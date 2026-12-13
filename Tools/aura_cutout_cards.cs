using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class AuraCutoutCards
{
    static StringBuilder sb = new StringBuilder();

    static readonly string[] Names =
    {
        "water_bottle", "food", "first_aid", "flash_light", "power_bank", "radio", "toy", "Tv"
    };

    // saturation ceiling for "this pixel is plain grey / white background"
    const float NeutralSat = 0.06f;
    // luminance at which a background-region pixel becomes fully opaque
    const float RampFloor = 0.45f;

    public static void Execute()
    {
        sb = new StringBuilder();

        string outDir = "Assets/Sprites/Items/Cutouts";

        if (!AssetDatabase.IsValidFolder(outDir))
            AssetDatabase.CreateFolder("Assets/Sprites/Items", "Cutouts");

        var made = new Dictionary<string, Sprite>();

        foreach (string name in Names)
        {
            string source = "Assets/Sprites/Items/" + name + ".png.png";
            string target = outDir + "/" + name + "_cut.png";

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(source);

            if (sprite == null)
            {
                sb.AppendLine("MISSING " + source);
                continue;
            }

            var src = sprite.texture;
            Color32[] px = Read(src);

            if (px == null)
            {
                sb.AppendLine("UNREADABLE " + source);
                continue;
            }

            int w = src.width, h = src.height;

            // ---- background colour taken from the outer ring --------------------
            double br = 0, bg = 0, bb = 0;
            int bn = 0;

            for (int x = 0; x < w; x++)
            {
                br += px[x].r; bg += px[x].g; bb += px[x].b;
                br += px[(h - 1) * w + x].r; bg += px[(h - 1) * w + x].g; bb += px[(h - 1) * w + x].b;
                bn += 2;
            }

            for (int y = 0; y < h; y++)
            {
                br += px[y * w].r; bg += px[y * w].g; bb += px[y * w].b;
                br += px[y * w + w - 1].r; bg += px[y * w + w - 1].g; bb += px[y * w + w - 1].b;
                bn += 2;
            }

            float bgLum = Lum((float)(br / bn), (float)(bg / bn), (float)(bb / bn));

            // ---- flood fill the plain background in from the border -------------
            // Only neutral, light pixels are traversable, so a saturated or dark
            // outline seals the artwork off and no interior white is ever reached.
            var region = new bool[px.Length];
            var queue = new Queue<int>();

            for (int x = 0; x < w; x++)
            {
                Seed(px, region, queue, w, h, x, 0);
                Seed(px, region, queue, w, h, x, h - 1);
            }

            for (int y = 0; y < h; y++)
            {
                Seed(px, region, queue, w, h, 0, y);
                Seed(px, region, queue, w, h, w - 1, y);
            }

            int floodCount = 0;

            while (queue.Count > 0)
            {
                int i = queue.Dequeue();
                floodCount++;

                int x = i % w, y = i / w;

                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;

                        if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                        Seed(px, region, queue, w, h, nx, ny);
                    }
                }
            }

            // ---- feather: also treat the 1px band touching the region ----------
            // Catches the anti-aliased white halo between backdrop and outline.
            var band = (bool[])region.Clone();

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (region[i]) continue;

                    if ((x > 0 && region[i - 1]) || (x < w - 1 && region[i + 1]) ||
                        (y > 0 && region[i - w]) || (y < h - 1 && region[i + w]))
                        band[i] = true;
                }
            }

            // ---- alpha ramp ----------------------------------------------------
            // Pure backdrop -> 0. Soft shadow and thin silver details keep a faint
            // fraction instead of turning into a hard grey blob.
            int cleared = 0;

            for (int i = 0; i < px.Length; i++)
            {
                if (!band[i]) continue;

                float l = Lum(px[i].r, px[i].g, px[i].b);
                float a = (bgLum - l) / (bgLum - RampFloor);

                if (a < 0f) a = 0f;
                if (a > 1f) a = 1f;

                byte al = (byte)Mathf.RoundToInt(a * 255f);
                px[i].a = al;

                if (al == 0) cleared++;
            }

            // ---- dilate RGB into the fully transparent pixels -------------------
            // Stops bilinear filtering from pulling a white fringe back in.
            for (int pass = 0; pass < 3; pass++)
            {
                var copy = (Color32[])px.Clone();

                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int i = y * w + x;

                        if (copy[i].a != 0) continue;

                        int r = 0, g = 0, b = 0, n = 0;

                        for (int dy = -1; dy <= 1; dy++)
                        {
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int nx = x + dx, ny = y + dy;

                                if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;

                                int j = ny * w + nx;

                                if (copy[j].a == 0) continue;

                                r += copy[j].r; g += copy[j].g; b += copy[j].b; n++;
                            }
                        }

                        if (n > 0)
                            px[i] = new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), 0);
                    }
                }
            }

            // ---- crop away the transparent margin --------------------------------
            // The source art is centred in a big white field; without this the item
            // would render as a speck in the middle of the 120x120 card slot.
            int minX = w, minY = h, maxX = -1, maxY = -1;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (px[y * w + x].a <= 8) continue;

                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            }

            if (maxX < 0) { minX = 0; minY = 0; maxX = w - 1; maxY = h - 1; }

            const int Pad = 2;
            minX = Mathf.Max(0, minX - Pad);
            minY = Mathf.Max(0, minY - Pad);
            maxX = Mathf.Min(w - 1, maxX + Pad);
            maxY = Mathf.Min(h - 1, maxY + Pad);

            int cw = maxX - minX + 1, ch = maxY - minY + 1;
            var cropped = new Color32[cw * ch];

            for (int y = 0; y < ch; y++)
                for (int x = 0; x < cw; x++)
                    cropped[y * cw + x] = px[(y + minY) * w + (x + minX)];

            var tex = new Texture2D(cw, ch, TextureFormat.RGBA32, false);
            tex.SetPixels32(cropped);
            tex.Apply();

            File.WriteAllBytes(Path.GetFullPath(target), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(target, ImportAssetOptions.ForceUpdate);

            var importer = (TextureImporter)AssetImporter.GetAtPath(target);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.spritePixelsPerUnit = 100f;
            importer.SaveAndReimport();

            var cut = AssetDatabase.LoadAssetAtPath<Sprite>(target);

            if (cut != null)
            {
                made[name] = cut;
                sb.AppendLine("OK " + name + " " + w + "x" + h + " crop=" + cw + "x" + ch +
                              " bgLum=" + bgLum.ToString("F3") +
                              " flood=" + floodCount + " cleared=" + cleared);
            }
            else
            {
                sb.AppendLine("FAILED to load " + target);
            }
        }

        // ---- assign onto the eight card faces ----------------------------------
        // Match by the sprite each Image already carries, so the odd child names
        // (" PowerBankImage", "Cardback", "TVImage") cannot break the mapping.
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int assigned = 0;

        var all = Resources.FindObjectsOfTypeAll<Image>();

        for (int i = 0; i < all.Length; i++)
        {
            var img = all[i];

            if (img == null || img.sprite == null) continue;
            if (img.gameObject.scene != scene) continue;

            string baseName = BaseName(img.sprite.name);

            if (baseName == null || !made.ContainsKey(baseName)) continue;

            string was = img.sprite.name;
            img.sprite = made[baseName];
            img.preserveAspect = true;
            assigned++;
            sb.AppendLine("assigned '" + PathOf(img.transform) + "' " + was + " -> " + made[baseName].name);
        }

        if (assigned == 0)
        {
            sb.AppendLine("WARNING: nothing assigned - dumping item images found in scene:");

            for (int i = 0; i < all.Length; i++)
            {
                var img = all[i];

                if (img == null || img.sprite == null) continue;
                if (img.gameObject.scene != scene) continue;

                sb.AppendLine("  '" + PathOf(img.transform) + "' sprite=" + img.sprite.name);
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene, scene.path);
        sb.AppendLine("assigned=" + assigned + " saved=" + saved + " scene=" + scene.name);

        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "cutout.txt")), sb.ToString());
    }

    static string BaseName(string spriteName)
    {
        string s = spriteName;

        if (s.EndsWith("_0")) s = s.Substring(0, s.Length - 2);
        if (s.EndsWith(".png")) s = s.Substring(0, s.Length - 4);

        for (int i = 0; i < Names.Length; i++)
            if (Names[i] == s) return s;

        return null;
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

    static float Lum(float r, float g, float b)
    {
        return (0.2126f * r + 0.7152f * g + 0.0722f * b) / 255f;
    }

    static bool IsBackdrop(Color32 c)
    {
        int max = c.r;
        if (c.g > max) max = c.g;
        if (c.b > max) max = c.b;

        if (max == 0) return false;

        int min = c.r;
        if (c.g < min) min = c.g;
        if (c.b < min) min = c.b;

        float sat = (float)(max - min) / max;

        return sat <= NeutralSat && Lum(c.r, c.g, c.b) >= 0.60f;
    }

    static void Seed(Color32[] px, bool[] region, Queue<int> queue, int w, int h, int x, int y)
    {
        int i = y * w + x;

        if (region[i]) return;
        if (!IsBackdrop(px[i])) return;

        region[i] = true;
        queue.Enqueue(i);
    }

    static Color32[] Read(Texture2D src)
    {
        var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var prev = RenderTexture.active;
        Graphics.Blit(src, rt);
        RenderTexture.active = rt;

        var copy = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
        copy.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        var px = copy.GetPixels32();
        Object.DestroyImmediate(copy);
        return px;
    }
}
