
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class WasteInventoryUI : MonoBehaviour
{
    [Header("References")]
    public MissionManager missionManager;
    public GameObject inventoryPanel;
    public Transform itemContainer;
    public GameObject wasteItemButtonPrefab;
    public TMP_Text sortingInstruction;
    public WasteEducationUI educationUI;

    [Header("Button Colors")]
    public Color normalColor = new Color32(190, 220, 195, 255);
    public Color selectedColor = new Color32(65, 145, 90, 255);

    private bool inventoryDisplayed = false;

    public int SelectedWasteIndex { get; private set; } = -1;

    private readonly List<Button> generatedButtons =
        new List<Button>();

    void Start()
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);
    }

    void Update()
    {
        if (inventoryDisplayed || missionManager == null)
            return;

        if (missionManager.IsCompleted)
            ShowInventory();
    }

    public void ShowInventory()
    {
        if (inventoryDisplayed)
            return;

        if (missionManager == null ||
            inventoryPanel == null ||
            itemContainer == null ||
            wasteItemButtonPrefab == null)
        {
            Debug.LogError("WasteInventoryUI: Assign all references!");
            return;
        }

        inventoryPanel.SetActive(true);
        inventoryDisplayed = true;

        RefreshInventory();
    }

    void CreateInventoryButtons()
    {
        for (int i = 0; i < missionManager.collectedWasteNames.Count; i++)
        {
            int index = i;

            GameObject newButton = Instantiate(
                wasteItemButtonPrefab,
                itemContainer
            );

            Button button = newButton.GetComponent<Button>();

            TMP_Text buttonText =
                newButton.GetComponentInChildren<TMP_Text>();

            if (button == null || buttonText == null)
            {
                Debug.LogError(
                    "WasteItemButton needs Button and TMP Text components!"
                );

                Destroy(newButton);
                continue;
            }

            buttonText.text =
                missionManager.collectedWasteNames[index];

            if (button.image != null)
                button.image.color = normalColor;

            button.onClick.AddListener(
                () => SelectWaste(index)
            );

            generatedButtons.Add(button);
        }
    }

    public void SelectWaste(int index)
    {
        if (missionManager == null ||
            index < 0 ||
            index >= missionManager.collectedWasteNames.Count)
            return;

        SelectedWasteIndex = index;

        for (int i = 0; i < generatedButtons.Count; i++)
        {
            Button button = generatedButtons[i];

            if (button != null && button.image != null)
            {
                button.image.color =
                    (i == index) ? selectedColor : normalColor;
            }
        }

        string itemName =
            missionManager.collectedWasteNames[index];

        WasteCategory category =
            missionManager.collectedWasteCategories[index];

        if (sortingInstruction != null)
        {
            sortingInstruction.text =
                "Selected: " + itemName +
                "\nTap the correct recycling bin!";
        }

        // Open educational information for the selected item.
        if (educationUI != null)
        {
            educationUI.ShowEducation(itemName, category);
        }
        else
        {
            Debug.LogWarning(
                "WasteInventoryUI: Education UI is not assigned!"
            );
        }

        Debug.Log(
            "Selected: " + itemName +
            " | Category: " + category
        );
    }

    public void ResetSelection()
    {
        SelectedWasteIndex = -1;

        foreach (Button button in generatedButtons)
        {
            if (button != null && button.image != null)
                button.image.color = normalColor;
        }
    }

    public void RefreshInventory()
    {
        if (missionManager == null ||
            itemContainer == null ||
            wasteItemButtonPrefab == null)
            return;

        foreach (Button button in generatedButtons)
        {
            if (button != null)
                Destroy(button.gameObject);
        }

        generatedButtons.Clear();
        SelectedWasteIndex = -1;

        if (missionManager.collectedWasteNames.Count == 0)
        {
            if (sortingInstruction != null)
                sortingInstruction.text = "ALL WASTE SORTED!\nGREAT JOB!";

            return;
        }

        CreateInventoryButtons();

        if (sortingInstruction != null)
            sortingInstruction.text = "Select a waste item to learn about it.";
    }
}
