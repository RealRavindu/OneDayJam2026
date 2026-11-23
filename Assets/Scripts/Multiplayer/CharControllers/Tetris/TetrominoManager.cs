using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Tilemaps;
//This class handles spawning tetrominos
public class TetrominoManager : NetworkBehaviour
{
    public static TetrominoManager instance;
    public List<TetrominoData> Tetrominos = new List<TetrominoData>();
    public GameObject TetrominoPrefab;
    public static Tilemap tilemap;
    [SerializeField] private Vector2 spawnPointOffsetFromTop;
    private void OnEnable()
    {
        EventCore.OnClientLoaded += StartAfterSync;
        EventCore.OnActiveShapeChanged += CompleteActiveShapeChangeTask;
        instance = this;
        tilemap = GameObject.FindAnyObjectByType<Tilemap>();
    }
    private void OnDisable()
    {
        EventCore.OnClientLoaded -= StartAfterSync;
        EventCore.OnActiveShapeChanged -= CompleteActiveShapeChangeTask;
    }
    private void StartAfterSync()
    {
        Debug.Log("Starting after syncing; [tetromino manager script]");
        SpawnRandomTetromino();
    }

    public void SpawnRandomTetromino()
    {
        if (!IsServer) return;
        int randomNum = Random.Range(0, 7);
        Vector2 spawnPos = (Vector2)Camera.main.ViewportToWorldPoint(Vector2.up) - spawnPointOffsetFromTop;
        SpawnTetromino(Tetrominos[randomNum], spawnPos);
    }
    public static TaskCompletionSource<bool> hasChangedActiveTetrominoShape;
    async void SpawnTetromino(TetrominoData data, Vector2 pos)
    {
        hasChangedActiveTetrominoShape = new TaskCompletionSource<bool>();
        ActiveTetrominoDataHolder.shape.Value = data.shape;

        await hasChangedActiveTetrominoShape.Task;

        GameObject spawnedTetromino = Instantiate(TetrominoPrefab, transform);
        NetworkObject networkObj = spawnedTetromino.GetComponent<NetworkObject>();
        networkObj.SpawnWithOwnership(NetworkManager.LocalClientId);

        Vector3 spawnPos = new Vector2();
        if (data.shape == TetrominoShape.I || data.shape == TetrominoShape.O)
        {
            spawnPos = pos + (Vector2.one * -0.5f);
        }
        else
        {
            spawnPos = tilemap.WorldToCell(pos);
        }
        spawnedTetromino.transform.position = spawnPos;

        GameManager.instance.ActiveTetromino = spawnedTetromino.GetComponent<Tetromino>();
    }
    private void CompleteActiveShapeChangeTask()
    {
        hasChangedActiveTetrominoShape?.TrySetResult(true);
    }
}


public enum TetrominoShape //names of the 7 tetromino shapes
{
    I, O, L, J, T, Z, S
}


