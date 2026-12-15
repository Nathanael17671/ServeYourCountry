using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;


public class DiningTable : NetworkBehaviour
{
    [Header("Eating Settings")]
    [SerializeField] private Transform eatingPoint;
    [SerializeField] private float plateMoveSpeed = 2f;

    [Header("Eating State")]
    [SerializeField] private ContainerScript eatingPlate;
    public bool IsEating => eatingPlate != null;

    private MainTableScript mainTableScript;
    OrderDatabaseSO orderDatabaseSO;
    private OrderManager orderManager;
    public SpriteRenderer spriteRenderer;
    //internal bool hasCustomer = true;
    [SerializeField] private List<IngridientID> customerOrder;

    [SerializeField] private ServicePoint servicePoint;
    private CustomerController Customer => servicePoint.CurrentCustomer;
    internal bool hasCustomer => servicePoint.CurrentState == ServicePoint.PointState.Occupied;
    
    
    void Start()
    {
        mainTableScript = GetComponent<MainTableScript>();
        orderManager = mainTableScript.masterManager.orderManager;
        orderManager.AddTableToManager(this);
        orderDatabaseSO = mainTableScript.masterManager.orderDatabaseSO;
    }

    public bool MatchingOrder(List<IngridientID> plateContents)
    {
        if (customerOrder.Count == 0) return false;
        if (!customerOrder.SequenceEqual(plateContents))
        {
            //Debug.Log(customerOrder + " != " + plateContents);
            return false;
        }
        //Debug.Log(customerOrder + " == " + plateContents);
        return true;
    }

    public bool OrderFulfilled(GameObject fullfilledItem)
    {
        if (!IsServer) return false;

        if (Customer == null || fullfilledItem == null) return false;

        bool isCounterCustomer = Customer.Service == CustomerController.ServiceType.Counter;

        ContainerScript container = fullfilledItem.GetComponent<ContainerScript>();
        if (container == null) return false;

        float patienceNormalized = Customer.PatienceNormalized;

        if (!Customer.ServeCustomer()) return false;

        mainTableScript.masterManager.economyManager.RewardOrder(patienceNormalized);

        PlayOrderSoundRpc(Sound.OrderComplete);

        if (isCounterCustomer)
        {
            //container.ClearItems(); // Clears the items on the plate only
            mainTableScript.RemoveTableItem(); // Clears all items on the table, including the plate
        }
        else
        {
            eatingPlate = container;
            StartCoroutine(MovePlateToCustomer(fullfilledItem));
        }

        ClearOrder();

        return true;
    }

    IEnumerator MovePlateToCustomer(GameObject plate)
    {
        if (plate == null || eatingPoint == null) yield break;

        while (plate != null && eatingPoint != null && eatingPlate != null && eatingPlate.gameObject == plate && Vector3.Distance(plate.transform.position, eatingPoint.position) > 0.01f)
        {
            plate.transform.position = Vector3.MoveTowards(plate.transform.position, eatingPoint.position, plateMoveSpeed * Time.deltaTime);
            yield return null;
        }

        if (plate != null && eatingPoint != null) 
            plate.transform.position = eatingPoint.position;
        
    }

    /*
    IEnumerator FloatToSky(GameObject floater)
    {
        Vector3 currentPosition = new Vector3(0, 0.05f, 0);
        int i = 0; 
        while (i < 1000)
        {
            floater.transform.localPosition += currentPosition;
            i++;
            yield return new WaitForSeconds(0.01f);
        }
        yield return new WaitForSeconds(10);
        if (floater != null && floater.TryGetComponent(out NetworkObject netObj) && netObj.IsSpawned)
        {
            netObj.Despawn();
        }
    }
    */

