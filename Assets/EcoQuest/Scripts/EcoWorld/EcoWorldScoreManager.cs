using TMPro;
using UnityEngine;

// Put this on an empty GameObject called "GameManager".
public class EcoWorldScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;

    public int Score { get; private set; }

    private void Start()
    {
        UpdateText();
    }

    public void AddPoints(int amount)
    {
        Score += amount;
        UpdateText();

        // Add to the saved total that your Dashboard scene reads.
        PlayerPrefs.SetInt("EcoPoints", PlayerPrefs.GetInt("EcoPoints", 0) + amount);
        PlayerPrefs.Save();
    }

    private void UpdateText()
    {
        scoreText.text = "Eco Points: " + Score;
    }
}
