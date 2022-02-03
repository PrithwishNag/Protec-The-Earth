using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float health = 100;
    public float maxHealth = 100;
    public float damage = 10;
    public int points = 10;
    private GameManager gm;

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
            addScore();
            die();
        }
    }

    private void OnCollisionEnter2D(Collision2D other) {
        GameObject go = other.gameObject;
        if(go.CompareTag("Player")) {
            go.GetComponent<Player> ().hit();
            die();
        }

        if(go.CompareTag("Precious")) {
            go.GetComponent<Precious> ().takeDamage(damage);
            die();
        }
    }

    void die() {
        Destroy(this.gameObject);
    }

    void addScore() {
        gm.addScore(points);
    }
}
