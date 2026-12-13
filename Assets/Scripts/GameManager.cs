using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameManager : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text scoreText;
    public TMP_Text suppliesText;
    public TMP_Text timeText;
    public TMP_Text pauseButtonText;

    [Header("Feedback banner")]
    public GameObject feedbackPanel;
    public TMP_Text feedbackText;

    [Header("End screens")]
    public GameObject winText;
    public GameObject loseText;
    public GameObject tryAgainText;
    public GameObject restartButton;
    public GameObject mainMenuButton;

    [Header("Level")]
    public TMP_Text levelText;
    public GameObject nextLevelButton;

    [Header("Supply request")]
    public TMP_Text requestText;

    [Header("Pause")]
    public GameObject pausePanel;

    [Header("Cards")]
    public Button[] cardButtons;

    [Header("Rules (overridden at runtime by the level ladder)")]
    public float startingTime = 45f;
    public int targetSupplies = 6;
    public int pointsPerCorrect = 10;
    public int timeBonusPerSecond = 2;
    public float lowTimeThreshold = 10f;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip cardFlipClip;
    public AudioClip collectClip;
    public AudioClip wrongClip;
    public AudioClip winClip;
    public AudioClip loseClip;
    public AudioClip tickClip;

    static readonly Color GoodColor = new Color(0.55f, 1f, 0.6f, 1f);
    static readonly Color BadColor = new Color(1f, 0.45f, 0.45f, 1f);
    static readonly Color UrgentColor = new Color(1f, 0.35f, 0.3f, 1f);
    static readonly Color GoldColor = new Color(1f, 0.788f, 0.235f, 1f);

    private int currentLevel = 1;
    private int score;
    private int supplies;
    private float timeRemaining;
    private bool gameOver;
    private bool isPaused;

    // Supply request / combo chase: following the named item builds a streak that
    // pays a growing bonus, so the safe known card stops being the obvious pick.
    private CardFlip requestedCard;
    private GameObject requestPlate;
    private int combo;
    private const int ComboBonusStep = 5;
    private const int ComboBonusCap = 5;

    private Color timerBaseColor = Color.white;
    private Vector3 scoreBaseScale = Vector3.one;
    private Vector3 timeBaseScale = Vector3.one;
    private Coroutine feedbackRoutine;
    private Coroutine punchRoutine;
    private Coroutine timePunchRoutine;

    // What the HUD is currently showing, so a refresh that changes nothing
    // costs nothing: no string is built and no text component is touched.
    private int shownScore = int.MinValue;
    private int shownSupplies = int.MinValue;
    private int shownSeconds = int.MinValue;
    private Color shownTimeColor = new Color(0f, 0f, 0f, 0f);

    void Awake()
    {
        cardButtons = EnsureCardButtons(cardButtons);

        // The request plate is a translucent navy bar at y 430 and the end-state
        // button row sits at y 415, so the bar covers MENU/RETRY. Blanking only the
        // label left that bar on screen as a see-through box over the buttons.
        if (requestText != null)
            requestPlate = requestText.transform.parent.gameObject;
    }

    void Start()
    {
        Time.timeScale = 1f;

        ApplyLevelRules();

        score = 0;
        supplies = 0;
        combo = 0;
        requestedCard = null;
        timeRemaining = startingTime;
        gameOver = false;
        isPaused = false;

        if (winText != null) winText.SetActive(false);
        if (loseText != null) loseText.SetActive(false);
        if (tryAgainText != null) tryAgainText.SetActive(false);
        if (restartButton != null) restartButton.SetActive(false);
        if (mainMenuButton != null) mainMenuButton.SetActive(false);
        if (nextLevelButton != null) nextLevelButton.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (feedbackPanel != null) feedbackPanel.SetActive(false);

        if (pauseButtonText != null) pauseButtonText.text = "PAUSE";
        if (timeText != null)
        {
            timerBaseColor = timeText.color;
            timeBaseScale = timeText.transform.localScale;
        }
        if (scoreText != null) scoreBaseScale = scoreText.transform.localScale;

        UpdateUI();
        PickRequest();

        ShowFeedback(LevelBanner(), GoldColor, 3.5f);
    }

    // ------------------------------------------------------------------
    // Level ladder
    // ------------------------------------------------------------------

    /// <summary>Takes this run's clock and supply target from the level ladder.</summary>
    void ApplyLevelRules()
    {
        currentLevel = LevelProgress.SelectedLevel;

        LevelProgress.LevelInfo info = LevelProgress.GetLevel(currentLevel);

        startingTime = info.timeLimit;
        targetSupplies = info.supplyTarget;

        if (levelText != null)
            levelText.text = "LEVEL " + currentLevel;
    }

    string LevelBanner()
    {
        LevelProgress.LevelInfo info = LevelProgress.GetLevel(currentLevel);

        return "LEVEL " + currentLevel + " - " + info.displayName +
               "\nPACK " + targetSupplies + " SUPPLIES IN " +
               Mathf.RoundToInt(startingTime) + "s";
    }

    /// <summary>Shows the MENU / NEXT / RETRY row, re-centred when there is no next level.</summary>
    void ShowEndButtons(bool canContinue)
    {
        if (nextLevelButton != null)
            nextLevelButton.SetActive(canContinue);

        if (restartButton != null)
        {
            restartButton.SetActive(true);
            SetEndButtonPosition(restartButton, canContinue ? 360f : 250f);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.SetActive(true);
            SetEndButtonPosition(mainMenuButton, canContinue ? -360f : -250f);
        }
    }

    static void SetEndButtonPosition(GameObject button, float x)
    {
        RectTransform rect = button.transform as RectTransform;

        if (rect != null)
            rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
    }

    void Update()
    {
        HandleBackInput();

        if (gameOver || isPaused || timeRemaining <= 0f)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            TimeUp();
            return;
        }

        UpdateUI();
    }

    void HandleBackInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            PauseGame();
