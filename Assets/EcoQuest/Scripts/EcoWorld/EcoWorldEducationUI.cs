using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Put this on the Canvas (NOT on the panel, because the panel gets hidden).
public class EcoWorldEducationUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text bodyText;
    public Button buttonA;
    public Button buttonB;
    public Button closeButton;

    private EcoObject current;

    private void Start()
    {
        buttonA.onClick.AddListener(() => Choose(buttonA));
        buttonB.onClick.AddListener(() => Choose(buttonB));
        closeButton.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    private Button correctButton;

    public void Show(EcoObject ecoObject)
    {
        current = ecoObject;
        titleText.text = ecoObject.objectName;
        bodyText.text = ecoObject.problem + "\n\nWhat should you do?";

        // Randomly place the correct answer so students cannot just guess "A".
        correctButton = Random.value < 0.5f ? buttonA : buttonB;
        Button wrongButton = correctButton == buttonA ? buttonB : buttonA;

        correctButton.GetComponentInChildren<TMP_Text>().text = ecoObject.correctAction;
        wrongButton.GetComponentInChildren<TMP_Text>().text = ecoObject.wrongAction;

        buttonA.gameObject.SetActive(true);
        buttonB.gameObject.SetActive(true);
        panel.SetActive(true);
    }

    private void Choose(Button chosen)
    {
        if (chosen == correctButton)
        {
            current.Complete();
            bodyText.text = "Correct! +" + current.points + " Eco Points\n\n" + current.benefit;
            buttonA.gameObject.SetActive(false);
            buttonB.gameObject.SetActive(false);
        }
        else
        {
            bodyText.text = "Not quite. " + current.problem + "\n\nTry again.";
        }
    }
    public void ShowMessage(string title, string message)
    {
        titleText.text = title;
        bodyText.text = message;
        buttonA.gameObject.SetActive(false);
        buttonB.gameObject.SetActive(false);
        panel.SetActive(true);
    }
}
