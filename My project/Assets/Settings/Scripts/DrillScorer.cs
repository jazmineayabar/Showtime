using System;
using UnityEngine;

// Calculates drill scores, stores music scores, and tracks collision penalties.
public class DrillScorer : MonoBehaviour
{
    // Stores the performance results for one round.
    [Serializable]
    public class MoveResult
    {
        public int moveNumber;
        public float distanceFromDot;
        public int drillPoints;

        public bool hasMusicScore;
        public int musicPoints;

        public int collisionCount;
        public int collisionPenalty;

        // Drill points already include collision deductions.
        public int RoundTotal => drillPoints + musicPoints;
    }

    public DrillManager drillManager;
    public DrillMarcher playerDrill;

    public int pointsLostPerCollision = 5;

    // Distance in yards at which the position score reaches zero.
    [Min(0.01f)]
    public float zeroScoreDistance = 10f;

    public MoveResult[] Results { get; private set; }
        = CreateResults();

    // Sum the drill scores across all three rounds.
    public int TotalDrillPoints
    {
        get
        {
            int total = 0;

            foreach (MoveResult result in Results)
                total += result.drillPoints;

            return total;
        }
    }

    // Sum the music scores submitted by the music scorer.
    public int TotalMusicPoints
    {
        get
        {
            int total = 0;

            foreach (MoveResult result in Results)
                total += result.musicPoints;

            return total;
        }
    }

    public int OverallPoints =>
        TotalDrillPoints + TotalMusicPoints;

    // Distinguish missing music results from submitted scores of zero.
    public bool AllMusicScoresReady
    {
        get
        {
            foreach (MoveResult result in Results)
            {
                if (!result.hasMusicScore)
                    return false;
            }

            return true;
        }
    }

    // Notify the results display when scores finish, reset, or change.
    public event Action ResultsReady;
    public event Action ResultsCleared;
    public event Action ResultsChanged;

    // Create an empty result for each round, numbered 1 through 3.
    static MoveResult[] CreateResults()
    {
        MoveResult[] results = new MoveResult[3];

        for (int i = 0; i < results.Length; i++)
        {
            results[i] = new MoveResult
            {
                moveNumber = i + 1
            };
        }

        return results;
    }

    // Subscribe to the manager's scoring and reset events.
    void OnEnable()
    {
        if (drillManager == null)
            return;

        drillManager.MoveCompleted += ScoreMove;
        drillManager.DrillFinished += FinishScoring;
        drillManager.DrillReset += ClearResults;
    }

    // Remove subscriptions when this component is disabled.
    void OnDisable()
    {
        if (drillManager == null)
            return;

        drillManager.MoveCompleted -= ScoreMove;
        drillManager.DrillFinished -= FinishScoring;
        drillManager.DrillReset -= ClearResults;
    }

    // Evaluate the player's distance from the destination at the move deadline.
    void ScoreMove(int moveIndex)
    {
        if (playerDrill == null)
            return;

        Vector2 actualPosition = playerDrill.transform.position;
        Vector2 targetPosition = playerDrill.dots[moveIndex + 1];

        float distance = Vector2.Distance(
            actualPosition, targetPosition
        );

        // Award 100 on the dot, decreasing linearly to zero with distance.
        float scoreFraction = Mathf.Clamp01(
            1f - distance / Mathf.Max(0.01f, zeroScoreDistance)
        );

        MoveResult result = Results[moveIndex];

        result.distanceFromDot = distance;
        int positionPoints = Mathf.RoundToInt(
            scoreFraction * 100f
        );

        // Apply accumulated penalties without allowing a negative score.
        result.drillPoints = Mathf.Max(
            0,
            positionPoints - result.collisionPenalty
        );

        ResultsChanged?.Invoke();
    }

    // Set or replace a round's music score using a zero-based round index.
    public void SetMusicScore(int moveIndex, int points)
    {
        if (moveIndex < 0 || moveIndex >= Results.Length)
        {
            Debug.LogWarning("Music move index must be 0, 1, or 2.");
            return;
        }

        MoveResult result = Results[moveIndex];

        result.musicPoints = Mathf.Clamp(points, 0, 100);
        result.hasMusicScore = true;

        ResultsChanged?.Invoke();
    }

    // Record a collision during an active round; ScoreMove applies the penalty.
    public bool RegisterCollision()
    {
        if (!drillManager.IsRunning)
            return false;

        int round = drillManager.CurrentMove;

        MoveResult result = Results[round];

        result.collisionCount++;
        result.collisionPenalty += pointsLostPerCollision;

        return true;
    }

    // Tell the results display that all drill rounds have finished.
    void FinishScoring()
    {
        ResultsReady?.Invoke();
    }

    // Replace all results with fresh entries when the drill resets.
    void ClearResults()
    {
        Results = CreateResults();
        ResultsCleared?.Invoke();
    }
}