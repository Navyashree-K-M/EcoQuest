
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WasteEducationUI : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject educationPanel;
    public TMP_Text educationTitle;
    public TMP_Text educationContent;
    public Button closeButton;

    void Start()
    {
        if (educationPanel != null)
            educationPanel.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseEducation);
        }
    }

    public void ShowEducation(string itemName, WasteCategory category)
    {
        if (educationPanel == null)
            return;

        educationPanel.SetActive(true);

        if (educationTitle != null)
            educationTitle.text = itemName;

        if (educationContent == null)
            return;

        switch (itemName)
        {
            case "Plastic Bottle":
                educationContent.text =
                    "MATERIAL: PLASTIC\n\n" +
                    "ENVIRONMENTAL IMPACT:\n" +
                    "Plastic bottles can remain in the environment " +
                    "for a very long time. They can break into tiny " +
                    "plastic particles and pollute soil and water.\n\n" +
                    "CORRECT DISPOSAL:\n" +
                    "Empty the bottle and keep it clean. Place it " +
                    "in the appropriate dry recyclable waste bin.\n\n" +
                    "ECO TIP:\n" +
                    "Use a reusable water bottle whenever possible.";
                break;

            case "Food Waste":
                educationContent.text =
                    "MATERIAL: ORGANIC WASTE\n\n" +
                    "ENVIRONMENTAL IMPACT:\n" +
                    "Food thrown into landfills can produce methane, " +
                    "a greenhouse gas that contributes to climate change.\n\n" +
                    "CORRECT DISPOSAL:\n" +
                    "Separate leftover food from packaging. " +
                    "Put suitable food scraps in the wet waste bin " +
                    "or compost them.\n\n" +
                    "ECO TIP:\n" +
                    "Avoid food waste by taking only what you need.";
                break;

            case "Paper Carton":
                educationContent.text =
                    "MATERIAL: PAPER / CARDBOARD\n\n" +
                    "ENVIRONMENTAL IMPACT:\n" +
                    "Paper production uses trees, water and energy. " +
                    "Discarded paper increases waste.\n\n" +
                    "CORRECT DISPOSAL:\n" +
                    "Keep paper and cardboard clean and dry. " +
                    "Reuse them or place them in the appropriate " +
                    "dry paper recycling collection.\n\n" +
                    "ECO TIP:\n" +
                    "Use both sides of paper before recycling it.";
                break;

            case "Disposable Cup":
                educationContent.text =
                    "MATERIAL: DISPOSABLE CUP AND STRAW\n\n" +
                    "ENVIRONMENTAL IMPACT:\n" +
                    "Single-use cups and straws create extra waste. " +
                    "Some cups contain plastic linings that make " +
                    "recycling difficult.\n\n" +
                    "CORRECT DISPOSAL:\n" +
                    "Check the cup material and local recycling rules. " +
                    "Separate the straw and cup when possible. " +
                    "Do not assume every disposable cup is recyclable.\n\n" +
                    "ECO TIP:\n" +
                    "Choose reusable cups and straws instead.";
                break;
            case "Battery":
                educationContent.text =
                    "MATERIAL: METALS AND CHEMICALS\n\n" +
                    "ENVIRONMENTAL IMPACT:\n" +
                    "Thrown-away batteries can leak harmful chemicals " +
                    "into soil and water.\n\n" +
                    "CORRECT DISPOSAL:\n" +
                    "Keep batteries separate. Put them in the hazardous " +
                    "waste bin or give them to an e-waste collection point.\n\n" +
                    "ECO TIP:\n" +
                    "Use rechargeable batteries where possible.";
                break;

            case "Used Mask":
                educationContent.text =
                    "MATERIAL: MIXED FIBRES AND PLASTIC\n\n" +
                    "ENVIRONMENTAL IMPACT:\n" +
                    "Littered masks can spread germs, trap animals " +
                    "and break into microplastics.\n\n" +
                    "CORRECT DISPOSAL:\n" +
                    "Wrap it in paper and put it in the special waste bin. " +
                    "Never recycle it.\n\n" +
                    "ECO TIP:\n" +
                    "Wash your hands after throwing it away.";
                break;

            default:
                educationContent.text =
                    "WASTE CATEGORY: " + category +
                    "\n\nSeparate waste correctly and help " +
                    "protect the environment.";
                break;
        }
    }

    public void CloseEducation()
    {
        if (educationPanel != null)
            educationPanel.SetActive(false);
    }
}
