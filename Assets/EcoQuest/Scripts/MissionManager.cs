
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class MissionManager : MonoBehaviour
{
    public TMP_Text progressText;
    public TMP_Text completionText;
    public Button startButton;

    [Header("Mission Settings")]
    public int targetWasteCount = 3;

    [Header("Collected Waste")]
    public List<WasteCategory> collectedWasteCategories =
        new List<WasteCategory>();

    public List<string> collectedWasteNames =
        new List<string>();

    private int collected = 0;
    private bool started = false;
    private bool completed = false;

    public bool IsCompleted
    {
        get { return completed; }
    }

    public void StartMission()
    {
        if (started || completed)
            return;

        started = true;
        // Start with an empty inventory
        collectedWasteNames.Clear();
        collectedWasteCategories.Clear();

        if (startButton != null)
            startButton.interactable = false;

        if (completionText != null)
            completionText.gameObject.SetActive(false);

        if (progressText != null)
            progressText.gameObject.SetActive(true);

        UpdateProgress();
    }

    public bool CollectWaste()
    {
        if (!started || completed)
            return false;

        collected++;
        UpdateProgress();

        if (collected >= targetWasteCount)
        {
            completed = true;

            // Hide the old mission UI.
            if (startButton != null)
                startButton.gameObject.SetActive(false);

            if (progressText != null)
                progressText.gameObject.SetActive(false);

            if (completionText != null)
                completionText.gameObject.SetActive(false);

            Debug.Log("Collection complete! Begin waste sorting.");
        }

        return true;
    }

    public bool CollectWaste(WasteItem waste)
    {
        if (waste == null)
            return false;

        bool accepted = CollectWaste();

        if (accepted)
        {
            collectedWasteCategories.Add(waste.category);
            collectedWasteNames.Add(waste.wasteName);

            Debug.Log(
                waste.wasteName +
                " added to inventory! Category: " +
                waste.category
            );
        }

        return accepted;
    }

    void UpdateProgress()
    {
        if (progressText != null)
        {
            progressText.text =
                "Waste Collected: " +
                collected + "/" + targetWasteCount;
        }
    }
}
