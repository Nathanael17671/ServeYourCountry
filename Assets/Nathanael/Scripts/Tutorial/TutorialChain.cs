using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialChain : MonoBehaviour
{
    internal TutorialChainManager tutorialChainManager;

    [Header("Interact")]
    [SerializeField] private GameObject nextChain;
    [SerializeField] private float waitTime;
    private bool hasWaited;

    [Header("Other")]
    [SerializeField] private bool startOfChain = false;
    [SerializeField] private bool endOfChain = false;

    [Header("Detector")]
    [SerializeField] private bool useDetector = false;
    [SerializeField, TextArea(3, 5)] private string notes;
    internal bool interacted = false;

    /*
    [Header("Typewriter")]
    [SerializeField] private bool useTypewriter = false;
    [SerializeField] private Typewriter typewriter;
    [SerializeField][TextArea(3, 10)] private List<string> newDialouge = new List<string>();
    [SerializeField] private bool endGameAfterDialouge = false;
    */

    void Awake()
    {
        if (startOfChain) 
            gameObject.SetActive(true);
        else
            gameObject.SetActive(false);
    }

    void Start()
    {
        /*
        if (useTypewriter)
        {
            AddTypewriterDialouge();
        }
        */
        StartCoroutine(Wait());
    }

    void Update()
    {
        if (useDetector)
            if (!interacted)
                return;
        
        if (hasWaited)
            NextChain();
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(waitTime);
        hasWaited = true;
    }

    void NextChain()
    {
        if (endOfChain)
        {
            StartCoroutine(tutorialChainManager.EndGame());
        } 
        else 
        {
            if (nextChain != null)
            {
                nextChain.SetActive(true);
            } else Debug.LogWarning("Next Interaction Detector is missing");
        }
        gameObject.SetActive(false);
    }
    

    /*
    void AddTypewriterDialouge()
    {
        foreach (string text in newDialouge)
        {
            typewriter.dialougeText.Add(text);
        }
        
        if (endGameAfterDialouge == true)
        {
            typewriter.endGameAfterDialouge = true;
        }
    }
    */
}
