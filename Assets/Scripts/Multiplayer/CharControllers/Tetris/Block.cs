using Unity.Netcode;
using UnityEngine;
public class Block : NetworkBehaviour
{
    public Tetromino tetromino;
    public NetworkVariable<Vector2> position = new NetworkVariable<Vector2>(Vector2.zero, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    private Vector2 _position;
    [Rpc(SendTo.Server)]
    private void ChangePositionOfBlockRpc(Vector2 oldValue, Vector2 value)
    {
        Debug.Log("Block pos changed" + value);
        transform.position = value + (Vector2)transform.parent.position;
    }
    public LayerMask LM_Tetromino;
    public void InstantiateBlock(Vector2 pos, Tetromino parentTetromino)
    {
        position.Value = pos;
        transform.position = pos + (Vector2)transform.parent.position;
        position.OnValueChanged += ChangePositionOfBlockRpc;
        tetromino = parentTetromino;
        //if (!IsServer) return;
    }
}
