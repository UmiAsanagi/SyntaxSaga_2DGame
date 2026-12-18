using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("NPC Settings")]
    public string npcName = "Carl";
    public float interactionRange = 2f;

    [Header("Dialogue Lines")]
    [TextArea(2, 5)]
    public string[] dialogueLines;

    [Header("Quest Dialogue (ada choices)")]
    public bool hasChoices = false;
    public string questQuestion = "";
    public string[] choiceTexts;

    [Header("Visual")]
    public GameObject interactPrompt; // UI "Tekan E untuk bercakap"

    private Transform player;
    private bool playerInRange = false;
    private bool hasSpoken = false;
    private bool dialogueActive = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    private void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        playerInRange = distance <= interactionRange;

        // Tunjuk prompt kalau player dekat
        if (interactPrompt != null)
            interactPrompt.SetActive(playerInRange && !dialogueActive);

        if (playerInRange && !dialogueActive)
        {
            TalkToNPC();
        }

        if (!playerInRange && dialogueActive)
        {
            dialogueActive = false;
            if (DialogueManager.Instance != null)
                DialogueManager.Instance.HideDialogue();
        }
    }

    private void TalkToNPC()
    {
        if (DialogueManager.Instance == null) return;

        dialogueActive = true;

        if (hasChoices && !hasSpoken)
        {
            // Dialogue dengan pilihan
            System.Action[] actions = new System.Action[]
            {
                () => OnChoiceSelected(0),
                () => OnChoiceSelected(1),
            };

            DialogueManager.Instance.ShowChoices(questQuestion, choiceTexts, actions);
        }
        else
        {
            // Dialogue biasa
            DialogueManager.Instance.StartDialogue(npcName, dialogueLines);
        }

        hasSpoken = true;
    }

    private void OnChoiceSelected(int choiceIndex)
    {
        Debug.Log("Player pilih choice: " + choiceIndex);

        if (choiceIndex == 0) // Jawapan betul
        {
            string[] correctResponse = { "Betul sekali! Awak faham konsep ini dengan baik." };
            DialogueManager.Instance.StartDialogue(npcName, correctResponse);
            LogicMeter.Instance?.CorrectAnswer();
        }
        else // Jawapan salah
        {
            string[] wrongResponse = { "Hmm, tidak tepat. Cuba fikirkan semula..." };
            DialogueManager.Instance.StartDialogue(npcName, wrongResponse);
            LogicMeter.Instance?.WrongAnswer();
        }
    }

    // Tunjuk gizmo dalam editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}