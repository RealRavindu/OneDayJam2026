using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class BlockShadow : MonoBehaviour
{
    [SerializeField] Tetromino parentTetromino;
    [SerializeField] List<Block> shadowList = new List<Block>();
    private void OnEnable()
    {
        EventCore.OnTetrominoLanded += DestroyShadows;
    }
    private void OnDisable()
    {
        EventCore.OnTetrominoLanded -= DestroyShadows;
    }
    private void Update()
    {
        transform.position = parentTetromino.GetLowestPositionTetrominoCanMoveTo();
    }
    public void UpdateShadowRotations(Block[] blocks)
    {
        for(int i = 0; i < 4; i++)
        {
            shadowList[i].position = blocks[i].position;
        }
    }
    public void InstantiateShadows(TetrominoData data)
    {
        for (int i =0; i< 4; i++)
        {
            shadowList[i].InstantiateBlock(data.blockPositions[i]);
        }
    }
    public void DestroyShadows()
    {
        Destroy(gameObject);
    }
    
}



