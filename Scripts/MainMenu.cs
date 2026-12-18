using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject optionsPanel;
    public GameObject levelSelectPanel;
    public GameObject creditsPanel;

    [Header("Audio")]
    public UnityEngine.Audio.AudioMixer audioMixer;

    private void Start()
    {
        // Pastikan main menu panel aktif
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
        levelSelectPanel.SetActive(false);

        if (creditsPanel != null)
            creditsPanel.SetActive(false);
    }

    public void OnPlayButton()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }

    public void OnOptionsButton()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void OnCreditsButton()
    {
        if (creditsPanel != null)
        {
            mainMenuPanel.SetActive(false);
            creditsPanel.SetActive(true);
        }
    }

    public void OnQuitButton()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    public void OnBackButton()
    {
        ShowMainMenu();
    }

    // Level select buttons
    public void OnLevel1Button()
    {
        SceneManager.LoadScene("Level1");
    }

    public void OnLevel2Button()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsLevel2Unlocked())
            SceneManager.LoadScene("Level2");
        else
            Debug.Log("Level 2 belum unlock!");
    }

    public void OnLevel3Button()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsLevel3Unlocked())
            SceneManager.LoadScene("Level3");
        else
            Debug.Log("Level 3 belum unlock!");
    }

    // Options - volume slider
    public void SetMasterVolume(float volume)
    {
        if (audioMixer != null)
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
    }
}