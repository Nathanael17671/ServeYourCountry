using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class WaveManager : NetworkBehaviour
{
    [Header("Spawning Settings")]
    [SerializeField] private bool spawningEnabled = true;
    [SerializeField] private int maxActiveCustomers = 8;
    [SerializeField] private float minSpawnInterval = 3f;
    [SerializeField] private float maxSpawnInterval = 7f;

    [Header("Wave State")]
    [SerializeField] private List<CustomerController> activeCustomers = new();
    [SerializeField] private float spawnTimer;

    [Header("Customer Prefabs")]
    [SerializeField] private GameObject regularCustomerPrefab;
    [SerializeField] private GameObject resistanceCustomerPrefab;
    [SerializeField] private GameObject naziCustomerPrefab;

    [Header("Customer Spawn Weights")]
    [SerializeField] private float regularWeight = 60f;
    [SerializeField] private float resistanceWeight = 20f;
    [SerializeField] private float naziWeight = 20f;

    [Header("Spawn References")]
    [SerializeField] private Transform spawnPoint;

    public int CurrentActiveCustomers => activeCustomers.Count;
    public int MaxActiveCustomers => maxActiveCustomers;

    private void Start()
    {
        ResetSpawnTimer();
    }

    private void Update()
    {
        if (!IsSpawned || !IsServer) return;

        if (CanSpawnCustomer())
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                SpawnCustomer();
                ResetSpawnTimer();
            }
        }
    }

    public void RegisterCustomer(CustomerController customer)
    {
        if (customer == null) return;

        if (activeCustomers.Contains(customer)) return;

        activeCustomers.Add(customer);
    }

    public void UnregisterCustomer(CustomerController customer)
    {
        activeCustomers.Remove(customer);
    }

    public bool CanSpawnCustomer()
    {
        if (!spawningEnabled) return false;

        if (CurrentActiveCustomers >= MaxActiveCustomers) return false;

        return true;
    }

    private void ResetSpawnTimer()
    {
        spawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private GameObject ChooseCustomerPrefab()
    {
        float totalWeight = regularWeight + resistanceWeight + naziWeight;

        if (totalWeight <= 0f) return null;

        float randomValue = Random.Range(0f, totalWeight);

        if (randomValue < regularWeight) return regularCustomerPrefab;

        if (randomValue < regularWeight + resistanceWeight) return resistanceCustomerPrefab;

        if (naziWeight > 0f) return naziCustomerPrefab;

        if (resistanceWeight > 0f) return resistanceCustomerPrefab;

        return regularCustomerPrefab;
    }

    private void SpawnCustomer()
    {
        if (!CanSpawnCustomer()) return;

        if (spawnPoint == null) return;

        GameObject customerPrefab = ChooseCustomerPrefab();

        if (customerPrefab == null) return;

        GameObject customerObject = Instantiate(customerPrefab, spawnPoint.position, spawnPoint.rotation);

        CustomerController customer = customerObject.GetComponent<CustomerController>();
        NetworkObject networkObject = customerObject.GetComponent<NetworkObject>();

        if (customer == null)
        {
            Destroy(customerObject);
            return;
        }

        networkObject.Spawn();

        RegisterCustomer(customer);
    }
}