using UnityEngine;
using UnityEngine.UI;

public class SuspicionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SuspicionManager suspicionManager;
    [SerializeField] private Image[] strikeIndicators;

    [Header("Visual Settings")]
    //[SerializeField] private Color inactiveColor = Color.gray;
    [SerializeField] private Sprite inactiveSprite = null;
    [SerializeField] private Sprite activeSprite = null;

    private void RefreshUI()
    {
        if (suspicionManager == null) return;

        for (int i = 0; i < strikeIndicators.Length; i++)
        {
            if (strikeIndicators[i] == null) continue;

            if (i < suspicionManager.CurrentStrikes)
            {
                strikeIndicators[i].sprite = activeSprite;
            }
            else
            {
                //strikeIndicators[i].color = inactiveColor;
                strikeIndicators[i].sprite = inactiveSprite;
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
