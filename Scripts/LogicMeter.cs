using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LogicMeter : MonoBehaviour
{
    public static LogicMeter Instance;

    [Header("Logic Meter Settings")]
    public float maxLogic = 100f;
    public float currentLogic;

    [Header("UI References")]
    public Slider logicSlider;
    public Image fillImage;
    public Color highColor = Color.green;
    public Color midColor = Color.yellow;
    public Color lowColor = Color.red;

    [Header("Completion Condition")]
    public GameObject pathToEnable;
    public GameObject particleToActivate;
    public bool isFinished = false;

    [Header("Points")]
    public float correctPoints = 20f;
    public float wrongPoints = 10f;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        if (particleToActivate != null)
            particleToActivate.SetActive(false);

        if (logicSlider != null)
            logicSlider.interactable = false;
    }

    private void Start()
    {
        // Start empty so increases are visible when player adds logic
        currentLogic = 0f;
        UpdateUI();

        if (currentLogic >= maxLogic)
        {
            isFinished = true;
            HandleFinishedCondition();
        }
    }

    public void IncreaseLogic(float amount)
    {
        currentLogic += amount;
        currentLogic = Mathf.Clamp(currentLogic, 0f, maxLogic);
        UpdateUI();

        Debug.Log("Logic increased! Current: " + currentLogic + ". Called by: " + GetCallerName());

        if (currentLogic >= maxLogic && !isFinished)
        {
            isFinished = true;
            HandleFinishedCondition();
        }
    }

    public void DecreaseLogic(float amount)
    {
        currentLogic -= amount;
        currentLogic = Mathf.Clamp(currentLogic, 0f, maxLogic);
        UpdateUI();
        Debug.Log("Logic decreased! Current: " + currentLogic);

        if (currentLogic <= 0)
        {
            Debug.Log("Logic Meter empty!");
            // boleh tambah game over atau retry di sini
        }

        if (isFinished && currentLogic < maxLogic)
        {
            isFinished = false;
            if (pathToEnable != null)
                pathToEnable.SetActive(false);
            if (particleToActivate != null)
                particleToActivate.SetActive(false);

            Debug.Log("Finished condition reset because logic meter dropped below full.");
        }
    }

    public void RemoveLogic(float amount)
    {
        DecreaseLogic(amount);
    }

    public void CorrectAnswer()
    {
        float pointsToAdd = correctPoints > 0f ? correctPoints : maxLogic / 5f;
        IncreaseLogic(pointsToAdd);
    }

    public void WrongAnswer()
    {
        // Wrong block placement should not reduce the logic meter for this puzzle flow.
        // Keep this method available for other interactions if needed, but do not penalize here.
    }

    private string GetCallerName()
    {
        System.Diagnostics.StackTrace stackTrace = new System.Diagnostics.StackTrace();
        if (stackTrace.FrameCount > 2)
        {
            var frame = stackTrace.GetFrame(2);
            if (frame != null && frame.GetMethod() != null)
                return frame.GetMethod().DeclaringType.Name + "." + frame.GetMethod().Name;
        }
        return "Unknown";
    }

    private void UpdateUI()
    {
        if (logicSlider != null)
            logicSlider.value = currentLogic / maxLogic;

        // Tukar warna berdasarkan nilai
        if (fillImage != null)
        {
            float percentage = currentLogic / maxLogic;

            if (percentage > 0.6f)
                fillImage.color = highColor;
            else if (percentage > 0.3f)
                fillImage.color = midColor;
            else
                fillImage.color = lowColor;
        }
    }

    private void HandleFinishedCondition()
    {
        if (particleToActivate != null)
            particleToActivate.SetActive(true);

        if (pathToEnable != null)
        {
            pathToEnable.SetActive(true);
            Debug.Log("Finished! Path enabled for player.");
        }
        else
        {
            Debug.LogWarning("Logic meter is full, but no path object has been assigned to enable.");
        }
    }

    public float GetLogicPercentage()
    {
        return currentLogic / maxLogic;
    }
}