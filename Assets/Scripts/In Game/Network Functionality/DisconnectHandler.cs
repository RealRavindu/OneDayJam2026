using Unity.Netcode;
using UnityEngine;

public class DisconnectHandler : MonoBehaviour
{
    private void Start()
    {
        NetworkManager.Singleton.OnClientDisconnectCallback += HandlePlayerDisconnect;
    }
    private void HandlePlayerDisconnect(ulong clientID)
    {
        if (clientID == 0) Debug.Log("Host disconnected");
        else Debug.Log("Client disconnected");
        NetworkManager.Singleton?.SceneManager.LoadScene("MainMenuScene", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }
}
