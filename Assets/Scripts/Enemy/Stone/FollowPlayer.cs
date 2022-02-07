using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public float minimumSpeed = 1;
    public float maximumSpeed = 5;
    public float rotationSpeed = 1f;
    Rigidbody2D rb;
    float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D> ();
        speed = Random.Range(minimumSpeed, maximumSpeed);
        setExtraPoints();
    }

    void Update() {
        rotate();
        movement();
    }

    void movement() {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player != null) {
            transform.position += 
            Vector3.Normalize(player.transform.position - transform.position) 
            * speed 
            * Time.deltaTime;
        }
    }

    void setExtraPoints() {
        float points = 5;
        int extraPoints = (int) (points * ((speed - minimumSpeed) / (maximumSpeed - minimumSpeed)));
        GetComponent<Enemy> ().points += extraPoints;
    }

    void rotate() {
        transform.Rotate(new Vector3(0, 0, rotationSpeed) * Time.deltaTime);
    }
}
