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

    private Dictionary<ulong, bool> playerReadyDictionary;

    private void Awake()
    {
        preventInput.SetActive(false);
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
            StartCoroutine(StartGame());
        }
    }

    public void SkipCutscene(bool skip)
    {
        skipCutscene = skip;
    }

    public IEnumerator StartGame()
    {
        Debug.Log("Start Game");
        preventInput.SetActive(true);
        
        if (skipCutscene)
        {
            fadeScript.FadeColor(fadeColorStart, fadeColorEnd, fadeTimer, 0);
            Debug.Log("Wait for cutscene: " + fadeTimer + " Seconds");
            yield return new WaitForSeconds(fadeTimer);
        }
        else
        {
            introCutscene.Play();
            Debug.Log("Wait for cutscene: " + (float)introCutscene.duration + " Seconds");
            yield return new WaitForSeconds((float)introCutscene.duration);
        }
        LoadScene();
    }

    public void LoadScene()
    {
        Debug.Log("Load scene: " + desiredScene);
        ServeYourCountryLobbyScript.Instance.DeleteLobby();
        NetworkManager.Singleton.SceneManager.LoadScene(desiredScene, LoadSceneMode.Single);
    }
}
