using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


//JOIN LOBBY SCRIPT
public class LobbyCodeInputManager : MonoBehaviour
{
    public Button connectBtn, backBtn;
    public TMP_InputField inputField;
    [SerializeField] TMP_Text establishingConnectionTextBox;
    private void Start()
    {
        inputField.onValueChanged.AddListener((string value) =>
        {
            inputField.SetTextWithoutNotify(value.ToUpper());
            if (value.Length == 6)
            {
                connectBtn.interactable = true;
            } else
            {
                connectBtn.interactable = false;
            }
        });
        connectBtn.onClick.AddListener(() =>
        {
            RelayConnector.Instance.JoinRelay(inputField.text);
            establishingConnectionTextBox.text = "Attempting Connection...";
        });

        backBtn.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(1);
        });
        EventCore.JoinConnectionFailed = () =>
        {
            establishingConnectionTextBox.text = "Connection failed. Re-check your code.";
        };
    }
    
}
