using Unity.Netcode;
public class ActiveTetrominoDataHolder : NetworkBehaviour
{
    public static NetworkVariable<TetrominoShape> shape = new NetworkVariable<TetrominoShape>(TetrominoShape.I);
    private void Start()
    {
        shape.OnValueChanged += ChangeShapeToNewlySpawnedTetromino;
    }

    private void ChangeShapeToNewlySpawnedTetromino(TetrominoShape oldShape, TetrominoShape newShape)
    {
        if (IsServer) return;

        ChangedShapeRpc();
    }

    [Rpc(SendTo.Server)]
    private void ChangedShapeRpc()
    {
        EventCore.OnActiveShapeChanged?.Invoke();
    }
}
