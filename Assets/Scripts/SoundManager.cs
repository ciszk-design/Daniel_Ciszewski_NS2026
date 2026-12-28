using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class SoundManager : MonoBehaviour
{

    private static SoundManager Instance;

    public AudioSource sfxSource;
    public AudioSource musicSource;
    public AudioClip backgroundMusic;


    private static SFXLibrary sfxLibrary;
    private Coroutine musicRoutine;

    private void Awake() 
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            sfxLibrary = GetComponent<SFXLibrary>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void Play(string soundName)
    {
        if (sfxLibrary == null || Instance == null) return;

        AudioClip audioClip = sfxLibrary.GetRandomClip(soundName);
        if (audioClip != null)
        {
            Instance.sfxSource.PlayOneShot(audioClip);
            
        }
        
    }

    void Start()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }

    }

    public static void SetSFXVolume(float volume)
    {
        if (Instance != null && Instance.sfxSource != null)
            Instance.sfxSource.volume = volume;
    }
    public static void SetMusicVolume(float volume)
    {
        if (Instance != null && Instance.musicSource != null)
            Instance.musicSource.volume = volume;
    }

    // to do tego jukeboxa co puszcza muze
    public static void PlayCustomMusic(AudioClip track)
    {
        if (Instance == null || Instance.musicSource == null || track == null) return;
        if (Instance.musicRoutine != null)
        {
            Instance.StopCoroutine(Instance.musicRoutine);
        }

        Instance.musicRoutine = Instance.StartCoroutine(Instance.PlayTrackAndReturn(track));


    }

    private System.Collections.IEnumerator PlayTrackAndReturn(AudioClip track)
    {
        musicSource.Stop();
        musicSource.clip = track;
        musicSource.loop = false;
        musicSource.Play();

        yield return new WaitForSecondsRealtime(track.length); // nie zawiesi sie przy odliczaniu nawet po esc

        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();

        }

        musicRoutine = null;
        
    }

    public static void PlayLoop(string name)
    {
        Instance.sfxSource.clip = sfxLibrary.GetRandomClip(name);
        Instance.sfxSource.loop = true;
        Instance.sfxSource.Play();
    }

    public static void StopLoop()
    {
        Instance.sfxSource.Stop();
    }

    public static float GetSFXVolume()
    {
        if (Instance != null && Instance.sfxSource != null)
        {
            return Instance.sfxSource.volume;
        }
        return 1f;
    }

    public static float GetMusicVolume()
    {
        if (Instance != null && Instance.musicSource != null)
        {
            return Instance.musicSource.volume;
        }
        return 1f;
    }
}
