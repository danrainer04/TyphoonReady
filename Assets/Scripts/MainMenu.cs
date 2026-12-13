using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Scoreboard")]
    public GameObject scoreboardPanel;
    public ScoreRow[] scoreboardRows;
    public TMP_Text scoreboardEmptyText;
    public TMP_Text resetButtonLabel;

    private Coroutine resetRoutine;

    void Start()
    {
        if (scoreboardPanel != null)
            scoreboardPanel.SetActive(false);

        RefreshScoreboard();
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }

    public void OpenInstructions()
    {
        SceneManager.LoadScene("Instructions");
    }

    public void OpenScoreboard()
    {
        RefreshScoreboard();

        if (scoreboardPanel != null)
            scoreboardPanel.SetActive(true);
    }

    public void CloseScoreboard()
    {
        if (scoreboardPanel != null)
            scoreboardPanel.SetActive(false);
    }

    /// <summary>Wipes the top-5 board and the per-level bests, then repaints the rows.</summary>
    public void ResetScoreboard()
    {
        LevelProgress.ClearScores();
        RefreshScoreboard();

        if (resetButtonLabel == null)
            return;

        if (resetRoutine != null)
            StopCoroutine(resetRoutine);

        resetRoutine = StartCoroutine(ResetFeedback());
    }

    IEnumerator ResetFeedback()
    {
        resetButtonLabel.text = "CLEARED";
        resetButtonLabel.color = new Color(0.55f, 1f, 0.6f, 1f);

        yield return new WaitForSecondsRealtime(1.4f);

        if (resetButtonLabel != null)
        {
            resetButtonLabel.text = "RESET";
            resetButtonLabel.color = new Color(0.961f, 0.906f, 0.788f, 1f);
        }

        resetRoutine = null;
    }

    void RefreshScoreboard()
    {
        LevelProgress.ScoreEntry[] entries = LevelProgress.GetScoreboard();

        if (scoreboardRows != null)
        {
            for (int i = 0; i < scoreboardRows.Length; i++)
            {
                if (scoreboardRows[i] == null)
                    continue;

                if (i < entries.Length)
                    scoreboardRows[i].Show(i + 1, entries[i].score, entries[i].level);
                else
                    scoreboardRows[i].ShowEmpty(i + 1);
            }
        }

        if (scoreboardEmptyText != null)
            scoreboardEmptyText.gameObject.SetActive(entries.Length == 0);
    }
}
