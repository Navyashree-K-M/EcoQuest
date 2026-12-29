
using UnityEngine;
using TMPro;

public class WasteSortingManager : MonoBehaviour
{
    [Header("References")]
    public MissionManager missionManager;
    public WasteInventoryUI inventoryUI;
    public TMP_Text sortingInstruction;
    public TMP_Text ecoPointsText;

    [Header("Completion Screen")]
    public GameObject missionCompletePanel;
    public TMP_Text finalPointsText;
    public GameObject startQuizButton;

    [Header("Eco Points")]
    public int pointsPerCorrectSort = 10;
    public int totalEcoPoints = 0;

    [Header("Sorting Progress")]
    public int correctlySorted = 0;

    void Start()
    {
        UpdateEcoPointsDisplay();

        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(false);

        if (startQuizButton != null)
            startQuizButton.SetActive(false);
    }

    public void SortWaste(WasteCategory selectedBin)
    {
        if (missionManager == null || inventoryUI == null)
            return;

        int index = inventoryUI.SelectedWasteIndex;

        if (index < 0 ||
            index >= missionManager.collectedWasteCategories.Count)
        {
            if (sortingInstruction != null)
                sortingInstruction.text =
                    "Please select a waste item first!";

            return;
        }

        WasteCategory wasteCategory =
            missionManager.collectedWasteCategories[index];

        if (wasteCategory == selectedBin)
        {
            correctlySorted++;
            totalEcoPoints += pointsPerCorrectSort;

            UpdateEcoPointsDisplay();

            missionManager.collectedWasteNames.RemoveAt(index);
            missionManager.collectedWasteCategories.RemoveAt(index);

            inventoryUI.RefreshInventory();

            if (missionManager.collectedWasteNames.Count == 0)
            {
                if (sortingInstruction != null)
                    sortingInstruction.text =
                        "ALL WASTE SORTED! GREAT JOB!";

                ShowCompletionScreen();
            }
            else
            {
                if (sortingInstruction != null)
                    sortingInstruction.text =
                        "CORRECT! +" +
                        pointsPerCorrectSort +
                        " ECO POINTS!";
            }

            Debug.Log("Total Eco Points: " + totalEcoPoints);
        }
        else
        {
            if (sortingInstruction != null)
                sortingInstruction.text =
                    "Incorrect bin! Try again.";

            Debug.Log("Incorrect waste segregation!");
        }
    }

    void UpdateEcoPointsDisplay()
    {
        if (ecoPointsText != null)
        {
            ecoPointsText.text =
                "Eco Points: " + totalEcoPoints;
        }
    }

    void ShowCompletionScreen()
    {
        // Save the points so the Dashboard can show them
        PlayerPrefs.SetInt("EcoPoints",
            PlayerPrefs.GetInt("EcoPoints", 0) + totalEcoPoints);
        PlayerPrefs.Save();
        if (finalPointsText != null)
        {
            finalPointsText.text =
                "TOTAL ECO POINTS: " + totalEcoPoints;
        }

        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(true);

        Debug.Log("EcoQuest mission fully completed!");
    }

    public void FinishMission()
    {
        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(false);

        if (startQuizButton != null)
            startQuizButton.SetActive(true);
    }
}
