using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public float minimumSpeed = 1;
    public float maximumSpeed = 5;
    // public bool followRotation = false;
    // public float rotationSpeed = 1f;

    Rigidbody2D rb;
    float speed;
    GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody2D> ();
        speed = Random.Range(minimumSpeed, maximumSpeed);
        setExtraPoints();
    }

    void Update() {
        // if(!followRotation) rotateUniform();
        // else rotateFollow();
        movement();
    }

    void movement() {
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

    // void rotateUniform() {
    //     transform.Rotate(new Vector3(0, 0, rotationSpeed) * Time.deltaTime);
    // }

    // void rotateFollow() {
    //     if(player != null) 
    //         transform.up = transform.position - player.transform.position;
    // }
}
