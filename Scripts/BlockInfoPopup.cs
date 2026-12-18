using UnityEngine;
using UnityEngine.UI;

public class BlockInfoPopup : MonoBehaviour
{
    public static BlockInfoPopup Instance { get; private set; }

    [Header("UI References")]
    public GameObject popupPanel;
    public Text popupText;
    public Vector3 popupPanelScale = Vector3.one;
    private Canvas canvas;
    private RectTransform canvasRectTransform;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        canvas = GetComponentInParent<Canvas>();
        canvasRectTransform = GetComponent<RectTransform>();

        Debug.Log($"[BlockInfoPopup] Awake: canvas={(canvas != null ? canvas.name : "TIADA")}, panel={(popupPanel != null ? popupPanel.name : "TIADA")}, text={(popupText != null ? popupText.name : "TIADA")}", this);

        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
            popupPanel.transform.localScale = popupPanelScale;
        }
    }

    public void Show(string message)
    {
        if (popupPanel == null || popupText == null)
        {
            Debug.LogError($"[BlockInfoPopup] Show gagal: popupPanel={(popupPanel != null)}, popupText={(popupText != null)}.", this);
            return;
        }

        popupText.text = message;
        popupPanel.SetActive(true);
        Debug.Log($"[BlockInfoPopup] Show berjaya: '{message}', panel aktif={popupPanel.activeInHierarchy}.", this);
    }

    public void Hide()
    {
        if (popupPanel == null)
        {
            Debug.LogError("[BlockInfoPopup] Hide gagal: popupPanel tiada.", this);
            return;
        }

        popupPanel.SetActive(false);
        Debug.Log("[BlockInfoPopup] Hide dipanggil.", this);
    }

    public void SetPosition(Vector3 worldPosition)
    {
        if (canvasRectTransform != null)
        {
            canvasRectTransform.position = worldPosition;
            Debug.Log($"[BlockInfoPopup] Posisi popup ditetapkan: {worldPosition}.", this);
        }
        else
        {
            Debug.LogError("[BlockInfoPopup] RectTransform popup tiada.", this);
        }
    }
}
