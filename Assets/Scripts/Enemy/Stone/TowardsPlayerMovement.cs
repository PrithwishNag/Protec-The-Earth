using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowardsPlayerMovement : MonoBehaviour
{
    public float minimumSpeed = 1;
    public float maximumSpeed = 5;
    // public float rotationSpeed = 1f;
    Rigidbody2D rb;
    float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D> ();
        speed = Random.Range(minimumSpeed, maximumSpeed);
        movement();
        setExtraPoints();
    }

    void Update() {
        // rotate();
    }

    void movement() {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player != null) {
            transform.up = transform.position - player.transform.position;
            Vector3 direction = Vector3.Normalize(player.transform.position - transform.position);
            Vector3 force = direction * speed;
            rb.AddForce(force, ForceMode2D.Impulse);
        }
    }

    void setExtraPoints() {
        float points = 3;
        int extraPoints = (int) (points * ((speed - minimumSpeed) / (maximumSpeed - minimumSpeed)));
        GetComponent<Enemy> ().points += extraPoints;
    }

    // void rotate() {
    //     transform.Rotate(new Vector3(0, 0, rotationSpeed) * Time.deltaTime);
    // }
}
