using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public Text dialogueText;
    public Button nextButton;
    public Button doneButton;

    private string[] currentLines;
    private int currentLineIndex;
    private string currentNpcName;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        EnsureDialogueUI();
        HideDialogue();
    }

    public void StartDialogue(string npcName, string[] lines)
    {
        if (lines == null || lines.Length == 0)
        {
            HideDialogue();
            return;
        }

        currentNpcName = npcName;
        currentLines = lines;
        currentLineIndex = 0;
        EnsureDialogueUI();
        ShowCurrentLine();
    }

    public void ShowChoices(string question, string[] choiceTexts, System.Action[] actions)
    {
        Debug.Log($"ShowChoices: {question} ({choiceTexts.Length} options)");
        EnsureDialogueUI();
        dialogueText.text = question;
        nextButton.gameObject.SetActive(false);
        doneButton.gameObject.SetActive(true);
        doneButton.GetComponentInChildren<Text>().text = "Close";
        dialoguePanel.SetActive(true);
    }

    private void EnsureDialogueUI()
    {
        if (dialoguePanel != null && dialogueText != null && nextButton != null && doneButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(ShowNextLine);

            doneButton.onClick.RemoveAllListeners();
            doneButton.onClick.AddListener(HideDialogue);

            return;
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("DialogueCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        if (dialoguePanel == null)
        {
            dialoguePanel = new GameObject("DialoguePanel");
            dialoguePanel.transform.SetParent(canvas.transform, false);

            var panelRect = dialoguePanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.2f);
            panelRect.anchorMax = new Vector2(0.5f, 0.2f);
            panelRect.sizeDelta = new Vector2(500f, 160f);
            panelRect.anchoredPosition = Vector2.zero;

            var panelImage = dialoguePanel.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.8f);
        }

        if (dialogueText == null)
        {
            GameObject textObj = new GameObject("DialogueText");
            textObj.transform.SetParent(dialoguePanel.transform, false);
            textObj.AddComponent<RectTransform>();
            dialogueText = textObj.AddComponent<Text>();
            dialogueText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            dialogueText.fontSize = 24;
            dialogueText.color = Color.white;
            dialogueText.alignment = TextAnchor.UpperLeft;
            dialogueText.resizeTextForBestFit = false;
            dialogueText.horizontalOverflow = HorizontalWrapMode.Wrap;
            dialogueText.verticalOverflow = VerticalWrapMode.Overflow;
            dialogueText.supportRichText = true;

            var textRect = dialogueText.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            textRect.offsetMin = new Vector2(20f, 70f);
            textRect.offsetMax = new Vector2(-20f, -20f);
        }
        else
        {
            dialogueText.horizontalOverflow = HorizontalWrapMode.Wrap;
            dialogueText.verticalOverflow = VerticalWrapMode.Overflow;
            dialogueText.supportRichText = true;
        }

        if (nextButton == null)
        {
            GameObject nextObj = new GameObject("NextButton");
            nextObj.transform.SetParent(dialoguePanel.transform, false);
            nextObj.AddComponent<RectTransform>();
            nextButton = nextObj.AddComponent<Button>();

            var nextRect = nextButton.GetComponent<RectTransform>();
            nextRect.anchorMin = new Vector2(0.5f, 0f);
            nextRect.anchorMax = new Vector2(0.5f, 0f);
            nextRect.sizeDelta = new Vector2(100f, 40f);
            nextRect.anchoredPosition = new Vector2(-60f, 20f);

            var nextImage = nextObj.AddComponent<Image>();
            nextImage.color = Color.green;
            nextButton.targetGraphic = nextImage;

            var nextTextObj = new GameObject("Text");
            nextTextObj.transform.SetParent(nextObj.transform, false);
            var nextText = nextTextObj.AddComponent<Text>();
            nextText.text = "Next";
            nextText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            nextText.fontSize = 20;
            nextText.alignment = TextAnchor.MiddleCenter;
            nextText.color = Color.white;

            nextButton.onClick.AddListener(ShowNextLine);
        }

        if (doneButton == null)
        {
            GameObject doneObj = new GameObject("DoneButton");
            doneObj.transform.SetParent(dialoguePanel.transform, false);
            doneObj.AddComponent<RectTransform>();
            doneButton = doneObj.AddComponent<Button>();

            var doneRect = doneButton.GetComponent<RectTransform>();
            doneRect.anchorMin = new Vector2(0.5f, 0f);
            doneRect.anchorMax = new Vector2(0.5f, 0f);
            doneRect.sizeDelta = new Vector2(100f, 40f);
            doneRect.anchoredPosition = new Vector2(60f, 20f);

            var doneImage = doneObj.AddComponent<Image>();
            doneImage.color = Color.blue;
            doneButton.targetGraphic = doneImage;

            var doneTextObj = new GameObject("Text");
            doneTextObj.transform.SetParent(doneObj.transform, false);
            var doneText = doneTextObj.AddComponent<Text>();
            doneText.text = "Done";
            doneText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            doneText.fontSize = 20;
            doneText.alignment = TextAnchor.MiddleCenter;
            doneText.color = Color.white;

            doneButton.onClick.AddListener(HideDialogue);
        }
    }

    private void ShowCurrentLine()
    {
        if (currentLines == null || currentLines.Length == 0)
        {
            HideDialogue();
            return;
        }

        dialoguePanel.SetActive(true);
        dialogueText.text = currentNpcName + ": " + currentLines[currentLineIndex];

        bool isLastLine = currentLineIndex >= currentLines.Length - 1;
        nextButton.gameObject.SetActive(!isLastLine);
        doneButton.gameObject.SetActive(isLastLine);
    }

    public void ShowNextLine()
    {
        if (currentLines == null || currentLines.Length == 0)
        {
            HideDialogue();
            return;
        }

        currentLineIndex++;
        if (currentLineIndex >= currentLines.Length)
        {
            HideDialogue();
            return;
        }

        ShowCurrentLine();
    }

    public void HideDialogue()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}
