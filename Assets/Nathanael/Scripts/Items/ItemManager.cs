using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ItemManager : NetworkBehaviour
{
    public ItemType itemType;

    [Header("Data")]
    [SerializeField] internal ItemDatabaseSO itemDatabaseSO;
    internal MasterManager masterManager;
    internal IngridientScript ingridientScript;
    internal ContainerScript containerScript;

    [Header("ProgressBar")]
    [SerializeField] private Image fillImage;
    [SerializeField] private GameObject progressBar;
    [SerializeField] private UIImageFlash uIImageFlash;
    private float progressBarTimeOut = 2;
    private float currentProgressBarTimeOut;
    private float currentBarFill;
    private float neededBarFill;

    [Header("Location")]
    internal MainTableScript currentTableScript;
    internal float currentTime;
    private RecipeData currentRecipeData;

    void Awake()
    {
        masterManager = FindAnyObjectByType<MasterManager>();
        currentTableScript = null;
        progressBar.SetActive(false);

        switch (itemType)
        {
            case ItemType.None:
                Debug.LogError("No Itemtype Selected");
            break;
            case ItemType.Container:
                containerScript = GetComponent<ContainerScript>();
            break;
            case ItemType.Ingridient:
                ingridientScript = GetComponent<IngridientScript>();
            break;
        }
    }

    void Update()
    {
        if (!IsServer)
        {
            // Clients only handle the visual timeout to hide the bar if updates stop
            if (progressBar != null && progressBar.activeSelf)
            {
                if (currentProgressBarTimeOut >= 0)
                {
                    currentProgressBarTimeOut -= Time.deltaTime;
                }
                else
                {
                    ResetTimers();
                }
            }
            return;
        }

        if (currentTableScript == null) return;
        if (currentTableScript.tableType != TableType.Workbench) return;

        //Is there a valid recipe in the recipe database
        
        if (currentRecipeData == null) return;
        
        if (currentProgressBarTimeOut >= 0)
        {
            currentProgressBarTimeOut -= Time.deltaTime;
        } 
        else 
        {
            ResetTimers();
        }
        if (currentTime < currentRecipeData.time)
        {
            return;
        }
        
        IngridientData newIngridient = itemDatabaseSO.GetIngridient(currentRecipeData.result);
        
        if (newIngridient == null) 
        {
            Debug.LogError("Missing result asset");
            return;
        }
        GameObject resultGameObject = Instantiate(newIngridient.Prefab, currentTableScript.itemHoldPoint.transform.position, Quaternion.identity);
        NetworkObject resultNetObj = resultGameObject.GetComponent<NetworkObject>();
        resultNetObj.Spawn();
        if (currentTableScript.workbenchScript.workbenchName == WorkbenchName.Oven)
        {
            SoundManager.PlaySound(
                Sound.OrderComplete,
                masterManager.audioDatabaseSO,
                gameObject);
        }

        switch (itemType)
        {
            case ItemType.Ingridient:
                resultNetObj.TrySetParent(currentTableScript.NetworkObject, true);
                SyncResultItemClientRpc(currentTableScript.NetworkObjectId, resultNetObj.NetworkObjectId);
                currentRecipeData = null;
                currentTableScript.workbenchScript.CheckHeldItemRecipe();

                ResetTimersClientRpc();
                GetComponent<NetworkObject>().Despawn();
                break;
            case ItemType.Container:
                containerScript.ClearItems();
                containerScript.AddItem(resultGameObject);
                currentRecipeData = null;
                ResetTimersClientRpc();
                currentTableScript.workbenchScript.CheckHeldItemRecipe();
                break;
        }

    }

    public void UpdateRecipeData(RecipeData newRecipeData)
    {
        currentRecipeData = newRecipeData;
        if (!IsServer)
        {
            return;
        }

        if (newRecipeData != null)
        {
            SyncRecipeTimeClientRpc(newRecipeData.time);
        }
        else
        {
            ResetTimersClientRpc();
        }
    }

    public void UpdateProgressBar()
    {
        if (IsServer)
        {
            SyncProgressBarClientRpc(currentTime, currentRecipeData.time);
        }
    }

    public void ResetTimers()
    {
        currentTime = 0f;
        progressBar.SetActive(false);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SyncRecipeTimeClientRpc(float neededTime)
    {
        neededBarFill = neededTime;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SyncProgressBarClientRpc(float serverTime, float neededTime)
    {
        if (progressBar == null) return;
        Quaternion lookRotation = Camera.main.transform.rotation;
        progressBar.transform.rotation = lookRotation;

        currentTime = serverTime;
        currentBarFill = serverTime;
        neededBarFill = neededTime;
        if (currentBarFill / neededBarFill > 0)
        {
            progressBar.SetActive(true);
            fillImage.fillAmount = currentBarFill / neededBarFill;
            if (uIImageFlash != null)
            {
                uIImageFlash.inputValue = currentBarFill / neededBarFill;
                if (uIImageFlash.inputValue > uIImageFlash.startFlashPast)
                    SoundManager.PlaySound(
                        Sound.OvenBurnWarning,
                        masterManager.audioDatabaseSO,
                        gameObject);
            }
                
        }
        else progressBar.SetActive(false);
        currentProgressBarTimeOut = progressBarTimeOut;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ResetTimersClientRpc()
    {
        ResetTimers();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SyncResultItemClientRpc(ulong tableNetId, ulong resultNetId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(tableNetId, out NetworkObject tableNetObj) &&
            NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(resultNetId, out NetworkObject resultNetObj))
        {
            MainTableScript table = tableNetObj.GetComponent<MainTableScript>();
            table.tableItemGameobject = resultNetObj.gameObject;
            table.tableItemGameobject.transform.position = table.itemHoldPoint.transform.position;
            table.tableItemScript = resultNetObj.GetComponent<ItemManager>();
            table.tableItemScript.currentTableScript = table;
        }
    }

    // Determines whether this item is visibly suspicious.
    public bool IsSuspicious()
    {
        switch (itemType)
        {
            case ItemType.Ingridient:
                return ingridientScript != null && ingridientScript.ingridientData != null && ingridientScript.ingridientData.isSuspicious;

            case ItemType.Container:
                return containerScript != null && containerScript.ContainsSuspiciousItems();

            default:
                return false;
        } 
    }
}
