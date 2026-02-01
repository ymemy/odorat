using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Video;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialogueBox;
    public TMP_Text dialogueText;
    public Button choiceAButton;
    public Button choiceBButton;
    public string[] dialogueLines;

    public VideoPlayer videoPlayer;
    private int currentLine = 0;
    private Animator animator;
    private TypeWriterText typewriter;

    void Start()
    {
        animator = dialogueBox.GetComponent<Animator>();
        typewriter = dialogueText.GetComponent<TypeWriterText>();
        choiceAButton.gameObject.SetActive(false);
        choiceBButton.gameObject.SetActive(false);
        dialogueBox.SetActive(false);

        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        ShowNextLine();
    }

    public void ShowNextLine()
    {
        if (currentLine < dialogueLines.Length)
        {
            dialogueBox.SetActive(true);
            animator.SetTrigger("Show");
            typewriter.StartTyping(dialogueLines[currentLine]);
            currentLine++;
        }
        else
        {
            dialogueBox.SetActive(false);
        }
    }
}
