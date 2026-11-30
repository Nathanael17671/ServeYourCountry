using Unity.Netcode;
using UnityEngine;

public class SpawnerTable : NetworkBehaviour
{
    private MainTableScript mainTableScript;
    [SerializeField] internal ItemType spawnItemType;
    [SerializeField] internal IngridientID spawnIngridientID;
    [SerializeField] internal ContainerID spawnContainerID;
    private GameObject spawnItemPrefab;

    void Awake()
    {
        mainTableScript = GetComponent<MainTableScript>();
    }

    public override void OnNetworkSpawn()
    {     
        ItemDatabaseSO itemDatabaseSO = mainTableScript.masterManager.itemDatabaseSO;
        switch (spawnItemType)
        {
            case ItemType.Container:
                spawnItemPrefab = itemDatabaseSO.GetContainer(spawnContainerID).Prefab;
            break;
            case ItemType.Ingridient:
                spawnItemPrefab = itemDatabaseSO.GetIngridient(spawnIngridientID).Prefab;
            break;
        }
        if (spawnItemPrefab == null)
        {
            Debug.LogError("Error Source: SpawnerTable. Item in database is missing prefab OR spawnItemType:" + spawnItemType + " / spawnIngridientID: " + spawnIngridientID + " / spawnContainerID: " + spawnContainerID + " is incorrect");
        }
        if (IsServer)
        {
            SpawnNewItemServerRpc();
        }
    }

    // RequireOwnership = false allows ANY client (not just the host) to trigger a plate respawn when they pick one up!
    [Rpc(SendTo.Server)]
    public void SpawnNewItemServerRpc()
    {
        if (mainTableScript.tableItemGameobject != null)
        {
            if (mainTableScript.tableItemGameobject.TryGetComponent(out NetworkObject oldNetObj) && oldNetObj.IsSpawned)
            {
                oldNetObj.Despawn(); // Destroys it for all clients
            }
            else
            {
                Destroy(mainTableScript.tableItemGameobject);
            }
        }

        GameObject newItem = Instantiate(spawnItemPrefab, mainTableScript.itemHoldPoint.transform.position, Quaternion.identity);
        NetworkObject newNetObj = newItem.GetComponent<NetworkObject>();

        // this line makes it so everyone sees it
        newNetObj.Spawn();
        newNetObj.TrySetParent(this.NetworkObject, true);
        SyncTableItemReferencesClientRpc(newNetObj.NetworkObjectId);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SyncTableItemReferencesClientRpc(ulong spawnedItemNetworkId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(spawnedItemNetworkId, out NetworkObject itemNetObj))
        {
            GameObject itemObj = itemNetObj.gameObject;

            itemObj.transform.position = mainTableScript.itemHoldPoint.transform.position;

            // Update the script references on every players pc
            mainTableScript.tableItemGameobject = itemObj;
            mainTableScript.tableItemScript = itemObj.GetComponent<ItemManager>();
            mainTableScript.tableItemScript.currentTableScript = mainTableScript;
        }
    }
}
