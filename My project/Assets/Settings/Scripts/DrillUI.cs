using TMPro;
using UnityEngine;

// Displays the current move and count using the manager's shared drill timer.
public class DrillUI : MonoBehaviour
{
    public DrillManager drillManager;
    public TMP_Text moveText;

    // Refresh the display after the manager updates its timing.
    void LateUpdate()
    {
        if (drillManager == null || moveText == null)
            return;

        bool finished =
            drillManager.CurrentMove == 2 &&
            drillManager.Progress >= 1f;

        if (finished)
        {
            // Clear gameplay text when the drill ends.
            moveText.text = " ";
        }
        else if (!drillManager.IsRunning)
        {
            // Show the start prompt while waiting or counting down.
            moveText.text =
                "<b><u>Move 1/3</u>\nPress Enter to begin</b>";
        }
        else
        {
            // Convert the zero-based move index to a player-facing number.
            int displayMove = drillManager.CurrentMove + 1;

            // Convert move progress into a count starting at 1.
            int count = Mathf.FloorToInt(
                drillManager.Progress * drillManager.countsPerMove
            ) + 1;

            count = Mathf.Clamp(
                count, 1, drillManager.countsPerMove
            );

            moveText.text =
                $"<b><u>Move {displayMove}/3</u>\n" +
                $"Count: {count} / {drillManager.countsPerMove}</b>";
        }
    }
}