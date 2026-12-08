using UnityEngine;
using System;

public class GameStateManager : MonoBehaviour
{
    public enum GameState
    {
        Preparation,
        OpeningRush,
        RegularService,
        ClosingRush,
        Closing,
        Victory,
        Defeat
    }

    [Header("References")]
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private SuspicionManager suspicionManager;
    [SerializeField] private PlaytestWaveManager waveManager;

    /*
    [Header("Day Settings")]
    [SerializeField] private float preparationDuration = 30f;
    [SerializeField] private float dayDuration = 300f;
    */

    [Header("Preparation Settings")]
    [SerializeField] private float preparationDuration = 30f;

    [Header("Opening Rush Settings")]
    [SerializeField] private float openingRushDuration = 90f;
    [SerializeField] private float openingRushInterval = 3f;
    [SerializeField] private int openingRushMaxCustomers = 6;

    [Header("Regular Service Settings")]
    [SerializeField] private float regularServiceDuration = 120f;
    [SerializeField] private float regularServiceInterval = 10f;
    [SerializeField] private int regularServiceMaxCustomers = 3;

    [Header("Closing Rush Settings")]
    [SerializeField] private float closingRushDuration = 60f;
    [SerializeField] private float closingRushInterval = 2f;
    [SerializeField] private int closingRushMaxCustomers = 8;

    [Header("Game State")]
    [SerializeField] private GameState currentState;
    [SerializeField] private float stateTimer;

    [Header("End Game Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject discoveredPanel;
    [SerializeField] private GameObject insufficientMoneyPanel;
    [SerializeField] private GameObject customerPatiencePanel;

    public GameState CurrentState => currentState;
    public float StateTimer => stateTimer;

    public bool IsGameOver => currentState == GameState.Victory || currentState == GameState.Defeat;
                              
    public event Action OnGameStateChanged;


    private void Start()
    {
        ChangeState(GameState.Preparation);
    }

    private void Update()
    {
        if (IsGameOver) return;

        switch (currentState)
        {
            case GameState.Preparation:
                stateTimer = Mathf.Max(0f, stateTimer - Time.deltaTime);

                if (stateTimer <= 0f) ChangeState(GameState.OpeningRush);
                break;

            case GameState.OpeningRush:
                stateTimer = Mathf.Max(0f, stateTimer - Time.deltaTime);

                if (stateTimer <= 0f) ChangeState(GameState.RegularService);
                break;

            case GameState.RegularService:
                stateTimer = Mathf.Max(0f, stateTimer - Time.deltaTime);

                if (stateTimer <= 0f) ChangeState(GameState.ClosingRush);
                break;

            case GameState.ClosingRush:
                stateTimer = Mathf.Max(0f, stateTimer - Time.deltaTime);

                if (stateTimer <= 0f) ChangeState(GameState.Closing);
                break;

            case GameState.Closing:
                if (waveManager.HasActiveCustomers) break;

                if (economyManager.HasEnoughMoney())
                {
                    VictoryScreen();
                }
                else
                {
                    LoseByBankruptcy();
                }
                break;
        }
    }

    private void ChangeState(GameState newState)
    {
        currentState = newState;

        stateTimer = 0f;

        switch (newState)
        {
            case GameState.Preparation:
                stateTimer = preparationDuration;

                waveManager.SetWaveEnabled(false);
                break;

            case GameState.OpeningRush:
                stateTimer = openingRushDuration;

                waveManager.SetWaveSettings(openingRushInterval,openingRushMaxCustomers);

                waveManager.SetWaveEnabled(true);
                break;

            case GameState.RegularService:
                stateTimer = regularServiceDuration;

                waveManager.SetWaveSettings(regularServiceInterval,regularServiceMaxCustomers);

                waveManager.SetWaveEnabled(true);
                break;

            case GameState.ClosingRush:
                stateTimer = closingRushDuration;

                waveManager.SetWaveSettings(closingRushInterval,closingRushMaxCustomers);

                waveManager.SetWaveEnabled(true);
                break;

            case GameState.Closing:
            case GameState.Victory:
            case GameState.Defeat:
                waveManager.SetWaveEnabled(false);
                break;
        }

        OnGameStateChanged?.Invoke();

        Debug.Log($"Game state changed to: {currentState}");
    }

    public void VictoryScreen()
    {
        if (IsGameOver) return;

        ChangeState(GameState.Victory);

        victoryPanel.SetActive(true);
    }

    public void LoseBySuspicion()
    {
        if (IsGameOver) return;

        ChangeState(GameState.Defeat);

        discoveredPanel.SetActive(true);
    }

    public void LoseByBankruptcy()
    {
        if (IsGameOver) return;

        ChangeState(GameState.Defeat);

        insufficientMoneyPanel.SetActive(true);
    }

    public void LoseByPatience()
    {
        if (IsGameOver) return;

        ChangeState(GameState.Defeat);

        customerPatiencePanel.SetActive(true);
    }

    private void OnEnable()
    {
        if (suspicionManager == null) return;

        suspicionManager.OnMaxStrikesReached += LoseBySuspicion;
    }

    private void OnDisable()
    {
        if (suspicionManager == null) return;

        suspicionManager.OnMaxStrikesReached -= LoseBySuspicion;
    }
}