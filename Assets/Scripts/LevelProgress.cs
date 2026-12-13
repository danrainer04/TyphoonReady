using UnityEngine;

/// <summary>
/// Single source of truth for the level ladder, the unlock state and the
/// local top-5 scoreboard. Everything is stored in PlayerPrefs so progress
/// survives a restart of the app.
/// </summary>
public static class LevelProgress
{
    public struct LevelInfo
    {
        public string displayName;
        public float timeLimit;
        public int supplyTarget;
    }

    /// <summary>Level ladder. The last entry is the original 45s / 6 supplies balance.</summary>
    public static readonly LevelInfo[] Levels =
    {
        new LevelInfo { displayName = "STORM WATCH", timeLimit = 55f, supplyTarget = 4 },
        new LevelInfo { displayName = "EVACUATION",  timeLimit = 50f, supplyTarget = 5 },
        new LevelInfo { displayName = "LANDFALL",    timeLimit = 45f, supplyTarget = 6 },
    };

    public const int BoardSize = 5;

    public static int LevelCount { get { return Levels.Length; } }

    const string UnlockedKey = "TR_UnlockedLevel";
    const string SelectedKey = "TR_SelectedLevel";
    const string BoardKey = "TR_Scoreboard";
    const string LevelBestPrefix = "TR_LevelBest_";
    const string BestScoreKey = "TR_BestScore";

    public struct ScoreEntry
    {
        public int score;
        public int level;
    }

    // ------------------------------------------------------------------
    // Level choice / unlock state
    // ------------------------------------------------------------------

    /// <summary>1-based level the Gameplay scene will load.</summary>
    public static int SelectedLevel
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(SelectedKey, 1), 1, LevelCount); }
        set
        {
            PlayerPrefs.SetInt(SelectedKey, Mathf.Clamp(value, 1, LevelCount));
            PlayerPrefs.Save();
        }
    }

    public static int UnlockedLevel
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 1), 1, LevelCount); }
    }

    public static bool IsUnlocked(int level)
    {
        return level >= 1 && level <= UnlockedLevel;
    }

    public static LevelInfo GetLevel(int level)
    {
        return Levels[Mathf.Clamp(level, 1, LevelCount) - 1];
    }

    public static int BestForLevel(int level)
    {
        return PlayerPrefs.GetInt(LevelBestPrefix + level, 0);
    }

    public static int BestScore
    {
        get { return PlayerPrefs.GetInt(BestScoreKey, 0); }
    }

    // ------------------------------------------------------------------
    // Results
    // ------------------------------------------------------------------

    /// <summary>Records a cleared level: best score, next unlock, scoreboard entry.</summary>
    public static void CompleteLevel(int level, int score)
    {
        level = Mathf.Clamp(level, 1, LevelCount);

        if (score > BestForLevel(level))
            PlayerPrefs.SetInt(LevelBestPrefix + level, score);

        if (level >= UnlockedLevel && level < LevelCount)
            PlayerPrefs.SetInt(UnlockedKey, level + 1);

        SubmitScore(level, score);
    }

    /// <summary>Records a failed run's score. Unlocks nothing.</summary>
    public static void RecordFailedRun(int level, int score)
    {
        if (score > 0)
            SubmitScore(level, score);
    }

    // ------------------------------------------------------------------
    // Scoreboard
    // ------------------------------------------------------------------

    public static ScoreEntry[] GetScoreboard()
    {
        string raw = PlayerPrefs.GetString(BoardKey, string.Empty);

        if (string.IsNullOrEmpty(raw))
            return new ScoreEntry[0];

        string[] parts = raw.Split('|');
        var list = new System.Collections.Generic.List<ScoreEntry>(parts.Length);

        for (int i = 0; i < parts.Length; i++)
        {
            if (string.IsNullOrEmpty(parts[i]))
                continue;

            string[] fields = parts[i].Split(',');

            if (fields.Length != 2)
                continue;

            int savedScore;
            int savedLevel;

            if (!int.TryParse(fields[0], out savedScore))
                continue;

            if (!int.TryParse(fields[1], out savedLevel))
                continue;

            list.Add(new ScoreEntry { score = savedScore, level = savedLevel });
        }

        return list.ToArray();
    }

    static void SubmitScore(int level, int score)
    {
        var entries = new System.Collections.Generic.List<ScoreEntry>(GetScoreboard());
        entries.Add(new ScoreEntry { score = score, level = level });
        entries.Sort(CompareByScore);

        while (entries.Count > BoardSize)
            entries.RemoveAt(entries.Count - 1);

        var builder = new System.Text.StringBuilder();

        for (int i = 0; i < entries.Count; i++)
        {
            if (i > 0)
                builder.Append('|');

            builder.Append(entries[i].score).Append(',').Append(entries[i].level);
        }

        PlayerPrefs.SetString(BoardKey, builder.ToString());

        if (score > PlayerPrefs.GetInt(BestScoreKey, 0))
            PlayerPrefs.SetInt(BestScoreKey, score);

        PlayerPrefs.Save();
    }

    static int CompareByScore(ScoreEntry a, ScoreEntry b)
    {
        return b.score.CompareTo(a.score);
    }

    /// <summary>Wipes the top-5 board and every per-level best. Level unlocks are kept.</summary>
    public static void ClearScores()
    {
        PlayerPrefs.DeleteKey(BoardKey);
        PlayerPrefs.DeleteKey(BestScoreKey);

        for (int level = 1; level <= LevelCount; level++)
            PlayerPrefs.DeleteKey(LevelBestPrefix + level);

        PlayerPrefs.Save();
    }

    /// <summary>Wipes every saved level, unlock and score. Used by the reset button.</summary>
    public static void ResetAll()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        PlayerPrefs.DeleteKey(SelectedKey);
        PlayerPrefs.DeleteKey(BoardKey);
        PlayerPrefs.DeleteKey(BestScoreKey);

        for (int level = 1; level <= LevelCount; level++)
            PlayerPrefs.DeleteKey(LevelBestPrefix + level);

        PlayerPrefs.Save();
    }
}
