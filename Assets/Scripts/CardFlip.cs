using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CardFlip : MonoBehaviour
{
    [Header("References")]
    public GameObject cardBack;
    public GameManager gameManager;

    [Header("Teaching")]
    [Tooltip("Name shown to the player for this item.")]
    public string displayName = "ITEM";

    [Tooltip("One line explaining why this item is or is not a survival supply.")]
    [TextArea(2, 4)]
    public string reason = "";

    [Header("Rules")]
    [Tooltip("Tick for items that are NOT typhoon survival supplies.")]
    public bool isWrongItem = false;

    /// <summary>True once the player has tapped this card. Read by GameManager's supply request.</summary>
    public bool HasBeenChosen { get { return hasBeenChosen; } }

    [Header("Feel")]
    public float flipSpeed = 0.25f;
    public float wrongRevealHold = 1.8f;

    private Image cardImage;
    private Color baseColor = Color.white;

    private bool isFlipping = false;
    private bool isRevealed = false;
    private bool hasBeenChosen = false;

    // Shared by ALL cards
    private static bool cardsLocked = false;

    // Prevents clicking another card while one is being chosen
    private static bool playerChoosingCard = false;

    void Awake()
    {
        cardsLocked = false;
        playerChoosingCard = false;

        cardImage = GetComponent<Image>();
        if (cardImage != null)
            baseColor = cardImage.color;
    }

    public static void LockAllCards()
    {
        cardsLocked = true;
        playerChoosingCard = false;
    }

    /// <summary>"WATER - 3 days per person", used by the feedback banner.</summary>
    public string FeedbackLine()
    {
        if (string.IsNullOrEmpty(reason))
            return string.IsNullOrEmpty(displayName) ? "SURVIVAL SUPPLY" : displayName;

        if (string.IsNullOrEmpty(displayName))
            return reason;

        return displayName + " - " + reason;
    }

    public IEnumerator RevealCard()
    {
        if (isFlipping || isRevealed)
            yield break;

        isFlipping = true;

        yield return StartCoroutine(CloseCard());

        if (cardBack != null)
            cardBack.SetActive(false);

        yield return StartCoroutine(OpenCard());

        isRevealed = true;
        isFlipping = false;
    }

    public IEnumerator HideCard()
    {
        if (isFlipping || !isRevealed)
            yield break;

        isFlipping = true;

        yield return StartCoroutine(CloseCard());

        if (cardBack != null)
            cardBack.SetActive(true);

        yield return StartCoroutine(OpenCard());

        isRevealed = false;
        isFlipping = false;
    }

    public void FlipCard()
    {
        // Game is already over, or another card is being chosen
        if (cardsLocked || playerChoosingCard)
            return;

        // Don't choose the same card twice
        if (isFlipping || isRevealed || hasBeenChosen)
            return;

        playerChoosingCard = true;

        StartCoroutine(PlayerChooseCard());
    }

    IEnumerator PlayerChooseCard()
    {
        hasBeenChosen = true;

        // Wrong card: lock the board immediately
        if (isWrongItem)
            cardsLocked = true;

        if (gameManager != null)
            gameManager.PlayCardFlip();

        yield return StartCoroutine(RevealCard());

        // Teaching beat: explain the item as soon as it is face up
        if (gameManager != null)
            gameManager.AnnouncePick(this);

        if (isWrongItem)
        {
            TintPermanent(Color.Lerp(baseColor, new Color(0.85f, 0.25f, 0.25f, 1f), 0.75f));
            StartCoroutine(ShakeCard());

            yield return new WaitForSeconds(wrongRevealHold);

            if (gameManager != null)
                gameManager.CollectWrongItem(this);

            yield break;
        }

        StartCoroutine(TintFlash(Color.Lerp(baseColor, new Color(0.35f, 0.85f, 0.45f, 1f), 0.6f)));
        StartCoroutine(PopCard());

        if (gameManager != null)
            gameManager.CollectCorrectItem(this);

        // Winning locks everything; otherwise hand control back to the player
        if (cardsLocked)
            yield break;

        playerChoosingCard = false;
    }

    IEnumerator TintFlash(Color tint)
    {
        if (cardImage == null)
            yield break;

        cardImage.color = tint;

        yield return new WaitForSeconds(0.28f);

        cardImage.color = baseColor;
    }

    /// <summary>Quick swell so a packed supply feels like it landed.</summary>
    IEnumerator PopCard()
    {
        const float duration = 0.26f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float progress = Mathf.Clamp01(time / duration);
            float pop = 1f + 0.14f * Mathf.Sin(progress * Mathf.PI);

            transform.localScale = new Vector3(pop, pop, 1f);
            yield return null;
        }

        transform.localScale = Vector3.one;
    }

    /// <summary>Side-to-side shake on a card that is not a survival supply.</summary>
    IEnumerator ShakeCard()
    {
        var rect = transform as RectTransform;

        if (rect == null)
            yield break;

        Vector2 home = rect.anchoredPosition;
        const float duration = 0.32f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float progress = Mathf.Clamp01(time / duration);
            float offset = Mathf.Sin(progress * Mathf.PI * 6f) * 16f * (1f - progress);

            rect.anchoredPosition = home + new Vector2(offset, 0f);
            yield return null;
        }

        rect.anchoredPosition = home;
    }

    void TintPermanent(Color tint)
    {
        if (cardImage != null)
            cardImage.color = tint;
    }

    IEnumerator CloseCard()
    {
        float time = 0f;

        while (time < flipSpeed)
        {
            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / flipSpeed);
            float x = Mathf.Lerp(1f, 0.05f, t);

            transform.localScale = new Vector3(x, 1f, 1f);

            yield return null;
        }

        transform.localScale = new Vector3(0.05f, 1f, 1f);
    }

    IEnumerator OpenCard()
    {
        float time = 0f;

        while (time < flipSpeed)
        {
            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / flipSpeed);
            float x = Mathf.Lerp(0.05f, 1f, t);

            transform.localScale = new Vector3(x, 1f, 1f);

            yield return null;
        }

        transform.localScale = Vector3.one;
    }
}
