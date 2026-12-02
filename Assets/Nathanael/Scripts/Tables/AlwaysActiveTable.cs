using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class AlwaysActiveTable : NetworkBehaviour
{
    private MainTableScript mainTableScript;
    private bool isAudioPlaying = false;
    [SerializeField] private SoundManager.Sound tableActiveSound;

    void Awake()
    {
        mainTableScript = GetComponent<MainTableScript>();
    }

    void Update()
    {
        //  if (mainTableScript.masterManager.pauseManager.isPaused) return;
        if (!IsServer)
        {
            return;
        }
        if (!mainTableScript.HasItemOnTable()) 
        {
            AudioOff();
            return;
        }
        if (!mainTableScript.workbenchScript.hasValidRecipe) 
        {
            AudioOff();
            return;
        }
        AudioOn();
        mainTableScript.tableItemScript.currentTime += Time.deltaTime;
        mainTableScript.tableItemScript.UpdateProgressBar(WorkbenchType.AlwaysActive); 
        
    }

    void AudioOn()
    {
        if (!isAudioPlaying)
        {
            isAudioPlaying = true;
            SoundManager.PlayLoopingSound(
                tableActiveSound,
                mainTableScript.masterManager.audioDatabaseSO,
                gameObject);
        }
    }

    void AudioOff()
    {
        if (isAudioPlaying)
        {
            isAudioPlaying = false;
            SoundManager.StopLoopingSound(tableActiveSound, gameObject);
        }
    }
}
