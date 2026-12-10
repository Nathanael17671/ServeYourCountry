using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ServeYourCountryMultiplayer : NetworkBehaviour
{
    public const int MAX_PLAYER_AMOUNT = 4;

    public static ServeYourCountryMultiplayer Instance { get; private set; }

    public event EventHandler OnPlayerDataNetworkListChange;

    public NetworkList<PlayerData_David> playerDataNetworkList;

    private void Awake()
    {
        Instance = this;

        playerDataNetworkList = new NetworkList<PlayerData_David>();
        playerDataNetworkList.OnListChanged += PlayerDataNetworkList_OnListChange;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += NetworkManager_OnClientConnectedCallback;
            NetworkManager.Singleton.OnClientDisconnectCallback += NetworkManager_OnClientDisconnectCallback;
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= NetworkManager_OnClientConnectedCallback;
            NetworkManager.Singleton.OnClientDisconnectCallback -= NetworkManager_OnClientDisconnectCallback;
        }
    }

    private void PlayerDataNetworkList_OnListChange(NetworkListEvent<PlayerData_David> changeEvent)
    {
        OnPlayerDataNetworkListChange?.Invoke(this, EventArgs.Empty);
    }

    private void NetworkManager_OnClientConnectedCallback(ulong clientId)
    {
        playerDataNetworkList.Add(new PlayerData_David
        {
            clientId = clientId,
        });
    }

    private void NetworkManager_OnClientDisconnectCallback(ulong clientId)
    {
        for (int i = 0; i < playerDataNetworkList.Count; i++)
        {
            if (playerDataNetworkList[i].clientId == clientId)
            {
                playerDataNetworkList.RemoveAt(i);
                break;
            }
        }
    }

    public bool IsPlayerIndexConnected(int playerIndex)
    {
        return playerIndex < playerDataNetworkList.Count;
    }
}
