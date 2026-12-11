using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : NetworkBehaviour
{
    public Button HostBtn, JoinBtn, QuitBtn;
    [SerializeField] TMP_Text establishingConnectionText;
    private void Start()
    {
        establishingConnectionText.enabled = false;
        HostBtn.onClick.AddListener(() =>
        {
            RelayConnector.Instance.CreateRelay();
            establishingConnectionText.enabled = true;
        });

        JoinBtn.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("JoiningLobby");
        });
        QuitBtn.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }

}
