using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectsVolume : MonoBehaviour
{
    public bool onStart = false;
    GameObject SoundManager;

    void Start() {
        SoundManager = GameObject.FindGameObjectWithTag("SoundManager");
        if(onStart)
            SetVolumeNPlay();
    }

    public void SetVolumeNPlay() {
        GetComponent<AudioSource> ().volume = SoundManager.GetComponent<SoundManager> ().getEffectsVolume();
        GetComponent<AudioSource> ().Play();
    }
}
