using System;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    private void Awake()
    {
        Instance = this;
    }
    [SerializeField] TMP_Text scoreText;
    private float _score;
    public float score
    {
        get { return _score; }
        set
        {
            _score = value;
            scoreText.text = _score.ToString();
            IncreaseCombo();
        }
    }
    [Header("Values that increment score")]
    [SerializeField] float tetrominoLandedScoreIncrement, joeReachedNewHeightIncrement;
    private Action increaseScoreByHeight, increaseScoreByLandedTetromino;
    [Header("Combo variables")]
    [SerializeField] float comboPersistTime;
    public float comboMultiplier =1;
    public Action OnComboIncrease;
    private float currentTime;
    private void IncreaseScore(float increment)
    {
        score += increment  * comboMultiplier;
    }
    private void OnEnable()
    {
        increaseScoreByHeight = () => IncreaseScore(joeReachedNewHeightIncrement);
        increaseScoreByLandedTetromino = () => IncreaseScore(tetrominoLandedScoreIncrement);
        EventCore.OnTetrominoLanded += increaseScoreByLandedTetromino;
        EventCore.OnJoeReachedNewHeight += increaseScoreByHeight;
    }
    private void OnDisable()
    {
        EventCore.OnTetrominoLanded -= increaseScoreByLandedTetromino;
        EventCore.OnJoeReachedNewHeight -= increaseScoreByHeight;
    }
    private void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime > comboPersistTime) comboMultiplier = 0;
    }
    [ContextMenu("Increase Combo")]
    private void IncreaseCombo()
    {
        currentTime = 0;
        comboMultiplier++;
        OnComboIncrease?.Invoke();
    }
}
