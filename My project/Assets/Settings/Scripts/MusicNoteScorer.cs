using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicNoteScorer : MonoBehaviour
{
    public DrillManager drillManager;
    public DrillScorer drillScorer;

    public float perfectTimingWindow = 0.15f;
    public float timingWindow = 0.6f;

    public NoteHitFeedback hitFeedback;

    public float perfectAccuracyDistance = 1f;
    public float maxAccuracyDistance = 5f;

    float[] roundPoints = new float[3];
    int[] notesHit = new int[3];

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

        float points =
            timingAccuracy * 70f +
            positionAccuracy * 30f;

        roundPoints[round] += points;
        notesHit[round]++;

        if (hitFeedback == null)
            return;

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

        string message =
            $"<b>{rating} +{Mathf.RoundToInt(points)}</b>";

        if (advice.Length > 0)
            message += $"\n<size=28>{advice}</size>";

        hitFeedback.ShowFeedback(message, color);
    }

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