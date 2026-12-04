using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Scores note timing and position, displays feedback, and submits round averages.
public class MusicNoteScorer : MonoBehaviour
{
    public DrillManager drillManager;
    public DrillScorer drillScorer;

    // Timing errors are measured in seconds.
    public float perfectTimingWindow = 0.15f;
    public float timingWindow = 0.6f;

    public NoteHitFeedback hitFeedback;

    // Position errors are measured in gameplay yards.
    public float perfectAccuracyDistance = 1f;
    public float maxAccuracyDistance = 5f;

    float[] roundPoints = new float[3];
    int[] notesHit = new int[3];

    // Listen for round deadlines and drill resets.
    void OnEnable()
    {
        drillManager.MoveCompleted += FinishRound;
        drillManager.DrillReset += ResetScores;
    }

    void OnDisable()
    {
        drillManager.MoveCompleted -= FinishRound;
        drillManager.DrillReset -= ResetScores;
    }

    // Evaluate an accepted note hit and add its points to the current round.
    public void ScoreNote(MarchingNote note, Transform player)
    {
        if (!drillManager.IsRunning || note == null || player == null)
            return;

        int round = drillManager.CurrentMove;

        float moveDuration =
            drillManager.countsPerMove * 60f / drillManager.bpm;

        // Negative means early; positive means late.
        float signedTimingError =
            (drillManager.Progress - note.expectedProgress)
            * moveDuration;

        float timingError = Mathf.Abs(signedTimingError);

        float timingAccuracy = ForgivingAccuracy(
            timingError,
            perfectTimingWindow,
            timingWindow
        );

        float distance = Vector2.Distance(
            player.position,
            note.transform.position
        );

        float positionAccuracy = ForgivingAccuracy(
            distance,
            perfectAccuracyDistance,
            maxAccuracyDistance
        );

        // Timing contributes 70 points and position contributes 30.
        float points =
            timingAccuracy * 70f +
            positionAccuracy * 30f;

        roundPoints[round] += points;
        notesHit[round]++;

        if (hitFeedback == null)
            return;

        // Choose a performance label for the hit.
        string rating;
        Color color;

        if (points >= 99.5f)
        {
            rating = "PERFECT!";
            color = new Color32(105, 240, 174, 255);
        }
        else if (points >= 75f)
        {
            rating = "GOOD!";
            color = new Color32(128, 216, 255, 255);
        }
        else
        {
            rating = "KEEP TRYING!";
            color = new Color32(255, 171, 64, 255);
        }

        // Explain timing or position errors outside the full-credit ranges.
        string advice = "";

        if (timingError > perfectTimingWindow)
        {
            advice = signedTimingError < 0f
                ? "A little early"
                : "A little late";
        }

        if (distance > perfectAccuracyDistance)
        {
            if (advice.Length > 0)
                advice += " • ";

            advice += "Off position";
        }

        // Rich-text tags set the displayed heading and advice colors.
        string message =
            $"<size=36><b><color=#FEC400>" +
            $"{rating} +{Mathf.RoundToInt(points)}" +
            "</color></b></size>";

        if (advice.Length > 0)
        {
            message +=
                $"\n<size=26><color=#3B778C>" +
                $"{advice}</color></size>";
        }

        hitFeedback.ShowFeedback(message, Color.white);
    }

    // Award full accuracy within a tolerance, then decrease linearly to zero.
    float ForgivingAccuracy(
        float error,
        float fullCreditLimit,
        float zeroCreditLimit)
    {
        // Prevent invalid settings from causing division by zero.
        zeroCreditLimit = Mathf.Max(
            zeroCreditLimit,
            fullCreditLimit + 0.001f
        );

        if (error <= fullCreditLimit)
            return 1f;

        return Mathf.Clamp01(
            1f -
            (error - fullCreditLimit) /
            (zeroCreditLimit - fullCreditLimit)
        );
    }

    // Average scored hits and submit the result; no hits produces zero.
    void FinishRound(int round)
    {
        int score = 0;

        if (notesHit[round] > 0)
        {
            score = Mathf.RoundToInt(
                roundPoints[round] / notesHit[round]
            );
        }

        drillScorer.SetMusicScore(round, score);
    }

    // Clear round totals and visible feedback for a fresh attempt.
    void ResetScores()
    {
        for (int i = 0; i < 3; i++)
        {
            roundPoints[i] = 0;
            notesHit[i] = 0;
        }

        if (hitFeedback != null)
            hitFeedback.Clear();
    }
}