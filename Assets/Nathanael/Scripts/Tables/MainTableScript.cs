using Unity.Netcode;
using UnityEngine;

public enum TableType
{
    Normal,
    Spawner,
    Trash,
    Delivery,
    Workbench
}

public enum DeliveryResult
{
    Rejected,
    Accepted,
    Wasted,
    Strike
}

public class MainTableScript : NetworkBehaviour
{
    //[Header("Table References")]
    internal MasterManager masterManager;
    internal TableValidityChecker tableValidityChecker;
    internal RecipeChecker recipeChecker;
    
    [Header("Table Settings")]
    [SerializeField] internal GameObject itemHoldPoint;
    [SerializeField] private GameObject indicator;
    [SerializeField] internal TableType tableType;

    [Header("Start Item")]
    [SerializeField] private ItemType startItemType;
    [SerializeField] private IngridientID startIngridient;
    [SerializeField] private ContainerID startContainer;
    
    //[Header("Table Inventory")]
    internal GameObject tableItemGameobject;
    internal ItemManager tableItemScript;

    internal WorkbenchScript workbenchScript;

    void Awake()
    {
        masterManager = FindAnyObjectByType<MasterManager>();
        tableValidityChecker = masterManager.tableValidityChecker;
        recipeChecker = masterManager.recipeChecker;
        SetIndicatorActive(false); // Set default state before network spawn
    }

    public override void OnNetworkSpawn()
    {
        if (tableType == TableType.Workbench)
        {
            workbenchScript = GetComponent<WorkbenchScript>();
        }
        if (startItemType != ItemType.None && IsServer)
        {
            SpawnStartItem();
        }
    }

    void SpawnStartItem()
    {
        GameObject spawnPrefab = null;
        switch (startItemType)
        {
            case ItemType.Container:
                spawnPrefab = masterManager.itemDatabaseSO.GetContainer(startContainer).Prefab;
                break;
            case ItemType.Ingridient:
                spawnPrefab = masterManager.itemDatabaseSO.GetIngridient(startIngridient).Prefab;
                break;
        }

        if (spawnPrefab == null)
        {
            Debug.LogError("Item in database is missing prefab OR startItemType:" + startItemType + " / startIngridientID: " + startIngridient + " / startContainerID: " + startContainer + " is incorrect");
        }

        //Remove current Item
        if (tableItemGameobject != null) tableItemGameobject.GetComponent<NetworkObject>().Despawn();
        tableItemGameobject = null;
        tableItemScript = null;

        //Create new Item on the server
        GameObject spawned = Instantiate(spawnPrefab, itemHoldPoint.transform.position, Quaternion.identity);
        NetworkObject netObj = spawned.GetComponent<NetworkObject>();
        netObj.Spawn();
        netObj.TrySetParent(NetworkObject, true);

        SyncTableItemClientRpc(netObj.NetworkObjectId);
    }

    public void SetIndicatorActive(bool isActive)
    {
        indicator.SetActive(isActive);
    }

    public bool HasItemOnTable()
    {
        if (tableItemGameobject == null || tableItemScript == null)
        {
            return false;
        }
        return true;
    }

    public GameObject PickupOnServer()
    {
        if (!IsServer || !HasItemOnTable()) return null;

        if (tableItemScript.itemType == ItemType.Container)
        {
            GameObject ingridientGameobject = tableItemScript.containerScript.TakeOutFirstAvailableItem();
            if (ingridientGameobject != null)
            {
                ItemManager ingridientScript = ingridientGameobject.GetComponent<ItemManager>();
                ingridientScript.UpdateRecipeData(null);
                ingridientScript.ResetTimers();
                ingridientScript.currentTableScript = null;
                return ingridientGameobject;
            }
        }

        //Take item from table
        GameObject pickedUpItem = tableItemGameobject;
        ItemManager pickedUpItemScript = tableItemScript;

        pickedUpItemScript.UpdateRecipeData(null);
        pickedUpItemScript.ResetTimers();
        pickedUpItemScript.currentTableScript = null;

        pickedUpItem.GetComponent<NetworkObject>().TryRemoveParent();
        tableItemGameobject = null;
        tableItemScript = null;
        ClearTableClientRpc();

        //Spawn new item
        if (tableType == TableType.Spawner)
        {
            GetComponent<SpawnerTable>().SpawnNewItemServerRpc();
        }
        return pickedUpItem;
    }

    public GameObject Pickup()
    {
        if (tableItemScript.itemType == ItemType.Container)
        {
            GameObject ingridientGameobject = tableItemScript.containerScript.TakeOutFirstAvailableItem();
            if (ingridientGameobject != null)
            {
                ItemManager ingridientScript = ingridientGameobject.GetComponent<ItemManager>();
                ingridientScript.UpdateRecipeData(null);
                ingridientScript.ResetTimers();
                ingridientScript.currentTableScript = null;
                return ingridientGameobject;
            }
        }

        //Take item from table
        GameObject pickedUpItem = tableItemGameobject;
        ItemManager pickedUpItemScript = tableItemScript;

        pickedUpItemScript.UpdateRecipeData(null);
        pickedUpItemScript.ResetTimers();
        pickedUpItemScript.currentTableScript = null;

        UnparentItemServerRpc(pickedUpItem.GetComponent<NetworkObject>().NetworkObjectId);

        //Spawn new item
        if (tableType == TableType.Spawner)
        {
            GetComponent<SpawnerTable>().SpawnNewItemServerRpc();
        }
        return pickedUpItem;
    }

