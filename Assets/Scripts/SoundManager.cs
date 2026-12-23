using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;


public class SoundManager : MonoBehaviour
{

    private static SoundManager Instance;

    public AudioSource sfxSource;
    public AudioSource musicSource;
    public AudioClip backgroundMusic;


    private static SFXLibrary sfxLibrary;
    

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

    public static float GetSFXVolume() => Instance != null && Instance.sfxSource != null ? Instance.sfxSource.volume : 1f;
    public static float GetMusicVolume() => Instance != null && Instance.musicSource != null ? Instance.musicSource.volume : 1f;
}
