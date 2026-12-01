using UnityEngine;

public class CharacterSelectPlayer : MonoBehaviour
{
    [SerializeField] private int playerIndex;
    private GameObject playerObj;

    private void Start()
    {
        playerObj = this.gameObject;

        ServeYourCountryMultiplayer.Instance.OnPlayerDataNetworkListChange += Instance_OnPlayerDataNetworkListChange;

        UpdatePlayer();
    }

    private void Instance_OnPlayerDataNetworkListChange(object sender, System.EventArgs e)
    {
        UpdatePlayer();
    }

    private void UpdatePlayer()
    {
        if (ServeYourCountryMultiplayer.Instance.IsPlayerIndexConnected(playerIndex))
        {
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Show()
    {
        playerObj.SetActive(true);
    }

    private void Hide()
    {
        playerObj.SetActive(false);
    }
}
