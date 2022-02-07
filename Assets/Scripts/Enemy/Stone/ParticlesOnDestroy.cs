using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticlesOnDestroy : MonoBehaviour
{
    public GameObject particles;
    public float cameraShakeDuration = 0.15f;
    public float cameraShakeMagnitude = 0.1f;
    CameraShake cs;

    // Start is called before the first frame update
    void Start()
    {
        cs = GameObject.FindGameObjectWithTag("CameraShakeManager").GetComponent<CameraShake> ();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void enableParticleBurst() {
        GameObject ps = Instantiate(particles, transform.position, Quaternion.identity);
        StartCoroutine(cs.Shake(cameraShakeDuration, cameraShakeMagnitude));
        Destroy(ps, 2f);
    }
}
