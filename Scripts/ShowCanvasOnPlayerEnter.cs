using System.Collections.Generic;
using UnityEngine;

public class ShowCanvasOnPlayerEnter : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private string playerTag = "Robot";
    [SerializeField] private CameraFollowPlayer cameraFollowPlayer;

    private readonly HashSet<Collider2D> playerColliders = new HashSet<Collider2D>();

    private void Start()
    {
        if (canvas != null)
            canvas.SetActive(false);

        if (cameraFollowPlayer == null)
            Debug.LogWarning("ShowCanvasOnPlayerEnter: Camera Follow Player belum di-assign.", this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsPlayer(other))
        {
            playerColliders.Add(other);
            SetCanvasVisible(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other))
        {
            playerColliders.Remove(other);
            if (playerColliders.Count == 0)
                SetCanvasVisible(false);
        }
    }

    private bool IsPlayer(Collider2D other)
    {
        return other.CompareTag(playerTag) || other.transform.root.CompareTag(playerTag);
    }

    private void SetCanvasVisible(bool visible)
    {
        if (canvas != null)
            canvas.SetActive(visible);
        else
            Debug.LogWarning("ShowCanvasOnPlayerEnter: Canvas belum di-assign.", this);

        if (cameraFollowPlayer != null)
            cameraFollowPlayer.SetZoomedOut(visible);
    }
}
