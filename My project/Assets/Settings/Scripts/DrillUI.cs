using TMPro;
using UnityEngine;

public class DrillUI : MonoBehaviour
{
    public DrillManager drillManager;
    public TMP_Text moveText;

    void LateUpdate()
    {
        if (drillManager == null || moveText == null)
            return;

        bool finished =
            drillManager.CurrentMove == 2 &&
            drillManager.Progress >= 1f;

        if (finished)
        {
            moveText.text =
                " ";
        }
        else if (!drillManager.IsRunning)
        {
            moveText.text =
               "<b><u>Move 1/3</u>\nPress Enter to begin</b>";
        }
        else
        {
            int displayMove = drillManager.CurrentMove + 1;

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