using UnityEngine;
using System.Collections.Generic;

public static class SoundManager
{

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
    
    private static AudioDatabaseSO.SoundAudioClips GetSoundData(Sound sound, AudioDatabaseSO audioDatabase)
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

        foreach (AudioDatabaseSO.SoundAudioClips soundAudioClip in audioDatabase.soundAudioClipArray)
        {
            if (soundAudioClip != null && soundAudioClip.sound == sound)
            {
                return soundAudioClip;
            }
        }
        //Debug.LogWarning("Sound " + sound + " not found!");
        return null;
    }

    private static AudioClip GetAudioClip(AudioDatabaseSO.SoundAudioClips soundData)
    {
        if (soundData.audioClip == null || soundData.audioClip.Length == 0)
        {
            Debug.LogError("No audio clips are assigned for sound " + soundData.sound + ".");
            return null;
        }

        return soundData.audioClip[Random.Range(0, soundData.audioClip.Length)];
    }

    private static bool CanPlaySound(Sound sound, GameObject soundOwner, float soundTimeOut)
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

                if (ownerTimers.TryGetValue(playerId, out float lastTimePlayed)
                    && lastTimePlayed + soundTimeOut >= Time.time)
                {
                    return false;
                }

                ownerTimers[playerId] = Time.time;
                return true;
        }
    }

    public static void PlaySound(Sound sound, AudioDatabaseSO audioDatabase, GameObject soundOwner = null)
    {
        EnsureInitialized();
        AudioDatabaseSO.SoundAudioClips soundData = GetSoundData(sound, audioDatabase);
        if (soundData == null || !CanPlaySound(sound, soundOwner, soundData.soundTimeOut))
        {
            return;
        }

        AudioClip audioClip = GetAudioClip(soundData);
        if (audioClip == null)
        {
            return;
        }

        GameObject soundGameObject = new GameObject("Sound");
        AudioSource audioSource = soundGameObject.AddComponent<AudioSource>();
        audioSource.volume = Mathf.Clamp01(soundData.volume / 100f);
        audioSource.PlayOneShot(audioClip);
    }    

    public static void PlayLoopingSound(Sound sound, AudioDatabaseSO audioDatabase, GameObject owner)
    {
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
                return;
            }

            ownerSources.Remove(ownerId);
        }

        AudioDatabaseSO.SoundAudioClips soundData = GetSoundData(sound, audioDatabase);
        if (soundData == null)
        {
            return;
        }

        AudioClip audioClip = GetAudioClip(soundData);
        if (audioClip == null)
        {
            return;
        }

        GameObject soundGameObject = new GameObject("Looping Sound");
        AudioSource audioSource = soundGameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.loop = true;
        audioSource.volume = Mathf.Clamp01(soundData.volume / 100f);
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

    public static void SetSoundVolume(Sound sound, AudioDatabaseSO audioDatabase, float volume)
    {
        EnsureInitialized();

        AudioDatabaseSO.SoundAudioClips soundData = GetSoundData(sound, audioDatabase);
        if (soundData == null)
        {
            return;
        }

        soundData.volume = Mathf.RoundToInt(Mathf.Clamp(volume, 0f, 100f));
        float normalizedVolume = soundData.volume / 100f;

        if (!loopingSoundDictionary.TryGetValue(sound, out Dictionary<int, AudioSource> ownerSources))
        {
            return;
        }

        foreach (AudioSource audioSource in ownerSources.Values)
        {
            if (audioSource != null)
            {
                audioSource.volume = normalizedVolume;
            }
        }
    }
}