using TMPro;
using UnityEngine;

public class EcoWorldMissionManager : MonoBehaviour
{
    public EcoObject[] missions;
    public EcoWorldScoreManager scoreManager;
    public GameObject educationPanel;
    public GameObject completePanel;
    public TMP_Text resultText;

    private bool shown;

    private void Start()
    {
        completePanel.SetActive(false);
    }

    private void Update()
    {
        // Wait until the student has closed the last learning panel
        if (shown || educationPanel.activeSelf) return;

        foreach (EcoObject mission in missions)
        {
            if (!mission.IsCompleted) return;
        }

        shown = true;
        resultText.text = "MISSION COMPLETED!\n\nEco Points: " +
            scoreManager.Score + "\n\nGreat job! Keep protecting the environment.";
        completePanel.SetActive(true);

        PlayerPrefs.SetInt("ActivitiesCompleted",
            PlayerPrefs.GetInt("ActivitiesCompleted", 0) + 1);
        PlayerPrefs.Save();
    }
}