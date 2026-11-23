using UnityEngine;
using UnityEngine.UI;
using static PlayerCharacterInfo;

public class SelectionSignifier : MonoBehaviour
{
    [SerializeField] Color normalRaccoonBGColor, selectedRaccoonBGColor, normalTetrisBGColor, selectedTetrisBGColor;
    [SerializeField] Image raccoonImage, tetrisImage;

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
        if (player2 != player.none) tetrisImage.color = selectedTetrisBGColor;
        else tetrisImage.color = normalTetrisBGColor;
    }
    private void SelectRaccoon(player player, player player2)
    {
        if (player2 != player.none) raccoonImage.color = selectedRaccoonBGColor;
        else raccoonImage.color = normalRaccoonBGColor;

    }
}
