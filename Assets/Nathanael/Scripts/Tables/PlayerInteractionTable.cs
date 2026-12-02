using UnityEngine;

public class PlayerInteractionTable : MonoBehaviour
{
    private MainTableScript mainTableScript;
    public float progressAmount = 0.25f;

    void Awake()
    {
        mainTableScript = GetComponent<MainTableScript>();
    }

    public void ProssesItemProgress()
    {
        if (!mainTableScript.workbenchScript.hasValidRecipe) return;
        
        mainTableScript.tableItemScript.currentTime += progressAmount;
        mainTableScript.tableItemScript.UpdateProgressBar(WorkbenchType.PlayerInteraction);
        
    }
}
