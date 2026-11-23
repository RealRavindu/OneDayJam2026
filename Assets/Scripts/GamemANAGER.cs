using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
//This class keeps track of ticks (G steps).
//This class steps active Tetrominos down.
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Tetromino ActiveTetromino;
    [SerializeField] Vector2 spawnPosition;
    public float GStepTime;
    public float boostValue;
    private float currentTime;

    private void OnEnable()
    {
        instance = this;
        EventCore.OnJoeDeath += JoeDied;
    }
    private void OnDisable()
    {
        EventCore.OnJoeDeath -= JoeDied;
    }
    private void Update()
    {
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
                ActiveTetromino.MoveTetrominoTo(ActiveTetromino.transform.position + Vector3.down);
            } else
            {
                SpawnTetrominoAtTop();
            }
             
        }
    }

    public void SpawnTetrominoAtTop()
    {
        Debug.Log("calling to spawn a tetromino");
        TetrominoManager.instance.SpawnRandomTetromino(spawnPosition);
    }

    private void JoeDied()
    {
        StartCoroutine(HandleJoeDying());
    }
    private IEnumerator HandleJoeDying()
    {
        yield return new WaitForSeconds(3);
        NetworkManager.Singleton.SceneManager.LoadScene("CharacterSelect", LoadSceneMode.Single);
    }

}
