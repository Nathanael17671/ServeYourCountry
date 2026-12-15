using System;
using Unity.Netcode;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class GameStateManager : NetworkBehaviour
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

    public enum EndGameReason
    {
        Victory,
        Suspicion,
        Bankruptcy,
        Patience
    }


    [Header("References")]
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private SuspicionManager suspicionManager;
    [SerializeField] private PlaytestWaveManager waveManager;
    [SerializeField] private DayTimerUI dayTimerUI;
    [SerializeField] private AudioDatabaseSO audioDatabaseSO;

    /*
    [Header("Day Settings")]
    [SerializeField] private float preparationDuration = 30f;
    [SerializeField] private float dayDuration = 300f;
    */

    [Header("Preparation Settings")]
    [SerializeField] internal float preparationDuration = 30f;

    [Header("Opening Rush Settings")]
    [SerializeField] internal float openingRushDuration = 90f;
    [SerializeField] private float openingRushInterval = 3f;
    [SerializeField] private int openingRushMaxCustomers = 6;

    [Header("Regular Service Settings")]
    [SerializeField] internal float regularServiceDuration = 120f;
    [SerializeField] private float regularServiceInterval = 10f;
    [SerializeField] private int regularServiceMaxCustomers = 3;

    [Header("Closing Rush Settings")]
    [SerializeField] internal float closingRushDuration = 60f;
    [SerializeField] private float closingRushInterval = 2f;
    [SerializeField] private int closingRushMaxCustomers = 8;

    [Header("Game State")]
    private NetworkVariable<GameState> currentState = new NetworkVariable<GameState>(GameState.Preparation);
    private NetworkVariable<float> stateTimer = new NetworkVariable<float>(0f);

    [Header("End Game Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject discoveredPanel;
    [SerializeField] private GameObject insufficientMoneyPanel;
    [SerializeField] private GameObject customerPatiencePanel;

    public GameState CurrentState => currentState.Value;
    public float StateTimer => stateTimer.Value;

    public bool IsGameOver => currentState.Value == GameState.Victory || currentState.Value == GameState.Defeat;
                              
    public event Action OnGameStateChanged;

    public override void OnNetworkSpawn()
    {
        currentState.OnValueChanged += HandleGameStateChanged;

        UpdateGameStateAudio(currentState.Value, false);

        if (!IsServer)
        {
            return;
        }

        dayTimerUI.SetClock();
        ChangeState(GameState.Preparation);
    }

    private void Update()
    {
        if (!IsServer)
        {
            return;
        }

        if (IsGameOver)
        {
            return;
        }

        switch (currentState.Value)
        {
            case GameState.Preparation:
                stateTimer.Value = Mathf.Max(0f, stateTimer.Value - Time.deltaTime);

                if (stateTimer.Value <= 0f) ChangeState(GameState.OpeningRush);
                break;

            case GameState.OpeningRush:
                stateTimer.Value = Mathf.Max(0f, stateTimer.Value - Time.deltaTime);

                if (stateTimer.Value <= 0f) ChangeState(GameState.RegularService);
                break;

            case GameState.RegularService:
                stateTimer.Value = Mathf.Max(0f, stateTimer.Value - Time.deltaTime);

                if (stateTimer.Value <= 0f) ChangeState(GameState.ClosingRush);
                break;

            case GameState.ClosingRush:
                stateTimer.Value = Mathf.Max(0f, stateTimer.Value - Time.deltaTime);

                if (stateTimer.Value <= 0f) ChangeState(GameState.Closing);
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
        currentState.Value = newState;

        stateTimer.Value = 0f;

        switch (newState)
        {
            case GameState.Preparation:
                stateTimer.Value = preparationDuration;

                waveManager.SetWaveEnabled(false);
                break;

            case GameState.OpeningRush:
                stateTimer.Value = openingRushDuration;

                waveManager.SetWaveSettings(openingRushInterval,openingRushMaxCustomers);

                waveManager.SetWaveEnabled(true);
                break;

            case GameState.RegularService:
                stateTimer.Value = regularServiceDuration;

                waveManager.SetWaveSettings(regularServiceInterval,regularServiceMaxCustomers);

                waveManager.SetWaveEnabled(true);
                break;

            case GameState.ClosingRush:
                stateTimer.Value = closingRushDuration;

                waveManager.SetWaveSettings(closingRushInterval,closingRushMaxCustomers);

                waveManager.SetWaveEnabled(true);
                break;

            case GameState.Closing:
            case GameState.Victory:
            case GameState.Defeat:
                waveManager.SetWaveEnabled(false);
                break;
        }

        Debug.Log($"Game state changed to: {currentState.Value}");
    }

    public void VictoryScreen()
    {
        if (!IsServer || IsGameOver) return;

        ChangeState(GameState.Victory);
        ShowEndPanelClientRpc(EndGameReason.Victory);
    }

    public void LoseBySuspicion()
    {
        if (!IsServer || IsGameOver) return;

        ChangeState(GameState.Defeat);
        ShowEndPanelClientRpc(EndGameReason.Suspicion);
    }

    public void LoseByBankruptcy()
    {
        if (!IsServer || IsGameOver) return;

        ChangeState(GameState.Defeat);
        ShowEndPanelClientRpc(EndGameReason.Bankruptcy);
    }

    public void LoseByPatience()
    {
        if (!IsServer || IsGameOver) return;

        ChangeState(GameState.Defeat);
        ShowEndPanelClientRpc(EndGameReason.Patience);
    }

    private void OnEnable()
    {
        if (suspicionManager == null) return;

        suspicionManager.OnMaxStrikesReached += LoseBySuspicion;
    }

    private void OnDisable()
    {
        StopAllGameAudio();

        if (suspicionManager == null) return;

        suspicionManager.OnMaxStrikesReached -= LoseBySuspicion;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ShowEndPanelClientRpc(EndGameReason reason)
    {
        switch (reason)
        {
            case EndGameReason.Victory:
                victoryPanel.SetActive(true);
                break;
            case EndGameReason.Suspicion:
                discoveredPanel.SetActive(true);
                break;
            case EndGameReason.Bankruptcy:
                insufficientMoneyPanel.SetActive(true);
                break;
            case EndGameReason.Patience:
                customerPatiencePanel.SetActive(true);
                break;
        }
    }

    private void HandleGameStateChanged(
    GameState oldState, GameState newState)
    {
        UpdateGameStateAudio(newState, true);

        OnGameStateChanged?.Invoke();
    }

    private void UpdateGameStateAudio(
    GameState newState, bool playTransitionSFX)
    {
        switch (newState)
        {
            case GameState.Preparation:
                SoundManager.PlayLoopingSound(Sound.Gameplay, audioDatabaseSO, gameObject);
                break;

            case GameState.OpeningRush:
                if (playTransitionSFX)
                {
                    SoundManager.PlaySound(Sound.RushStart, audioDatabaseSO, gameObject);
                }
                break;

            case GameState.RegularService:
                if (playTransitionSFX)
                {
                    SoundManager.PlaySound(Sound.RushEnd, audioDatabaseSO, gameObject);
                }
                break;

            case GameState.ClosingRush:
                if (playTransitionSFX)
                {
                    SoundManager.PlaySound(Sound.RushStart, audioDatabaseSO, gameObject);
                }
                break;

            case GameState.Closing:
                if (playTransitionSFX)
                {
                    SoundManager.PlaySound(Sound.RushEnd, audioDatabaseSO, gameObject);
                }
                break;

            case GameState.Victory:
                SoundManager.StopLoopingSound(Sound.Gameplay, gameObject);

                if (playTransitionSFX)
                {
                    SoundManager.PlaySound(Sound.VictorySFX, audioDatabaseSO, gameObject);
                }

                SoundManager.PlayLoopingSound(Sound.VictoryMusic, audioDatabaseSO, gameObject);
                break;

            case GameState.Defeat:
                SoundManager.StopLoopingSound(Sound.Gameplay, gameObject);

                if (playTransitionSFX)
                {
                    SoundManager.PlaySound(Sound.DefeatSFX, audioDatabaseSO, gameObject);
                }

                SoundManager.PlayLoopingSound(Sound.DefeatMusic, audioDatabaseSO, gameObject);
                break;
        }

        if (newState != GameState.Victory &&
            newState != GameState.Defeat)
        {
            SoundManager.PlayLoopingSound(Sound.Gameplay, audioDatabaseSO, gameObject);
        }

        UpdateAmbiance(newState);
    }

    private void UpdateAmbiance(GameState state)
    {
        bool isRush = state == GameState.OpeningRush || state == GameState.ClosingRush; 

        bool isQuiet = state == GameState.RegularService || state == GameState.Closing;

        if (isRush)
        {
            SoundManager.StopLoopingSound(Sound.ChatterQuiet, gameObject);

            SoundManager.PlayLoopingSound(Sound.ChatterLoud, audioDatabaseSO, gameObject);
        }
        else if (isQuiet)
        {
            SoundManager.StopLoopingSound(Sound.ChatterLoud, gameObject);

            SoundManager.PlayLoopingSound(Sound.ChatterQuiet, audioDatabaseSO, gameObject);
        }
        else
        {
            SoundManager.StopLoopingSound(Sound.ChatterLoud, gameObject);

            SoundManager.StopLoopingSound(Sound.ChatterQuiet, gameObject);
        }
    }

    private void StopAllGameAudio()
    {
        SoundManager.StopLoopingSound(Sound.Gameplay, gameObject);

        SoundManager.StopLoopingSound(Sound.VictoryMusic, gameObject);

        SoundManager.StopLoopingSound(Sound.DefeatMusic, gameObject);

        SoundManager.StopLoopingSound(Sound.ChatterLoud, gameObject);

        SoundManager.StopLoopingSound(Sound.ChatterQuiet, gameObject);
    }

    public override void OnNetworkDespawn()
    {
        currentState.OnValueChanged -= HandleGameStateChanged;

        StopAllGameAudio();
    }
}