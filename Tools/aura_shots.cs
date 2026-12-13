using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public static class AuraShots
{
    static string Dir()
    {
        string d = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "shots"));

        if (!Directory.Exists(d)) Directory.CreateDirectory(d);

        return d;
    }

    static string Log_ = "";

    static void Shot(string file)
    {
        var tex = ScreenCapture.CaptureScreenshotAsTexture();

        if (tex == null)
        {
            Log_ += "CAPTURE NULL for " + file + "\n";
            return;
        }

        File.WriteAllBytes(Path.Combine(Dir(), file), tex.EncodeToPNG());
        Log_ += "saved " + file + " " + tex.width + "x" + tex.height + "\n";
        Object.DestroyImmediate(tex);
    }

    static void Flush()
    {
        File.AppendAllText(Path.Combine(Dir(), "shots_log.txt"), Log_);
        Log_ = "";
    }

    static GameManager Gm()
    {
        return Object.FindFirstObjectByType<GameManager>();
    }

    static void CallPrivate(string method)
    {
        var gm = Gm();

        if (gm == null)
        {
            Log_ += "no GameManager for " + method + "\n";
            return;
        }

        var m = typeof(GameManager).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance);

        if (m == null)
        {
            Log_ += "no method " + method + "\n";
            return;
        }

        m.Invoke(gm, null);
        Log_ += "invoked " + method + "\n";
    }

    static System.Collections.IEnumerator ShotAfter(float delay, string file)
    {
        yield return new WaitForSecondsRealtime(delay);
        Shot(file);
        Flush();
    }

    static void Schedule(float delay, string file)
    {
        var gm = Gm();

        if (gm == null)
        {
            Log_ += "no gm to schedule " + file + "\n";
            Flush();
            return;
        }

        gm.StartCoroutine(ShotAfter(delay, file));
        Log_ += "scheduled " + file + " in " + delay + "s\n";
        Flush();
    }

    // ------------------------------------------------------------- capture only

    public static void Warm() { Shot("_warm.png"); Flush(); }
    public static void ShotMenu() { Shot("main_menu.png"); Flush(); }
    public static void ShotScoreboard() { Shot("scoreboard.png"); Flush(); }
    public static void ShotLevelSelect() { Shot("level_select.png"); Flush(); }
    public static void ShotInstructions() { Shot("instructions.png"); Flush(); }
    public static void ShotBoardStart() { Shot("board_start.png"); Flush(); }
    public static void ShotCorrect() { Shot("correct_pick.png"); Flush(); }
    public static void ShotPause() { Shot("pause_overlay.png"); Flush(); }
    public static void ShotWin() { Shot("win_screen.png"); Flush(); }
    public static void ShotTimeUp() { Shot("time_up.png"); Flush(); }

    // ------------------------------------------------------------- actions

    public static void OpenScoreboard()
    {
        var menu = Object.FindFirstObjectByType<MainMenu>();

        if (menu == null)
        {
            Log_ += "no MainMenu\n";
            Flush();
            return;
        }

        var methods = typeof(MainMenu).GetMethods(BindingFlags.Public | BindingFlags.Instance);

        foreach (var m in methods)
        {
            if (m.GetParameters().Length != 0) continue;
            if (!m.Name.ToLower().Contains("scoreboard")) continue;
            if (m.Name.ToLower().Contains("reset")) continue;

            m.Invoke(menu, null);
            Log_ += "opened via " + m.Name + "\n";
            Flush();
            return;
        }

        if (menu.scoreboardPanel != null)
        {
            menu.scoreboardPanel.SetActive(true);
            Log_ += "opened via SetActive fallback\n";
        }

        Flush();
    }

    public static void Pick()
    {
        var gm = Gm();

        if (gm == null || gm.cardButtons == null)
        {
            Log_ += "no cards\n";
            Flush();
            return;
        }

        foreach (var b in gm.cardButtons)
        {
            if (b == null) continue;

            var flip = b.GetComponent<CardFlip>();

            if (flip == null || flip.isWrongItem || flip.HasBeenChosen) continue;

            flip.FlipCard();
            Log_ += "picked correct " + b.name + "\n";
            // The reveal plus the popup and banner land about 0.5 s after the tap.
            Schedule(0.85f, "correct_pick.png");
            return;
        }

        Log_ += "no unused correct card\n";
        Flush();
    }

    public static void Pause()
    {
        var gm = Gm();

        if (gm != null) gm.PauseGame();

        Log_ += "paused\n";
        Schedule(0.2f, "pause_overlay.png");
    }

    public static void Resume()
    {
        var gm = Gm();

        if (gm != null) gm.PauseGame();

        Log_ += "resumed\n";
        Flush();
    }

    public static void Win()
    {
        CallPrivate("Win");
        Schedule(0.3f, "win_screen.png");
    }

    /// <summary>Plays a real round out: picks correct cards until the level is cleared.</summary>
    public static void AutoWin()
    {
        var gm = Gm();

        if (gm == null)
        {
            Log_ += "no gm\n";
            Flush();
            return;
        }

        gm.StartCoroutine(AutoWinRoutine());
        Log_ += "autowin started\n";
        Flush();
    }

    static System.Collections.IEnumerator AutoWinRoutine()
    {
        var gm = Gm();

        var suppliesField = typeof(GameManager).GetField("supplies", BindingFlags.NonPublic | BindingFlags.Instance);
        var gameOverField = typeof(GameManager).GetField("gameOver", BindingFlags.NonPublic | BindingFlags.Instance);

        for (int i = 0; i < 12; i++)
        {
            if (gm == null) yield break;

            if (gameOverField != null && (bool)gameOverField.GetValue(gm))
                break;

            CardFlip target = null;

            foreach (var b in gm.cardButtons)
            {
                if (b == null) continue;

                var flip = b.GetComponent<CardFlip>();

                if (flip == null || flip.isWrongItem || flip.HasBeenChosen) continue;

                target = flip;
                break;
            }

            if (target == null) break;

            target.FlipCard();
            yield return new WaitForSecondsRealtime(1.1f);
        }

        // Let the win banner and button row settle before the shot.
        yield return new WaitForSecondsRealtime(0.6f);

        int supplies = suppliesField != null ? (int)suppliesField.GetValue(gm) : -1;
        bool over = gameOverField != null && (bool)gameOverField.GetValue(gm);

        Log_ += "autowin done supplies=" + supplies + " gameOver=" + over + "\n";
        Shot("win_screen.png");
        Flush();
    }

    public static void TimeUp()
    {
        CallPrivate("TimeUp");
        Schedule(0.3f, "time_up.png");
    }

    /// <summary>Runs the clock to zero first, then ends the round, so the HUD agrees with the banner.</summary>
    public static void TimeUpZero()
    {
        var gm = Gm();

        if (gm == null)
        {
            Log_ += "no gm\n";
            Flush();
            return;
        }

        var t = typeof(GameManager).GetField("timeRemaining", BindingFlags.NonPublic | BindingFlags.Instance);

        if (t != null) t.SetValue(gm, 0f);

        CallPrivate("TimeUp");
        Schedule(0.3f, "time_up.png");
    }

    public static void Reload()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Log_ += "reloaded\n";
        Flush();
    }

    /// <summary>Freezes the clock and pins the HUD to a clean starting value.</summary>
    public static void FreezeStart()
    {
        var gm = Gm();

        if (gm == null)
        {
            Log_ += "no gm\n";
            Flush();
            return;
        }

        Time.timeScale = 0f;

        var f = typeof(GameManager).GetField("timeRemaining", BindingFlags.NonPublic | BindingFlags.Instance);

        if (f != null) f.SetValue(gm, 42f);

        var m = typeof(GameManager).GetMethod("UpdateUI", BindingFlags.NonPublic | BindingFlags.Instance);

        if (m != null) m.Invoke(gm, null);

        Log_ += "frozen at 42\n";
        Flush();
    }

    public static void Unfreeze()
    {
        Time.timeScale = 1f;
        Log_ += "unfrozen\n";
        Flush();
    }

    // ------------------------------------------------------------- probe

    public static void Probe()
    {
        var sb = new StringBuilder();
        sb.AppendLine("scene=" + SceneManager.GetActiveScene().name);

        var gm = Gm();
        sb.AppendLine("GameManager=" + (gm != null ? "yes" : "no"));

        if (gm != null)
            sb.AppendLine("cards=" + (gm.cardButtons != null ? gm.cardButtons.Length.ToString() : "null"));

        sb.AppendLine("selectedLevel=" + LevelProgress.SelectedLevel);
        sb.AppendLine("unlocked=" + PlayerPrefs.GetInt("TR_UnlockedLevel", 0) + " best=" + PlayerPrefs.GetInt("TR_BestScore", 0));

        File.WriteAllText(Path.Combine(Dir(), "probe.txt"), sb.ToString());
    }
}
