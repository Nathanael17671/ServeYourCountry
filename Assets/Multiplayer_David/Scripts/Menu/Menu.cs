using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // [SerializeField] private GameObject menuObj;

    private ServeYourCountryMultiplayer serveYourCountryMultiplayer;

    private void Awake()
    {
        serveYourCountryMultiplayer = FindAnyObjectByType<ServeYourCountryMultiplayer>();
    }

    public void OnHostPressed()
    {
        NetworkManager.Singleton.StartHost();

        HideMenu();
    }

    public void OnClientPressed()
    {
        NetworkManager.Singleton.StartClient();

        HideMenu();
    }

    void HideMenu()
    {
        Time.timeScale = 1f;
        // menuObj.SetActive(false);
    }

    public void OnMainMenuPressed()
    {
        if (NetworkManager.Singleton != null)
        {
            // 1. If we are the server/host, explicitly despawn all spawned NetworkObjects
            if (NetworkManager.Singleton.IsServer)
            {
                // Copy to a new list first because Despawn() modifies SpawnedObjectsList
                var spawnedObjects = new List<NetworkObject>(NetworkManager.Singleton.SpawnManager.SpawnedObjectsList);

                foreach (var netObj in spawnedObjects)
                {
                    if (netObj != null && netObj.IsSpawned)
                    {
                        // 'true' destroys the GameObject on both server and clients
                        netObj.Despawn(true);
                    }
                }
            }

            // 2. Shut down the network session (disconnects clients and clears server state)
            NetworkManager.Singleton.Shutdown();
        }

        SceneManager.LoadScene("MainMenuLobby");
    }
}
