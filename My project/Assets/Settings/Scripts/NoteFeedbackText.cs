using TMPro;
using UnityEngine;

// Displays temporary music or collision messages with a background box.
public class NoteHitFeedback : MonoBehaviour
{
    public TMP_Text feedbackText;
    public CanvasGroup feedbackGroup;
    public float displaySeconds = 0.8f;

    float remainingTime;

    // Find the local text component if needed and start with feedback hidden.
    void Awake()
    {
        if (feedbackText == null)
            feedbackText = GetComponent<TMP_Text>();

        Clear();
    }

    // Replace the current message and show the text and box at full opacity.
    public void ShowFeedback(string message, Color color)
    {
        feedbackText.text = message;

        color.a = 1f;
        feedbackText.color = color;

        remainingTime = displaySeconds;
        feedbackGroup.alpha = 1f;
    }

    // Keep feedback visible for the configured duration, then hide it.
    void Update()
    {
        if (remainingTime <= 0f)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
            Clear();
    }

    // Remove the message and hide the background, including during resets.
    public void Clear()
    {
        remainingTime = 0f;

        if (feedbackText != null)
            feedbackText.text = "";

        if (feedbackGroup != null)
            feedbackGroup.alpha = 0f;
    }
}