using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;

public class DiningTable : NetworkBehaviour
{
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

    public void OrderFulfilled(GameObject fullfilledItem)
    {
        if (Customer == null || !Customer.CanBeServed) return;

        Customer.ServeCustomer();

        StartCoroutine(FloatToSky(fullfilledItem));
        ClearOrder();
    }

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

    public void ClearOrder()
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

    public void TakeOrder()
    {
        if (CanTakeOrder())
        {
            NewOrder();

            Customer.TakeOrder();
        } 
    }


    // changed to make it so all players dont generate differnt random numbers
    // now the server generates it and the players get it.
    public void NewOrder()
    {
        ClearOrder();
        if (!IsServer) return;
        int randomOrder = Random.Range(0, orderDatabaseSO.orders.Count);
        SyncNewOrderClientRpc(randomOrder);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SyncNewOrderClientRpc(int randomOrder)
    {
        OrderData orderData = orderDatabaseSO.orders[randomOrder];

        if (orderData.sprite != null || spriteRenderer != null)
            spriteRenderer.sprite = orderData.sprite;
        for (int i = 0; i < orderData.ingridients.Count; i++)
        {
            customerOrder.Add(orderData.ingridients[i]);
        }
        customerOrder.Sort();
    }
}
