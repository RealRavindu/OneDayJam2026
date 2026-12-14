using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ComboDisplay : MonoBehaviour
{
    ScoreManager scoreManager;
    float comboMult => scoreManager.comboMultiplier;
    [SerializeField] TMP_Text comboTextBox;
    [Header("Fade Variables")]
    [SerializeField] CanvasGroup comboCG;
    private float fadeTime;
    [SerializeField] float fadeDuration;
    [Header("Pop Animation Variables")]
    [SerializeField] float popAnimationDuration;
    [SerializeField] float popRadius;
    private Vector2 startingPosition;
    [SerializeField] AnimationCurve radiusChangeCurve, animationSpeedMod;
    [Header("Combo Colors")]
    [SerializeField] List<Color> comboColors = new List<Color>();
    [Header("Combo Sizes")]
    [SerializeField] List<float> comboSizes = new List<float>();
    private Vector3 startingScale;
    private Coroutine PopRoutine;
    private void OnEnable()
    {
        scoreManager = ScoreManager.Instance;
        scoreManager.OnComboIncrease += HandleComboIncrease;
        startingScale = transform.localScale;
        startingPosition = transform.position;
    }
    private void OnDisable()
    {
        scoreManager.OnComboIncrease -= HandleComboIncrease;
    }
    private void Update()
    {
        comboTextBox.text = "x" + comboMult;
        if(comboMult == 0)
        {
            fadeTime += Time.deltaTime;
        } else
        {
            fadeTime = 0;
        }
        comboCG.alpha = (fadeDuration - fadeTime)/fadeDuration;
    }
    private void HandleComboIncrease()
    {
        if(PopRoutine != null)
        {
            transform.position = startingPosition;
            StopCoroutine(PopRoutine);
        }
        PopRoutine = StartCoroutine(PopAnimation());
        ChangeTextColor();
        ChangeTextSize();
    }
    private IEnumerator PopAnimation()
    {
        float animationPercentage = 0;
        float timePassed = 0;
        while (timePassed < popAnimationDuration)
        {
            timePassed += Time.deltaTime;
            animationPercentage = animationSpeedMod.Evaluate(timePassed/popAnimationDuration);
            
            transform.position = startingPosition + new Vector2(Mathf.Cos(animationPercentage), Mathf.Sin(animationPercentage)) *
                /*radiusChangeCurve.Evaluate(animationPercentage)* */ popRadius * comboMult;

            yield return null;
        }
    }
    private void ChangeTextColor()
    {
        if (comboMult >= comboColors.Count) return;
        comboTextBox.color = comboColors[(int)comboMult];
    }
    private void ChangeTextSize()
    {
        if (comboMult >= comboColors.Count) return;
        comboTextBox.transform.localScale = startingScale * comboSizes[(int)comboMult];
    }
}
