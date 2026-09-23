using System.Collections;
using UnityEngine;

public class CardFlip : MonoBehaviour
{
    public GameObject cardBack;
    public GameManager gameManager;

    // Check ONLY Toy and TV
    public bool isWrongItem = false;

    public float flipSpeed = 0.25f;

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
    }

    public static void LockAllCards()
    {
        cardsLocked = true;
        playerChoosingCard = false;
    }

    public IEnumerator RevealCard()
    {
        if (isFlipping || isRevealed)
            yield break;

        isFlipping = true;

        yield return StartCoroutine(CloseCard());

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

        cardBack.SetActive(true);

        yield return StartCoroutine(OpenCard());

        isRevealed = false;
        isFlipping = false;
    }

    public void FlipCard()
    {
        // Game is already over
        if (cardsLocked)
            return;

        // Another card is currently being selected
        if (playerChoosingCard)
            return;

        // Don't choose same card twice
        if (isFlipping || isRevealed || hasBeenChosen)
            return;

        playerChoosingCard = true;

        StartCoroutine(PlayerChooseCard());
    }

    IEnumerator PlayerChooseCard()
    {
        hasBeenChosen = true;

        // Wrong card:
        // immediately lock the entire game
        if (isWrongItem)
        {
            cardsLocked = true;
        }

        // Flip selected card
        yield return StartCoroutine(RevealCard());

        if (isWrongItem)
        {
            // Show Toy or TV for 1 second
            yield return new WaitForSeconds(1f);

            gameManager.CollectWrongItem(gameObject);

            yield break;
        }

        // Correct card:
        // update score immediately
        gameManager.CollectCorrectItem(gameObject);

        // If winning caused all cards to lock,
        // keep everything locked.
        if (cardsLocked)
        {
            yield break;
        }

        // Otherwise player can choose the next card
        playerChoosingCard = false;
    }

    IEnumerator CloseCard()
    {
        float time = 0f;

        while (time < flipSpeed)
        {
            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / flipSpeed);
            float x = Mathf.Lerp(1f, 0.05f, t);

            transform.localScale =
                new Vector3(x, 1f, 1f);

            yield return null;
        }

        transform.localScale =
            new Vector3(0.05f, 1f, 1f);
    }

    IEnumerator OpenCard()
    {
        float time = 0f;

        while (time < flipSpeed)
        {
            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / flipSpeed);
            float x = Mathf.Lerp(0.05f, 1f, t);

            transform.localScale =
                new Vector3(x, 1f, 1f);

            yield return null;
        }

        transform.localScale = Vector3.one;
    }
}