    public void ClearOrder()
    {
        if (IsServer)
        {
            ClearOrderClientRpc();
        }
        else
        {
            ClearOrderLocal();
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ClearOrderClientRpc()
    {
        ClearOrderLocal();
    }

    private void ClearOrderLocal()
    {
        customerOrder.Clear();
        if (spriteRenderer != null)
            spriteRenderer.sprite = null;
    }

    bool CanTakeOrder()
    {
        return customerOrder.Count == 0 && hasCustomer && Customer != null && Customer.CanTakeOrder;

        /*
        if (customerOrder.Count == 0 && hasCustomer) 
            return true;
        else
            return false;
        */
    }

    public bool TakeOrder()
    {
        if (!IsServer) return false;

        if (!CanTakeOrder()) return false;

        if (!NewOrder()) return false;

        if (!Customer.TakeOrder()) return false;

        PlayOrderSoundRpc(Sound.TakeOrder);

        return true;
    }

    // changed to make it so all players dont generate differnt random numbers
    // now the server generates it and the players get it.
    // Generates a random valid order based on the current customer type.
    public bool NewOrder()
    {
        if (!IsServer)
        {
            return false;
        }

        List<int> validOrders = GetValidOrders();

        if (validOrders.Count == 0)
        {
            Debug.LogWarning("No valid orders available for this customer.");
            return false;
        }

        int randomOrder = validOrders[Random.Range(0, validOrders.Count)];

        ClearOrder();
        
        SyncNewOrderClientRpc(randomOrder);

        return true;
    }

    public DeliveryResult EvaluateDelivery(ContainerScript container)
    {
        if (Customer == null || container == null) return DeliveryResult.Rejected;

        if (!Customer.CanBeServed) return DeliveryResult.Rejected;

        bool containsContraband = container.ContainsContraband();

        if (Customer.Type == CustomerController.CustomerType.Nazi && containsContraband)
        {
            return DeliveryResult.Strike;
        }

        if (Customer.Type == CustomerController.CustomerType.Regular && containsContraband)
        {
            return DeliveryResult.Wasted;
        }

        if (MatchingOrder(container.ingridientIDList))
        {
            return DeliveryResult.Accepted;
        }

        return DeliveryResult.Rejected;
    }

    private void OnEnable()
    {
        if (servicePoint != null)
        {
            servicePoint.OnCustomerReleased += HandleCustomerReleased;
        }
    }

    private void OnDisable()
    {
        if (servicePoint != null)
        {
            servicePoint.OnCustomerReleased -= HandleCustomerReleased;
        }
    }

    // Clears any remaining order when a customer releases the service point.
    // Prevents abandoned orders from blocking the next customer.
    private void HandleCustomerReleased()
    {
        if (!IsServer) return;

        ClearOrder();

        if (eatingPlate != null)
        {
            mainTableScript.RemoveTableItem(); // Clears all items on the table, including the plate
            //eatingPlate.ClearItems(); // Clears the items on the plate only
            eatingPlate = null;
        }
    }

    // Returns a list of valid order indexes based on the current customer type.
    private List<int> GetValidOrders()
    {
        List<int> validOrders = new List<int>();

        if (Customer == null) return validOrders;

        // Resistance customers require contraband.
        // Regular and Nazi customers only request normal food.
        bool requiresContraband = Customer.Type == CustomerController.CustomerType.Resistance;

        for (int i = 0; i < orderDatabaseSO.orders.Count; i++)
        {
            OrderData order = orderDatabaseSO.orders[i];
            if (requiresContraband == order.containsContraband)
            {
                validOrders.Add(i);
            }
        }

        return validOrders;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SyncNewOrderClientRpc(int randomOrder)
    {
        ClearOrderLocal();

        OrderData orderData = orderDatabaseSO.orders[randomOrder];

        if (spriteRenderer != null)
            spriteRenderer.sprite = orderData.sprite;
        for (int i = 0; i < orderData.ingridients.Count; i++)
        {
            customerOrder.Add(orderData.ingridients[i]);
        }
        customerOrder.Sort();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void PlayOrderSoundRpc(Sound sound)
    {
        SoundManager.PlaySound(
            sound,
            mainTableScript.masterManager.audioDatabaseSO,
            gameObject);
    }
}
