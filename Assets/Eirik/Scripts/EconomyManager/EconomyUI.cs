using UnityEngine;
using TMPro;

public class EconomyUI : MonoBehaviour
{
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private TMP_Text moneyText;

    private void RefreshUI()
    {
        if (economyManager == null || moneyText == null) return;

        moneyText.text = $"{economyManager.CurrentMoney}/{economyManager.RequiredMoney} kr";
    }

    private void OnEnable()
    {
        if (economyManager == null) return;

        economyManager.OnMoneyChanged += RefreshUI;
        RefreshUI();
    }

    private void OnDisable()
    {
        if (economyManager == null) return;

        economyManager.OnMoneyChanged -= RefreshUI;
    }
}