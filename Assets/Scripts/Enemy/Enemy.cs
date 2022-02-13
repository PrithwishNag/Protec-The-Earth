using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    public float health = 100;
    public float maxHealth = 100;
    public float damage = 10;
    public int points = 10;
    public bool isCrashable = true;
    public bool selfDamaging = false;
    public float selfDamage = 10;
    public UnityEvent onDeath;
    public UnityEvent onResetLevel;
    public UnityEvent onIncLevel;

    private GameManager gm;
    private bool isDead = false;

    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager> ();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void takeDamage(float damage) {
        if(damage < this.health) {
            this.health -= damage;
        } else {
            death();
        }
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if(isCrashable) crash(other.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(isCrashable) crash(other.gameObject);
    }

    // crashing into player / precious
    void crash(GameObject go) {
        if(go.CompareTag("Player")) {
            if(!isDead) {
                isDead = true;
                go.GetComponent<Player> ().hit();
                go.GetComponent<Player> ().addForce(transform.position);
                die();
            }
        }

        if(go.CompareTag("Precious")) {
            if(!isDead) {
                isDead = true;
                go.GetComponent<Precious> ().takeDamage(damage);
                die();
            }
        }

        if(selfDamaging) {
            if(go.CompareTag("Enemy")) {
                if(!isDead) {
                    isDead = true;
                    go.GetComponent<Enemy> ().takeDamage(selfDamage);
                    death();
                }
            }
        }
    }

    // die because of player
    void death() {
        if(!isDead) {
            isDead = true;
            GameObject.FindGameObjectWithTag("GameManager")
            .GetComponent<Level> ()
            .addKill();
            gm.addScore(points);
            die();
        }
    }

    void die() {
        onDeath.Invoke();
        Destroy(this.gameObject);
    }

    public void ResetLevel() {
        onResetLevel.Invoke();
    }

    public void IncLevel() {
        onIncLevel.Invoke();
    }
}
