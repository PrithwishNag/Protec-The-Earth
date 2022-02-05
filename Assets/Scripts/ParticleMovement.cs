using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleMovement : MonoBehaviour
{
    public int type = 0;
    private Rigidbody2D rb;
    private GameObject precious;
    public float force = 1f;
    public float rotationSpeed = 1f;

    private void Start() {
        rb = GetComponent<Rigidbody2D> ();
        precious = GameObject.FindGameObjectWithTag("Precious");
        if(type == 0) {
            Focused();
        } else {
            Random();
        }
    }

    void Update() {
        transform.Rotate(new Vector3(0, 0, rotationSpeed) * Time.deltaTime);
    }

    void Focused() {
        Vector3 direction = precious.transform.position - transform.position;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }

    void Random() {
        
    }
}
