using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LimitingBoundary : MonoBehaviour
{
    public Vector2 bound;
    private float radius;

    void Start() {
        radius = Mathf.Pow(bound.x, 2) + Mathf.Pow(bound.y, 2);
    }

    void Update() {
        float x2 = Mathf.Pow(transform.position.x, 2);
        float y2 = Mathf.Pow(transform.position.y, 2);
        if(x2 + y2 > radius) {
            Destroy(this.gameObject);
        }        
    }
}
