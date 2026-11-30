using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class AlwaysActiveTable : NetworkBehaviour
{
    private MainTableScript mainTableScript;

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
        if (!mainTableScript.HasItemOnTable()) return;
        if (!mainTableScript.workbenchScript.hasValidRecipe) return;

        mainTableScript.tableItemScript.currentTime += Time.deltaTime;
        mainTableScript.tableItemScript.UpdateProgressBar(WorkbenchType.AlwaysActive); 
        
    }
}
