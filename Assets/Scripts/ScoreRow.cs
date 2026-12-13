using TMPro;
using UnityEngine;

/// <summary>One row of the main-menu scoreboard: rank, score and the level it was set on.</summary>
public class ScoreRow : MonoBehaviour
{
    public TMP_Text rankText;
    public TMP_Text scoreText;
    public TMP_Text levelText;

    // The scoreboard panel is cream, so rows must be dark on cream - cream or gold on
    // cream measures 1.0-2.8:1 and reads as invisible. These are 6-9:1.
    static readonly Color LeaderColor = new Color(0.478f, 0.180f, 0.071f, 1f);
    static readonly Color RowColor = new Color(0.227f, 0.165f, 0.094f, 1f);
    static readonly Color EmptyColor = new Color(0.227f, 0.165f, 0.094f, 0.8f);

    public void Show(int rank, int score, int level)
    {
        Set(rank, score.ToString(), "LEVEL " + level, rank == 1 ? LeaderColor : RowColor);
    }

    public void ShowEmpty(int rank)
    {
        Set(rank, "---", "---", EmptyColor);
    }

    void Set(int rank, string score, string level, Color color)
    {
        if (rankText != null)
        {
            rankText.text = rank.ToString();
            rankText.color = color;
        }

        if (scoreText != null)
        {
            scoreText.text = score;
            scoreText.color = color;
        }

        if (levelText != null)
        {
            levelText.text = level;
            levelText.color = color;
        }
    }
}
