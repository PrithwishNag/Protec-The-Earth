using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spaceship : MonoBehaviour
{
    public float distance = 5;
    public float speed = 0.1f;

    private float travelDistance;
    private Vector3 orgPos;
    private GameObject precious;
    private bool enabledShoot = false;

    // Start is called before the first frame update
    void Start()
    {
        precious = GameObject.FindGameObjectWithTag("Precious");
        if(precious == null) return;
        Vector3 direction = (precious.transform.position - transform.position);
        travelDistance = Mathf.Sqrt(Mathf.Pow(direction.x, 2f) 
        + Mathf.Pow(direction.y, 2f)) - distance;
        orgPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = (orgPos - transform.position);
        float dist = Mathf.Sqrt(Mathf.Pow(direction.x, 2f) 
        + Mathf.Pow(direction.y, 2f));
        if(dist <= travelDistance) {
            transform.position += (precious.transform.position - transform.position) * speed * Time.deltaTime;
        } else if(!enabledShoot) {
            GetComponent<EnemyShoot> ().shoot = true;
            enabledShoot = true;
        }
    }
}
