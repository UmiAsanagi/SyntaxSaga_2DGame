using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartSceneOnPlayerTouch : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private bool restartStarted;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryRestart(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryRestart(collision.gameObject);
    }

    private void TryRestart(GameObject other)
    {
        if (restartStarted || other == null)
            return;

        if (!other.CompareTag(playerTag) && !other.transform.root.CompareTag(playerTag))
            return;

        restartStarted = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
