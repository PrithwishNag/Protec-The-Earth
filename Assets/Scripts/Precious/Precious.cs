using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Precious : MonoBehaviour
{
    public float health = 100;
    public float maxHealth = 100;
    public float rotationSpeed;
    public PreciousBar bar;
    public ParticleSystem particlesOnDestroy;

    private GameManager gm;

    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager> ();
        bar.setMaxHealth(maxHealth);
        bar.setHealth(health);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, 0, rotationSpeed) * Time.deltaTime);
    }

    public void takeDamage(float damage) {
        if(damage < this.health) {
            this.health -= damage;
        } else {
            this.health = 0;
            die();
        }
        bar.setHealth(this.health);
    }

    public void addHealth(float health) {
        if(this.health + health <= this.maxHealth) 
            this.health += health;
        else 
            this.health = this.maxHealth;
        bar.setHealth(this.health);
    }

    void die() {
        gm.gameOver();
        Instantiate(particlesOnDestroy, transform.position, Quaternion.identity);
        Destroy(this.gameObject);
    }
}
