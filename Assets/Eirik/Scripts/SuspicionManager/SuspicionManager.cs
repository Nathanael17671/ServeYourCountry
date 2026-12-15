using System;
using Unity.Netcode;
using UnityEngine;

public class SuspicionManager : NetworkBehaviour
{
    [Header("References")]
    [SerializeField] private AudioDatabaseSO audioDatabaseSO;

    [Header("Suspicion Settings")]
    [SerializeField] private int maxStrikes = 3;

    [Header("Observation Strike Settings")]
    [SerializeField] private float globalStrikeCooldown = 5f;
    [SerializeField] private float globalStrikeCooldownTimer;

    [Header("Current State")]
    [SerializeField] private int currentStrikes = 0;

    private readonly NetworkVariable<int> netCurrentStrikes = new(0);

    public int CurrentStrikes => currentStrikes;
    public int MaxStrikes => maxStrikes;

    public event Action OnStrikeReceived;
    public event Action OnMaxStrikesReached;

    public override void OnNetworkSpawn()
    {
        currentStrikes = netCurrentStrikes.Value;
        netCurrentStrikes.OnValueChanged += OnStrikesChanged;
        OnStrikeReceived?.Invoke();
    }

    public override void OnNetworkDespawn()
    {
        netCurrentStrikes.OnValueChanged -= OnStrikesChanged;
    }

    private void OnStrikesChanged(int previousValue, int newValue)
    {
        currentStrikes = newValue;

        Debug.Log($"Strikes: {currentStrikes}/{maxStrikes}");

        if (newValue > previousValue)
        {
            SoundManager.PlaySound(
                Sound.Strike,
                audioDatabaseSO,
                gameObject);
        }

        OnStrikeReceived?.Invoke();

        if (currentStrikes >= maxStrikes)
        {
            OnMaxStrikesReached?.Invoke();
        }
    }

    private void Update()
    {
        if (!IsServer) return;

        globalStrikeCooldownTimer = Mathf.Max(0f, globalStrikeCooldownTimer - Time.deltaTime);
    }

    public bool CanReceiveObservationStrike => globalStrikeCooldownTimer <= 0f && netCurrentStrikes.Value < maxStrikes;

    public void AddStrike()
    {
        if (!IsServer) return;
        if (netCurrentStrikes.Value >= maxStrikes) return;

        netCurrentStrikes.Value++;
    }

    public bool AddObservationStrike()
    {
        if (!IsServer) return false;
        if (!CanReceiveObservationStrike) return false;

        globalStrikeCooldownTimer = globalStrikeCooldown;

        AddStrike();

        return true;
    }
}