using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{

    public bool isMusic = false; //jak muzyka tak jak sfx nie 
    private Slider slider;

    void OnEnable()
    {

        slider = GetComponent<Slider>();

        if (isMusic)
        {
            slider.value = SoundManager.GetMusicVolume();
        }
        else
        {
            slider.value = SoundManager.GetSFXVolume();
        }

        slider.onValueChanged.RemoveAllListeners();
        slider.onValueChanged.AddListener(v =>
                {
                    if (isMusic) SoundManager.SetMusicVolume(v);
                    else SoundManager.SetSFXVolume(v);
                });
        
    }










}
