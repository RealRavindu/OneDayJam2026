using Unity.Netcode;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
//This class positions itself on instantiation
//This class checks for collisions in orthogonal directions
//This class moves in orthogonal directions
public class Block : NetworkBehaviour
{
    public Tetromino tetromino;
    public NetworkVariable<Vector2> position = new NetworkVariable<Vector2>(Vector2.zero, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    /*public Vector2 position
    {
        get
        {
            return _position;
        }
        set
        {
            _position = value;
            ChangePositionOfBlock(value);
        }
    }*/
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
