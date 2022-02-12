using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public float minimumSpeed = 1;
    public float maximumSpeed = 5;
    public float speedIncreamentor = 0.25f;

    public float[] speedLimits;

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

    public void ResetLevel() {
        minimumSpeed = speedLimits[0];
        maximumSpeed = speedLimits[1];
    }

    public void IncLevel() {
        if(maximumSpeed < speedLimits[3]) {
            maximumSpeed += speedIncreamentor;
        } else if(minimumSpeed < speedLimits[2]) {
            minimumSpeed += speedIncreamentor;
        }
    }
}
