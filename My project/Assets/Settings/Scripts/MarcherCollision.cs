using UnityEngine;

public class MarcherCollision : MonoBehaviour
{
    public DrillManager drillManager;
    public DrillScorer drillScorer;
    public NoteHitFeedback feedback;

    public float cooldownSeconds = 1f;

    float nextAllowedCollisionTime;

    void OnEnable()
    {
        if (drillManager != null)
            drillManager.DrillReset += ResetCooldown;
    }

    void OnDisable()
    {
        if (drillManager != null)
            drillManager.DrillReset -= ResetCooldown;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (drillManager == null || drillScorer == null)
            return;

        if (!drillManager.IsRunning)
            return;

        DrillMarcher marcher =
            other.GetComponentInParent<DrillMarcher>();

        // Ignore notes, the player, and unrelated triggers.
        if (marcher == null ||
            marcher.isPlayer ||
            marcher.transform == transform)
            return;

        if (Time.time < nextAllowedCollisionTime)
            return;

        if (!drillScorer.RegisterCollision())
            return;

        nextAllowedCollisionTime =
            Time.time + cooldownSeconds;

        if (feedback != null)
        {
            feedback.ShowFeedback(
                $"<b>COLLISION! −{drillScorer.pointsLostPerCollision}</b>",
                new Color32(255, 100, 100, 255)
            );
        }
    }

    void ResetCooldown()
    {
        nextAllowedCollisionTime = 0f;
    }
}