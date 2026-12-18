using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneDoor : MonoBehaviour
{
    [Tooltip("Name of the scene to load (must be added to Build Settings)")]
    public string sceneName;

    [Tooltip("Tag used to identify the player object")]
    public string playerTag = "Player";

    [Tooltip("Optional delay (seconds) before loading the scene")]
    public float delay = 0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other != null && other.CompareTag(playerTag))
        {
            if (delay > 0f)
            {
                StartCoroutine(LoadAfterDelay(delay));
            }
            else
            {
                LoadSceneImmediate();
            }
        }
    }

    private IEnumerator LoadAfterDelay(float t)
    {
        yield return new WaitForSeconds(t);
        LoadSceneImmediate();
    }

    private void LoadSceneImmediate()
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("SceneDoor: sceneName is empty. Please set the target scene in the inspector.");
            return;
        }

        // Make sure the scene is in Build Settings (best-effort debug message)
        SceneManager.LoadScene(sceneName);
    }
}
