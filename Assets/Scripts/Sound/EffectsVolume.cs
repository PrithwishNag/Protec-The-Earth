using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectsVolume : MonoBehaviour
{
    GameObject SoundManager;

    void Start() {
        SoundManager = GameObject.FindGameObjectWithTag("SoundManager");
        GetComponent<AudioSource> ().volume = SoundManager.GetComponent<SoundManager> ().getEffectsVolume();
    }
}
