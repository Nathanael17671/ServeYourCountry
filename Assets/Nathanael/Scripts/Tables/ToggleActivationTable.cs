using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ToggleActivationTable : NetworkBehaviour
{
    private MainTableScript mainTableScript;
    internal bool tableIsActive = false;
    [SerializeField] private GameObject tableActiveDisplay;
    [SerializeField] private GameObject tableInactiveDisplay;
    [SerializeField] private Sound tableActiveSound;

    void Awake()
    {
        mainTableScript = GetComponent<MainTableScript>();
    }

    void Start()
    {
        if (tableActiveDisplay != null)
            tableActiveDisplay.SetActive(false);
        if (tableInactiveDisplay != null)
            tableInactiveDisplay.SetActive(true);
    }

    public void ToggleProsses()
    {
        if (tableIsActive)
        {
            //Debug.Log("OFF");
            ProssesToggleOff();
        }
        else
        {
            //Debug.Log("ON");
            ProssesToggleOn();
        }
    }

    void ProssesToggleOn()
    {
        if (IsServer)
        {
            if (mainTableScript.HasItemOnTable() && mainTableScript.workbenchScript.hasValidRecipe)
                SyncProssesToggleClientRpc(true);
        }
    }


    public void ProssesToggleOff()
    {
        if (IsServer)
        {
            SyncProssesToggleClientRpc(false);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void SyncProssesToggleClientRpc(bool isActive)
    {
        tableActiveDisplay.SetActive(isActive);
        tableInactiveDisplay.SetActive(!isActive);
        tableIsActive = isActive;
        mainTableScript.workbenchScript.canPickupPutDown = !isActive;

        if (isActive)
        {
            if (mainTableScript.HasItemOnTable() && mainTableScript.workbenchScript.hasValidRecipe)
            {
                SoundManager.PlayLoopingSound(
                    tableActiveSound,
                    mainTableScript.masterManager.audioDatabaseSO,
                    gameObject);
            }
        }
        else
        {
            SoundManager.StopLoopingSound(tableActiveSound, gameObject);
        }
    }

    void Update()
    {
        // if (mainTableScript.masterManager.pauseManager.isPaused) return;
        if (!IsServer)
        {
            return;
        }

        if (!tableIsActive) return;
        if (!mainTableScript.HasItemOnTable()) return;
        if (!mainTableScript.workbenchScript.hasValidRecipe)
        {
            ProssesToggleOff();
            return;
        }
        mainTableScript.tableItemScript.currentTime += Time.deltaTime;
        mainTableScript.tableItemScript.UpdateProgressBar(WorkbenchType.ToggleActivation);        
    }
}
