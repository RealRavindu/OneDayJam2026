using System;
using System.Collections;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
//This class keeps track of ticks (G steps).
//This class steps active Tetrominos down.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Tetromino ActiveTetromino;
    public float GStepTime;
    public float boostValue;
    private float currentTime;
    private static Action Tick;
    private void Start()
    {
        Instance = this;
    }
    private void OnEnable()
    {
        EventCore.OnJoeDeath += GameOver;
        Tick += StepActiveTetrominoDown;
        EventCore.OnTetrominoLanded += SpawnTetrominoAtTop;
    }
    private void OnDisable()
    {
        EventCore.OnJoeDeath -= GameOver;
        Tick -= StepActiveTetrominoDown;
        EventCore.OnTetrominoLanded -= SpawnTetrominoAtTop;
    }
    private void Update()
    {
        if (!NetworkManager.Singleton.IsServer && ActiveTetromino == null) return;
        currentTime += Time.deltaTime;
        if( currentTime > GStepTime)
        {
            DoTick();
            currentTime = 0;
        }
    }
    public void DoTick()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        Tick?.Invoke();
    }
    void StepActiveTetrominoDown()
    {
        if (ActiveTetromino != null) 
        { 
            if(ActiveTetromino.CanTetrominoMoveTo(ActiveTetromino.transform.position + Vector3.down))
            {
                ActiveTetromino.MoveTetrominoToRpc(ActiveTetromino.transform.position + Vector3.down);
            } else
            {
                EventCore.OnTetrominoLanded.Invoke();
            }
        }
        Debug.Log("No active tetromino");
    }
    public void SpawnTetrominoAtTop()
    {
        if(!NetworkManager.Singleton.IsServer)
        Debug.Log("calling to spawn a tetromino");
        TetrominoManager.instance.SpawnRandomTetrominoRpc();
    }
    private void GameOver()
    {
        StartCoroutine(EndGameRoutine());
    }
    private IEnumerator EndGameRoutine()
    {
        
        yield return new WaitForSeconds(3);
        DespawnAllNetworkSpawnedObjects();
        NetworkManager.Singleton.SceneManager.LoadScene("CharacterSelect", LoadSceneMode.Single);
    }
    private void DespawnAllNetworkSpawnedObjects()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        var spawnedObjects = NetworkManager.Singleton.SpawnManager.SpawnedObjectsList.ToList();
        foreach(var obj in spawnedObjects)
        {
            if (obj.CompareTag("dontDestroy")) continue;
            obj.Despawn(true);
        }
    }

}
