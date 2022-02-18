using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void spawn(GameObject go) {
        float r = transform.position.x;
        float x = Random.Range(-r, r);
        float sign = Random.Range(0, 2);
        float y = ((sign == 0)? 1:-1) * Mathf.Sqrt(r*r - x*x);
        Vector3 position = new Vector3(x, y, 0);
        Instantiate(go, position, Quaternion.identity);
    }
}
