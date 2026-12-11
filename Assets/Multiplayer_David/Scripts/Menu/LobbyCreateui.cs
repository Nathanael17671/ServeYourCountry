using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(MenuBounceSlide))]
public class LobbyCreateui : MonoBehaviour
{
    [SerializeField] private TMP_InputField lobbyNameInputField;
    private MenuBounceSlide menuBounceSlide;

    private void Awake()
    {
        menuBounceSlide = GetComponent<MenuBounceSlide>();
    }

    public void OnCreatePrivateGame()
    {
        ServeYourCountryLobbyScript.Instance.CreateLobby(lobbyNameInputField.text, true);
    }

    public void OnCreatePublicGame()
    {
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
