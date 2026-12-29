
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WasteQuizManager : MonoBehaviour
{
    [Header("Quiz UI")]
    public GameObject quizPanel;
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public TMP_Text scoreText;

    [Header("Answer Buttons")]
    public Button[] answerButtons;

    [Header("Final Result Screen")]
    public GameObject resultPanel;
    public TMP_Text missionStatusText;
    public TMP_Text resultEcoPointsText;
    public TMP_Text resultQuizScoreText;
    public TMP_Text resultMessageText;
    public WasteSortingManager sortingManager;

    private int currentQuestion = 0;
    private int score = 0;
    private bool answered = false;

    private string[] questions =
{
        "Which bin should a plastic bottle be placed in?",
        "Which category does food waste belong to?",
        "How should a paper carton be disposed of?",
        "Which is a better alternative to disposable cups?",
        "What should you do before recycling a plastic bottle?",
        "Which bin should a used battery go in?",
        "In this game, which bin is for a used mask?",
        "Why should batteries stay out of normal waste?"
    };

    private string[,] options =
    {
        { "Blue Bin", "Green Bin", "Red Bin", "Yellow Bin" },
        { "Dry Waste", "Wet Waste", "Hazardous", "Special" },
        { "Wet Bin", "Red Bin", "Dry Paper Recycling", "Yellow Bin" },
        { "Plastic Cup", "Reusable Cup", "Paper Waste", "No Cup" },
        { "Fill it with water", "Burn it", "Empty and clean it", "Throw it anywhere" },
        { "Green Bin", "Blue Bin", "Red Bin", "Yellow Bin" },
        { "Yellow Bin", "Blue Bin", "Green Bin", "Red Bin" },
        { "Too light", "Looks untidy", "Made of paper", "Leaks chemicals" }
    };

    private int[] correctAnswers = { 0, 1, 2, 1, 2, 2, 0, 3 };

    

    void Start()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        UpdateScore();
    }

    public void StartQuiz()
    {
        currentQuestion = 0;
        score = 0;

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(true);
            button.interactable = true;
        }

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (quizPanel != null)
            quizPanel.SetActive(true);

        UpdateScore();
        ShowQuestion();
    }

    void ShowQuestion()
    {
        answered = false;

        questionText.text = questions[currentQuestion];
        feedbackText.text = "Select your answer!";

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;

            TMP_Text buttonText =
                answerButtons[i].GetComponentInChildren<TMP_Text>();

            buttonText.text = options[currentQuestion, i];

            answerButtons[i].interactable = true;
            answerButtons[i].onClick.RemoveAllListeners();

            answerButtons[i].onClick.AddListener(
                () => CheckAnswer(index)
            );
        }
    }

    void CheckAnswer(int selectedAnswer)
    {
        if (answered)
            return;

        answered = true;

        if (selectedAnswer == correctAnswers[currentQuestion])
        {
            score++;
            feedbackText.text = "CORRECT! WELL DONE!";
        }
        else
        {
            feedbackText.text =
                "INCORRECT! Correct answer: " +
                options[currentQuestion, correctAnswers[currentQuestion]];
        }

        UpdateScore();

        foreach (Button button in answerButtons)
            button.interactable = false;

        Invoke(nameof(NextQuestion), 1.5f);
    }

    void NextQuestion()
    {
        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            ShowFinalResult();
        }
    }

    void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Quiz Score: " + score + "/" + questions.Length;
    }

    void ShowFinalResult()
    {
        questionText.text = "QUIZ COMPLETED!";

        feedbackText.text =
            "Your final score: " + score + "/" + questions.Length;

        scoreText.text =
            "FINAL SCORE: " + score + "/" + questions.Length;

        foreach (Button button in answerButtons)
            button.gameObject.SetActive(false);

        if (quizPanel != null)
            quizPanel.SetActive(false);

        if (missionStatusText != null)
            missionStatusText.text = "Mission Status: Completed";

        if (resultEcoPointsText != null && sortingManager != null)
        {
            resultEcoPointsText.text =
                "Eco Points: " + sortingManager.totalEcoPoints + "/60";
        }

        if (resultQuizScoreText != null)
        {
            resultQuizScoreText.text =
                "Quiz Score: " + score + "/" + questions.Length;
        }

        if (resultMessageText != null)
        {
            resultMessageText.text =
                "THANK YOU FOR HELPING THE ENVIRONMENT!";
        }

        if (resultPanel != null)
            resultPanel.SetActive(true);
    }
}
