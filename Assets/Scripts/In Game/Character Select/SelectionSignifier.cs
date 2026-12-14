using UnityEngine;
using UnityEngine.UI;
using static PlayerCharacterInfo;

public class SelectionSignifier : MonoBehaviour
{
    [SerializeField] Color normalRaccoonBGColor, selectedRaccoonBGColor, normalTetrisBGColor, selectedTetrisBGColor;
    [SerializeField] Image raccoonImage, tetrisImage;
    [SerializeField] CanvasGroup pressSpaceSignifierCG;

    private void OnEnable()
    {
        PlayerCharacterInfo.instance.TetrisPlayer.OnValueChanged += SelectTetris;
        PlayerCharacterInfo.instance.RaccoonPlayer.OnValueChanged += SelectRaccoon;
    }
    private void OnDisable()
    {
        PlayerCharacterInfo.instance.TetrisPlayer.OnValueChanged -= SelectTetris;
        PlayerCharacterInfo.instance.RaccoonPlayer.OnValueChanged -= SelectRaccoon;
    }
    private void SelectTetris(player player, player player2)
    {
        if (player2 != player.none)
        {
            tetrisImage.color = selectedTetrisBGColor;
            pressSpaceSignifierCG.alpha = 1;
        }
        else 
        { 
            tetrisImage.color = normalTetrisBGColor;
            pressSpaceSignifierCG.alpha = 0;
        }
    }
    private void SelectRaccoon(player player, player player2)
    {
        if (player2 != player.none) 
        { 
            raccoonImage.color = selectedRaccoonBGColor;
            pressSpaceSignifierCG.alpha = 1;
        }
        else 
        { 
            raccoonImage.color = normalRaccoonBGColor;
            pressSpaceSignifierCG.alpha = 0;
        }

    }
}
