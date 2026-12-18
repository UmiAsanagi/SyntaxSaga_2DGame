using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockPickup : MonoBehaviour
{
    [Header("Block Settings")]
    public string blockType = ""; // contoh: "sequence", "loop", "function"
    public int blockOrder = 0;    // urutan yang betul dalam puzzle
    public float popupHeight = 2f;

    [Header("Visual Feedback")]
    public SpriteRenderer spriteRenderer;
    public Color normalColor = Color.white;
    public Color highlightColor = Color.yellow;
    public Color carriedColor = Color.cyan;
    public Color previewColor = new Color(1f, 1f, 1f, 0.5f);

    [Header("Snap Settings")]
    public bool isInSnapZone = false;
    public SnapZone snapZone;

    private bool isCarried = false;
    private bool isPlacedInSnapZone = false;
    private Rigidbody2D rb;
    private Collider2D infoTrigger;
    private Collider2D[] playerColliders;
    private bool playerWasInInfoTrigger;
    // Preview object shown when carrying and in a snap zone
    private GameObject previewObject;
    private SpriteRenderer previewSpriteRenderer;

    private void Start()
    {
        Debug.Log($"[BlockPickup] Aktif: {name}, blockType='{blockType}'.", this);
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = normalColor;

        Transform infoTriggerTransform = transform.Find("InfoTrigger");
        if (infoTriggerTransform != null)
            infoTrigger = infoTriggerTransform.GetComponent<Collider2D>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerColliders = player.GetComponentsInChildren<Collider2D>();

        if (infoTrigger == null)
            Debug.LogError($"[BlockPickup] {name}: child InfoTrigger atau Collider2D tiada.", this);
        if (playerColliders == null || playerColliders.Length == 0)
            Debug.LogError("[BlockPickup] Collider2D pemain bertag Player tidak ditemui.", this);
    }

    public void OnPickedUp()
    {
        isCarried = true;
        spriteRenderer.color = carriedColor;

        if (rb != null)
            rb.isKinematic = true;

        // Hide block info popup when picked up
        if (BlockInfoPopup.Instance != null)
            BlockInfoPopup.Instance.Hide();

        // Remove block from placed order if it was in a snap zone
        if (isInSnapZone && PuzzleManager.Instance != null)
            PuzzleManager.Instance.ClearPlacedBlock(this);

        Debug.Log($"OnPickedUp: {gameObject.name}, isInSnapZone={isInSnapZone}");
        isPlacedInSnapZone = false;

        // If already in a snap zone, show preview at snap position
        if (isInSnapZone && snapZone != null)
            CreatePreview();

        Debug.Log("Block " + blockType + " diambil!");
    }

    public void OnDropped()
    {
        isCarried = false;

        // The SnapZone trigger defines the placement area; match the preview by snapping to its point.
        if (isInSnapZone && snapZone != null)
        {
            // Snap ke snap point (kanak-kanak bernama SnapPoint jika ada)
            Transform snapPoint = snapZone.GetSnapPoint();
            transform.position = snapPoint.position;

            // Semak betul/salah
            bool correct = snapZone.IsCorrectBlock(this);
            Debug.Log($"OnDropped: {gameObject.name}, isInSnapZone={isInSnapZone}, correct={correct}, isPlacedInSnapZone={isPlacedInSnapZone}");
            if (correct)
            {
                spriteRenderer.color = highlightColor;
            }
            else
            {
                spriteRenderer.color = Color.red;
                Debug.Log("Block snap ke tempat SALAH - tiada markah diberikan");
            }

            if (PuzzleManager.Instance != null)
            {
                int index = PuzzleManager.Instance.GetSnapZoneIndex(snapZone);
                if (index >= 0)
                {
                    isPlacedInSnapZone = true;
                    PuzzleManager.Instance.BlockPlaced(this, index);
                }
            }
        }
        else
        {
            if (snapZone != null)
                snapZone.HideGlow();

            isInSnapZone = false;
            snapZone = null;
            spriteRenderer.color = normalColor;
            if (rb != null)
                rb.isKinematic = false;
        }

        if (snapZone != null)
            snapZone.HideGlow();

        // Remove preview when dropped
        DestroyPreview();

        Debug.Log("Block " + blockType + " dilepaskan!");
    }

    // Dipanggil bila player masuk range
    public void Highlight()
    {
        if (!isCarried)
            spriteRenderer.color = highlightColor;
    }

    // Dipanggil bila player keluar range
    public void Unhighlight()
    {
        if (!isCarried)
            spriteRenderer.color = normalColor;
    }

    private void ShowBlockPopup()
    {
        if (BlockInfoPopup.Instance == null)
        {
            Debug.LogError($"[BlockPickup] {name}: BlockInfoPopup.Instance tiada.", this);
            return;
        }

        Vector3 popupPos = transform.position + Vector3.up * popupHeight;
        Debug.Log($"[BlockPickup] {name}: meminta popup '{blockType}'.", this);
        BlockInfoPopup.Instance.SetPosition(popupPos);
        BlockInfoPopup.Instance.Show(blockType);
    }

    private void HideBlockPopup()
    {
        if (BlockInfoPopup.Instance != null)
            BlockInfoPopup.Instance.Hide();
    }

    private void Update()
    {
        UpdateInfoPopup();

        // When carried and inside a snap zone, keep preview positioned
        if (isCarried)
        {
            if (isInSnapZone && snapZone != null)
            {
                if (previewObject == null)
                    CreatePreview();

                if (previewObject != null)
                    previewObject.transform.position = snapZone.GetSnapPoint().position;
            }
            else
            {
                // hide preview if leaving snap zone while carrying
                if (previewSpriteRenderer != null)
                    previewSpriteRenderer.enabled = false;

                if (snapZone != null)
                    snapZone.HideGlow();
            }
        }
    }

    private void UpdateInfoPopup()
    {
        bool playerInside = false;

        if (!isCarried && infoTrigger != null && infoTrigger.enabled && playerColliders != null)
        {
            Bounds triggerBounds = infoTrigger.bounds;
            Rect triggerRect = new Rect(
                triggerBounds.min.x,
                triggerBounds.min.y,
                triggerBounds.size.x,
                triggerBounds.size.y);

            foreach (Collider2D playerCollider in playerColliders)
            {
                if (playerCollider == null || !playerCollider.enabled || !playerCollider.gameObject.activeInHierarchy)
                    continue;

                Bounds playerBounds = playerCollider.bounds;
                Rect playerRect = new Rect(
                    playerBounds.min.x,
                    playerBounds.min.y,
                    playerBounds.size.x,
                    playerBounds.size.y);

                if (triggerRect.Overlaps(playerRect))
                {
                    playerInside = true;
                    break;
                }
            }
        }

        if (playerInside == playerWasInInfoTrigger)
            return;

        playerWasInInfoTrigger = playerInside;
        if (playerInside)
        {
            Debug.Log($"[BlockPickup] {name}: pemain dikesan dalam bounds InfoTrigger.", this);
            ShowBlockPopup();
        }
        else
        {
            HideBlockPopup();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[BlockPickup] {name}: trigger masuk daripada {other.name}, tag={other.tag}, layer={LayerMask.LayerToName(other.gameObject.layer)}", this);

        if (other.CompareTag("SnapZone"))
        {
            isInSnapZone = true;
            // Try to get SnapZone component from the collider
            snapZone = other.GetComponent<SnapZone>();
            if (snapZone == null)
                snapZone = other.GetComponentInParent<SnapZone>();

            if (isCarried && snapZone != null)
            {
                snapZone.ShowGlow();
                CreatePreview();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"[BlockPickup] {name}: trigger keluar oleh {other.name}, tag={other.tag}.", this);

        if (other.CompareTag("SnapZone"))
        {
            // OnTriggerExit boleh berlaku selepas block telah disnap ke
            // SnapPoint. Jangan buang rekod UI dalam keadaan itu.
            if (isCarried && PuzzleManager.Instance != null)
                PuzzleManager.Instance.ClearPlacedBlock(this);

            if (!isPlacedInSnapZone && snapZone != null)
                snapZone.HideGlow();

            if (!isPlacedInSnapZone)
            {
                isInSnapZone = false;
                snapZone = null;
                DestroyPreview();
            }
        }
    }

    private void CreatePreview()
    {
        if (previewObject != null) return;
        previewObject = new GameObject(gameObject.name + "_Preview");
        previewSpriteRenderer = previewObject.AddComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            previewSpriteRenderer.sprite = spriteRenderer.sprite;
            previewSpriteRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
            previewSpriteRenderer.sortingOrder = spriteRenderer.sortingOrder - 1;
        }
        previewSpriteRenderer.color = previewColor;
        previewObject.transform.position = snapZone != null ? snapZone.GetSnapPoint().position : transform.position;
    }

    private void DestroyPreview()
    {
        if (previewObject != null)
        {
            Destroy(previewObject);
            previewObject = null;
            previewSpriteRenderer = null;
        }
    }
}