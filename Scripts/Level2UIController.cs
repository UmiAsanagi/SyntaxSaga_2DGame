using UnityEngine;
using TMPro;
using System.Text;

public class Level2UIController : MonoBehaviour
{
    public BlockPlacer blockPlacer;
    public RobotController robotController;
    public Transform robotSpawnPoint;
    public TMP_Text commandDisplay;
    public TMP_Text statusText;

    public void AddLeft() => AddCommand(CommandDirection.Left);
    public void AddRight() => AddCommand(CommandDirection.Right);
    public void AddUp() => AddCommand(CommandDirection.Up);
    public void AddDown() => AddCommand(CommandDirection.Down);

    private void AddCommand(CommandDirection direction)
    {
        if (blockPlacer == null)
        {
            Debug.LogWarning("Level2UIController: BlockPlacer tidak diset");
            return;
        }

        blockPlacer.PlaceCommand(direction);
        UpdateCommandDisplay();
    }

    public void RunCommands()
    {
        if (blockPlacer == null || robotController == null) return;

        var commands = blockPlacer.GetCommands();
        if (commands.Count == 0)
        {
            SetStatus("Tambah arahan dahulu.");
            return;
        }

        robotController.RunCommands(commands);
        SetStatus("Robot sedang bergerak...");
    }

    public void ClearCommands()
    {
        if (blockPlacer == null) return;
        blockPlacer.ClearCommands();
        UpdateCommandDisplay();
        SetStatus("Arahan dibersihkan.");
    }

    public void ResetRobot()
    {
        if (robotController == null)
        {
            Debug.LogWarning("Level2UIController: RobotController tidak diset");
            SetStatus("Robot belum diset.");
            return;
        }

        if (robotSpawnPoint == null)
        {
            Debug.LogWarning("Level2UIController: Spawn point robot tidak diset");
            SetStatus("Spawn point robot belum diset.");
            return;
        }

        robotController.ResetToPosition(robotSpawnPoint.position, robotSpawnPoint.rotation);
        SetStatus("Robot kembali ke spawn point.");
    }

    public void UpdateCommandDisplay()
    {
        if (commandDisplay == null) return;

        var commands = blockPlacer != null ? blockPlacer.GetCommands() : null;
        if (commands == null || commands.Count == 0)
        {
            commandDisplay.text = "Arahan: -";
            return;
        }

        var sb = new StringBuilder("Arahan: ");
        foreach (var cmd in commands)
        {
            string icon = GetIcon(cmd.direction);
            sb.Append(icon);
            sb.Append(' ');
        }

        commandDisplay.text = sb.ToString();
    }

    private string GetIcon(CommandDirection direction)
    {
        switch (direction)
        {
            case CommandDirection.Left: return "←";
            case CommandDirection.Right: return "→";
            case CommandDirection.Up: return "↑";
            case CommandDirection.Down: return "↓";
            default: return "?";
        }
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
