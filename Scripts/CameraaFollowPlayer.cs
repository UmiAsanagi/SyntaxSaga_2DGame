using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public Transform player;   // Drag your Player here in Inspector
    public Vector3 offset;     // Adjust in Inspector (e.g., (0, 2, -10))
    public float smoothSpeed = 0.125f;

    [Header("Zoom Out Settings")]
    public bool useOrthographicZoom = true;
    public float normalOrthoSize = 8f;
    public float zoomedOutOrthoSize = 11f;
    public float zoomSpeed = 5f;
    public float zoomedOutYOffset = 3f;

    private Camera cam;
    private float targetSize;
    private Vector3 targetOffset;

    void Awake()
    {
        cam = GetComponent<Camera>();
        targetSize = normalOrthoSize;
        targetOffset = offset;

        if (cam != null && cam.orthographic)
        {
            cam.orthographicSize = normalOrthoSize;
        }
    }

    void Update()
    {
        if (useOrthographicZoom && cam != null && cam.orthographic)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, Time.deltaTime * zoomSpeed);
        }
    }

    public void SetZoomedOut(bool zoomOut)
    {
        if (!useOrthographicZoom)
            return;

        targetSize = zoomOut ? zoomedOutOrthoSize : normalOrthoSize;
        targetOffset = zoomOut
            ? new Vector3(offset.x, offset.y + zoomedOutYOffset, offset.z)
            : offset;
    }

    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 desiredPosition = player.position + targetOffset;
            desiredPosition.z = -10; // force camera back
            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        }
    }
}

