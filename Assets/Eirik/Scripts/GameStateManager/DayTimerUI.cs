using UnityEngine;
using TMPro;

public class DayTimerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameStateManager gameStateManager;
    [SerializeField] private TMP_Text phaseText;
    [SerializeField] private TMP_Text timerText;


    private void Update()
    {
        RefreshUI();
    }

    private string FormatTime(float time)
    {
        int totalSeconds = Mathf.CeilToInt(time);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return $"{minutes:00}:{seconds:00}";
    }
    
    private void RefreshUI()
    {
        if (gameStateManager == null || phaseText == null || timerText == null) return;

        switch (gameStateManager.CurrentState)
        {
            case GameStateManager.GameState.Preparation:
                phaseText.text = "Bakery opens in";
                timerText.text = FormatTime(gameStateManager.StateTimer);
                break;

            case GameStateManager.GameState.OpeningRush:
                phaseText.text = "Bakery open";
                timerText.text = FormatTime(gameStateManager.StateTimer);
                break;

            case GameStateManager.GameState.RegularService:
                phaseText.text = "Serve customers";
                timerText.text = FormatTime(gameStateManager.StateTimer);
                break;

            case GameStateManager.GameState.ClosingRush:
                phaseText.text = "Bakery closes in";
                timerText.text = FormatTime(gameStateManager.StateTimer);
                break;

            case GameStateManager.GameState.Closing:
                phaseText.text = "Fininsh remaining orders";
                timerText.text = "Closing";
                break;

            case GameStateManager.GameState.Victory:
            case GameStateManager.GameState.Defeat:
                phaseText.text = "";
                timerText.text = "";
                break;
        }
    }
}