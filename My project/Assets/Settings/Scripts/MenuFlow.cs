using UnityEngine;

// Controls the title and instructions screens before entering gameplay.
public class MenuFlow : MonoBehaviour
{
    public DrillManager drillManager;

    public GameObject titlePanel;
    public GameObject instructionsPanel;
    public GameObject moveText;

    // Show the title screen and block drill input when the scene loads.
    void Awake()
    {
        drillManager.MenuOpen = true;

        titlePanel.SetActive(true);
        instructionsPanel.SetActive(false);
        moveText.SetActive(false);
    }

    // Called by the Play button to open the instructions.
    public void ShowInstructions()
    {
        titlePanel.SetActive(false);
        instructionsPanel.SetActive(true);
    }

    // Show the gameplay display and allow Enter to start the countdown.
    public void StartGame()
    {
        titlePanel.SetActive(false);
        instructionsPanel.SetActive(false);
        moveText.SetActive(true);

        drillManager.MenuOpen = false;
    }
}