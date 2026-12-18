using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Animator animator;
    private bool unlocked = false;

    public void Unlock()
    {
        if (unlocked) return;
        unlocked = true;
        if (animator != null) animator.SetTrigger("Open");
        // fallback: disable collider so player can pass
        var col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
    }
}
