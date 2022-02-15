using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Shoot : MonoBehaviour
{
    public Transform shootpoint;
    public GameObject bullet;
    public float speed;
    public float shootRate;
    public Joystick joystick_shoot;

    private float nextShootTime = 0f;
    private GameManager gm;

    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager> ();
    }

    // Update is called once per frame
    void Update()
    {
        if(gm.inputEnabled) {
            shoot();
        }
    }

    void shoot () {
        Vector2 dir = joystick_shoot.Direction;
        if(Vector2.Distance(dir, new Vector2(0, 0)) > 0) {
            transform.up = dir;
            if(Time.time >= nextShootTime) {
                GameObject spawnedBullet = Instantiate(bullet, shootpoint.position, transform.rotation);
                Vector3 direction = Vector3.Normalize(shootpoint.position - transform.position);
                spawnedBullet.GetComponent<Rigidbody2D> ().AddForce(direction * speed, ForceMode2D.Impulse);
                nextShootTime = Time.time + 1/shootRate;
            }
        }
    }
}
