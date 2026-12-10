using UnityEngine;

public enum Sound
    {
        None = 0,

        [Header("Player")] // 1-10
        [InspectorName("Player/PlayerMove")] PlayerMove = 1, // 1 0
        [InspectorName("Player/PickUpItem")] PickUpItem = 2, // 1 0
        [InspectorName("Player/PutDownItem")] PutDownItem = 3, // 1 0

        [Header("Kitchen")] // 11-30
        [InspectorName("Kitchen/DoughKnead")] DoughKnead = 11, // 1 0
        [InspectorName("Kitchen/ContrabandAssemble")] ContrabandAssemble = 12, // 1 0
        [InspectorName("Kitchen/OvenActive")] OvenActive = 13, // 1 0
        [InspectorName("Kitchen/MixerActive")] MixerActive = 14, // 1 0
        [InspectorName("Kitchen/IngridientChange")] IngridientChange = 15, // 1 0
        [InspectorName("Kitchen/Trash")] Trash = 16, // 1 0

        [Header("Customer")] // 31-50
        [InspectorName("Customer/CustomerArive")] CustomerArive = 31,
        [InspectorName("Customer/CustomerLeave")] CustomerLeave = 32,
        [InspectorName("Customer/CustomerWalk")] CustomerWalk = 33, // 0 0
        [InspectorName("Customer/NaziWalk")] NaziWalk = 34, // 0 0
        [InspectorName("Customer/TakeOrder")] TakeOrder = 35, // 0 0
        [InspectorName("Customer/OrderComplete")] OrderComplete = 36, // 0 0
        [InspectorName("Customer/OrderFail")] OrderFail = 37, // 0 0

        [Header("Music")] // 51-60
        [InspectorName("Music/MainMenu")] MainMenu = 51, // 0 0
        [InspectorName("Music/Gameplay")] Gameplay = 52, // 0 0
        [InspectorName("Music/VictoryMusic")] VictoryMusic = 53, // 0 0
        [InspectorName("Music/DefeatMusic")] DefeatMusic = 54, // 0 0

        [Header("UI/UX")]// 61-80
        [InspectorName("UI UX/Victory")] VictorySFX = 61, // 0 0
        [InspectorName("UI UX/Defeat")] DefeatSFX = 62, // 0 0
        [InspectorName("UI UX/Button")] Button = 63, // 0 0

        [Header("Ambiance")]// 81-100
        [InspectorName("Ambiance/ChatterLoud")] ChatterLoud = 81,
        [InspectorName("Ambiance/ChatterQuiet")] ChatterQuiet = 82,

        //Unsorted
        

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

