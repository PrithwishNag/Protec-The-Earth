using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceshipRandomMovement : MonoBehaviour
{
    public float minimumDistance = 5f;
    public float maximumDistance = 10f;
    public float angle = 30f;
    public float speed = 1f;

    private Vector3 point;


    // Start is called before the first frame update
    void Start()
    {
        point = findRandomPoint();
    }

    // Update is called once per frame
    void Update()
    {
        if(getDistance(transform.position, point) < 0.1) {
            point = findRandomPoint();
            Debug.Log(point);
        } else {
            move(point);
        }
    }

    void move (Vector3 point) {
        transform.position += Vector3.Normalize(point - transform.position) 
        * speed 
        * Time.deltaTime;
    }

    Vector3 findRandomPoint () {
        float randomRadius = Random.Range(minimumDistance, maximumDistance);
        float randomAngle = Random.Range(0, 30);
        float currentAngle = getAngle(transform.position);
        float theta = currentAngle + randomAngle;
        return new Vector3(randomRadius * Mathf.Cos(theta * Mathf.Deg2Rad), 
        randomRadius * Mathf.Sin(theta * Mathf.Deg2Rad), 0);
    }

    float getDistance(Vector3 A, Vector3 B) {
        return Mathf.Sqrt(Mathf.Pow(A.x - B.x, 2) + Mathf.Pow(A.y - B.y, 2));
    }

    float getAngle(Vector3 pos) {
        float angle = Mathf.Atan(pos.y/pos.x) * Mathf.Rad2Deg;
        if(angle <= 0) {
            angle += 90;
            if(pos.x < 0 && pos.y >= 0) angle += 1*90;
            else if(pos.x >= 0 && pos.y < 0) angle += 3*90;
            else if(pos.x > 0) angle -= 90;
        } else {
            if(pos.x < 0 && pos.y < 0) angle += 2*90;
        }
        return angle;
    }
}
