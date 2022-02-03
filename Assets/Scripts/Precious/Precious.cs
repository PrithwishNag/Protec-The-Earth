using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Precious : MonoBehaviour
{
    public float health = 100;
    public float maxHealth = 100;
    public PreciousBar bar;

    // Start is called before the first frame update
    void Start()
    {
        bar.setMaxHealth(maxHealth);
        bar.setHealth(health);
    }

    // Update is called once per frame
    void Update()
    {
        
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

    void die() {
        Destroy(this.gameObject);
    }
}
