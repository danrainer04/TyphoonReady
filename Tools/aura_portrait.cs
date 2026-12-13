using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AuraPortraitRunner : MonoBehaviour
{
}

/// <summary>
/// Captures deliverable evidence screenshots at the 1080x1920 design size.
/// Overlay canvases are switched to Screen Space - Camera for the duration of a
/// shot and rendered through a 1080x1920 RenderTexture, so the portrait layout is
/// captured at scale 1 instead of being letterboxed into the landscape Game view.
/// </summary>
public static class AuraPortrait
{
    const int W = 1080;
    const int H = 1920;

    const BindingFlags Priv = BindingFlags.NonPublic | BindingFlags.Instance;

    static Camera cam;
    static RenderTexture rt;
    static AuraPortraitRunner runner;
    static readonly List<Canvas> switched = new List<Canvas>();
    static string log = "";

    static string Dir()
    {
        string d = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "shots2"));

        if (!Directory.Exists(d))
            Directory.CreateDirectory(d);

        return d;
    }

    static void Write(string line)
    {
        log += line + "\n";
        File.WriteAllText(Path.Combine(Dir(), "capture_log.txt"), log);
    }

    static AuraPortraitRunner Runner()
    {
        if (runner == null)
        {
            var go = new GameObject("AuraPortraitRunner");
            Object.DontDestroyOnLoad(go);
            runner = go.AddComponent<AuraPortraitRunner>();
        }

        return runner;
    }

    static GameManager Gm()
    {
        return Object.FindFirstObjectByType<GameManager>();
    }

    static object Field(object target, string name)
    {
        if (target == null)
            return null;

        FieldInfo f = target.GetType().GetField(name, Priv);

        return f != null ? f.GetValue(target) : null;
    }

    static void Method(object target, string name)
    {
        if (target == null)
            return;

        MethodInfo m = target.GetType().GetMethod(name, Priv);

        if (m != null)
            m.Invoke(target, null);
    }

    // ------------------------------------------------------------- scene helpers

    public static void Load(string scene)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
        Write("load " + scene);
    }

    public static void SelectLevel(int level)
    {
        LevelProgress.SelectedLevel = level;
        Write("selected level " + level);
    }

    public static void GoMainMenu()
    {
        Load("MainMenu");
    }

    public static void GoInstructions()
    {
        Load("Instructions");
    }

    public static void GoLevelSelect()
    {
        Load("LevelSelect");
    }

    /// <summary>Starts the deepest level, so the HUD reads LEVEL 3 and 6 supplies.</summary>
    public static void GoGameplay()
    {
        LevelProgress.SelectedLevel = 3;
        Load("Gameplay");
    }

    public static void Probe()
    {
        var sb = new StringBuilder();
        sb.AppendLine("scene=" + SceneManager.GetActiveScene().name);
        sb.AppendLine("level=" + LevelProgress.SelectedLevel + " unlocked=" + LevelProgress.UnlockedLevel);
        sb.AppendLine("scoreboard=" + PlayerPrefs.GetString("TR_Scoreboard", "<none>"));
        Write(sb.ToString().Trim());
    }

    // ------------------------------------------------------------- prefs seeding

    static readonly string[] Keys =
    {
        "TR_UnlockedLevel", "TR_SelectedLevel", "TR_BestScore",
        "TR_LevelBest_1", "TR_LevelBest_2", "TR_LevelBest_3", "TR_Scoreboard"
    };

    public static void BackupPrefs()
    {
        var sb = new StringBuilder();

        foreach (string key in Keys)
        {
            string value;

            if (!PlayerPrefs.HasKey(key))
                value = "<missing>";
            else if (key == "TR_Scoreboard")
                value = PlayerPrefs.GetString(key, "");
            else
                value = PlayerPrefs.GetInt(key, 0).ToString();

            sb.Append(key).Append('\t').Append(value).Append('\n');
        }

        File.WriteAllText(Path.Combine(Dir(), "prefs_backup.tsv"), sb.ToString());
        Write("prefs backed up");
    }

    public static void RestorePrefs()
    {
        string path = Path.Combine(Dir(), "prefs_backup.tsv");

        if (!File.Exists(path))
        {
            Write("no prefs backup to restore");
            return;
        }

        foreach (string line in File.ReadAllLines(path))
        {
            if (string.IsNullOrEmpty(line))
                continue;

            string[] parts = line.Split('\t');

            if (parts.Length != 2)
                continue;

            string key = parts[0];
            string value = parts[1];

            if (value == "<missing>")
            {
                PlayerPrefs.DeleteKey(key);
                continue;
            }

            if (key == "TR_Scoreboard")
                PlayerPrefs.SetString(key, value);
            else
            {
                int parsed;

                if (int.TryParse(value, out parsed))
                    PlayerPrefs.SetInt(key, parsed);
            }
        }

        PlayerPrefs.Save();
        Write("prefs restored");
    }

    /// <summary>Writes a plausible progress state so the board and level cards are populated.</summary>
    public static void SeedScores()
    {
        PlayerPrefs.SetInt("TR_UnlockedLevel", 3);
        PlayerPrefs.SetInt("TR_SelectedLevel", 3);
        PlayerPrefs.SetString("TR_Scoreboard", "148,3|126,3|104,2|88,2|61,1");
        PlayerPrefs.SetInt("TR_BestScore", 148);
        PlayerPrefs.SetInt("TR_LevelBest_1", 61);
        PlayerPrefs.SetInt("TR_LevelBest_2", 104);
        PlayerPrefs.SetInt("TR_LevelBest_3", 148);
        PlayerPrefs.Save();
        Write("scores seeded");
    }

    // ------------------------------------------------------------- capture core

    static void Begin()
    {
        if (rt == null)
        {
            rt = new RenderTexture(W, H, 24);
            rt.antiAliasing = 4;
            rt.Create();
        }

        if (cam == null)
        {
            var go = new GameObject("AuraPortraitCamera");
            Object.DontDestroyOnLoad(go);
            cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.086f, 0.133f, 0.231f, 1f);
            cam.cullingMask = ~0;
            cam.depth = 50f;
            cam.enabled = false;
            cam.allowHDR = false;
            cam.allowMSAA = false;
        }

        switched.Clear();

        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);

        foreach (Canvas canvas in canvases)
        {
            if (canvas == null || canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                continue;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 20f;
            switched.Add(canvas);
        }
    }

    static void End()
    {
        foreach (Canvas canvas in switched)
        {
            if (canvas == null)
                continue;

            canvas.worldCamera = null;
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }

        switched.Clear();
    }

    static void Shot(string file)
    {
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;

        var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0f, 0f, W, H), 0, 0);
        tex.Apply();

        File.WriteAllBytes(Path.Combine(Dir(), file), tex.EncodeToPNG());

        RenderTexture.active = previous;
        cam.targetTexture = null;

        Object.DestroyImmediate(tex);
        Write("saved " + file + " " + W + "x" + H);
    }

    /// <summary>Immediate 1080x1920 capture of whatever is on screen right now.</summary>
    public static void ShotScene(string file)
    {
        Begin();
        Shot(file);
        End();
    }

    // ------------------------------------------------------------- delayed shots

    static IEnumerator DelayedRoutine(float delay, string file, bool freeze)
    {
        yield return new WaitForSecondsRealtime(delay);

        float previous = Time.timeScale;

        if (freeze)
            Time.timeScale = 0f;

        yield return null;

        Begin();
        Shot(file);
        End();

        if (freeze)
            Time.timeScale = previous;
    }

    /// <summary>Waits <paramref name="delay"/> seconds, then captures.</summary>
    public static void Delayed(string file, float delay, bool freeze)
    {
        Runner().StartCoroutine(DelayedRoutine(delay, file, freeze));
        Write("delayed " + file + " in " + delay + "s");
    }

    public static void ShotMainMenu()
    {
        ShotScene("main_menu.png");
    }

    public static void ShotScoreboardPanel()
    {
        OpenScoreboard();
        ShotScene("scoreboard.png");
    }

    public static void ShotInstructionsScene()
    {
        ShotScene("instructions.png");
    }

    public static void ShotLevelSelectScene()
    {
        ShotScene("level_select.png");
    }

    /// <summary>Waits out the card preview and shuffle, then freezes and captures the dealt board.</summary>
    public static void ShotBoardStart()
    {
        Delayed("board_start.png", 9.5f, true);
    }

    public static void ShotPause()
    {
        OpenPause();
        ShotScene("pause_overlay.png");
    }

    // ------------------------------------------------------------- gameplay actions

    /// <summary>Packs the two supplies the game asks for, so the shot shows a live combo.</summary>
    public static void PickOnTarget()
    {
        Runner().StartCoroutine(PickOnTargetRoutine());
    }

    static IEnumerator PickOnTargetRoutine()
    {
        GameManager gm = Gm();

        for (int i = 0; i < 2; i++)
        {
            if (gm == null)
                yield break;

            var requested = Field(gm, "requestedCard") as CardFlip;

            if (requested == null)
            {
                // Fall back to any untouched supply so the shot is never empty.
                foreach (Button button in gm.cardButtons)
                {
                    if (button == null)
                        continue;

                    var flip = button.GetComponent<CardFlip>();

                    if (flip != null && !flip.isWrongItem && !flip.HasBeenChosen)
                    {
                        requested = flip;
                        break;
                    }
                }
            }

            if (requested == null)
                yield break;

            Write("picking " + requested.displayName);
            requested.FlipCard();

            yield return new WaitForSecondsRealtime(i == 0 ? 1.7f : 0.75f);
        }

        Time.timeScale = 0f;
        yield return null;

        Begin();
        Shot("correct_pick.png");
        End();

        Time.timeScale = 1f;
        Write("combo shot done combo=" + Field(gm, "combo"));
    }

    /// <summary>Plays the round out properly until the level is cleared.</summary>
    public static void AutoWin()
    {
        Runner().StartCoroutine(AutoWinRoutine());
    }

    static IEnumerator AutoWinRoutine()
    {
        GameManager gm = Gm();

        for (int i = 0; i < 14; i++)
        {
            if (gm == null)
                yield break;

            if ((bool)Field(gm, "gameOver"))
                break;

            CardFlip target = null;

            foreach (Button button in gm.cardButtons)
            {
                if (button == null)
                    continue;

                var flip = button.GetComponent<CardFlip>();

                if (flip == null || flip.isWrongItem || flip.HasBeenChosen)
                    continue;

                target = flip;
                break;
            }

            if (target == null)
                break;

            target.FlipCard();
            yield return new WaitForSecondsRealtime(1.15f);
        }

        yield return new WaitForSecondsRealtime(0.8f);

        Begin();
        Shot("win_screen.png");
        End();

        Write("win shot supplies=" + Field(gm, "supplies") + " over=" + Field(gm, "gameOver"));
    }

    /// <summary>Picks one of the two wrong cards and waits out the reveal hold.</summary>
    public static void WrongPick()
    {
        Runner().StartCoroutine(WrongPickRoutine());
    }

    static IEnumerator WrongPickRoutine()
    {
        GameManager gm = Gm();
        CardFlip wrong = null;

        if (gm != null)
        {
            foreach (Button button in gm.cardButtons)
            {
                if (button == null)
                    continue;

                var flip = button.GetComponent<CardFlip>();

                if (flip != null && flip.isWrongItem)
                {
                    wrong = flip;
                    break;
                }
            }
        }

        if (wrong == null)
        {
            Write("no wrong card found");
            yield break;
        }

        Write("picking wrong card " + wrong.displayName);
        wrong.FlipCard();

        yield return new WaitForSecondsRealtime(2.6f);

        Begin();
        Shot("wrong_pick.png");
        End();

        Write("wrong shot over=" + Field(gm, "gameOver"));
    }

    /// <summary>Lets the clock run out for real, so the HUD reads TIME: 0 on the end screen.</summary>
    public static void RunOutOfTime()
    {
        Runner().StartCoroutine(RunOutOfTimeRoutine());
    }

    static IEnumerator RunOutOfTimeRoutine()
    {
        yield return new WaitForSecondsRealtime(0.25f);

        GameManager gm = Gm();
        FieldInfo field = typeof(GameManager).GetField("timeRemaining", Priv);

        if (gm != null && field != null)
            field.SetValue(gm, 0.1f);

        yield return new WaitForSecondsRealtime(1.2f);

        Begin();
        Shot("time_up.png");
        End();

        Write("time up shot over=" + Field(gm, "gameOver"));
    }

    /// <summary>Packs three supplies in quick succession, the way a hurried player does.</summary>
    public static void AfterRapidInput()
    {
        Runner().StartCoroutine(RapidInputRoutine());
    }

    static IEnumerator RapidInputRoutine()
    {
        yield return new WaitForSecondsRealtime(9.5f);

        GameManager gm = Gm();

        for (int i = 0; i < 3; i++)
        {
            if (gm == null)
                yield break;

            CardFlip target = null;

            foreach (Button button in gm.cardButtons)
            {
                if (button == null)
                    continue;

                var flip = button.GetComponent<CardFlip>();

                if (flip != null && !flip.isWrongItem && !flip.HasBeenChosen)
                {
                    target = flip;
                    break;
                }
            }

            if (target == null)
                yield break;

            target.FlipCard();
            yield return new WaitForSecondsRealtime(0.65f);
        }

        yield return new WaitForSecondsRealtime(0.6f);

        Begin();
        Shot("after_rapid_input.png");
        End();

        Write("rapid input shot supplies=" + Field(gm, "supplies") + " over=" + Field(gm, "gameOver"));
    }

    /// <summary>Finishes the same run after the rapid input, for the stability evidence.</summary>
    public static void StressWin()
    {
        Runner().StartCoroutine(StressWinRoutine());
    }

    static IEnumerator StressWinRoutine()
    {
        yield return new WaitForSecondsRealtime(1.2f);

        GameManager gm = Gm();

        for (int i = 0; i < 14; i++)
        {
            if (gm == null)
                yield break;

            if ((bool)Field(gm, "gameOver"))
                break;

            CardFlip target = null;

            foreach (Button button in gm.cardButtons)
            {
                if (button == null)
                    continue;

                var flip = button.GetComponent<CardFlip>();

                if (flip != null && !flip.isWrongItem && !flip.HasBeenChosen)
                {
                    target = flip;
                    break;
                }
            }

            if (target == null)
                break;

            target.FlipCard();
            yield return new WaitForSecondsRealtime(0.9f);
        }

        yield return new WaitForSecondsRealtime(0.9f);

        Begin();
        Shot("stress_win.png");
        End();

        Write("stress win shot supplies=" + Field(gm, "supplies") + " over=" + Field(gm, "gameOver"));
    }

    // ------------------------------------------------------------- menu action

    public static void OpenScoreboard()
    {
        var menu = Object.FindFirstObjectByType<MainMenu>();

        if (menu == null)
        {
            Write("no MainMenu to open the scoreboard");
            return;
        }

        menu.OpenScoreboard();
        Write("scoreboard opened");
    }

    public static void OpenPause()
    {
        GameManager gm = Gm();

        if (gm == null)
        {
            Write("no GameManager to pause");
            return;
        }

        gm.PauseGame();
        Write("paused timeScale=" + Time.timeScale);
    }

    public static void Resume()
    {
        GameManager gm = Gm();

        if (gm != null)
            gm.PauseGame();

        Write("resumed timeScale=" + Time.timeScale);
    }

    /// <summary>Lists every TMP label in the open scene with its screen rect, for layout checks.</summary>
    public static void DumpTexts()
    {
        var sb = new StringBuilder();

        foreach (var label in Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None))
        {
            var rect = label.transform as RectTransform;
            string pos = rect != null ? rect.anchoredPosition.x + "," + rect.anchoredPosition.y : "?";
            string shown = label.text != null ? label.text.Replace("\n", " / ") : "";

            sb.Append(label.gameObject.activeInHierarchy ? "ON  " : "off ");
            sb.Append(NodePath(label.transform)).Append("  pos=").Append(pos);
            sb.Append("  rect=").Append(rect != null ? rect.rect.width + "x" + rect.rect.height : "?");
            sb.Append("  color=").Append(label.color);
            sb.Append("  text=\"").Append(shown).Append("\"\n");
        }

        File.WriteAllText(Path.Combine(Dir(), "texts.txt"), sb.ToString());
    }

    static string NodePath(Transform t)
    {
        string path = t.name;
        Transform parent = t.parent;

        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }

        return path;
    }
}
