using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOutBGAudio : MonoBehaviour
{
    public float fadeTime = 1; // fade time in seconds
    AudioSource gameAudio;

    // Start is called before the first frame update
    void Start()
    {
        gameAudio = GameObject.FindGameObjectWithTag("BackgroundAudio").GetComponent<AudioSource> ();
        if(gameAudio == null) return;
        FadeOutSound();
    }

    public void FadeOutSound() { 
        if(fadeTime == 0) { 
            gameAudio.volume = 0;
            return;
        }
        StartCoroutine(_FadeOutSound()); 
    }
    
    IEnumerator _FadeOutSound() {
        float startVolume = gameAudio.volume;
        
        while (gameAudio.volume > 0) {
            gameAudio.volume -= startVolume * Time.unscaledDeltaTime / fadeTime;
            yield return null;
        }
        
        Destroy(GameObject.FindGameObjectWithTag("BackgroundAudio"));
        yield break;
    }
}
