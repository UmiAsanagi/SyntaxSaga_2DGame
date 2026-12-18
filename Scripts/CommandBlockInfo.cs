using UnityEngine;

public class CommandBlockInfo : MonoBehaviour
{
    [Tooltip("Optional display name for the block")] public string customName;
    [Tooltip("Auto-hide popup after seconds; 0 = disabled")] public float autoHideSeconds = 3f;

    void OnMouseDown()
    {
        if (BlockInfoPopup.Instance == null) return;

        var cb = GetComponent<CommandBlock>();
        if (cb != null)
        {
            string msg = "Arahan: " + cb.direction + "\nUlangan: " + cb.repeat;
            BlockInfoPopup.Instance.Show(msg);
            if (autoHideSeconds > 0f) Invoke(nameof(Hide), autoHideSeconds);
        }
        else
        {
            BlockInfoPopup.Instance.Show(string.IsNullOrEmpty(customName) ? gameObject.name : customName);
            if (autoHideSeconds > 0f) Invoke(nameof(Hide), autoHideSeconds);
        }
    }

    void OnMouseExit()
    {
        BlockInfoPopup.Instance?.Hide();
    }

    void Hide()
    {
        BlockInfoPopup.Instance?.Hide();
    }
}
