using UnityEngine;

public enum Sound
    {
        None = 0,

        [Header("Player")] // 1-10
        [InspectorName("Player/PlayerMove")] PlayerMove = 1, // 1
        [InspectorName("Player/PickUpItem")] PickUpItem = 2, // 1
        [InspectorName("Player/PutDownItem")] PutDownItem = 3, // 1

        [Header("Kitchen")] // 11-30
        [InspectorName("Kitchen/DoughKnead")] DoughKnead = 11, // 1
        [InspectorName("Kitchen/ContrabandAssemble")] ContrabandAssemble = 12, // 1
        [InspectorName("Kitchen/OvenActive")] OvenActive = 13, // 1
        [InspectorName("Kitchen/MixerActive")] MixerActive = 14, // 1
        [InspectorName("Kitchen/IngridientChange")] IngridientChange = 15, // 0
        [InspectorName("Kitchen/Trash")] Trash = 16, // 1
        [InspectorName("Kitchen/OvenComplete")] OvenComplete = 17, // 0
        [InspectorName("Kitchen/OvenBurnWarning")] OvenBurnWarning = 18, // 0

        [Header("Customer")] // 31-50
        [InspectorName("Customer/CustomerArive")] CustomerArive = 31, // 0
        [InspectorName("Customer/CustomerImpatient")] CustomerImpatient = 32, // 0
        [InspectorName("Customer/CustomerLeave")] CustomerLeave = 33, // 0
        [InspectorName("Customer/CustomerWalk")] CustomerWalk = 34, // 1
        [InspectorName("Customer/NaziWalk")] NaziWalk = 35, // 1
        [InspectorName("Customer/TakeOrder")] TakeOrder = 36, // 1
        [InspectorName("Customer/OrderComplete")] OrderComplete = 37, // 1
        [InspectorName("Customer/OrderFail")] OrderFail = 38, // 1
        [InspectorName("Customer/RushStart")] RushStart = 39, // 0
        [InspectorName("Customer/RushEnd")] RushEnd = 40, // 0
        [InspectorName("Customer/SoldierDetection")] SoldierDetection = 41, // 1

        [Header("Music")] // 51-60
        [InspectorName("Music/MainMenu")] MainMenu = 51, // 0
        [InspectorName("Music/Gameplay")] Gameplay = 52, // 0
        [InspectorName("Music/VictoryMusic")] VictoryMusic = 53, // 0
        [InspectorName("Music/DefeatMusic")] DefeatMusic = 54, // 0

        [Header("UI/UX")]// 61-80
        [InspectorName("UI UX/Victory")] VictorySFX = 61, // 0
        [InspectorName("UI UX/Defeat")] DefeatSFX = 62, // 0
        [InspectorName("UI UX/Strike")] Strike = 63, // 0
        [InspectorName("UI UX/UISelect")] UISelect = 64, // 0
        [InspectorName("UI UX/MultiplayerJoin")] MultiplayerJoin = 65, // 0
        [InspectorName("UI UX/MultiplayerLeave")] MultiplayerLeave = 66, // 0


        [Header("Ambiance")]// 81-100
        [InspectorName("Ambiance/ChatterLoud")] ChatterLoud = 81, // 0
        [InspectorName("Ambiance/ChatterQuiet")] ChatterQuiet = 82, // 0

    }

[CreateAssetMenu(menuName = "Resturant/AudioDatabaseSO", order = 3)]
public class AudioDatabaseSO : ScriptableObject
{
    public SoundAudioClip[] soundAudioClipArray;
}

[System.Serializable]
public class SoundAudioClip
{
    public string Name;
    public Sound sound;
    [Range(0, 100)] public int volume = 100;
    public float soundTimeOut;
    public AudioClip[] audioClip;
}

