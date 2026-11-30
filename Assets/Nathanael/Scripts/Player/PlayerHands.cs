using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class PlayerHands : NetworkBehaviour
{
    private MasterManager masterManager;
    public GameObject heldItem;
    public GameObject itemHoldPoint;
    private Collider currentTableCollider;
    private MainTableScript tableScript;

    void Awake()
    {
        masterManager = FindAnyObjectByType<MasterManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsOwner) return;

        if (other.gameObject.CompareTag("Table"))
        {
            currentTableCollider = other;
            tableScript = currentTableCollider.GetComponent<TableColider>().mainTableScript;
            other.GetComponent<TableColider>().mainTableScript.SetIndicatorActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!IsOwner) return;

        if (other == currentTableCollider)
        {
            currentTableCollider = null;
            tableScript = null;
            other.GetComponent<TableColider>().mainTableScript.SetIndicatorActive(false);
        }
    }

    void Update()
    {
        // if (masterManager.pauseManager.isPaused) return;
        if (!IsOwner)
        {
            return;
        }

        if (currentTableCollider != null)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Grab();
            }
            if (Input.GetKeyDown(KeyCode.Q))
            {
                UsePress();
            }
            if (Input.GetKey(KeyCode.Q))
            {
                UseHold();
            }
        }
    }

    private void LateUpdate()
    {
        if (heldItem != null && itemHoldPoint != null)
        {
            heldItem.transform.position = itemHoldPoint.transform.position;
            heldItem.transform.rotation = itemHoldPoint.transform.rotation;
        }
    }

    void Grab()
    {
        //Check if hands are empty
        if (heldItem == null)
        {
            if (tableScript.tableValidityChecker.CanPickup(tableScript))
            {
                //Move item from table to hands
                GameObject newHandItem = tableScript.Pickup();
                AddItemToHands(newHandItem);
            }
        }

        //Check if item in hands
        else if (heldItem != null)
        {
            // 0 = Do Nothing, 
            // 1 = Put on Table,
            // 2 = Put in Hand (Not in use), 
            // 3 = Move to Plate, put on Table, 
            // 4 = Move to Plate, put in Hand
            // 5 = Combine Items, and put on Table
            // 6 = Combine Items, and put in Hands
            GameObject newItem = heldItem;
            switch (tableScript.tableValidityChecker.CanPutDown(tableScript, heldItem))
            {
                case 0:
                break;
                case 1:
                    RemoveItemFromHands();
                    tableScript.PutDownItem(newItem, 0);
                break;
                case 2:
                    Debug.Log("idk man. you should not be able to get this yet");
                break;
                case 3:
                    RemoveItemFromHands();
                    tableScript.PutDownItem(newItem,1);
                    //Debug.Log("Can put down. PLATE!");
                break;
                case 4:
                    RemoveItemFromHands();
                    tableScript.PutDownItem(newItem,1);
                    newItem = tableScript.Pickup();
                    AddItemToHands(newItem);
                    //Debug.Log("Can pick up. PLATE!");
                break;
                case 5:
                    RemoveItemFromHands();
                    tableScript.PutDownItem(newItem,2);
                    //Debug.Log("Can put down. Combination");
                break;
                case 6:
                    RemoveItemFromHands();
                    tableScript.PutDownItem(newItem,2);
                    newItem = tableScript.Pickup();
                    AddItemToHands(newItem);
                    //Debug.Log("Can pick up. Combination");
                break;
            }
        }
    }

    void RemoveItemFromHands()
    {
        if (heldItem == null) return;
        ulong oldItemId = heldItem.GetComponent<NetworkObject>().NetworkObjectId;
        if (heldItem.TryGetComponent(out NetworkTransform netTransform))
        {
            netTransform.enabled = true;
        }
        heldItem = null;
        ClearHeldItemServerRpc(oldItemId);
    }

    [Rpc(SendTo.Server)]
    private void ClearHeldItemServerRpc(ulong oldItemId)
    {
        ClearHeldItemClientRpc(oldItemId);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ClearHeldItemClientRpc(ulong oldItemId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(oldItemId, out NetworkObject oldNetObj))
        {
            if (oldNetObj.TryGetComponent(out NetworkTransform netTransform))
            {
                netTransform.enabled = true;
            }
        }
        if (heldItem != null && heldItem.GetComponent<NetworkObject>().NetworkObjectId == oldItemId)
        {
            heldItem = null;
        }
    }

    void AddItemToHands(GameObject item)
    {
        if (item == null) return;
        heldItem = item;
        if (heldItem.TryGetComponent(out NetworkTransform netTransform))
        {
            netTransform.enabled = false;
        }
        AddItemToHandsServerRpc(item.GetComponent<NetworkObject>().NetworkObjectId);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SyncHeldItemClientRpc(ulong itemNetId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(itemNetId, out NetworkObject itemNetObj))
        {
            heldItem = itemNetObj.gameObject;
            if (heldItem.TryGetComponent(out NetworkTransform netTransform))
            {
                netTransform.enabled = false;
            }
            heldItem.transform.position = itemHoldPoint.transform.position;
            heldItem.transform.rotation = itemHoldPoint.transform.rotation;
        }
    }

    [Rpc(SendTo.Server)]
    private void AddItemToHandsServerRpc(ulong itemNetId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(itemNetId, out NetworkObject itemNetObj))
        {
            itemNetObj.TrySetParent(NetworkObject, false);
            SyncHeldItemClientRpc(itemNetId);
        }
    }

    void UsePress()
    {
        tableScript.InteractPress();
    }

    void UseHold()
    {
        tableScript.InteractHold();
    }
}
