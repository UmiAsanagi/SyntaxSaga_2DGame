using UnityEngine;

public class Destination : MonoBehaviour
{
    public DoorController door;
    private bool pressed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (pressed) return;
        if (other.CompareTag("Robot"))
        {
            pressed = true;
            if (door != null) door.Unlock();
        }
    }
}
