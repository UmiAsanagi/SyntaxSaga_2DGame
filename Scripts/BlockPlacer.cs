using UnityEngine;
using System.Collections.Generic;

public class BlockPlacer : MonoBehaviour
{
    public GameObject blockPrefab;
    public Transform blocksParent;
    public Vector3 nextBlockLocalPos = Vector3.zero;
    public Vector3 blockSpacing = new Vector3(1.2f, 0f, 0f);

    private List<CommandData> commandList = new List<CommandData>();

    public void PlaceCommand(CommandDirection dir, int repeat = 1)
    {
        var data = new CommandData { direction = dir, repeat = Mathf.Max(1, repeat) };
        commandList.Add(data);

        if (blockPrefab != null && blocksParent != null)
        {
            var go = Instantiate(blockPrefab, blocksParent);
            go.transform.localPosition = nextBlockLocalPos;
            var cb = go.GetComponent<CommandBlock>();
            if (cb != null)
            {
                cb.direction = dir;
                cb.repeat = data.repeat;
            }
            nextBlockLocalPos += blockSpacing;
        }
    }

    public List<CommandData> GetCommands()
    {
        return new List<CommandData>(commandList);
    }

    public void ClearCommands()
    {
        commandList.Clear();
        nextBlockLocalPos = Vector3.zero;
        if (blocksParent != null)
        {
            for (int i = blocksParent.childCount - 1; i >= 0; i--)
                DestroyImmediate(blocksParent.GetChild(i).gameObject);
        }
    }
}
