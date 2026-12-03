using TMPro;
using UnityEngine;

public class NoteHitFeedback : MonoBehaviour
{
    public TMP_Text feedbackText;
    public CanvasGroup feedbackGroup;
    public float displaySeconds = 0.8f;

    float remainingTime;

    void Awake()
    {
        if (feedbackText == null)
            feedbackText = GetComponent<TMP_Text>();

        Clear();
    }

    public void ShowFeedback(string message, Color color)
    {
        feedbackText.text = message;

        // Darker colors are easier to read on white.
        color = Color.Lerp(color, Color.black, 0.55f);
        color.a = 1f;

        feedbackText.color = color;

        remainingTime = displaySeconds;
        feedbackGroup.alpha = 1f;
    }

    void Update()
    {
        if (remainingTime <= 0f)
            return;

        remainingTime -= Time.deltaTime;

        feedbackGroup.alpha =
            Mathf.Clamp01(remainingTime / 0.25f);

        if (remainingTime <= 0f)
            Clear();
    }

    public void Clear()
    {
        remainingTime = 0f;

        if (feedbackText != null)
            feedbackText.text = "";

        if (feedbackGroup != null)
            feedbackGroup.alpha = 0f;
    }
}