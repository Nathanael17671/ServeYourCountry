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
            // AssignServicePointClientRpc(customer.NetworkObject, pointIndex);

            return selectedPoint;
        }

        return null;
    }

    [ClientRpc]
    private void AssignServicePointClientRpc(NetworkObjectReference customerRef, int pointIndex)
    {
        // Clients receive the index and look up the matching ServicePoint locally
        if (customerRef.TryGet(out NetworkObject customerNetObj))
        {
            CustomerController customer = customerNetObj.GetComponent<CustomerController>();
            ServicePoint assignedPoint = servicePoints[pointIndex];

            // Update the customer on all clients (e.g., set NavMesh destination or state)
            // customer.SetAssignedServicePoint(assignedPoint);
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
