using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a UI click for every Button under this object.
/// Drop one on a Canvas instead of wiring each button by hand.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class ButtonClickSfx : MonoBehaviour
{
    public AudioClip clickClip;
    [Range(0f, 1f)] public float volume = 0.35f;

    private AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();

        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.spatialBlend = 0f;

        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    public void PlayClick()
    {
        if (source != null && clickClip != null)
            source.PlayOneShot(clickClip, volume);
    }
}
