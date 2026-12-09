using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialChainManager : MonoBehaviour
{
    [SerializeField] private TutorialChain[] tutorialChains;
    
    [Header("End Game - Level")]
    [SerializeField] private bool loadNextLevel = false;
    [SerializeField] private string nextLevelName;
    
    [Header("End Game - Fade")]
    [SerializeField] private Fade fadeScript;
    [SerializeField] private float fadeTimer = 3f;
    [SerializeField] private Color fadeColorStart = new Color(1, 1, 1, 0);
    [SerializeField] private Color fadeColorEnd = new Color(1, 1, 1, 1);
    
    void Start() 
    {
        foreach(TutorialChain tutorialChain in tutorialChains)
        {
            tutorialChain.tutorialChainManager = this;
        }
    }

    public IEnumerator EndGame()
    {
        Debug.Log("End Game");
        
        if (loadNextLevel)
        {
            fadeScript.FadeColor(fadeColorStart, fadeColorEnd, fadeTimer);
            yield return new WaitForSeconds(fadeTimer);
            SceneManager.LoadScene(nextLevelName);
        }
        else
        {
            //gameManager.TriggerVictory();
        }
    }
}
