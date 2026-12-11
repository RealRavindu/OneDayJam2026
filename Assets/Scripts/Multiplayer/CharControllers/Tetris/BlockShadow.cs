using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class BlockShadow : MonoBehaviour
{
    [SerializeField] Tetromino parentTetromino;
    [SerializeField] List<Block> shadowList = new List<Block>();
    private void Update()
    {
        transform.position = parentTetromino.GetLowestPositionTetrominoCanMoveTo();
        if (parentTetromino != GameManager.instance.ActiveTetromino) Destroy(gameObject);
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
    
}



