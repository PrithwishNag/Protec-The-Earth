using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public GameObject shootable;
    public Transform shootpoint;
    public float attackRate;
    public bool shoot = true;

    private float nextShootTime;
    private Vector3 orgPos;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(shoot) {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            transform.up = transform.position - player.transform.position;
            if(Time.time >= nextShootTime) {
                transform.position = orgPos;
                Instantiate(shootable, shootpoint.position, Quaternion.identity);
                nextShootTime = Time.time + 1/attackRate;
            } else {
                transform.position += (transform.position - shootpoint.position)
                * 1 
                * Time.deltaTime;
            }
        } else {
            orgPos = transform.position;
        }
    }
}
