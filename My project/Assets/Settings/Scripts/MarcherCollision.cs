using UnityEngine;

// Detects player contact with NPC marchers and requests scoring penalties.
public class MarcherCollision : MonoBehaviour
{
	public DrillManager drillManager;
	public DrillScorer drillScorer;
	public NoteHitFeedback feedback;

	// Minimum time between penalties, shared across all NPC contacts.
	public float cooldownSeconds = 1f;

	float nextAllowedCollisionTime;

	// Reset the cooldown whenever a new attempt is prepared.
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

	// Penalize new NPC contacts only while the drill is running.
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

		// Prevent rapid contacts from repeatedly deducting points.
		if (Time.time < nextAllowedCollisionTime)
			return;

		if (!drillScorer.RegisterCollision())
			return;

		nextAllowedCollisionTime =
			Time.time + cooldownSeconds;

		// Display the penalty using the collision feedback box.
		if (feedback != null)
		{
			feedback.ShowFeedback(
				$"<b>COLLISION! −{drillScorer.pointsLostPerCollision}</b>",
				new Color32(191, 73, 73, 255)
			);
		}
	}

	// Allow the first collision of a fresh attempt to register immediately.
	void ResetCooldown()
	{
		nextAllowedCollisionTime = 0f;
	}
}