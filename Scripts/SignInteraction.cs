using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

public class SignInteraction : MonoBehaviour
{
    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    public float interactionRange = 2f;
    public GameObject interactPrompt;
    public string promptMessage = "Tekan E untuk tonton video";

    [Header("Video Panel")]
    public GameObject videoPanel;
    public VideoPlayer videoPlayer;
    public bool pauseGameWhenVideoOpen = false;
    public KeyCode closeKey = KeyCode.Escape;

    private Transform player;
    private bool playerInRange = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
            SetPromptText(promptMessage);
        }

        if (videoPanel != null)
            videoPanel.SetActive(false);

        if (videoPlayer == null && videoPanel != null)
            videoPlayer = videoPanel.GetComponentInChildren<VideoPlayer>();

        // Auto-configure VideoPlayer -> RawImage if possible so video is visible
        if (videoPlayer != null && videoPanel != null)
        {
            // Find a RawImage in the video panel to display the video
            RawImage raw = videoPanel.GetComponentInChildren<RawImage>();
            if (raw != null)
            {
                // Ensure render mode is RenderTexture
                videoPlayer.renderMode = VideoRenderMode.RenderTexture;

                // Create a RenderTexture if none assigned
                if (videoPlayer.targetTexture == null)
                {
                    // If clip provides valid width/height, use them; otherwise prepare video and create RT after prepare
                    if (videoPlayer.clip != null && videoPlayer.clip.width > 0 && videoPlayer.clip.height > 0)
                    {
                        int w = (int)videoPlayer.clip.width;
                        int h = (int)videoPlayer.clip.height;
                        RenderTexture rt = new RenderTexture(w, h, 0);
                        rt.name = gameObject.name + "_VideoRT";
                        videoPlayer.targetTexture = rt;
                    }
                    else
                    {
                        // Create RT after the VideoPlayer has prepared so we can use the actual texture size
                        videoPlayer.prepareCompleted += OnVideoPrepared;
                        videoPlayer.Prepare();
                    }
                }

                // Assign RenderTexture to RawImage so it becomes visible
                raw.texture = videoPlayer.targetTexture;
            }
        }
    }

    private void Update()
    {
        if (player == null)
            return;

        playerInRange = Vector2.Distance(transform.position, player.position) <= interactionRange;

        if (interactPrompt != null)
            interactPrompt.SetActive(playerInRange && (videoPanel == null || !videoPanel.activeSelf));

        if (playerInRange && Input.GetKeyDown(interactKey))
            ShowVideo();

        if (videoPanel != null && videoPanel.activeSelf && Input.GetKeyDown(closeKey))
            HideVideo();
    }

    private void ShowVideo()
    {
        if (videoPanel != null)
            videoPanel.SetActive(true);

        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.Play();
        }

        if (pauseGameWhenVideoOpen)
            Time.timeScale = 0f;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    private void HideVideo()
    {
        if (videoPanel != null)
            videoPanel.SetActive(false);

        if (videoPlayer != null)
            videoPlayer.Pause();

        if (pauseGameWhenVideoOpen)
            Time.timeScale = 1f;
    }

    private void SetPromptText(string message)
    {
        var text = interactPrompt.GetComponent<UnityEngine.UI.Text>();
        if (text != null)
        {
            text.text = message;
            return;
        }

        var tmpText = interactPrompt.GetComponent<TMPro.TMP_Text>();
        if (tmpText != null)
            tmpText.text = message;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }

    private void OnVideoPrepared(VideoPlayer source)
    {
        // Create RenderTexture using prepared video texture size
        int w = 1920;
        int h = 1080;
        if (source.texture != null)
        {
            w = source.texture.width > 0 ? source.texture.width : w;
            h = source.texture.height > 0 ? source.texture.height : h;
        }

        RenderTexture rt = new RenderTexture(w, h, 0);
        rt.name = gameObject.name + "_VideoRT";
        source.targetTexture = rt;

        // Assign to RawImage if present
        if (videoPanel != null)
        {
            RawImage raw = videoPanel.GetComponentInChildren<RawImage>();
            if (raw != null)
                raw.texture = source.targetTexture;
        }

        source.prepareCompleted -= OnVideoPrepared;
    }
}
