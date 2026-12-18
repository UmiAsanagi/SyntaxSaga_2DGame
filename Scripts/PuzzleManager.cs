using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;

    [Header("Puzzle Settings")]
    public string puzzleID = "Puzzle1";
    public BlockPickup[] correctBlockOrder; // Drag block ikut susunan betul dalam Inspector

    [Header("Order Display UI")]
    public Text orderDisplayText;          // use regular UI Text
    public TMP_Text orderDisplayTMPText;   // or TextMeshPro text
    public string emptySlotText = "Kosong";

    [Header("Snap Zones")]
    public Transform[] snapZones; // Tempat letak block

    [Header("Timer")]
    public float timeLimit = 120f; // 2 minit
    private float timeRemaining;
    private bool timerRunning = false;

    [Header("Hint")]
    public GameObject hintButton;
    private bool hintShown = false;

    [Header("Events")]
    public UnityEvent onPuzzleComplete;
    public UnityEvent onPuzzleFailed;

    private BlockPickup[] placedBlocks;
    private bool puzzleComplete = false;
    private int logicCorrectBlockCount;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        placedBlocks = new BlockPickup[snapZones.Length];
        timeRemaining = timeLimit;
        timerRunning = true;

        if (hintButton != null)
            hintButton.SetActive(false);

        if (orderDisplayText == null && orderDisplayTMPText == null)
            Debug.LogWarning("PuzzleManager: Order display Text is not assigned.");

        if (snapZones == null || snapZones.Length == 0)
            Debug.LogWarning("PuzzleManager: Snap zones array is empty. Add your snap zone transforms in the Inspector.");
        else
            Debug.Log("PuzzleManager: snapZones count = " + snapZones.Length);

        UpdateOrderDisplay();
    }

    private void UpdateOrderDisplay()
    {
        if (placedBlocks == null)
            return;

        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < placedBlocks.Length; i++)
        {
            string lineText = emptySlotText;
            if (placedBlocks[i] != null)
            {
                lineText = string.IsNullOrEmpty(placedBlocks[i].blockType)
                    ? $"Block #{placedBlocks[i].blockOrder}"
                    : placedBlocks[i].blockType;
            }

            builder.AppendLine($"{i + 1}. {lineText}");
        }

        string finalText = builder.ToString();
        Debug.Log("UpdateOrderDisplay: " + finalText.Replace("\n", " | "));

        if (orderDisplayText != null)
        {
            orderDisplayText.text = finalText;
            Debug.Log("orderDisplayText assigned: " + orderDisplayText.gameObject.activeInHierarchy + " (active)");
        }
        else
            Debug.LogWarning("orderDisplayText is NULL");

        if (orderDisplayTMPText != null)
        {
            orderDisplayTMPText.text = finalText;
            Debug.Log("orderDisplayTMPText assigned: " + orderDisplayTMPText.gameObject.activeInHierarchy + " (active)");
        }
        else
            Debug.LogWarning("orderDisplayTMPText is NULL");
    }

    private void Update()
    {
        if (timerRunning && !puzzleComplete)
        {
            timeRemaining -= Time.deltaTime;

            // Tunjuk hint selepas 2 minit
            if (timeRemaining <= 0 && !hintShown)
            {
                ShowHint();
                timerRunning = false;
            }
        }
    }

    // Dipanggil bila block diletakkan kat snap zone
    public void BlockPlaced(BlockPickup block, int snapZoneIndex)
    {
        if (snapZoneIndex >= 0 && snapZoneIndex < placedBlocks.Length)
        {
            placedBlocks[snapZoneIndex] = block;
            Debug.Log("Block diletakkan di slot " + snapZoneIndex);

            UpdateOrderDisplay();
            UpdateLogicFromPlacedBlocks();
            // Check sama ada semua slot dah diisi
            CheckIfAllPlaced();
        }
        else
        {
            Debug.LogWarning("PuzzleManager: Invalid snap zone index for placed block. Verify snapZones array and SnapZone component mapping.");
        }
    }

    public void ClearPlacedBlock(BlockPickup block)
    {
        if (block == null || placedBlocks == null)
            return;

        bool changed = false;
        for (int i = 0; i < placedBlocks.Length; i++)
        {
            if (placedBlocks[i] == block)
            {
                placedBlocks[i] = null;
                changed = true;
            }
        }

        if (changed)
        {
            UpdateOrderDisplay();
            UpdateLogicFromPlacedBlocks();
        }
    }

    private void UpdateLogicFromPlacedBlocks()
    {
        if (LogicMeter.Instance == null || correctBlockOrder == null || correctBlockOrder.Length == 0)
            return;

        int correctCount = 0;
        int slotCount = placedBlocks != null ? Mathf.Min(placedBlocks.Length, correctBlockOrder.Length) : 0;
        for (int i = 0; i < slotCount; i++)
        {
            if (IsCorrectBlockInSlot(i))
                correctCount++;
        }

        int countChange = correctCount - logicCorrectBlockCount;
        logicCorrectBlockCount = correctCount;

        float pointsPerBlock = LogicMeter.Instance.maxLogic / correctBlockOrder.Length;
        float pointsToChange = Mathf.Abs(countChange) * pointsPerBlock;
        if (countChange > 0)
            LogicMeter.Instance.IncreaseLogic(pointsToChange);
        else if (countChange < 0)
            LogicMeter.Instance.DecreaseLogic(pointsToChange);
    }

    private bool IsCorrectBlockInSlot(int index)
    {
        if (placedBlocks == null || correctBlockOrder == null ||
            index < 0 || index >= placedBlocks.Length || index >= correctBlockOrder.Length ||
            placedBlocks[index] == null || correctBlockOrder[index] == null)
        {
            return false;
        }

        return placedBlocks[index].blockType == correctBlockOrder[index].blockType
            && placedBlocks[index].blockOrder == correctBlockOrder[index].blockOrder;
    }

    private void CheckIfAllPlaced()
    {
        foreach (BlockPickup block in placedBlocks)
        {
            if (block == null) return; // Ada slot yang kosong
        }

        // Semua slot dah diisi, validate sekarang
        ValidatePuzzle();
    }

    public int GetSnapZoneIndex(SnapZone zone)
    {
        if (zone == null || snapZones == null)
            return -1;

        if (zone.zoneIndex >= 0 && zone.zoneIndex < snapZones.Length)
        {
            Transform expectedTransform = snapZones[zone.zoneIndex];
            if (expectedTransform != null &&
                (expectedTransform == zone.transform || expectedTransform.GetComponent<SnapZone>() == zone || expectedTransform.IsChildOf(zone.transform) || zone.transform.IsChildOf(expectedTransform)))
            {
                Debug.Log("PuzzleManager: Using explicit zoneIndex " + zone.zoneIndex + " for " + zone.name);
                return zone.zoneIndex;
            }
        }

        for (int i = 0; i < snapZones.Length; i++)
        {
            Transform snapZoneTransform = snapZones[i];
            if (snapZoneTransform == null)
                continue;

            if (snapZoneTransform == zone.transform
                || snapZoneTransform.IsChildOf(zone.transform)
                || zone.transform.IsChildOf(snapZoneTransform)
                || snapZoneTransform.GetComponent<SnapZone>() == zone)
            {
                return i;
            }
        }

        StringBuilder names = new StringBuilder();
        for (int i = 0; i < snapZones.Length; i++)
            names.AppendLine($"[{i}] " + (snapZones[i] != null ? snapZones[i].name : "NULL"));

        Debug.LogWarning("PuzzleManager: SnapZone index not found for " + (zone != null ? zone.name : "null") + ". Current snapZones:\n" + names.ToString());
        return -1;
    }

    public void ValidatePuzzle()
    {
        bool isCorrect = placedBlocks != null
            && correctBlockOrder != null
            && placedBlocks.Length == correctBlockOrder.Length;

        for (int i = 0; isCorrect && i < placedBlocks.Length; i++)
            isCorrect = IsCorrectBlockInSlot(i);

        if (isCorrect)
        {
            PuzzleSuccess();
        }
        else
        {
            PuzzleFailed();
        }
    }

    private void PuzzleSuccess()
    {
        puzzleComplete = true;
        timerRunning = false;
        Debug.Log("Puzzle betul! Tahniah!");

        onPuzzleComplete?.Invoke();
    }

    private void PuzzleFailed()
    {
        Debug.Log("Puzzle salah. Cuba lagi!");
        LogicMeter.Instance?.WrongAnswer();
        onPuzzleFailed?.Invoke();
    }

    public void ResetPuzzle()
    {
        for (int i = 0; i < placedBlocks.Length; i++)
        {
            placedBlocks[i] = null;
        }

        UpdateOrderDisplay();
        UpdateLogicFromPlacedBlocks();
        Debug.Log("Puzzle di-reset. Cuba lagi!");
    }

    private void ShowHint()
    {
        hintShown = true;
        if (hintButton != null)
            hintButton.SetActive(true);

        Debug.Log("Hint tunjuk! Logic Meter tidak dapat markah penuh.");
        // Kurangkan markah maksimum sebab guna hint
        LogicMeter.Instance?.DecreaseLogic(10f);
    }

    public bool IsPuzzleComplete() { return puzzleComplete; }
}