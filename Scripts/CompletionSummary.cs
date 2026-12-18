using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CompletionSummary : MonoBehaviour
{
    [Header("UI References")]
    public GameObject summaryPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI logicScoreText;
    public TextMeshProUGUI gradeText;
    public Slider logicSlider;

    [Header("Buttons")]
    public Button replayButton;
    public Button nextLevelButton;
    public Button mainMenuButton;

    [Header("Next Level")]
    public string nextLevelScene = "";

    private void Start()
    {
        summaryPanel.SetActive(false);
    }

    public void ShowSummary(string levelName)
    {
        summaryPanel.SetActive(true);
        Time.timeScale = 0f;

        float logicPercentage = 0f;

        if (LogicMeter.Instance != null)
            logicPercentage = LogicMeter.Instance.GetLogicPercentage();

        // Update UI
        titleText.text = levelName + " Selesai!";

        int score = Mathf.RoundToInt(logicPercentage * 100);
        logicScoreText.text = "Logic Meter: " + score + "%";

        if (logicSlider != null)
            logicSlider.value = logicPercentage;

        // Tentukan gred
        if (logicPercentage >= 0.8f)
            gradeText.text = "⭐⭐⭐ Cemerlang!";
        else if (logicPercentage >= 0.5f)
            gradeText.text = "⭐⭐ Baik!";
        else
            gradeText.text = "⭐ Cuba Lagi!";

        // Setup buttons
        replayButton.onClick.RemoveAllListeners();
        replayButton.onClick.AddListener(ReplayLevel);

        mainMenuButton.onClick.RemoveAllListeners();
        mainMenuButton.onClick.AddListener(GoToMainMenu);

        if (nextLevelButton != null)
        {
            if (nextLevelScene != "")
            {
                nextLevelButton.gameObject.SetActive(true);
                nextLevelButton.onClick.RemoveAllListeners();
                nextLevelButton.onClick.AddListener(LoadNextLevel);
            }
            else
            {
                nextLevelButton.gameObject.SetActive(false);
            }
        }
    }

    private void ReplayLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void LoadNextLevel()
    {
        Time.timeScale = 1f;
        if (nextLevelScene != "")
            SceneManager.LoadScene(nextLevelScene);
    }

    private void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}