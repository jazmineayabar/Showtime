using TMPro;
using UnityEngine;

public class ResultsUI : MonoBehaviour
{
    public DrillScorer drillScorer;
    public GameObject resultsPanel;

    public TMP_Text[] roundTexts = new TMP_Text[3];
    public TMP_Text totalsText;

    const string BestDrillKey = "Marching_BestDrill";
    const string BestOverallKey = "Marching_BestOverall";

    const string Blue = "#80D8FF";
    const string Gray = "#CCCCCC";

    int bestDrill;
    int bestOverall;
    bool hasOverallRecord;
    bool runFinished;

    void Awake()
    {
        bestDrill = PlayerPrefs.GetInt(BestDrillKey, 0);
        bestOverall = PlayerPrefs.GetInt(BestOverallKey, 0);
        hasOverallRecord = PlayerPrefs.HasKey(BestOverallKey);
    }

    void OnEnable()
    {
        if (drillScorer == null)
            return;

        drillScorer.ResultsReady += ShowResults;
        drillScorer.ResultsCleared += ClearDisplay;
        drillScorer.ResultsChanged += RefreshText;
    }

    void OnDisable()
    {
        if (drillScorer == null)
            return;

        drillScorer.ResultsReady -= ShowResults;
        drillScorer.ResultsCleared -= ClearDisplay;
        drillScorer.ResultsChanged -= RefreshText;
    }

    void ShowResults()
    {
        runFinished = true;
        RefreshText();
        resultsPanel.SetActive(true);
    }

    void ClearDisplay()
    {
        runFinished = false;
        resultsPanel.SetActive(false);
    }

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

    void RefreshText()
    {
        if (drillScorer == null)
            return;

        UpdateHighScores();
        UpdateRoundCards();
        UpdateTotalsCard();
    }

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

            string music = result.hasMusicScore
                ? FormatScore(result.musicPoints, 100)
                : $"<color={Gray}>Pending</color>";

            string total = result.hasMusicScore
                ? FormatScore(result.RoundTotal, 200)
                : $"<color={Gray}>Pending</color>";

            string collisions = result.collisionCount > 0
                ? $"<color=#FF8080>Collisions: " +
                  $"{result.collisionCount}  |  " +
                  $"-{result.collisionPenalty} points</color>"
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

    string FormatScore(int points, int maximum)
    {
        float percentage = (float)points / maximum;
        string color = GetScoreColor(percentage);

        return $"<color={color}><b>{points}/{maximum}</b></color>";
    }

    string GetScoreColor(float percentage)
    {
        if (percentage >= 0.9f)
            return "#69F0AE";

        if (percentage >= 0.7f)
            return "#FFD740";

        if (percentage >= 0.5f)
            return "#FFAB40";

        return "#FF8080";
    }
}