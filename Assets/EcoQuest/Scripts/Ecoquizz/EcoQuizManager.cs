using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EcoQuizManager : MonoBehaviour
{
    public TMP_Text questionText;
    public Button[] answerButtons;

    private string[] questions =
    {
        "What should you do when a tap is not in use?",
        "Which is the best way to save electricity?",
        "Which bottle is more sustainable?"
    };
    private string[,] options =
    {
        { "Leave it running", "Turn it off", "Open it fully" },
        { "Keep lights on all day", "Use natural daylight", "Leave appliances running" },
        { "Reusable bottle", "Single-use bottle", "Disposable cup" }
    };
    private int[] answers = { 1, 1, 0 };

    private int current, correct;

    private void Start()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].onClick.AddListener(() => Answer(index));
        }
        ShowQuestion();
    }

    private void ShowQuestion()
    {
        questionText.text = questions[current];
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].interactable = true;
            answerButtons[i].GetComponentInChildren<TMP_Text>().text = options[current, i];
        }
    }

    private void Answer(int choice)
    {
        foreach (Button button in answerButtons) button.interactable = false;

        if (choice == answers[current])
        {
            correct++;
            questionText.text = "Correct! +10 Eco Points";
            PlayerPrefs.SetInt("EcoPoints", PlayerPrefs.GetInt("EcoPoints", 0) + 10);
            PlayerPrefs.Save();
        }
        else
        {
            questionText.text = "Not quite. Answer: " + options[current, answers[current]];
        }
        Invoke(nameof(Next), 2f);
    }

    private void Next()
    {
        current++;
        if (current < questions.Length)
        {
            ShowQuestion();
            return;
        }

        questionText.text = "Quiz Score: " + correct + "/" + questions.Length;
        foreach (Button button in answerButtons) button.gameObject.SetActive(false);
    }
}