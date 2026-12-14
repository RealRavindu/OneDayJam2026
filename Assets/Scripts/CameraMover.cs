using TMPro;
using UnityEngine;

public class CameraMover : MonoBehaviour
{
    [Header("Camera Flying Speed Variables")]
    Camera _camera;
    [SerializeField] AnimationCurve curve;
    [SerializeField] float maxFlySpeed, gracePeriod, curveTimeMod;
    [SerializeField] CanvasGroup cameraFlyTextCG;
    private float currentTime, currentFlySpeed;
    [Header("Text Signifier Variables")]
    [SerializeField] TMP_Text cameraFlyTextBox;
    [SerializeField] Transform arrowsTransform;
    [SerializeField] float timeToFadeText, arrowsMoveRadius, arrowsMoveSpeed;
    private Vector3 startPos;
    private void Start()
    {
        _camera = Camera.main;
        startPos = arrowsTransform.position;
    }
    private void Update()
    {
        currentTime += Time.deltaTime;
        cameraFlyTextBox.text = "Camera will start moving up in\n" + Mathf.Clamp(((int)(gracePeriod - currentTime)),0, gracePeriod).ToString() + " seconds";
        arrowsTransform.position = new Vector2(arrowsTransform.position.x, startPos.y+ Mathf.Sin(currentTime * arrowsMoveSpeed) * arrowsMoveRadius);

        if (currentTime > gracePeriod)
        {
            cameraFlyTextCG.alpha = gracePeriod + timeToFadeText - currentTime;
            currentFlySpeed = curve.Evaluate((currentTime - gracePeriod) / curveTimeMod) * maxFlySpeed;
        }
        _camera.transform.position += Vector3.up * currentFlySpeed * Time.deltaTime;
    }
}
