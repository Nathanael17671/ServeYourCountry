using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlaytestWaveManager : MonoBehaviour
{
    [Header("Customer References")]
    [SerializeField] private List<CustomerController> waitingCustomers = new();

    [Header("Wave Settings")]
    [SerializeField] private bool waveEnabled = true;
    [SerializeField] private int maxActiveCustomers = 5;
    [SerializeField] private float spawnInterval = 5f;
    //[SerializeField] private float preparationTime = 20f;

    [Header("Wave State")]
    [SerializeField] private List<CustomerController> activeCustomers = new();
    [SerializeField] private float spawnTimer;

    public int CurrentActiveCustomers => activeCustomers.Count;
    public int RemainingCustomers => waitingCustomers.Count;

    private void Start()
    {
        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        if (NetworkManager.Singleton == null) return;

        if (!NetworkManager.Singleton.IsServer) return;

        RemoveFinishedCustomers();

        if (!CanReleaseCustomer()) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            ReleaseCustomer();
            spawnTimer = spawnInterval;
        }
    }

    private bool CanReleaseCustomer()
    {
        if (!waveEnabled) return false;
        
        if (waitingCustomers.Count <= 0) return false;

        if (activeCustomers.Count >= maxActiveCustomers) return false;

        return true;
    }

    private void RemoveFinishedCustomers()
    {
        activeCustomers.RemoveAll(customer => customer == null);
    }

    private CustomerController GetNextCustomer()
    {
        if (waitingCustomers.Count == 0) return null;

        CustomerController customer = waitingCustomers[0];

        waitingCustomers.RemoveAt(0);

        return customer;
    }

    private void ReleaseCustomer()
    {
        if (!CanReleaseCustomer()) return;

        CustomerController customer = GetNextCustomer();

        if (customer == null) return;

        activeCustomers.Add(customer);

        // Enable customer behaviour.
        customer.enabled = true;
        customer.StartCustomer();

        Debug.Log($"Customer released: {customer.name}");
    }

    public void SetWaveEnabled(bool enabled)
    {
        waveEnabled = enabled;
    }

    public bool HasActiveCustomers => activeCustomers.Count > 0;

    public void SetWaveSettings(float interval, int maxCustomers)
    {
        spawnInterval = Mathf.Max(0.1f, interval);
        maxActiveCustomers = Mathf.Max(0, maxCustomers);

        spawnTimer = spawnInterval;
    }
}