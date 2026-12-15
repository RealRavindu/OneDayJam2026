using TMPro;
using UnityEngine;

public class JoeDeathCheck : MonoBehaviour
{
    [SerializeField] private TMP_Text suffocationTimer;
    [SerializeField] private ParticleSystem deathParticleSystem;
    [SerializeField] private float timeTillSuffocation;
    private float suffocationTime;
    private void OnEnable()
    {
        EventCore.OnJoeDeath += Die;
    }
    private void OnDisable()
    {
        EventCore.OnJoeDeath -= Die;
    }
    private void Update()
    {
        //suffocation = out of camera view
        if(transform.position.y < Camera.main.ViewportToWorldPoint(Vector2.zero).y)
        {
            suffocationTime += Time.deltaTime;
            suffocationTimer.enabled = true;
            suffocationTimer.text = $"Joe will die in: {timeTillSuffocation - suffocationTime}";
        }else
        {
            suffocationTime = 0;
            suffocationTimer.enabled = false;
        }
        if (suffocationTime > timeTillSuffocation) EventCore.OnJoeDeath.Invoke();

    }
    private void Die()
    {
        suffocationTimer.enabled = false;
        deathParticleSystem.loop = false;
        deathParticleSystem.Play();
        EventCore.OnGameOver.Invoke("Joe the Raccon has died!");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        EventCore.OnJoeDeath.Invoke();
    }
}
