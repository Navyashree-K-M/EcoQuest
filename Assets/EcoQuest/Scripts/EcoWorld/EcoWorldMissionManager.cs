using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EcoWorldMissionManager : MonoBehaviour
{
    public EcoObject[] missions;
    public EcoWorldScoreManager scoreManager;
    public GameObject educationPanel;
    public GameObject completePanel;
    public TMP_Text resultText;
    public EcoLitter[] litter;
    public Slider healthBar;

    private bool shown;

    private void Start()
    {
        completePanel.SetActive(false);
    }

    private void Update()
    {
        // Count everything that has been fixed or picked up
        int done = 0;
        foreach (EcoObject mission in missions)
            if (mission.IsCompleted) done++;
        foreach (EcoLitter item in litter)
            if (!item.gameObject.activeSelf) done++;

        int total = missions.Length + litter.Length;
        healthBar.value = (float)done / total;

        if (shown || done < total || educationPanel.activeSelf) return;

        shown = true;
        resultText.text = "ROOM IS CLEAN!\n\nEco Points: " +
            scoreManager.Score + "\n\nGreat job! Keep protecting the environment.";
        completePanel.SetActive(true);

        PlayerPrefs.SetInt("ActivitiesCompleted",
            PlayerPrefs.GetInt("ActivitiesCompleted", 0) + 1);
        PlayerPrefs.Save();
    }
}