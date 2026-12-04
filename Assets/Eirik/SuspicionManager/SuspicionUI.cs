using UnityEngine;
using UnityEngine.UI;

public class SuspicionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SuspicionManager suspicionManager;
    [SerializeField] private Image[] strikeIndicators;

    [Header("Visual Settings")]
    //[SerializeField] private Color inactiveColor = Color.gray;
    [SerializeField] private Color inactiveTransparentColor = new Color(1f, 1f, 1f, 1f);
    [SerializeField] private Color activeColor = Color.red;

    private void RefreshUI()
    {
        if (suspicionManager == null) return;

        for (int i = 0; i < strikeIndicators.Length; i++)
        {
            if (strikeIndicators[i] == null) continue;

            if (i < suspicionManager.CurrentStrikes)
            {
                strikeIndicators[i].color = activeColor;
            }
            else
            {
                //strikeIndicators[i].color = inactiveColor;
                strikeIndicators[i].color = inactiveTransparentColor;
            }
        }
    }

    private void OnEnable()
    {
        if (suspicionManager == null) return;

        suspicionManager.OnStrikeReceived += RefreshUI;
        RefreshUI();
    }

    private void OnDisable()
    {
        if (suspicionManager == null) return;

        suspicionManager.OnStrikeReceived -= RefreshUI;
    }
}
