using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public Slider gameVolumeSlider;
    public float GameVolumeDefault = 1;
    public Slider effectsVolumeSlider;
    public float EffectsVolumeDefault = 1;
    
    AudioSource gameAudio;
    float effectsVolume;

    private const string GameAudioString = "GameAudio";
    private const string EffectsAudioString = "EffectsAudio";

    // Start is called before the first frame update
    void Start()
    {
        GameObject bgAudio = GameObject.FindGameObjectWithTag("BackgroundAudio");
        gameAudio = bgAudio.GetComponent<AudioSource> ();
        if(!PlayerPrefs.HasKey(GameAudioString)) {
            SetDefault();
        } 
        else {
            Load(gameVolumeSlider, GameAudioString);
            Load(effectsVolumeSlider, EffectsAudioString);
        }
    }

    private void SetDefault() {
        gameVolumeSlider.value = GameVolumeDefault;
        effectsVolumeSlider.value = EffectsVolumeDefault;
        Save(gameVolumeSlider, GameAudioString);
        Save(effectsVolumeSlider, EffectsAudioString);
    }

    public void GameChangeVolume() {
        gameAudio.volume = gameVolumeSlider.value;
        Save(gameVolumeSlider, GameAudioString);
    }

    public void EffectChangeVolume() {
        effectsVolume = effectsVolumeSlider.value;
        Save(effectsVolumeSlider, EffectsAudioString);
    }

    void Load(Slider slider, string AudioString) {
        slider.value = PlayerPrefs.GetFloat(AudioString);
    }

    void Save(Slider slider, string AudioString) {
        PlayerPrefs.SetFloat(AudioString, slider.value);
        PlayerPrefs.Save();
    }

    public float getEffectsVolume() {
        return effectsVolume;
    }
}
