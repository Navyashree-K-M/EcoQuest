
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DashboardController : MonoBehaviour
{
    [Header("Dashboard UI")]
    [SerializeField] private TMP_Text ecoPointsValue;
    [SerializeField] private TMP_Text activitiesValue;
    [SerializeField] private TMP_Text levelText;

    private void Start()
    {
        UpdateDashboard();
    }

    public void UpdateDashboard()
    {
        int points = PlayerPrefs.GetInt("EcoPoints", 0);
        int activities = PlayerPrefs.GetInt("ActivitiesCompleted", 0);

        if (ecoPointsValue != null)
            ecoPointsValue.text = points.ToString();

        if (activitiesValue != null)
            activitiesValue.text = activities.ToString();

        if (levelText != null)
        {
            int level = (points / 100) + 1;
            levelText.text = "Level " + level +
                             " - Nature Explorer";
        }
    }

    public void OpenWasteSorting()
    {
        SceneManager.LoadScene("WasteSorting");
    }

    public void OpenEcoQuiz()
    {
        SceneManager.LoadScene("EcoQuiz");
    }

    public void OpenARLearning()
    {
        SceneManager.LoadScene("ARLearning");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
