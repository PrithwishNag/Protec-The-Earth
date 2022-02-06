using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleMovement : MonoBehaviour
{
    public int type = 0;
    private Rigidbody2D rb;
    private GameObject precious;
    public float minimumSpeed = 10f;
    public float maximumSpeed = 15f;
    public float rotationSpeed = 1f;
    private float speed = 0;

    private void Start() {
        rb = GetComponent<Rigidbody2D> ();
        precious = GameObject.FindGameObjectWithTag("Precious");
        speed = 0.01f * Random.Range(minimumSpeed, maximumSpeed);
        if(type == 0) {
            Focused();
        } else {
            _Random();
        }
    }

    void Update() {
        transform.Rotate(new Vector3(0, 0, rotationSpeed) * Time.deltaTime);
    }

    void Focused() {
        Vector3 direction = precious.transform.position - transform.position;
        rb.AddForce(direction * speed, ForceMode2D.Impulse);
    }

    void _Random() {
        
    }
}
