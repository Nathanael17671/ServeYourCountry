using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class CharacterSelectReady : NetworkBehaviour
{
    [SerializeField] private string desiredScene;
    
    [Header("Start Game")]
    [SerializeField] private Fade fadeScript;
    [SerializeField] private float fadeTimer = 2f;
    [SerializeField] private Color fadeColorStart = new Color(0, 0, 0, 0);
    [SerializeField] private Color fadeColorEnd = new Color(0, 0, 0, 1);
    [SerializeField] private GameObject preventInput;
    [SerializeField] private PlayableDirector introCutscene;
    [SerializeField] internal bool skipCutscene;

    [SerializeField] private GameObject skipButton;
    private Dictionary<ulong, bool> playerReadyDictionary;
    private bool gameStarting = false;

    private void Awake()
    {
        preventInput.SetActive(false);
        playerReadyDictionary = new Dictionary<ulong, bool>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        skipButton.SetActive(IsHost);
    }

    public void SetPlayerReady()
    {
        SetPlayerReadyServerRpc();
    }

    [Rpc(SendTo.Server)]
    private void SetPlayerReadyServerRpc(RpcParams serverRpcparams = default)
    {
        if (gameStarting) return;

        playerReadyDictionary[serverRpcparams.Receive.SenderClientId] = true;

        bool allClientReady = true;
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (!playerReadyDictionary.ContainsKey(clientId) || !playerReadyDictionary[clientId])
            {
                allClientReady = false;
                break;
            }
        }

        if (allClientReady)
        {
            gameStarting = true;

            // 1. Tell all clients (including the host) to play the visual sequence
            PlayIntroSequenceClientRpc(skipCutscene);

            // 2. Keep the timer and scene transition on the server
            StartCoroutine(ServerWaitAndLoadScene(skipCutscene));
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void PlayIntroSequenceClientRpc(bool shouldSkip)
    {
        preventInput.SetActive(true);

        if (shouldSkip)
        {
            fadeScript.FadeColor(fadeColorStart, fadeColorEnd, fadeTimer, 0);
        }
        else
        {
            introCutscene.Play();
        }
    }

    private IEnumerator ServerWaitAndLoadScene(bool shouldSkip)
    {
        float waitTime = shouldSkip ? fadeTimer : (float)introCutscene.duration;
        Debug.Log($"Waiting {waitTime} seconds before loading scene...");

        yield return new WaitForSeconds(waitTime);

        LoadScene();
    }

    public void SkipCutscene(bool skip)
    {
        skipCutscene = skip;
    }

    public void LoadScene()
    {
        if (!IsServer) return;

        Debug.Log("Load scene: " + desiredScene);
        ServeYourCountryLobbyScript.Instance.DeleteLobby();
        NetworkManager.Singleton.SceneManager.LoadScene(desiredScene, LoadSceneMode.Single);
    }
}
