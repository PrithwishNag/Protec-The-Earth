using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public GameObject cam;

    public IEnumerator Shake(float duration, float magnitude) {
        
        Vector3 orgPosition = cam.transform.position;
        float elapsed = 0;
        bool turn = false;

        while(elapsed <= duration) {

            // float x = Random.Range(-1, 1) * magnitude;
            // float y = Random.Range(-1, 1) * magnitude;
            float x;

            if(turn) {
                x = -magnitude;
                turn = false;
            } else {
                x = magnitude;
                turn = true;
            }
            

            cam.transform.position = new Vector3(orgPosition.x + x, orgPosition.y, orgPosition.z);

            elapsed += Time.deltaTime;

            yield return null;
        }
    }
}
