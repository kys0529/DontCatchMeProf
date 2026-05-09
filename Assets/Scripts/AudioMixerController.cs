using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioMixerController : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider BGMSlider;

    void Awake()
    {
        BGMSlider.value = -15.0f;
    }

    public void SetBGMVolume()
    {
        float volume = BGMSlider.value;

        if (volume == -30)
        {
            audioMixer.SetFloat("BGM", -80); // 음소거 기능
        }
        else
        {
            audioMixer.SetFloat("BGM", volume);
        }
    }
}
