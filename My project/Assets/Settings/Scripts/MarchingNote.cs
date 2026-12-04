using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Handles a note's timing window, missed appearance, and sound playback.
public class MarchingNote : MonoBehaviour
{
	public AudioClip[] sounds;

	// Intended hit time as a fraction of the move, from 0 to 1.
	public float expectedProgress;

	public DrillManager drillManager;
	public MusicNoteScorer musicScorer;
	public int roundIndex;

	public bool IsMissed { get; private set; }
	bool wasPlayed;

	AudioSource audioSource;

	// Cache the audio component used to play this note.
	void Start()
	{
		audioSource = GetComponent<AudioSource>();
	}

	// Expire unplayed notes once their timing window or round has passed.
	void Update()
	{
		if (IsMissed || wasPlayed ||
			drillManager == null || musicScorer == null)
			return;

		if (drillManager.CurrentMove > roundIndex)
		{
			MarkMissed();
			return;
		}

		if (!drillManager.IsRunning ||
			drillManager.CurrentMove != roundIndex)
			return;

		float moveDuration =
			drillManager.countsPerMove * 60f / drillManager.bpm;

		// Convert the difference in move progress into seconds late.
		float secondsLate =
			(drillManager.Progress - expectedProgress)
			* moveDuration;

		if (secondsLate > musicScorer.timingWindow)
			MarkMissed();
	}

	// Turn missed notes red and disable their hit detection.
	void MarkMissed()
	{
		IsMissed = true;

		SpriteRenderer sprite = GetComponent<SpriteRenderer>();

		if (sprite != null)
			sprite.color = new Color32(191, 73, 73, 255);

		Collider2D trigger = GetComponent<Collider2D>();

		if (trigger != null)
			trigger.enabled = false;
	}

	// Play a random available sound once, then remove the note.
	public void PlayNote()
	{
		if (IsMissed || wasPlayed)
			return;

		wasPlayed = true;

		if (sounds.Length > 0 && audioSource != null)
		{
			AudioClip sound = sounds[Random.Range(0, sounds.Length)];

			if (sound != null)
			{
				// Hide and disable the note while its audio plays.
				GetComponent<SpriteRenderer>().enabled = false;
				GetComponent<Collider2D>().enabled = false;

				audioSource.PlayOneShot(sound);
				Destroy(gameObject, 1.5f);
				return;
			}
		}

		// Remove immediately if there is no usable sound to play.
		Destroy(gameObject);
	}
}