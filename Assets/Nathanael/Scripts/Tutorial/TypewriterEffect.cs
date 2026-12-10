using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class Typewriter : MonoBehaviour
{
    [Header("Referances")]
    [SerializeField] private TMP_Text tMP_Text;
    [SerializeField] private GameObject dialougeObject;
    

    [Header("Settings")]
    [SerializeField] private float startupWait = 0f;
    [SerializeField] private bool isPaused;
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private float displayTimeAfterWriten = 5f;

    [Header("Text")]
    [TextArea(3, 10)] public List<string> dialougeText = new List<string>();

    [Header("End Game")]
    [SerializeField] private bool canEndLevel = false;

    [Header("End Game - Level")]
    [SerializeField] private bool loadNextLevel = false;
    [SerializeField] private string nextLevelName;
    
    [Header("End Game - Fade")]
    [SerializeField] private Fade fadeScript;
    [SerializeField] private float fadeTimer = 3f;
    [SerializeField] private Color fadeColorStart = new Color(1, 1, 1, 0);
    [SerializeField] private Color fadeColorEnd = new Color(1, 1, 1, 1);
    
    private int currentDialougeInt;
    private string currentGoal;
    internal bool isTyping = false;
    private bool visible;
    internal bool endGameAfterDialouge = false;
    

    void Start()
    {
        dialougeObject.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isTyping == false)
        {
            StartTexting();
        }
    }

    void StartTexting()
    {
        if(dialougeText.Count > currentDialougeInt)
        {
            visible = true;
            StartCoroutine(TypeText());
        }
        else if (visible == true)
        {
            visible = false;
            dialougeObject.gameObject.SetActive(false);
            Debug.Log("There is no more Dialouge");
            if (endGameAfterDialouge == true) StartCoroutine(EndGame());
        }
    }

    IEnumerator TypeText()
    {
        isTyping = true;
        if (startupWait > 0)
        {
            yield return new WaitForSeconds(startupWait);
            startupWait = 0;
        }
            
        dialougeObject.gameObject.SetActive(true);
        currentGoal = dialougeText[currentDialougeInt];

        tMP_Text.maxVisibleCharacters = 0;
        tMP_Text.text = currentGoal;
        Canvas.ForceUpdateCanvases();
        tMP_Text.ForceMeshUpdate();
        int characterCount = tMP_Text.textInfo.characterCount;

        for (int i = 0; i <= characterCount; i++)
        {
            while (isPaused == true)
            {
                yield return new WaitForSeconds(typingSpeed);
            }

            tMP_Text.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }
        
        yield return new WaitForSeconds(displayTimeAfterWriten);
        while (isPaused == true)
        {
            yield return new WaitForSeconds(1);
        }
        currentDialougeInt++;
        isTyping = false;
    }

    IEnumerator EndGame()
    {
        if (canEndLevel == false) yield break;
        Debug.Log("End Game");
        
        if (loadNextLevel)
        {
            fadeScript.FadeColor(fadeColorStart, fadeColorEnd, fadeTimer, 0);
            yield return new WaitForSeconds(fadeTimer);
            SceneManager.LoadScene(nextLevelName);
        }
        else
        {
            //gameManager.TriggerVictory();
        }
    }
}