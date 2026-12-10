using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyButtonManager : MonoBehaviour
{
    [SerializeField] private LobbyCreateui lobbyCreateui;
    [SerializeField] private TMP_InputField joinCodeInputField;
    [SerializeField] private Transform lobbyContainer;
    [SerializeField] private Transform lobbyTemplate;

    private bool isStartingTutorial = false;

    private void Awake()
    {
        if (lobbyTemplate != null)
        {
            lobbyTemplate.gameObject.SetActive(false);
        }
    }

    public async void OnReturnToMainMenu()
    {
        await ServeYourCountryLobbyScript.Instance.LeaveLobby();

        SceneManager.LoadScene("MainMenuLobby");
    }

    public async void OnRetryButton()
    {
        await ServeYourCountryLobbyScript.Instance.LeaveLobby();

        SceneManager.LoadScene("Eirik_Testing");
    }

    public async void OnTutorial()
    {
        if (isStartingTutorial) return;
        isStartingTutorial = true;

        try
        {
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(1);
            RelayServerData relayServerData = AllocationUtils.ToRelayServerData(allocation, "dtls");
            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

            NetworkManager.Singleton.StartHost();
            NetworkManager.Singleton.SceneManager.LoadScene("Tutorial_Level", LoadSceneMode.Single);
        }
        catch (System.Exception e)
        {
            isStartingTutorial = false;
            Debug.LogError("Failed to start tutorial Relay: " + e.Message);
        }
    }

    public void OnCreateLobby()
    {
        lobbyCreateui.Show();
    }

    public void OnQuickJoin()
    {
        ServeYourCountryLobbyScript.Instance.QuickJoin();
    }

    public void OnJoinCode()
    {
        ServeYourCountryLobbyScript.Instance.JoinWithCode(joinCodeInputField.text);
    }

    private void Start()
    {
        ServeYourCountryLobbyScript.Instance.onLobbyListChanged += ServeYourCountryLobbyScript_onLobbyListChanged;
        UpdateLobbyList(new List<Lobby>());
    }

    private void ServeYourCountryLobbyScript_onLobbyListChanged(object sender, ServeYourCountryLobbyScript.OnLobbyListChangedEventArgs e)
    {
        UpdateLobbyList(e.lobbyList);
    }

    private void UpdateLobbyList(List<Lobby> lobbyList)
    {
        if (lobbyContainer != null)
        {
            foreach (Transform child in lobbyContainer)
            {
                if (child == lobbyTemplate)
                    continue;
                Destroy(child.gameObject);
            }

            foreach (Lobby lobby in lobbyList)
            {
                Transform lobbyTransform = Instantiate(lobbyTemplate, lobbyContainer);
                lobbyTransform.gameObject.SetActive(true);
                lobbyTransform.GetComponent<LobbyListSingleUi>().SetLobby(lobby);
            }
        }
    }
}
