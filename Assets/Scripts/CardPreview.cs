using System.Collections;
using UnityEngine;

public class CardPreview : MonoBehaviour
{
    public CardFlip[] cards;

    [Tooltip("Pause after the cards land before the preview reveal starts.")]
    public float previewDelay = 0.35f;

    public float previewTime = 2f;

    [Tooltip("Safety net: never wait longer than this for the shuffle to finish.")]
    public float maxShuffleWait = 8f;

    IEnumerator Start()
    {
        yield return StartCoroutine(WaitForShuffleToFinish());

        if (previewDelay > 0f)
            yield return new WaitForSeconds(previewDelay);

        // Flip all cards to reveal the items
        for (int i = 0; i < cards.Length; i++)
        {
            StartCoroutine(cards[i].RevealCard());
        }

        // Keep all items visible for a moment
        yield return new WaitForSeconds(previewTime);

        // Flip all cards back to question marks
        for (int i = 0; i < cards.Length; i++)
        {
            StartCoroutine(cards[i].HideCard());
        }
    }

    /// <summary>
    /// Waits for the real end of the card throw instead of guessing a delay.
    /// </summary>
    IEnumerator WaitForShuffleToFinish()
    {
        ItemShuffler shuffler = FindAnyObjectByType<ItemShuffler>();

        float waited = 0f;

        while (shuffler != null && !shuffler.HasFinishedShuffling && waited < maxShuffleWait)
        {
            waited += Time.deltaTime;
            yield return null;
        }
    }
}
