using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TracePlayerMovement : MonoBehaviour
{
    public GameObject player;
    public float speed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(player != null) {
            transform.position += new Vector3(player.transform.position.x - transform.position.x,
            player.transform.position.y - transform.position.y, 0) 
            * Time.deltaTime
            * speed;
        }
    }
}
