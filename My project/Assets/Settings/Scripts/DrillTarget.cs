using UnityEngine;

// Positions the next drill target and generates notes along the planned route.
public class DrillTarget : MonoBehaviour
{
    public DrillManager drillManager;
    public DrillMarcher playerDrill;
    public NoteGenerator noteGenerator;

    // Track the destination index to avoid regenerating notes every frame.
    int currentDot = -1;

    // Listen for resets so notes are recreated when the player restarts.
    void OnEnable()
    {
        if (drillManager != null)
            drillManager.DrillReset += ResetTarget;
    }

    void OnDisable()
    {
        if (drillManager != null)
            drillManager.DrillReset -= ResetTarget;
    }

    // Initialize the target and notes when this object starts.
    void Start()
    {
        UpdateTarget(true);
    }

    // Update after the manager has advanced the current move.
    void LateUpdate()
    {
        UpdateTarget(false);
    }

    // Force the first target and its notes to be generated again.
    void ResetTarget()
    {
        currentDot = -1;
        UpdateTarget(true);
    }

    // Move the target to the destination and refresh notes when needed.
    void UpdateTarget(bool forceUpdate)
    {
        if (drillManager == null || playerDrill == null)
            return;

        int nextDot = drillManager.CurrentMove + 1;

        if (nextDot >= playerDrill.dots.Length)
            return;

        Vector2 destination = playerDrill.dots[nextDot];

        // Keep gameplay coordinates in yards; ProjectedSprite handles visuals.
        transform.position = new Vector3(
            destination.x,
            destination.y,
            0
        );

        if (forceUpdate || nextDot != currentDot)
        {
            currentDot = nextDot;

            if (noteGenerator != null)
            {
                // Use the planned beginning dot so mistakes do not shift notes.
                Vector2 beginningDot =
                    playerDrill.dots[drillManager.CurrentMove];

                noteGenerator.GenerateNotes(
                    new Vector3(beginningDot.x, beginningDot.y, 0),
                    new Vector3(destination.x, destination.y, 0)
                );
            }
        }
    }
}