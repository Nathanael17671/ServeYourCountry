using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class PlayerHands : NetworkBehaviour
{
    [Header("Animation")]
    [SerializeField] private PlayerAnimationController animationController;

    private MasterManager masterManager;
    public GameObject heldItem;
    public GameObject itemHoldPoint;
    private Collider currentTableCollider;
    private MainTableScript tableScript;

    public float progressCooldown = 0.25f;
    private float currentProgressCooldown;

    void Awake()
    {
        masterManager = FindAnyObjectByType<MasterManager>();

        if (animationController == null) animationController = GetComponentInChildren<PlayerAnimationController>();    
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsOwner)
        {
            return;
        }
        if (!other.gameObject.CompareTag("Table"))
        {
            return;
        }

        if (currentTableCollider != null && other != currentTableCollider)
        {
            currentTableCollider.GetComponent<TableColider>().mainTableScript.SetIndicatorActive(false);
            currentTableCollider = null;
            tableScript = null;
        }
        currentTableCollider = other;
        tableScript = currentTableCollider.GetComponent<TableColider>().mainTableScript;
        other.GetComponent<TableColider>().mainTableScript.SetIndicatorActive(true);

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
        if (!IsOwner)
        {
            return;
        }

        // if (mainTableScript.masterManager.pauseManager.isPaused) return;
        if (currentProgressCooldown > 0)
            currentProgressCooldown -= Time.deltaTime;
        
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
        if (tableScript == null) return;

        bool hasHeldItem = heldItem != null;
        ulong heldNetId = hasHeldItem ? heldItem.GetComponent<NetworkObject>().NetworkObjectId : 0;

        GrabServerRpc(tableScript.NetworkObjectId, hasHeldItem, heldNetId);
    }

    [Rpc(SendTo.Server)]
    private void GrabServerRpc(ulong tableNetId, bool hasHeldItem, ulong heldNetId)
    {
        if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(tableNetId, out NetworkObject tableNetObj))
        {
            return;
        }

        MainTableScript serverTable = tableNetObj.GetComponent<MainTableScript>();

        // Check if hands are empty
        if (!hasHeldItem)
        {
            if (serverTable.tableValidityChecker.CanPickup(serverTable))
            {
                GameObject newHandItem = serverTable.PickupOnServer();
                if (newHandItem != null)
                {
                    AddItemToHandsOnServer(newHandItem);
                    SoundManager.PlaySound(
                        Sound.PickUpItem,
                        masterManager.audioDatabaseSO,
                        gameObject);
                }
            }
        }
        // Check if item in hands
        else
        {
            if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(heldNetId, out NetworkObject heldNetObj))
            {
                return;
            }

            GameObject newItem = heldNetObj.gameObject;

            // 0 = Do Nothing, 
            // 1 = Put on Table,
            // 2 = Put in Hand (Not in use), 
            // 3 = Move to Plate, put on Table, 
            // 4 = Move to Plate, put in Hand
            // 5 = Combine Items, and put on Table
            // 6 = Combine Items, and put in Hands
            switch (serverTable.tableValidityChecker.CanPutDown(serverTable, newItem))
            {
                case 0:
                    break;
                case 1:
                    RemoveItemFromHandsOnServer(heldNetId);
                    serverTable.PutDownOnServer(newItem, 0);
                    SoundManager.PlaySound(
                        Sound.PutDownItem,
                        masterManager.audioDatabaseSO,
                        gameObject);
                    break;
                case 2:
                    Debug.LogError("idk man. you should not be able to get this yet");
                    break;
                case 3:
                    RemoveItemFromHandsOnServer(heldNetId);
                    serverTable.PutDownOnServer(newItem, 1);
                    SoundManager.PlaySound(
                        Sound.PutDownItem,
                        masterManager.audioDatabaseSO,
                        gameObject);
                    break;
                case 4:
                    serverTable.PutDownOnServer(newItem, 1);
                    newItem = serverTable.PickupOnServer();
                    if (newItem != null)
                    {
                        AddItemToHandsOnServer(newItem);
                        SoundManager.PlaySound(
                            Sound.PickUpItem,
                            masterManager.audioDatabaseSO,
                            gameObject);
                    }
                    break;
                case 5:
                    RemoveItemFromHandsOnServer(heldNetId);
                    serverTable.PutDownOnServer(newItem, 2);
                    SoundManager.PlaySound(
                        Sound.PutDownItem,
                        masterManager.audioDatabaseSO,
                        gameObject);
                    break;
                case 6:
                    RemoveItemFromHandsOnServer(heldNetId);
                    serverTable.PutDownOnServer(newItem, 2);
                    newItem = serverTable.PickupOnServer();
                    if (newItem != null)
                    {
                        AddItemToHandsOnServer(newItem);
                        SoundManager.PlaySound(
                            Sound.PickUpItem,
                            masterManager.audioDatabaseSO,
                            gameObject);
                    }
                    break;
            }
        }
    }


    // added here so the clients can detect stuff before doing them.
    // before the joined players palced items down before checking if they were allowed to.
    private void RemoveItemFromHandsOnServer(ulong oldItemId)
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
        ClearHeldItemClientRpc(oldItemId);
    }

    private void AddItemToHandsOnServer(GameObject item)
    {
        if (item == null) return;
        NetworkObject itemNetObj = item.GetComponent<NetworkObject>();
        itemNetObj.TrySetParent(NetworkObject, false);
        SyncHeldItemClientRpc(itemNetObj.NetworkObjectId);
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

            if (animationController != null) animationController.SetCarrying(false);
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

            if (animationController != null)
            {
                animationController.SetCarrying(true);
            }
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
        if (currentProgressCooldown <= 0)
        {
            currentProgressCooldown = progressCooldown;
            tableScript.InteractHold();
        }
    }
}
