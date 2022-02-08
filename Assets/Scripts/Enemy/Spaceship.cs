using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Spaceship : MonoBehaviour
{
    public float minimumDistance = 5;
    public float maximumDistance = 5;
    public float speed = 0.1f;

    private float travelDistance;
    private Vector3 orgPos;
    private GameObject precious;
    private bool done = false;
    public UnityEvent onDone;

    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Rigidbody2D> ().isKinematic = true;

        precious = GameObject.FindGameObjectWithTag("Precious");
        if(precious == null) return;
        // Point towards precious
        transform.up = transform.position - precious.transform.position;

        // Calculating distance from spawnpoint to precious
        Vector3 direction = (precious.transform.position - transform.position);
        travelDistance = getDistance2D(direction.x, direction.y) - Random.Range(minimumDistance, maximumDistance);
        orgPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(!done) {
            Vector3 direction = (orgPos - transform.position);
            float dist = getDistance2D(direction.x, direction.y);
            if(dist <= travelDistance) {
                transform.position += (precious.transform.position - transform.position) * speed * Time.deltaTime;
            } else {
                // GetComponent<EnemyShoot> ().shoot = true;
                onDone.Invoke();
                done = true;
            }
        }
    }

    float getDistance2D(float x, float y) {
        return Mathf.Sqrt(Mathf.Pow(x, 2f) + Mathf.Pow(y, 2f));
    }
}
