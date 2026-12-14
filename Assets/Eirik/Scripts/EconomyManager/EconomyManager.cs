using System;
using Unity.Netcode;
using UnityEngine;

public class EconomyManager : NetworkBehaviour
{
    [SerializeField] private int requiredMoney = 100;
    [SerializeField] private int baseOrderReward = 10;
    [SerializeField] private int maxPatienceBonus = 2;

    [Header("Penalty Settings")]
    [SerializeField, Range(0f, 1f)] private float patiencePenaltyPercentage = 0.25f;

    // Server writes, everyone reads. Automatically syncs to all clients & late joiners.
    private NetworkVariable<int> currentMoney = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public event Action OnMoneyChanged;

    public int CurrentMoney => currentMoney.Value;
    public int RequiredMoney => requiredMoney;

    public override void OnNetworkSpawn()
    {
        // Subscribe to network changes so UI updates on both Host and Clients
        currentMoney.OnValueChanged += HandleMoneyChanged;

        // Trigger once on spawn so clients joining mid-game immediately update their UI
        OnMoneyChanged?.Invoke();
    }

    public override void OnNetworkDespawn()
    {
        currentMoney.OnValueChanged -= HandleMoneyChanged;
    }

    private void HandleMoneyChanged(int previousValue, int newValue)
    {
        OnMoneyChanged?.Invoke();
    }

    public void AddMoney(int amount)
    {
        if (!IsServer) return;
        if (amount <= 0) return;

        currentMoney.Value += amount;
    }

    public int CalculateOrderReward(float patienceNormalized)
    {
        patienceNormalized = Mathf.Clamp01(patienceNormalized);

        int patienceBonus = Mathf.RoundToInt(maxPatienceBonus * patienceNormalized);

        return baseOrderReward + patienceBonus;
    }

    public void RewardOrder(float patienceNormalized)
    {
        if (!IsServer) return;

        AddMoney(CalculateOrderReward(patienceNormalized));
    }

    public bool HasEnoughMoney()
    {
        return currentMoney.Value >= requiredMoney;
    }

    public void RemoveMoney(int amount)
    {
        if (!IsServer) return;
        if (amount <= 0) return;

        currentMoney.Value = Mathf.Max(0, currentMoney.Value - amount);
    }

    public void ApplyPatiencePenalty()
    {
        if (!IsServer) return;

        int penalty = Mathf.CeilToInt(CurrentMoney * patiencePenaltyPercentage);

        RemoveMoney(penalty);
    }
}
