using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text suppliesText;
    public TMP_Text timeText;
    public TMP_Text pauseButtonText;

    public GameObject winText;
    public GameObject loseText;
    public GameObject tryAgainText;
    public GameObject restartButton;
    public GameObject mainMenuButton;

    // Put all 8 card Buttons here
    public Button[] cardButtons;

    private int score = 0;
    private int supplies = 0;
    private float timeRemaining = 45f;

    private bool gameOver = false;
    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;

        winText.SetActive(false);
        loseText.SetActive(false);
        tryAgainText.SetActive(false);
        restartButton.SetActive(false);
        mainMenuButton.SetActive(false);

        pauseButtonText.text = "PAUSE";

        UpdateUI();
    }

    void Update()
    {
        if (!gameOver && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                gameOver = true;

                DisableAllCards();

                loseText.SetActive(true);
                restartButton.SetActive(true);
                mainMenuButton.SetActive(true);
            }

            UpdateUI();
        }
    }

    void UpdateUI()
    {
        scoreText.text = "SCORE: " + score;
        suppliesText.text = "SUPPLIES: " + supplies + "/6";
        timeText.text = "TIME: " + Mathf.CeilToInt(timeRemaining);
    }

    public void CollectCorrectItem(GameObject item)
    {
        if (gameOver || isPaused)
            return;

        score += 10;
        supplies += 1;

        UpdateUI();

        if (supplies >= 6)
        {
            gameOver = true;

            // Physically disable all card buttons
            DisableAllCards();

            CardFlip.LockAllCards();

            winText.SetActive(true);
            restartButton.SetActive(true);
            mainMenuButton.SetActive(true);
        }
    }

    public void CollectWrongItem(GameObject item)
    {
        if (gameOver || isPaused)
            return;

        gameOver = true;

        DisableAllCards();
        CardFlip.LockAllCards();

        tryAgainText.SetActive(true);
        restartButton.SetActive(true);
        mainMenuButton.SetActive(true);
    }

    void DisableAllCards()
    {
        foreach (Button card in cardButtons)
        {
            if (card != null)
            {
                card.interactable = false;
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void PauseGame()
    {
        if (gameOver)
            return;

        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            pauseButtonText.text = "CONTINUE";
        }
        else
        {
            Time.timeScale = 1f;
            pauseButtonText.text = "PAUSE";
        }
    }
}