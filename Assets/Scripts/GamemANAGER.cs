using System.Collections;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
//This class keeps track of ticks (G steps).
//This class steps active Tetrominos down.
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Tetromino ActiveTetromino;
    public float GStepTime;
    public float boostValue;
    private float currentTime;

    private void OnEnable()
    {
        instance = this;
        EventCore.OnJoeDeath += HandleJoeDeath;
    }
    private void OnDisable()
    {
        EventCore.OnJoeDeath -= HandleJoeDeath;
    }
    private void Update()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        currentTime += Time.deltaTime;
        if( currentTime > GStepTime)
        {
            Tick();
        }
    }
    public void Tick()
    {
        StepActiveTetrominoDown();
        currentTime = 0;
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
                SpawnTetrominoAtTop();
            }
             
        }
    }
    public void SpawnTetrominoAtTop()
    {
        Debug.Log("calling to spawn a tetromino");
        TetrominoManager.instance.SpawnRandomTetrominoRpc();
    }
    private void HandleJoeDeath()
    {
        StartCoroutine(JoeDyingRoutine());
    }
    private IEnumerator JoeDyingRoutine()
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
