using System.Collections;
using UnityEngine;

public class CardPreview : MonoBehaviour
{
    public CardFlip[] cards;

    public float previewTime = 2f;

    IEnumerator Start()
    {
        // Small delay so the throwing animation finishes first
        yield return new WaitForSeconds(1.5f);

        // Flip all cards to reveal the items
        for (int i = 0; i < cards.Length; i++)
        {
            StartCoroutine(cards[i].RevealCard());
        }

        // Keep all items visible for 2 seconds
        yield return new WaitForSeconds(previewTime);

        // Flip all cards back to question marks
        for (int i = 0; i < cards.Length; i++)
        {
            StartCoroutine(cards[i].HideCard());
        }
    }
}