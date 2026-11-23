using UnityEngine;

public class CameraMover : MonoBehaviour
{
    Camera _camera;
    [SerializeField] AnimationCurve curve;
    [SerializeField] float maxFlySpeed, gracePeriod, curveTimeMod;
    private float currentTime, currentFlySpeed;
    private void Start()
    {
        _camera = Camera.main;
    }
    private void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime > gracePeriod)
        {
            currentFlySpeed = curve.Evaluate((currentTime - gracePeriod) / curveTimeMod) * maxFlySpeed;
        }
        _camera.transform.position += Vector3.up * currentFlySpeed * Time.deltaTime;
    }
}
