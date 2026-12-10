using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class GameManager : NetworkBehaviour
{
    [SerializeField] private List<Transform> playerPrefabs;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnSceneLoadCompleted;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnSceneLoadCompleted;
        }
    }
    private int GetPlayerIndexFromClientId(ulong clientId)
    {
        if (ServeYourCountryMultiplayer.Instance != null)
        {
            for (int i = 0; i < ServeYourCountryMultiplayer.Instance.playerDataNetworkList.Count; i++)
            {
                if (ServeYourCountryMultiplayer.Instance.playerDataNetworkList[i].clientId == clientId)
                {
                    return Mathf.Clamp(i, 0, playerPrefabs.Count - 1);
                }
            }
        }

        return 0;
    }

    private void OnSceneLoadCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsDisconnected)
    {
        if (!IsServer) return;
        StartCoroutine(SpawnPlayersAfterFrame());
    }

    private System.Collections.IEnumerator SpawnPlayersAfterFrame()
    {
        yield return null; // Wait 1 frame so client scene-sync queue clears first

        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject != null)
                continue;

            int playerIndex = GetPlayerIndexFromClientId(clientId);
            Transform prefabToSpawn = playerPrefabs[playerIndex];

            Transform playerTransform = Instantiate(prefabToSpawn);
            playerTransform.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId, true);
        }
    }
}
