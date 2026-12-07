using UnityEngine;
using System;

public class EconomyManager : MonoBehaviour
{
    [SerializeField] private int requiredMoney = 100;
    [SerializeField] private int currentMoney = 0;
    [SerializeField] private int baseOrderReward = 10;
    [SerializeField] private int maxPatienceBonus = 2;

    public event Action OnMoneyChanged;

    public int CurrentMoney => currentMoney;
    public int RequiredMoney => requiredMoney;


    public void AddMoney(int amount)
    {
        if (amount <= 0) return;

        currentMoney += amount;

        OnMoneyChanged?.Invoke();
    }

    public int CalculateOrderReward(float patienceNormalized)
    {
        patienceNormalized = Mathf.Clamp01(patienceNormalized);

        int patienceBonus = Mathf.RoundToInt(maxPatienceBonus * patienceNormalized);

        return baseOrderReward + patienceBonus;
    }

    public void RewardOrder(float patienceNormalized)
    {
        AddMoney(CalculateOrderReward(patienceNormalized));
    }

    public bool HasEnoughMoney()
    {
        return currentMoney >= requiredMoney;
    }
}
