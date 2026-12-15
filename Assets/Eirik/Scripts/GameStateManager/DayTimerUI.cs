using UnityEngine;
using TMPro;

public class DayTimerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameStateManager gameStateManager;
    [SerializeField] private Clock uIClock;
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

    public void SetClock()
    {
        uIClock.timeFrames[0].time = gameStateManager.preparationDuration;
        uIClock.timeFrames[1].time = gameStateManager.openingRushDuration;
        uIClock.timeFrames[2].time = gameStateManager.regularServiceDuration;
        uIClock.timeFrames[3].time = gameStateManager.closingRushDuration;
        uIClock.StartClock();
    }
    
    private void RefreshUI()
    {
        if (gameStateManager == null || phaseText == null || timerText == null) return;

        switch (gameStateManager.CurrentState)
        {
            case GameStateManager.GameState.Preparation:
                phaseText.text = "Down time";
                timerText.text = FormatTime(gameStateManager.StateTimer);
                break;

            case GameStateManager.GameState.OpeningRush:
                phaseText.text = "Opening rush";
                timerText.text = FormatTime(gameStateManager.StateTimer);
                break;

            case GameStateManager.GameState.RegularService:
                phaseText.text = "Mid day";
                timerText.text = FormatTime(gameStateManager.StateTimer);
                break;

            case GameStateManager.GameState.ClosingRush:
                phaseText.text = "Closing rush";
                timerText.text = FormatTime(gameStateManager.StateTimer);
                break;

            case GameStateManager.GameState.Closing:
                phaseText.text = "Closing time";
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