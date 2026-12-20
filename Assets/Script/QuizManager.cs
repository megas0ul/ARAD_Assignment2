using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [System.Serializable] //AI was used to teach me how to do questions without using too many repeated lines
    public class Question
    {
        [TextArea(2, 5)]
        public string questionText;

        public string[] options = new string[4];

        // Index of the correct answer (0-3)
        public int correctAnswer;
    }

    [Header("UI References")]
    public GameObject quizPanel;
    public GameObject resultPanel;

    public TextMeshProUGUI questionText;
    public TextMeshProUGUI questionNumberText;
    public TextMeshProUGUI scoreText;

    public Button[] optionButtons;
    public TextMeshProUGUI[] optionTexts;

    [Header("Quiz Questions")]
    public Question[] questions;

    private int currentQuestion = 0;
    private int score = 0;

    void Start()
    {
        quizPanel.SetActive(false);
        resultPanel.SetActive(false);
    }

    public void StartQuiz()
    {
        currentQuestion = 0;
        score = 0;

        quizPanel.SetActive(true);
        resultPanel.SetActive(false);

        DisplayQuestion();
    }

    void DisplayQuestion()
    {
        Question q = questions[currentQuestion];

        questionNumberText.text =
            "Question " + (currentQuestion + 1) + " / " + questions.Length;

        questionText.text = q.questionText;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionTexts[i].text = q.options[i];

            optionButtons[i].onClick.RemoveAllListeners();

            int selectedIndex = i;

            optionButtons[i].onClick.AddListener(
                () => SelectAnswer(selectedIndex)
            );
        }
    }

    void SelectAnswer(int selectedIndex)
    {
        if (selectedIndex == questions[currentQuestion].correctAnswer)
        {
            score++;
        }

        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            DisplayQuestion();
        }
        else
        {
            ShowResults();
        }
    }

    void ShowResults()
    {
        quizPanel.SetActive(false);
        resultPanel.SetActive(true);

        scoreText.text = "You scored " + score +
                         " / " + questions.Length + "!";
    }
}