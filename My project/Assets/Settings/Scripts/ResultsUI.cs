using TMPro;
using UnityEngine;

// Displays round results, combined scores, and locally saved personal bests.
public class ResultsUI : MonoBehaviour
{
    public DrillScorer drillScorer;
    public GameObject resultsPanel;

    public TMP_Text[] roundTexts = new TMP_Text[3];
    public TMP_Text totalsText;

    // Persistent storage keys for records saved on this device.
    const string BestDrillKey = "Marching_BestDrill";
    const string BestOverallKey = "Marching_BestOverall";

    const string Blue = "#80D8FF";
    const string Gray = "#CCCCCC";

    int bestDrill;
    int bestOverall;
    bool hasOverallRecord;
    bool runFinished;

    // Load personal bests and check whether an overall record exists.
    void Awake()
    {
        bestDrill = PlayerPrefs.GetInt(BestDrillKey, 0);
        bestOverall = PlayerPrefs.GetInt(BestOverallKey, 0);
        hasOverallRecord = PlayerPrefs.HasKey(BestOverallKey);
    }

    // Listen for completed runs, resets, and updated music or drill results.
    void OnEnable()
    {
        if (drillScorer == null)
            return;

        drillScorer.ResultsReady += ShowResults;
        drillScorer.ResultsCleared += ClearDisplay;
        drillScorer.ResultsChanged += RefreshText;
    }

    // Remove event subscriptions when this component is disabled.
    void OnDisable()
    {
        if (drillScorer == null)
            return;

        drillScorer.ResultsReady -= ShowResults;
        drillScorer.ResultsCleared -= ClearDisplay;
        drillScorer.ResultsChanged -= RefreshText;
    }

    // Mark the run complete, refresh scores, and open the results panel.
    void ShowResults()
    {
        runFinished = true;
        RefreshText();
        resultsPanel.SetActive(true);
    }

    // Hide results and prevent unfinished runs from setting records.
    void ClearDisplay()
    {
        runFinished = false;
        resultsPanel.SetActive(false);
    }

    // Save improved records only after the drill has finished.
    void UpdateHighScores()
    {
        if (!runFinished)
            return;

        bool changed = false;

        if (drillScorer.TotalDrillPoints > bestDrill)
        {
            bestDrill = drillScorer.TotalDrillPoints;
            PlayerPrefs.SetInt(BestDrillKey, bestDrill);
            changed = true;
        }

        // Overall records require all three music scores to be submitted.
        if (drillScorer.AllMusicScoresReady &&
            (!hasOverallRecord ||
             drillScorer.OverallPoints > bestOverall))
        {
            bestOverall = drillScorer.OverallPoints;
            hasOverallRecord = true;

            PlayerPrefs.SetInt(BestOverallKey, bestOverall);
            changed = true;
        }

        if (changed)
            PlayerPrefs.Save();
    }

    // Refresh both columns, including music scores received after completion.
    void RefreshText()
    {
        if (drillScorer == null)
            return;

        UpdateHighScores();
        UpdateRoundCards();
        UpdateTotalsCard();
    }

    // Populate each round card with scores and collision counts.
    void UpdateRoundCards()
    {
        int count = Mathf.Min(
            roundTexts.Length,
            drillScorer.Results.Length
        );

        for (int i = 0; i < count; i++)
        {
            if (roundTexts[i] == null)
                continue;

            DrillScorer.MoveResult result =
                drillScorer.Results[i];

            if (result == null)
                continue;

            // Show pending labels instead of treating missing scores as zero.
            string music = result.hasMusicScore
                ? FormatScore(result.musicPoints, 100)
                : $"<color={Gray}>Pending</color>";

            string total = result.hasMusicScore
                ? FormatScore(result.RoundTotal, 200)
                : $"<color={Gray}>Pending</color>";

            // Collision deductions are already included in the drill score.
            string collisions = result.collisionCount > 0
                ? $"<color=#BF4949>Collisions: {result.collisionCount}</color>"
                : "<color=#3B778C>No collisions</color>";

            roundTexts[i].text =
                $"<size=45><b><color=#FEC400>" +
                $"ROUND {result.moveNumber}</color></b></size>\n" +

                $"Drill  {FormatScore(result.drillPoints, 100)}" +
                $"     Music  {music}\n" +

                $"<size=35>{collisions}</size>\n" +

                $"<size=32><b>TOTAL</b>  {total}</size>";
        }
    }

    // Build the centered totals card with overall points and personal bests.
    void UpdateTotalsCard()
    {
        if (totalsText == null)
            return;

        bool complete = drillScorer.AllMusicScoresReady;

        string heading = complete
            ? "FINAL SCORE"
            : "SCORE SO FAR";

        string overall = complete
            ? FormatScore(drillScorer.OverallPoints, 600)
            : $"<color=#3B778C><b>" +
              $"{drillScorer.OverallPoints}/600</b></color>";

        string music = complete
            ? FormatScore(drillScorer.TotalMusicPoints, 300)
            : "<color=#3B778C>Pending</color>";

        string overallBest = hasOverallRecord
            ? $"{bestOverall}/600"
            : "--";

        string waiting = complete
            ? ""
            : "<size=28><color=#3B778C>" +
              "Waiting for music scores</color></size>\n";

        totalsText.text =
            "<align=center>" +

            $"<size=52><b><color=#FEC400>" +
            $"{heading}</color></b></size>\n" +

            $"<size=100>{overall}</size>\n" +

            waiting +

            "\n<size=38>" +
            $"<b>DRILL</b>  " +
            $"{FormatScore(drillScorer.TotalDrillPoints, 300)}\n" +
            $"<b>MUSIC</b>  {music}</size>\n\n" +

            "<size=40><b><color=#FEC400>" +
            "PERSONAL BEST</color></b></size>\n" +

            $"<size=64><b><color=#3B778C>" +
            $"{overallBest}</color></b></size>\n" +

            $"<size=30><color=#3B778C>" +
            $"Best drill: {bestDrill}/300" +
            "</color></size>" +

            "</align>";
    }

    // Format a score with bold text and a percentage-based color.
    string FormatScore(int points, int maximum)
    {
        float percentage = (float)points / maximum;
        string color = GetScoreColor(percentage);

        return $"<color={color}><b>{points}/{maximum}</b></color>";
    }

    // Apply the same performance thresholds to round and overall scores.
    string GetScoreColor(float percentage)
    {
        if (percentage >= 0.9f)
            return "#69F0AE";

        if (percentage >= 0.7f)
            return "#FFD740";

        if (percentage >= 0.5f)
            return "#FFAB40";

        return "#BF4949";
    }
}