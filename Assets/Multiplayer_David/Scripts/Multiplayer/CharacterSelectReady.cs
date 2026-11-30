using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectReady : NetworkBehaviour
{
    [SerializeField] private string desiredScene;

    private Dictionary<ulong, bool> playerReadyDictionary;

    private void Awake()
    {
        playerReadyDictionary = new Dictionary<ulong, bool>();
    }

    public void SetPlayerReady()
    {
        SetPlayerReadyServerRpc();
    }

    [Rpc(SendTo.Server)]
    private void SetPlayerReadyServerRpc(RpcParams serverRpcparams = default)
    {
        playerReadyDictionary[serverRpcparams.Receive.SenderClientId] = true;

        bool allClientReady = true;
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {

            if (!playerReadyDictionary.ContainsKey(clientId) || !playerReadyDictionary[clientId])
            {
                // this player is not ready
                allClientReady = false;
                break;
            }

            Debug.Log("Player ready: " + clientId);
        }

        if (allClientReady)
        {
            ServeYourCountryLobbyScript.Instance.DeleteLobby();
            NetworkManager.Singleton.SceneManager.LoadScene(desiredScene, LoadSceneMode.Single);
        }
    }
}
