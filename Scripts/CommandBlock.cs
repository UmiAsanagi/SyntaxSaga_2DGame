using UnityEngine;

[System.Serializable]
public struct CommandData
{
    public CommandDirection direction;
    public int repeat; // jumlah ulangan (seperti loop)
}

public enum CommandDirection { Left, Right, Up, Down }

public class CommandBlock : MonoBehaviour
{
    public CommandDirection direction = CommandDirection.Right;
    public int repeat = 1;

    public CommandData ToData()
    {
        return new CommandData { direction = direction, repeat = Mathf.Max(1, repeat) };
    }
}
