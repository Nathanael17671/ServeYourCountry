using UnityEngine;

public enum Sound
    {
        None = 0,

        [Header("Player")] // 1-10
        [InspectorName("Player/PlayerMove")] PlayerMove = 1,
        [InspectorName("Player/PickUpItem")] PickUpItem = 2,
        [InspectorName("Player/PutDownItem")] PutDownItem = 3,

        [Header("Kitchen")] // 11-30
        [InspectorName("Kitchen/DoughKnead")] DoughKnead = 11,
        [InspectorName("Kitchen/ContrabandAssemble")] ContrabandAssemble = 12,
        [InspectorName("Kitchen/OvenActive")] OvenActive = 13,
        [InspectorName("Kitchen/MixerActive")] MixerActive = 14,
        [InspectorName("Kitchen/IngridientChange")] IngridientChange = 15,
        [InspectorName("Kitchen/Trash")] Trash = 16,
        [InspectorName("Kitchen/OvenComplete")] OvenComplete = 17,
        [InspectorName("Kitchen/OvenBurnWarning")] OvenBurnWarning = 18,

        [Header("Customer")] // 31-50
        [InspectorName("Customer/CustomerArive")] CustomerArive = 31,
        [InspectorName("Customer/CustomerImpatient")] CustomerImpatient = 32,
        [InspectorName("Customer/CustomerLeave")] CustomerLeave = 33,
        [InspectorName("Customer/CustomerWalk")] CustomerWalk = 34,
        [InspectorName("Customer/NaziWalk")] NaziWalk = 35,
        [InspectorName("Customer/TakeOrder")] TakeOrder = 36,
        [InspectorName("Customer/OrderComplete")] OrderComplete = 37,
        [InspectorName("Customer/OrderFail")] OrderFail = 38,
        [InspectorName("Customer/RushStart")] RushStart = 39,
        [InspectorName("Customer/RushEnd")] RushEnd = 40,

        [Header("Music")] // 51-60
        [InspectorName("Music/MainMenu")] MainMenu = 51,
        [InspectorName("Music/Gameplay")] Gameplay = 52,
        [InspectorName("Music/VictoryMusic")] VictoryMusic = 53,
        [InspectorName("Music/DefeatMusic")] DefeatMusic = 54,

        [Header("UI/UX")]// 61-80
        [InspectorName("UI UX/Victory")] VictorySFX = 61,
        [InspectorName("UI UX/Defeat")] DefeatSFX = 62,
        [InspectorName("UI UX/Strike")] Strike = 63,
        [InspectorName("UI UX/UISelect")] UISelect = 64,
        [InspectorName("UI UX/MultiplayerJoin")] MultiplayerJoin = 65,
        [InspectorName("UI UX/MultiplayerLeave")] MultiplayerLeave = 66,


        [Header("Ambiance")]// 81-100
        [InspectorName("Ambiance/ChatterLoud")] ChatterLoud = 81,
        [InspectorName("Ambiance/ChatterQuiet")] ChatterQuiet = 82,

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

