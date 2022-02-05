using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Smoke : MonoBehaviour
{
    private ParticleSystem ps;
    private bool on;
    private Vector3 prevPosition;

    // Start is called before the first frame update
    void Start()
    {
        ps = GetComponent<ParticleSystem> ();
        ps.Stop();
        on = false;
        prevPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(prevPosition == transform.position) {
            ps.Stop();
            on = false;
        } else if(!on) {
            ps.Play();
            on = true;
        }
        prevPosition = transform.position;
    }
}
