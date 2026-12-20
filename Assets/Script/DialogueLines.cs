using UnityEngine;
using TMPro;

public class DialogueLines : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialogueBox;
    public TextMeshProUGUI dialogueText;

    // Reference toParent object containing the Yes and No buttons
    public GameObject quizChoiceButtons;

    //Another reference to Parent object containing the quiz answer buttons
    public GameObject quizAnswerButtons;

    [Header("Quiz Reference")]
    public QuizManager quizManager;

    [Header("Dialogue Lines")]
    [TextArea(2, 5)]
    public string[] lines;

    private int currentIndex = 0; //Index of dialogue line being played

    void Start()
    {
        // Keep dialogue hidden until the AR image is detected
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }

        // Hide the Yes and No buttons at the start
        if (quizChoiceButtons != null)
        {
            quizChoiceButtons.SetActive(false);
        }

        // Hide the quiz answer buttons at the start
        if (quizAnswerButtons != null)
        {
            quizAnswerButtons.SetActive(false);
        }
    }

    // Called when an AR image is detected
    public void StartDialogue()
    {

        if (lines.Length == 0) return;


        currentIndex = 0;

        // Display the first dialogue line
        dialogueText.text = lines[currentIndex];

 
        dialogueBox.SetActive(true);


        quizChoiceButtons.SetActive(false);
    }

    // Hides the dialogue box
    public void HideDialogue()
    {
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }
    }

    // Goes to the next line when player clicks on the box
    public void NextLine()
    {

        currentIndex++;

        // Check if there are still dialogue lines remaining
        if (currentIndex < lines.Length)
        {
            // Display the next dialogue line
            dialogueText.text = lines[currentIndex];

            // Check if this is the final dialogue line
            if (currentIndex == lines.Length - 1)
            {

                dialogueBox.SetActive(false);


                quizChoiceButtons.SetActive(true);
            }
        }
        else
        {
            // Hide the dialogue if there are no more lines
            HideDialogue();
        }
    }

    // Called when the Yes button is pressed
    public void ReadyForQuiz()
    {
        // Hide the dialogue and quiz choice buttons
        HideDialogue();
        quizChoiceButtons.SetActive(false);

        // Start the quiz
        quizManager.StartQuiz();
    }

    // Called when the No button is pressed
    public void NotReadyForQuiz()
    {
        // Hide the dialogue and quiz choice buttons
        HideDialogue();
        quizChoiceButtons.SetActive(false);
    }//May add a backwards button for users to backread
}