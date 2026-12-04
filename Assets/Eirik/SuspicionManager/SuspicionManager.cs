using System;
using UnityEngine;

public class SuspicionManager : MonoBehaviour
{
    [Header("Suspicion Settings")]
    [SerializeField] private int maxStrikes = 3;

    [Header("Observation Strike Settings")]
    [SerializeField] private float globalStrikeCooldown = 5f;
    [SerializeField] private float globalStrikeCooldownTimer;

    [Header("Current State")]
    [SerializeField] private int currentStrikes = 0;

    public int CurrentStrikes => currentStrikes;
    public int MaxStrikes => maxStrikes;

    public event Action OnStrikeReceived;
    public event Action OnMaxStrikesReached;

    private void Update()
    {
        globalStrikeCooldownTimer = Mathf.Max(0f, globalStrikeCooldownTimer - Time.deltaTime);
    }

    public bool CanReceiveObservationStrike => globalStrikeCooldownTimer <= 0f && currentStrikes < maxStrikes;

    public void AddStrike()
    {
        if (currentStrikes >= maxStrikes) return;

        currentStrikes++;

        Debug.Log($"Strikes: {currentStrikes}/{maxStrikes}");
            
        OnStrikeReceived?.Invoke();

        if (currentStrikes >= maxStrikes)
        {
            OnMaxStrikesReached?.Invoke();
        }
    }

    public bool AddObservationStrike()
    {
        if (!CanReceiveObservationStrike) return false;

        globalStrikeCooldownTimer = globalStrikeCooldown;

        AddStrike();

        return true;
    }
}