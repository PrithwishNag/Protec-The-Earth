using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float range;
    public float damage;
    private Vector3 initPos;
    private bool penetrable = false;

    // Start is called before the first frame update
    void Start()
    {
        initPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float x = transform.position.x - initPos.x;
        float y = transform.position.y - initPos.y;
        if(x*x + y*y > range*range) {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.CompareTag("Enemy")) {
            other.gameObject.GetComponent<Enemy> ().takeDamage(damage);
            if(!penetrable) 
                Destroy(this.gameObject);
        }
    }
}