#else
        if (Input.GetKeyDown(KeyCode.Escape))
            PauseGame();
#endif
    }

    void UpdateUI()
    {
        if (scoreText != null && score != shownScore)
        {
            shownScore = score;
            scoreText.text = "SCORE: " + score;
        }

        if (suppliesText != null && supplies != shownSupplies)
        {
            shownSupplies = supplies;
            suppliesText.text = "SUPPLIES: " + supplies + "/" + targetSupplies;
        }

        if (timeText != null)
        {
            int seconds = Mathf.CeilToInt(timeRemaining);

            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                timeText.text = "TIME: " + seconds;

                if (seconds > 0 && timeRemaining <= lowTimeThreshold)
                {
                    PlayOneShot(tickClip, 0.55f);

                    if (timePunchRoutine != null)
                        StopCoroutine(timePunchRoutine);

                    timePunchRoutine = StartCoroutine(PunchTime());
                }
            }

            Color wanted = timeRemaining <= lowTimeThreshold ? UrgentColor : timerBaseColor;

            if (wanted != shownTimeColor)
            {
                shownTimeColor = wanted;
                timeText.color = wanted;
            }
        }
    }

    // ------------------------------------------------------------------
    // Picks
    // ------------------------------------------------------------------

    /// <summary>Called by CardFlip the moment a card has finished turning over.</summary>
    public void AnnouncePick(CardFlip card)
    {
        if (card == null)
            return;

        ShowFeedback(card.FeedbackLine(), card.isWrongItem ? BadColor : GoodColor);
    }

    public void CollectCorrectItem(CardFlip card)
    {
        if (gameOver || isPaused)
            return;

        // Following the named item keeps the streak alive; a safe, off-request pick
        // still counts but drops the streak, so there is a real choice every click.
        bool onTarget = card != null && card == requestedCard;
        string askedFor = requestedCard != null ? requestedCard.displayName : null;

        combo = onTarget ? combo + 1 : 0;

        int gained = pointsPerCorrect;

        if (onTarget)
            gained += Mathf.Min(combo - 1, ComboBonusCap) * ComboBonusStep;

        score += gained;
        supplies++;

        UpdateUI();
        PlayOneShot(collectClip);

        if (card != null)
            SpawnPopup(card.transform as RectTransform, "+" + gained, onTarget ? GoldColor : Color.white);

        if (punchRoutine != null)
            StopCoroutine(punchRoutine);
        punchRoutine = StartCoroutine(PunchScore());

        if (supplies >= targetSupplies)
        {
            Win();
            return;
        }

        PickRequest();

        string line = (card != null) ? card.FeedbackLine() : "SUPPLY PACKED";

        if (onTarget)
        {
            if (combo > 1)
                line += "   COMBO x" + combo;
        }
        else if (askedFor != null)
        {
            line += "   (ASKED FOR " + askedFor + ")";
        }

        ShowFeedback(line, onTarget ? GoodColor : Color.white, 2.5f);
    }

    // ------------------------------------------------------------------
    // Supply request
    // ------------------------------------------------------------------

    /// <summary>Asks for a random supply that has not been packed yet.</summary>
    void PickRequest()
    {
        var pool = new System.Collections.Generic.List<CardFlip>(cardButtons.Length);

        foreach (Button button in cardButtons)
        {
            if (button == null)
                continue;

            CardFlip flip = button.GetComponent<CardFlip>();

            if (flip == null || flip.isWrongItem || flip.HasBeenChosen)
                continue;

            pool.Add(flip);
        }

        requestedCard = pool.Count > 0 ? pool[Random.Range(0, pool.Count)] : null;

        UpdateRequestText();
    }

    void UpdateRequestText()
    {
        if (requestText == null)
            return;

        if (requestPlate != null && !requestPlate.activeSelf)
            requestPlate.SetActive(true);

        if (requestedCard == null)
        {
            requestText.text = "ALL SUPPLIES PACKED";
            return;
        }

        string line = "PACK THE " + requestedCard.displayName;

        if (combo >= 2)
            line += "     COMBO x" + combo;

        requestText.text = line;
    }

    void ClearRequest()
    {
        requestedCard = null;

        if (requestText != null)
            requestText.text = "";

        if (requestPlate != null)
            requestPlate.SetActive(false);
    }

    /// <summary>Floats a "+15" up from the card that was tapped, on a navy chip so it reads anywhere.</summary>
    void SpawnPopup(RectTransform card, string message, Color color)
    {
        if (card == null || scoreText == null)
            return;

        var go = new GameObject("ScorePopup", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        go.layer = card.gameObject.layer;
        go.transform.SetParent(card.parent, false);

        var rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(240f, 96f);
        rect.anchoredPosition = card.anchoredPosition + new Vector2(0f, 70f);
        rect.SetAsLastSibling();

        var plate = go.GetComponent<Image>();

        if (feedbackPanel != null)
        {
            var source = feedbackPanel.GetComponent<Image>();

            if (source != null && source.sprite != null)
            {
                plate.sprite = source.sprite;
                plate.type = Image.Type.Sliced;
                plate.pixelsPerUnitMultiplier = source.sprite.border.x / 20f;
            }
        }

        plate.color = new Color(0.055f, 0.098f, 0.18f, 1f);
        plate.raycastTarget = false;

        var group = go.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;

        var textGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGo.layer = card.gameObject.layer;
        textGo.transform.SetParent(go.transform, false);

        var textRect = (RectTransform)textGo.transform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        var label = textGo.GetComponent<TextMeshProUGUI>();
        label.text = message;
        label.font = scoreText.font;
        label.fontSize = 52f;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.color = color;
        label.raycastTarget = false;

        StartCoroutine(FloatPopup(rect, group));
    }

    IEnumerator FloatPopup(RectTransform rect, CanvasGroup group)
    {
        const float hold = 0.35f;
        const float fade = 0.6f;
        const float rise = 120f;
        const float popIn = 0.12f;

        Vector2 start = rect.anchoredPosition;
        float time = 0f;

        while (time < hold + fade)
        {
            time += Time.deltaTime;

            float progress = Mathf.Clamp01(time / (hold + fade));
            rect.anchoredPosition = start + new Vector2(0f, rise * progress);
            rect.localScale = Vector3.one * Mathf.Lerp(0.82f, 1f, Mathf.Clamp01(time / popIn));

            group.alpha = time <= hold ? 1f : 1f - Mathf.Clamp01((time - hold) / fade);

            yield return null;
        }

        Destroy(rect.gameObject);
    }

    public void CollectWrongItem(CardFlip card)
    {
        if (gameOver)
            return;

        gameOver = true;
        ClearRequest();

        LevelProgress.RecordFailedRun(currentLevel, score);

        DisableAllCards();
        CardFlip.LockAllCards();

        PlayOneShot(wrongClip);

        string message = (card != null)
            ? card.FeedbackLine()
            : "THAT IS NOT A SURVIVAL SUPPLY";

        ShowFeedback(
            message + "\nLEVEL " + currentLevel + "   BEST: " + LevelProgress.BestScore,
            BadColor);

        if (tryAgainText != null) tryAgainText.SetActive(true);

        ShowEndButtons(false);
    }

    // ------------------------------------------------------------------
    // End states
    // ------------------------------------------------------------------

    void Win()
    {
        gameOver = true;
        ClearRequest();

        int bonus = Mathf.RoundToInt(timeRemaining) * timeBonusPerSecond;
        score += bonus;

        LevelProgress.CompleteLevel(currentLevel, score);

        bool hasNext = currentLevel < LevelProgress.LevelCount;

        DisableAllCards();
        CardFlip.LockAllCards();

        UpdateUI();
        PlayOneShot(winClip);

        if (punchRoutine != null)
            StopCoroutine(punchRoutine);
        punchRoutine = StartCoroutine(PunchScore());

        if (winText != null) winText.SetActive(true);

        ShowEndButtons(hasNext);

        string headline = hasNext
            ? "LEVEL " + currentLevel + " CLEARED!   +" + bonus + " BONUS\nBEST: " + LevelProgress.BestScore
            : "ALL " + LevelProgress.LevelCount + " LEVELS CLEARED!\nFINAL BEST: " + LevelProgress.BestScore;

        ShowFeedback(headline, GoodColor);
    }

    void TimeUp()
    {
        gameOver = true;
        ClearRequest();

        LevelProgress.RecordFailedRun(currentLevel, score);

        // The clock reached zero on this frame and Update() has already returned,
        // so refresh the HUD here or the screen keeps showing TIME: 1.
        UpdateUI();

        DisableAllCards();
        CardFlip.LockAllCards();

        PlayOneShot(loseClip);

        if (loseText != null) loseText.SetActive(true);

        ShowEndButtons(false);

        ShowFeedback(
            "TIME UP - " + supplies + "/" + targetSupplies + " SUPPLIES PACKED\n" +
            "LEVEL " + currentLevel + "   BEST: " + LevelProgress.BestScore,
            BadColor);
    }

    // ------------------------------------------------------------------
    // Feedback banner
    // ------------------------------------------------------------------

    public void ShowFeedback(string message, Color color, float holdSeconds = 0f)
    {
        if (feedbackPanel == null || feedbackText == null)
            return;

        if (feedbackRoutine != null)
        {
            StopCoroutine(feedbackRoutine);
            feedbackRoutine = null;
        }

        feedbackPanel.SetActive(true);
        feedbackText.text = message;
        feedbackText.color = color;

        if (holdSeconds > 0f)
            feedbackRoutine = StartCoroutine(HideFeedbackAfter(holdSeconds));
    }

    IEnumerator HideFeedbackAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        if (feedbackPanel != null)
            feedbackPanel.SetActive(false);

        feedbackRoutine = null;
    }

    IEnumerator PunchScore()
    {
        if (scoreText == null)
            yield break;

        const float duration = 0.18f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(time / duration);
            float pop = 1f + 0.25f * Mathf.Sin(progress * Mathf.PI);

            scoreText.transform.localScale = scoreBaseScale * pop;
            yield return null;
        }

        scoreText.transform.localScale = scoreBaseScale;
        punchRoutine = null;
    }

    IEnumerator PunchTime()
    {
        if (timeText == null)
            yield break;

        const float duration = 0.22f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(time / duration);
            float pop = 1f + 0.18f * Mathf.Sin(progress * Mathf.PI);

            timeText.transform.localScale = timeBaseScale * pop;
            yield return null;
        }

        timeText.transform.localScale = timeBaseScale;
        timePunchRoutine = null;
    }

    // ------------------------------------------------------------------
    // Cards / audio
    // ------------------------------------------------------------------

    void DisableAllCards()
    {
        if (cardButtons == null)
            return;

        foreach (Button card in cardButtons)
        {
            if (card == null)
                continue;

            // The default ColorTint disabled state is alpha 0.502, and the card's own
            // plate is the button's target graphic - so locking the board used to fade
            // every face-up card to a half-transparent "blank box". Keep the plate opaque.
            ColorBlock colors = card.colors;
            colors.disabledColor = Color.white;
            card.colors = colors;

            card.interactable = false;
        }
    }

    public void PlayCardFlip()
    {
        PlayOneShot(cardFlipClip, 0.8f);
    }

    public void PlayOneShot(AudioClip clip, float volume = 1f)
    {
        if (sfxSource == null || clip == null)
            return;

        sfxSource.PlayOneShot(clip, volume);
    }

    /// <summary>
    /// Repairs an empty cardButtons array at runtime so the card lock
    /// can never silently no-op again.
    /// </summary>
    static Button[] EnsureCardButtons(Button[] current)
    {
        if (current != null && current.Length > 0)
            return current;

        CardFlip[] flips = UnityEngine.Object.FindObjectsByType<CardFlip>(FindObjectsSortMode.None);
        var found = new System.Collections.Generic.List<Button>(flips.Length);

        foreach (CardFlip flip in flips)
        {
            Button button = flip.GetComponent<Button>();

            if (button != null)
                found.Add(button);
        }

        return found.ToArray();
    }

    // ------------------------------------------------------------------
    // Pause / navigation
    // ------------------------------------------------------------------

    public void PauseGame()
    {
        if (gameOver)
            return;

        isPaused = !isPaused;

        Time.timeScale = isPaused ? 0f : 1f;

        if (pauseButtonText != null)
            pauseButtonText.text = isPaused ? "CONTINUE" : "PAUSE";

        if (pausePanel != null)
            pausePanel.SetActive(isPaused);
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && !gameOver && !isPaused)
            PauseGame();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>Loads the level after this one, if it exists.</summary>
    public void NextLevel()
    {
        if (currentLevel >= LevelProgress.LevelCount)
            return;

        LevelProgress.SelectedLevel = currentLevel + 1;

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
