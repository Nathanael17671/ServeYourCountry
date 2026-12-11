using UnityEngine;
using Unity.Netcode;

public class PlayerInGameMenu : NetworkBehaviour
{
    [SerializeField] private GameObject inGameMenu;
    private MenuBounceSlide menuBounceSlide;

    void Awake()
    {
        menuBounceSlide = inGameMenu.GetComponent<MenuBounceSlide>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !inGameMenu.activeInHierarchy)
        {
            inGameMenu.SetActive(true);
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && inGameMenu.activeInHierarchy)
        {
            menuBounceSlide.Close();
        }
    }
}