    public void PutDownOnServer(GameObject item, int action)
    {
        if (!IsServer || item == null) return;

        // 0 = Put on Table,
        // 1 = Move to Container, put on Table, 
        // 2 = Combine Items, and put on Table

        NetworkObject heldNetObj = item.GetComponent<NetworkObject>();
        ItemManager itemScript = item.GetComponent<ItemManager>();

        switch (action)
        {
            case 0:
                tableItemGameobject = item;
                break;
            case 1: //Is it a Plate
                if (tableItemScript.itemType == ItemType.Container)
                {
                    ContainerScript containerScript = tableItemScript.containerScript;
                    containerScript.AddItem(item);
                }
                else if (itemScript.itemType == ItemType.Container)
                {
                    ContainerScript containerScript = itemScript.containerScript;
                    containerScript.AddItem(tableItemGameobject);
                    tableItemGameobject = item;
                }
                break;
            case 2: //Combine Ingridients
                IngridientID combinationResult = masterManager.recipeChecker.CombinationRecipeCheck(itemScript.ingridientScript, tableItemScript.ingridientScript);
                tableItemGameobject.GetComponent<NetworkObject>().Despawn();
                tableItemGameobject = null;
                tableItemScript = null;
                heldNetObj.Despawn();
                GameObject newItemPrefab = masterManager.itemDatabaseSO.GetIngridient(combinationResult).Prefab;
                GameObject combined = Instantiate(newItemPrefab, itemHoldPoint.transform.position, Quaternion.identity);
                combined.GetComponent<NetworkObject>().Spawn();
                tableItemGameobject = combined;
                break;
        }

        //Destroy item if bin
        if (tableType == TableType.Trash)
        {
            SoundManager.PlaySound(
                Sound.Trash,
                masterManager.audioDatabaseSO,
                gameObject);
            tableItemGameobject.GetComponent<NetworkObject>().Despawn();
            ClearTableClientRpc();
            return;
        }

        //Place item
        NetworkObject finalNetObj = tableItemGameobject.GetComponent<NetworkObject>();
        finalNetObj.TrySetParent(NetworkObject, true);
        SyncTableItemClientRpc(finalNetObj.NetworkObjectId);

        //Get item script
        tableItemScript = tableItemGameobject.GetComponent<ItemManager>();
        tableItemScript.currentTableScript = this;
        if (tableType == TableType.Workbench)
        {
            workbenchScript.CheckHeldItemRecipe();
        }

        if (tableType == TableType.Delivery && tableItemScript.itemType == ItemType.Container)
        {
            if (!tableItemScript.containerScript.containerData.isForDelivery)
                return;

            DiningTable diningTableScript = GetComponent<DiningTable>();

            DeliveryResult result = diningTableScript.EvaluateDelivery(tableItemScript.containerScript);

            switch (result)
            {
                case DeliveryResult.Rejected:
                    Debug.Log("Delivery Rejected");
                    break;
                case DeliveryResult.Accepted:
                    if (diningTableScript.OrderFulfilled(tableItemGameobject))
                    {
                        Debug.Log("Delivery Accepted");
                        //ClearTableClientRpc(); //Destroys plate. This is now handled in OrderFulfilled
                    }
                    break;
                case DeliveryResult.Wasted:
                    Debug.Log("Delivery Wasted");
                    tableItemScript.containerScript.ClearItems();
                    break;
                case DeliveryResult.Strike:
                    Debug.Log("Delivery Strike");
                    masterManager.suspicionManager.AddStrike();
                    tableItemScript.containerScript.ClearItems();
                    break;
            }
        }
    }

    public void PutDownItem(GameObject item, int action)
    {
        PutDownItemServerRpc(item.GetComponent<NetworkObject>().NetworkObjectId, action);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void PutDownItemServerRpc(ulong itemNetId, int action)
    {
        if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(itemNetId, out NetworkObject heldNetObj))
        {
            return;
        }

        PutDownOnServer(heldNetObj.gameObject, action);
    }

    public void InteractPress()
    {
        if (tableType == TableType.Workbench || tableType == TableType.Delivery)
        {
            InteractPressServerRpc();
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void InteractPressServerRpc()
    {
        if (tableType == TableType.Workbench)
        {
            workbenchScript.ToggleActivation();
        }
        if (tableType == TableType.Delivery)
        {
            DiningTable diningTable = GetComponent<DiningTable>();
            diningTable.TakeOrder();
        }
    }

    public void InteractHold()
    {
        if (!HasItemOnTable())
            return;
        if (tableType == TableType.Workbench)
        {
            InteractHoldServerRpc();
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void InteractHoldServerRpc()
    {
        workbenchScript.ProssesWorkbench();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void UnparentItemServerRpc(ulong itemNetId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(itemNetId, out NetworkObject netObj))
            netObj.TryRemoveParent();

        ClearTableClientRpc();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SyncTableItemClientRpc(ulong itemNetId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(itemNetId, out NetworkObject netObj))
        {
            tableItemGameobject = netObj.gameObject;
            tableItemGameobject.transform.position = itemHoldPoint.transform.position;
            tableItemGameobject.transform.rotation = Quaternion.identity;
            tableItemScript = tableItemGameobject.GetComponent<ItemManager>();
            tableItemScript.currentTableScript = this;
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    internal void ClearTableClientRpc()
    {
        tableItemGameobject = null;
        tableItemScript = null;
    }

    // Removes the item from the game and clears the table inventory.
    public void RemoveTableItem()
    {
        if (!IsServer) return;

        if (!HasItemOnTable()) return;

        // Remove contained ingredients before removing the container.
        if (tableItemScript.itemType == ItemType.Container)
        {
            tableItemScript.containerScript.ClearItems();
        }

        NetworkObject netObj = tableItemGameobject.GetComponent<NetworkObject>();

        if (netObj != null && netObj.IsSpawned)
        {
            netObj.Despawn();
        }

        tableItemGameobject = null;
        tableItemScript = null;

        ClearTableClientRpc();
    }
}
