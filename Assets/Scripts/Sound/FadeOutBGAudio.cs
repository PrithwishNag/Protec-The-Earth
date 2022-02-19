using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOutBGAudio : MonoBehaviour
{
    AudioSource gameAudio;

    // Start is called before the first frame update
    void Start()
    {
        gameAudio = GameObject.FindGameObjectWithTag("BackgroundAudio").GetComponent<AudioSource> ();
        if(gameAudio == null) return;
        FadeSound(-1);
    }

    public float fadeTime = 1; // fade time in seconds
    public void FadeSound(int factor) { 
        if(fadeTime == 0) { 
            gameAudio.volume = 0;
            return;
        }
        StartCoroutine(_FadeSound(factor)); 
    }
    
    IEnumerator _FadeSound(int factor) {
        float t = fadeTime;
        while (t > 0) {
            yield return null;
            t+= factor * Time.unscaledDeltaTime;
            gameAudio.volume = t/fadeTime;
        }
        Destroy(GameObject.FindGameObjectWithTag("BackgroundAudio"));
        yield break;
    }
}
