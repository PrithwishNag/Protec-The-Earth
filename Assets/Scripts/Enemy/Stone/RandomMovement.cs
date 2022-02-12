using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomMovement : MonoBehaviour
{
    public float minimumSpeed = 1;
    public float maximumSpeed = 5;
    public float speedIncreamentor = 0.25f;

    public float[] speedLimits;

    Rigidbody2D rb;
    float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D> ();
        speed = Random.Range(minimumSpeed, maximumSpeed);
        movement();
        setExtraPoints();
    }

    void movement() {
        GameObject precious = GameObject.FindGameObjectWithTag("Precious");
        
        if(precious != null) {
            Vector3 direction = Vector3.Normalize(precious.transform.position - transform.position);
            float angleRange = 30, angle = Random.Range(-angleRange, angleRange);
            float radians = (angle * Mathf.PI)/180;
            float x = direction.x;
            float y = direction.y;
            float _x = x * Mathf.Cos(radians) - y * Mathf.Sin(radians);
            float _y = x * Mathf.Sin(radians) + y * Mathf.Cos(radians);
            Vector3 force = new Vector3(_x, _y, direction.z) * speed;
            rb.AddForce(force, ForceMode2D.Impulse);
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
