using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(MenuBounceSlide))]
public class LobbyCreateui : MonoBehaviour
{
    [SerializeField] private TMP_InputField lobbyNameInputField;
    [SerializeField] private GameObject preventMoreLobbys;
    private MenuBounceSlide menuBounceSlide;

    private void Awake()
    {
        menuBounceSlide = GetComponent<MenuBounceSlide>();
    }

    public void OnCreatePrivateGame()
    {
        if (string.IsNullOrWhiteSpace(lobbyNameInputField.text))
        {
            Debug.LogWarning("No name Entered!");
            return;
        }
        // preventMoreLobbys.SetActive(true);
        ServeYourCountryLobbyScript.Instance.CreateLobby(lobbyNameInputField.text, true);
    }

    public void OnCreatePublicGame()
    {
        if (string.IsNullOrWhiteSpace(lobbyNameInputField.text))
        {
            Debug.LogWarning("No name Entered!");
            return;
        } 
        // preventMoreLobbys.SetActive(true);
        ServeYourCountryLobbyScript.Instance.CreateLobby(lobbyNameInputField.text, false);
    }

    public void OnBackButton()
    {
        Hide();
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    private void Hide()
    {
        menuBounceSlide.Close();
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
}
