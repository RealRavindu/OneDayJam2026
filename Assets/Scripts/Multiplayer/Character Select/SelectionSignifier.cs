using UnityEngine;
using UnityEngine.UI;

public class SelectionSignifier : MonoBehaviour
{
    [SerializeField] Color normalRaccoonBGColor, selectedRaccoonBGColor, normalTetrisBGColor, selectedTetrisBGColor;
    [SerializeField] Image raccoonImage, tetrisImage;

    private void OnEnable()
    {
        EventCore.OnTetrisSelectionMade.AddListener(SelectTetris);
        EventCore.OnRaccoonSelectionMade.AddListener(SelectRaccoon);
    }
    private void SelectTetris(bool isSelected)
    {
        if (isSelected) tetrisImage.color = selectedTetrisBGColor;
        else tetrisImage.color = normalTetrisBGColor;
    }
    private void SelectRaccoon(bool isSelected)
    {
        if (isSelected) raccoonImage.color = selectedRaccoonBGColor;
        else raccoonImage.color = normalRaccoonBGColor;

    }
}
