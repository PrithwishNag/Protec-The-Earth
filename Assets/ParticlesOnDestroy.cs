using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticlesOnDestroy : MonoBehaviour
{
    ParticleSystem ps;
    SpriteRenderer sp;
    CameraShake cs;

    // Start is called before the first frame update
    void Start()
    {
        ps = GetComponent<ParticleSystem> ();
        sp = GetComponent<SpriteRenderer> ();
        cs = GameObject.FindGameObjectWithTag("CameraShakeManager").GetComponent<CameraShake> ();
        ps.Stop();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void enableParticleBurst() {
        sp.enabled = false;
        StartCoroutine(cs.Shake(0.15f, 0.1f));
        ps.Play();
    }
}
