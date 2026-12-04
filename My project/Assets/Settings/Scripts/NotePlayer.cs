using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Plays and scores a nearby note when the player presses Space.
public class NotePlayer : MonoBehaviour
{
    public DrillManager drillManager;
    public MusicNoteScorer musicScorer;

    // Notes whose trigger areas currently overlap the player.
    readonly List<MarchingNote> nearbyNotes =
        new List<MarchingNote>();

    // Prevent the same note from being scored more than once per attempt.
    readonly HashSet<MarchingNote> playedNotes =
        new HashSet<MarchingNote>();

    void OnEnable()
    {
        drillManager.DrillReset += ResetNotes;
    }

    void OnDisable()
    {
        drillManager.DrillReset -= ResetNotes;
    }

    // Add notes when the player enters their trigger areas.
    void OnTriggerEnter2D(Collider2D other)
    {
        MarchingNote note = other.GetComponent<MarchingNote>();

        if (note != null && !nearbyNotes.Contains(note))
            nearbyNotes.Add(note);
    }

    // Remove notes when the player leaves their trigger areas.
    void OnTriggerExit2D(Collider2D other)
    {
        MarchingNote note = other.GetComponent<MarchingNote>();

        if (note != null)
            nearbyNotes.Remove(note);
    }

    // On each Space press, select the eligible note closest to its hit time.
    void Update()
    {
        if (!drillManager.IsRunning)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null ||
            !keyboard.spaceKey.wasPressedThisFrame)
            return;

        MarchingNote bestNote = null;
        float bestTimingError = float.MaxValue;

        float moveDuration =
            drillManager.countsPerMove * 60f / drillManager.bpm;

        foreach (MarchingNote note in nearbyNotes)
        {
            // Skip removed, inactive, missed, or previously played notes.
            if (note == null ||
                !note.gameObject.activeInHierarchy ||
                note.IsMissed ||
                playedNotes.Contains(note))
            {
                continue;
            }

            float timingError = Mathf.Abs(
                drillManager.Progress - note.expectedProgress
            ) * moveDuration;

            // Ignore notes outside the scorer's allowed timing window.
            if (timingError > musicScorer.timingWindow)
                continue;

            if (timingError < bestTimingError)
            {
                bestTimingError = timingError;
                bestNote = note;
            }
        }

        if (bestNote == null)
            return;

        // Record the hit before scoring it and triggering sound playback.
        playedNotes.Add(bestNote);
        musicScorer.ScoreNote(bestNote, transform);
        bestNote.PlayNote();
    }

    // Clear hit history so notes can be played during a new attempt.
    void ResetNotes()
    {
        playedNotes.Clear();

        // Preserve overlaps because resetting may not trigger another entry.
        // Invalid entries are skipped when selecting a note.
    }
}