using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RobotController : MonoBehaviour
{
    public float stepDistance = 1f;
    public float moveSpeed = 4f; // higher is faster
    public bool isRunning = false;
    private Coroutine commandRoutine;

    IEnumerator ExecuteCommands(List<CommandData> commands)
    {
        if (isRunning) yield break;
        isRunning = true;

        foreach (var cmd in commands)
        {
            int count = Mathf.Max(1, cmd.repeat);
            for (int i = 0; i < count; i++)
            {
                Vector3 dir = DirectionToVector(cmd.direction);
                Vector3 start = transform.position;
                Vector3 target = start + dir * stepDistance;

                float t = 0f;
                while (t < 1f)
                {
                    t += Time.deltaTime * moveSpeed;
                    transform.position = Vector3.Lerp(start, target, t);
                    yield return null;
                }

                transform.position = target;
                yield return new WaitForSeconds(0.05f);
            }
        }

        isRunning = false;
        commandRoutine = null;
    }

    Vector3 DirectionToVector(CommandDirection d)
    {
        switch (d)
        {
            case CommandDirection.Left: return Vector3.left;
            case CommandDirection.Right: return Vector3.right;
            case CommandDirection.Up: return Vector3.up;
            case CommandDirection.Down: return Vector3.down;
            default: return Vector3.zero;
        }
    }

    public void RunCommands(List<CommandData> cmds)
    {
        if (isRunning) return;
        commandRoutine = StartCoroutine(ExecuteCommands(cmds));
    }

    public void ResetToPosition(Vector3 position, Quaternion rotation)
    {
        if (commandRoutine != null)
        {
            StopCoroutine(commandRoutine);
            commandRoutine = null;
        }

        isRunning = false;
        transform.SetPositionAndRotation(position, rotation);

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.position = position;
            body.rotation = rotation.eulerAngles.z;
            body.velocity = Vector2.zero;
            body.angularVelocity = 0f;
        }
    }
}
