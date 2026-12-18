using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnapZone : MonoBehaviour
{
    [Header("Expected Block")]
    public string expectedBlockType = ""; // contoh: "sequence", "loop"
    public int expectedBlockOrder = 0;     // jika guna urutan
    public bool useOrder = false;          // kalau true bandingkan order, else bandingkan type

    [Header("Snap Range")]
    public float snapDistance = 1f;

    // Check sama ada block yang diberikan adalah betul untuk zone ini
    public int zoneIndex = -1;

    public bool IsCorrectBlock(BlockPickup block)
    {
        if (block == null) return false;
        if (useOrder)
            return block.blockOrder == expectedBlockOrder;
        else
            return !string.IsNullOrEmpty(expectedBlockType) && block.blockType == expectedBlockType;
    }

    public bool IsWithinSnapDistance(Vector2 position)
    {
        return Vector2.Distance(position, GetSnapPoint().position) <= snapDistance;
    }

    [Header("Glow Feedback")]
    public SpriteRenderer glowRenderer;
    public Color glowColor = new Color(0.2f, 0.6f, 1f, 0.8f);
    public float glowAlpha = 0.7f;

    private void Awake()
    {
        UpdateGlow(false);
    }

    public void ShowGlow()
    {
        UpdateGlow(true);
    }

    public void HideGlow()
    {
        UpdateGlow(false);
    }

    private void UpdateGlow(bool visible)
    {
        if (glowRenderer == null)
            return;

        glowRenderer.enabled = visible;
        if (visible)
            glowRenderer.color = new Color(glowColor.r, glowColor.g, glowColor.b, glowAlpha);
    }

    // Optional: expose a snap point transform child named "SnapPoint"
    public Transform GetSnapPoint()
    {
        Transform t = transform.Find("SnapPoint");
        return t != null ? t : transform;
    }
}
