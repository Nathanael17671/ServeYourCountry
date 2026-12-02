using UnityEngine;

public class PlayerInteractionTable : MonoBehaviour
{
    private MainTableScript mainTableScript;
    public float progressAmount = 0.25f;
    [SerializeField] private SoundManager.Sound progressSound;

    void Awake()
    {
        mainTableScript = GetComponent<MainTableScript>();
    }

    public void ProssesItemProgress()
    {
        if (!mainTableScript.workbenchScript.hasValidRecipe) return;
        mainTableScript.tableItemScript.currentTime += progressAmount;
        mainTableScript.tableItemScript.UpdateProgressBar(WorkbenchType.PlayerInteraction);
        SoundManager.PlaySound(
                progressSound,
                mainTableScript.masterManager.audioDatabaseSO,
                gameObject);
    }
}
