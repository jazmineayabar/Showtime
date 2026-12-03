using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class NotePlayer : MonoBehaviour
{
    public DrillManager drillManager;
    public MusicNoteScorer musicScorer;

    readonly List<MarchingNote> nearbyNotes =
        new List<MarchingNote>();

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

    void OnTriggerEnter2D(Collider2D other)
    {
        MarchingNote note = other.GetComponent<MarchingNote>();

        if (note != null && !nearbyNotes.Contains(note))
            nearbyNotes.Add(note);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        MarchingNote note = other.GetComponent<MarchingNote>();

        if (note != null)
            nearbyNotes.Remove(note);
    }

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

            // Ignore notes that are too early or too late.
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

        playedNotes.Add(bestNote);
        musicScorer.ScoreNote(bestNote, transform);
        bestNote.PlayNote();
    }

    void ResetNotes()
    {
        playedNotes.Clear();

        // Keep nearbyNotes: resetting the drill does not
        // necessarily cause triggers to enter again.
    }
}