
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MissionManager : MonoBehaviour
{
    public TMP_Text progressText;
    public TMP_Text completionText;
    public Button startButton;

    private int collected = 0;
    private bool started = false;
    private bool completed = false;

    public void StartMission()
    {
        if (started || completed) return;

        started = true;
        startButton.interactable = false;
        UpdateProgress();
    }

    public void CollectWaste()
    {
        if (!started || completed) return;

        collected++;
        UpdateProgress();

        if (collected >= 3)
        {
            completed = true;

            completionText.gameObject.SetActive(true);
            completionText.text =
                "MISSION COMPLETED!\n+50 ECO POINTS";

            Debug.Log("Mission completed! +50 Eco Points");
        }
    }

    void UpdateProgress()
    {
        progressText.text =
            "Waste Collected: " + collected + "/3";
    }
}
