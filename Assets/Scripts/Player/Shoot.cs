using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    public Transform shootpoint;
    public GameObject bullet;
    public float speed;
    public float shootRate;

    private bool pressed;
    private float nextShootTime = 0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0)) {
            pressed = true;
        }

        if(pressed) {
            if(Time.time >= nextShootTime) {
                GameObject spawnedBullet = Instantiate(bullet, shootpoint.position, Quaternion.identity);
                Vector3 direction = shootpoint.position - transform.position;
                spawnedBullet.GetComponent<Rigidbody2D> ().AddForce(direction * speed, ForceMode2D.Impulse);
                nextShootTime = Time.time + 1/shootRate;
            }
        }

        if(Input.GetMouseButtonUp(0)) {
            pressed = false;
        }
    }
}
