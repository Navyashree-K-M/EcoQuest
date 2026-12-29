using TMPro;
using UnityEngine;

public class ARHintUI : MonoBehaviour
{
    public TMP_Text hintText;
    public MissionManager missionManager;

    private void Update()
    {
        bool wasteVisible = FindObjectOfType<WasteItem>() != null;

        if (!missionManager.IsCompleted)
        {
            hintText.text = wasteVisible
                ? "Tap Start Mission, then tap each waste item"
                : "Move your phone slowly to find the floor";
        }
        else if (missionManager.collectedWasteNames.Count > 0)
        {
            hintText.text = FindObjectOfType<WasteBin>() != null
                ? "Choose an item, then tap the correct bin"
                : "Point at the floor to place the bins";
        }
        else
        {
            hintText.text = "";
        }
    }
}