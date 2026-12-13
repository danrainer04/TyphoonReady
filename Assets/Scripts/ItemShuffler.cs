using System.Collections;
using UnityEngine;

public class ItemShuffler : MonoBehaviour
{
    public RectTransform[] items;

    public float throwTime = 0.35f;
    public float delayBetweenCards = 0.08f;
    public float spinAmount = 20f;

    /// <summary>True once the last card has landed. Read by CardPreview.</summary>
    public bool HasFinishedShuffling { get; private set; }

    private Vector2[] shuffledPositions;

    void Start()
    {
        StartCoroutine(ThrowCards());
    }

    IEnumerator ThrowCards()
    {
        HasFinishedShuffling = false;

        shuffledPositions = new Vector2[items.Length];

        // Save the original positions
        for (int i = 0; i < items.Length; i++)
        {
            shuffledPositions[i] = items[i].anchoredPosition;
        }

        // Shuffle the destination positions
        for (int i = 0; i < shuffledPositions.Length; i++)
        {
            int randomIndex = Random.Range(i, shuffledPositions.Length);

            Vector2 temp = shuffledPositions[i];
            shuffledPositions[i] = shuffledPositions[randomIndex];
            shuffledPositions[randomIndex] = temp;
        }

        // Starting point: center of the item area
        Vector2 cardStackPosition = Vector2.zero;

        // Put all items in the center first
        for (int i = 0; i < items.Length; i++)
        {
            items[i].anchoredPosition = cardStackPosition;
            items[i].localRotation = Quaternion.identity;
            items[i].localScale = Vector3.one * 0.85f;
        }

        yield return new WaitForSeconds(0.3f);

        // Throw each item one by one
        for (int i = 0; i < items.Length; i++)
        {
            StartCoroutine(
                ThrowOneCard(
                    items[i],
                    shuffledPositions[i],
                    i
                )
            );

            yield return new WaitForSeconds(delayBetweenCards);
        }

        // Wait for the final card to actually land before reporting done
        yield return new WaitForSeconds(throwTime);

        HasFinishedShuffling = true;
    }

    IEnumerator ThrowOneCard(
        RectTransform card,
        Vector2 destination,
        int index
    )
    {
        Vector2 startPosition = card.anchoredPosition;

        // Alternate rotation left/right
        float direction = index % 2 == 0 ? 1f : -1f;
        float rotation = spinAmount * direction;

        float timer = 0f;

        while (timer < throwTime)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / throwTime);

            // Smooth fast card throw
            float smoothT = 1f - Mathf.Pow(1f - t, 3f);

            card.anchoredPosition =
                Vector2.Lerp(startPosition, destination, smoothT);

            // Spin while flying
            float currentRotation =
                Mathf.Lerp(rotation, 0f, smoothT);

            card.localRotation =
                Quaternion.Euler(0f, 0f, currentRotation);

            // Grow from the card stack
            card.localScale =
                Vector3.Lerp(
                    Vector3.one * 0.85f,
                    Vector3.one,
                    smoothT
                );

            yield return null;
        }

        card.anchoredPosition = destination;
        card.localRotation = Quaternion.identity;
        card.localScale = Vector3.one;
    }
}
