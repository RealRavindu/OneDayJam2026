using UnityEngine;

public class JoeDieCanvasGroup : MonoBehaviour
{
    [SerializeField] CanvasGroup cg;
    void OnEnable()
    {
        cg.alpha = 0;
        EventCore.OnJoeDeath += EnableCanvasGroup;
    }
    private void OnDisable()
    {
        EventCore.OnJoeDeath -= EnableCanvasGroup;
    }
    private void EnableCanvasGroup()
    {
        cg.alpha = 1;
    }
    

}
