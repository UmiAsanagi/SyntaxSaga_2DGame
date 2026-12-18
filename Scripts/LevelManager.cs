using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Level Names - Kena sama dengan Scene name dalam Build Settings")]
    public string mainMenuScene = "MainMenu";
    public string level1Scene = "Level1";
    public string level2Scene = "Level2";
    public string level3Scene = "Level3";

    // Simpan progress player
    private bool level1Completed = false;
    private bool level2Completed = false;
    private bool level3Completed = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadLevel1()
    {
        SceneManager.LoadScene(level1Scene);
    }

    public void LoadLevel2()
    {
        // Level 2 hanya boleh dimainkan kalau Level 1 dah selesai
        if (level1Completed)
            SceneManager.LoadScene(level2Scene);
        else
            Debug.Log("Kena selesaikan Level 1 dulu!");
    }

    public void LoadLevel3()
    {
        if (level2Completed)
            SceneManager.LoadScene(level3Scene);
        else
            Debug.Log("Kena selesaikan Level 2 dulu!");
    }

    public void CompleteLevel1()
    {
        level1Completed = true;
        Debug.Log("Level 1 Selesai!");
    }

    public void CompleteLevel2()
    {
        level2Completed = true;
        Debug.Log("Level 2 Selesai!");
    }

    public void CompleteLevel3()
    {
        level3Completed = true;
        Debug.Log("Level 3 Selesai! Tahniah, semua level selesai!");
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }

    // Check sama ada level dah unlock
    public bool IsLevel2Unlocked() { return level1Completed; }
    public bool IsLevel3Unlocked() { return level2Completed; }
}