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

        [Header("Customer")] // 31-50
        [InspectorName("Customer/CustomerWalk")] CustomerWalk = 31,
        [InspectorName("Customer/NaziWalk")] NaziWalk = 32,
        [InspectorName("Customer/TakeOrder")] TakeOrder = 33,
        [InspectorName("Customer/OrderComplete")] OrderComplete = 34,
        [InspectorName("Customer/OrderFail")] OrderFail = 35,

        [Header("Music")] // 51-60
        [InspectorName("Music/MainMenu")] MainMenu = 51,
        [InspectorName("Music/Gameplay")] Gameplay = 52,
        [InspectorName("Music/VictoryMusic")] VictoryMusic = 53,
        [InspectorName("Music/DefeatMusic")] DefeatMusic = 54,

        [Header("UI/UX")]// 61-80
        [InspectorName("UI UX/Victory")] VictorySFX = 61,
        [InspectorName("UI UX/Defeat")] DefeatSFX = 62,
        [InspectorName("UI UX/Button")] Button = 63,
    }

[CreateAssetMenu(menuName = "Resturant/AudioDatabaseSO", order = 3)]
public class AudioDatabaseSO : ScriptableObject
{
    public SoundAudioClips[] soundAudioClipArray;

    [System.Serializable]
    public class SoundAudioClips
    {
        public string Name;
        public Sound sound;
        [Range(0, 100)] public int volume = 100;
        public float soundTimeOut;
        public AudioClip[] audioClip;
    }

    
}

