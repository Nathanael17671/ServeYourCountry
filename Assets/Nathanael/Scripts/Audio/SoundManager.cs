using UnityEngine;
using System.Collections.Generic;

public static class SoundManager
{

    public enum Sound
    {
        None,
        PlayerMove,
        PlayerPickUp,
        PlayerPutDown,
        DoughKnead,
        ContrabandAssemble,
        OvenActive,
        MixerActive,
        Customer,
        OrderComplete,
        OrderFail
    }

    private static Dictionary<Sound, Dictionary<int, float>> soundTimerDictionary;
    private static Dictionary<Sound, Dictionary<int, AudioSource>> loopingSoundDictionary;

    public static void Instantiate()
    {
        soundTimerDictionary = new Dictionary<Sound, Dictionary<int, float>>();
        loopingSoundDictionary = new Dictionary<Sound, Dictionary<int, AudioSource>>();
    }

    private static void EnsureInitialized()
    {
        if (soundTimerDictionary == null || loopingSoundDictionary == null)
        {
            Instantiate();
        }
    }
    
    private static AudioClip GetAudioClip(Sound sound, AudioDatabaseSO audioDatabase)
    {
        if (audioDatabase == null)
        {
            Debug.LogError("AudioDatabaseSO is not assigned on MasterManager.");
            return null;
        }

        if (audioDatabase.soundAudioClipArray == null)
        {
            Debug.LogError("No sound clips are assigned in AudioDatabaseSO.");
            return null;
        }

        foreach (AudioDatabaseSO.SoundAudioClip soundAudioClip in audioDatabase.soundAudioClipArray)
        {
            if (soundAudioClip != null && soundAudioClip.sound == sound)
            {
                if (soundAudioClip.audioClip == null)
                {
                    Debug.LogError("Audio clip for sound " + sound + " is not assigned.");
                    return null;
                }

                return soundAudioClip.audioClip;
            }
        }
        Debug.LogError("Sound " + sound + " not found!");
        return null;
    }

    public static void PlaySound(Sound sound, AudioDatabaseSO audioDatabase, GameObject soundOwner = null)
    {
        EnsureInitialized();
        if (!CanPlaySound(sound, soundOwner))
        {
            return;
        }

        AudioClip audioClip = GetAudioClip(sound, audioDatabase);
        if (audioClip == null)
        {
            return;
        }

        GameObject soundGameObject = new GameObject("Sound");
        AudioSource audioSource = soundGameObject.AddComponent<AudioSource>();
        audioSource.PlayOneShot(audioClip);
    }    

    private static bool CanPlaySound(Sound sound, GameObject soundOwner)
    {
        switch (sound)
        {
            default:
                return true;
            case Sound.PlayerMove:
                if (soundOwner == null)
                {
                    Debug.LogError("A player GameObject is required to play the PlayerMove sound.");
                    return false;
                }

                int playerId = soundOwner.GetInstanceID();
                if (!soundTimerDictionary.TryGetValue(sound, out Dictionary<int, float> ownerTimers))
                {
                    ownerTimers = new Dictionary<int, float>();
                    soundTimerDictionary[sound] = ownerTimers;
                }

                float playerMoveTimerMax = 0.05f;
                if (ownerTimers.TryGetValue(playerId, out float lastTimePlayed)
                    && lastTimePlayed + playerMoveTimerMax >= Time.time)
                {
                    return false;
                }

                ownerTimers[playerId] = Time.time;
                return true;
        }
    }

    public static void PlayLoopingSound(Sound sound, AudioDatabaseSO audioDatabase, GameObject owner)
    {
        Debug.Log("Play looping " + sound + " sound");
        EnsureInitialized();

        if (owner == null)
        {
            Debug.LogError("A GameObject owner is required to play a looping sound.");
            return;
        }

        int ownerId = owner.GetInstanceID();
        if (loopingSoundDictionary.TryGetValue(sound, out Dictionary<int, AudioSource> ownerSources)
            && ownerSources.TryGetValue(ownerId, out AudioSource existingAudioSource))
        {
            if (existingAudioSource != null)
            {
                if (!existingAudioSource.isPlaying)
                {
                    existingAudioSource.Play();
                }
                Debug.Log("aaa");
                return;
            }

            ownerSources.Remove(ownerId);
        }

        AudioClip audioClip = GetAudioClip(sound, audioDatabase);
        Debug.Log("Get audioclip " + audioClip + "!");
        if (audioClip == null)
        {
            return;
        }

        GameObject soundGameObject = new GameObject("Looping Sound");
        AudioSource audioSource = soundGameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.loop = true;
        if (ownerSources == null)
        {
            ownerSources = new Dictionary<int, AudioSource>();
            loopingSoundDictionary[sound] = ownerSources;
        }
        ownerSources[ownerId] = audioSource;
        audioSource.Play();
    }

    public static void StopLoopingSound(Sound sound, GameObject owner)
    {
        EnsureInitialized();

        if (owner == null)
        {
            Debug.LogError("A GameObject owner is required to stop a looping sound.");
            return;
        }

        int ownerId = owner.GetInstanceID();
        if (!loopingSoundDictionary.TryGetValue(sound, out Dictionary<int, AudioSource> ownerSources)
            || !ownerSources.TryGetValue(ownerId, out AudioSource audioSource))
        {
            return;
        }

        ownerSources.Remove(ownerId);
        if (ownerSources.Count == 0)
        {
            loopingSoundDictionary.Remove(sound);
        }

        if (audioSource != null)
        {
            audioSource.Stop();
            Object.Destroy(audioSource.gameObject);
        }
    }
}