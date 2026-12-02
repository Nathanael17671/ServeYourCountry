using System;
using UnityEngine;

public class SuspicionManager : MonoBehaviour
{
    [Header("Suspicion Settings")]
    [SerializeField] private int maxStrikes = 3;

    [Header("Current State")]
    [SerializeField] private int currentStrikes = 0;

    public int CurrentStrikes => currentStrikes;
    public int MaxStrikes => maxStrikes;

    public event Action OnStrikeReceived;
    public event Action OnMaxStrikesReached;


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
}