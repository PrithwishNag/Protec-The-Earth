using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public GameObject shootable;
    public Transform shootpoint;
    public float attackRate;
    public float startAttackRate;
    public float maxAttackRate;
    public bool recoil = false;

    private float nextShootTime;
    private Vector3 orgPos;

    // Start is called before the first frame update
    void Start()
    {
        orgPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player == null) return;
        // transform.up = transform.position - player.transform.position;

        if(recoil) {
            if(Time.time >= nextShootTime) {
                transform.position = orgPos;
                Instantiate(shootable, shootpoint.position, Quaternion.identity);
                nextShootTime = Time.time + 1/attackRate;
                orgPos = transform.position;
            } else {
                transform.position += (orgPos - shootpoint.position)
                * 1 
                * Time.deltaTime;
            }
        } else {
            if(Time.time >= nextShootTime) {
                Instantiate(shootable, shootpoint.position, Quaternion.identity);
                nextShootTime = Time.time + 1/attackRate;
            }
        }
    }

    public void IncreaseLevel() {
        if(attackRate < maxAttackRate) attackRate += 0.01f;
    }

    public void ResetLevel() {
        attackRate = startAttackRate;
    }
}
