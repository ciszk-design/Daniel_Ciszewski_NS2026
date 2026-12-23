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

        slider.value = isMusic ? SoundManager.GetMusicVolume() : SoundManager.GetSFXVolume();

        slider.onValueChanged.RemoveAllListeners();
        slider.onValueChanged.AddListener(v =>
                {
                    if (isMusic) SoundManager.SetMusicVolume(v);
                    else SoundManager.SetSFXVolume(v);
                });
        
    }










}
