using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ServicePointManager : NetworkBehaviour
{
    [Header("Service Points")]
    [SerializeField] private List<ServicePoint> servicePoints = new List<ServicePoint>();

    private List<ServicePoint> availablePoints = new List<ServicePoint>();

    public ServicePoint RequestServicePoint(CustomerController customer, CustomerController.ServiceType serviceType)
    {
        if (!IsServer)
        {
            Debug.LogWarning("RequestServicePoint should only be called on the server.");
            return null;
        }

        // 1. Always clear the list from previous requests
        availablePoints.Clear();

        foreach (ServicePoint point in servicePoints)
        {
            if (point.IsAvailable && point.ServiceType == serviceType)
            {
                availablePoints.Add(point);
            }
        }

        if (availablePoints.Count == 0) return null;

        int randomIndex = Random.Range(0, availablePoints.Count);

        ServicePoint selectedPoint = availablePoints[randomIndex];

        if (selectedPoint.TryReserve(customer))
        {
            int pointIndex = servicePoints.IndexOf(selectedPoint);

            if (customer.TryGetComponent(out NetworkObject netObj))
            {
                // Sync the reservation to all clients so ServicePoint.currentState matches everywhere
                SyncReserveClientRpc(netObj, pointIndex);
            }

            return selectedPoint;
        }

        return null;
    }

    // Call this from CustomerController (on the server) when the customer arrives at the point
    public void OccupyServicePoint(ServicePoint point, CustomerController customer)
    {
        if (!IsServer || point == null || customer == null) return;

        point.Occupy(customer);
        int pointIndex = servicePoints.IndexOf(point);
        if (pointIndex >= 0 && customer.TryGetComponent(out NetworkObject netObj))
        {
            SyncOccupyClientRpc(netObj, pointIndex);
        }
    }
    // Call this from CustomerController (on the server) when the customer leaves the point
    public void ReleaseServicePoint(ServicePoint point, CustomerController customer)
    {
        if (!IsServer || point == null || customer == null) return;

        point.Release(customer);
        int pointIndex = servicePoints.IndexOf(point);
        if (pointIndex >= 0 && customer.TryGetComponent(out NetworkObject netObj))
        {
            SyncReleaseClientRpc(netObj, pointIndex);
        }
    }

    [Rpc(SendTo.NotServer)]
    private void SyncReserveClientRpc(NetworkObjectReference customerRef, int pointIndex)
    {
        if (customerRef.TryGet(out NetworkObject customerNetObj) && pointIndex >= 0 && pointIndex < servicePoints.Count)
        {
            CustomerController customer = customerNetObj.GetComponent<CustomerController>();
            servicePoints[pointIndex].TryReserve(customer);
        }
    }

    [Rpc(SendTo.NotServer)]
    private void SyncOccupyClientRpc(NetworkObjectReference customerRef, int pointIndex)
    {
        if (customerRef.TryGet(out NetworkObject customerNetObj) && pointIndex >= 0 && pointIndex < servicePoints.Count)
        {
            CustomerController customer = customerNetObj.GetComponent<CustomerController>();
            servicePoints[pointIndex].Occupy(customer);
        }
    }

    [Rpc(SendTo.NotServer)]
    private void SyncReleaseClientRpc(NetworkObjectReference customerRef, int pointIndex)
    {
        if (customerRef.TryGet(out NetworkObject customerNetObj) && pointIndex >= 0 && pointIndex < servicePoints.Count)
        {
            CustomerController customer = customerNetObj.GetComponent<CustomerController>();
            servicePoints[pointIndex].Release(customer);
        }
    }

    public bool HasAvailablePoint(CustomerController.ServiceType serviceType)
    {
        foreach (ServicePoint point in servicePoints)
        {
            if (point != null && point.IsAvailable && point.ServiceType == serviceType)
            {
                return true;
            }
        }

        return false;
    }
}
