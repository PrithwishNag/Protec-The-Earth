using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    private SpriteRenderer sprite;
    
    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void spawn(GameObject go) {
        float width = sprite.bounds.size.x;
        float x = Random.Range(-width/2, width/2);
        Vector3 position = new Vector3(transform.position.x+x, transform.position.y, 0);
        Instantiate(go, position, Quaternion.identity);
    }
}
