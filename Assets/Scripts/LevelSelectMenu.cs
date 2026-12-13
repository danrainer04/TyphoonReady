using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Fills the level-select cards from <see cref="LevelProgress"/> and starts the
/// chosen level. Locked levels stay non-interactable until the one before is clear.
/// </summary>
public class LevelSelectMenu : MonoBehaviour
{
    [System.Serializable]
    public class LevelCard
    {
        public Button button;
        public TMP_Text levelLabel;
        public TMP_Text nameLabel;
        public TMP_Text infoLabel;
        public TMP_Text bestLabel;
        public GameObject lockBadge;
    }

    public LevelCard[] cards;
    public TMP_Text footerText;

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (cards == null)
            return;

        for (int i = 0; i < cards.Length; i++)
        {
            LevelCard card = cards[i];

            if (card == null)
                continue;

            int level = i + 1;
            LevelProgress.LevelInfo info = LevelProgress.GetLevel(level);
            bool unlocked = LevelProgress.IsUnlocked(level);

            if (card.levelLabel != null)
                card.levelLabel.text = "LEVEL " + level;

            if (card.nameLabel != null)
                card.nameLabel.text = info.displayName;

            if (card.infoLabel != null)
            {
                card.infoLabel.text =
                    info.supplyTarget + " SUPPLIES  -  " +
                    Mathf.RoundToInt(info.timeLimit) + "s";
            }

            int best = LevelProgress.BestForLevel(level);

            if (card.bestLabel != null)
            {
                card.bestLabel.gameObject.SetActive(best > 0);
                card.bestLabel.text = "BEST " + best;
            }

            if (card.lockBadge != null)
                card.lockBadge.SetActive(!unlocked);

            if (card.button != null)
                card.button.interactable = unlocked;
        }

        if (footerText != null)
        {
            bool allClear = LevelProgress.UnlockedLevel >= LevelProgress.LevelCount;

            footerText.text = allClear
                ? "ALL LEVELS UNLOCKED"
                : "CLEAR A LEVEL TO UNLOCK THE NEXT ONE";
        }
    }

    public void ChooseLevel(int level)
    {
        if (!LevelProgress.IsUnlocked(level))
            return;

        LevelProgress.SelectedLevel = level;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay");
    }

    public void GoBack()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
