using UnityEngine;

public class PauseManager : MonoBehaviour
{

    [SerializeField] internal bool isPaused = false;
    [SerializeField] private GameObject pauseScreen;

    void Awake()
    {
        UnPause();
    }

    void Update()
    {
        /*/
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) 
            {
                UnPause();
            } 
            else if (!isPaused) 
            {
                Pause();
            }
        }
        /*/
    }
    void Pause()
    {
        isPaused = true;
        pauseScreen.SetActive(true);
    }

    void UnPause()
    {
        isPaused = false;
        pauseScreen.SetActive(false);
    }
}
