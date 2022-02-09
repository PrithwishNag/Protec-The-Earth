using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public float duration;
    public float magnitude;
    public float rotation;
    public GameObject cam;

    void Update() {
        if(Input.GetKeyDown(KeyCode.T))
            Shake(duration, magnitude, rotation);
    }

    public void Shake(float duration, float magnitude, float rotation) {
        StartCoroutine(ShakeCoroutine(duration, magnitude, rotation));
    }

    private IEnumerator ShakeCoroutine(float duration, float magnitude, float rotation) {
        
        Vector3 orgPosition = cam.transform.position;
        float elapsed = 0;
        bool turn = true;
        float total = 0;

        while(elapsed <= duration) {

            if(turn) {
                cam.transform.position = new Vector3(orgPosition.x + magnitude, orgPosition.y, orgPosition.z);
                cam.transform.Rotate(new Vector3(0, 0, rotation));
                total += magnitude;
                if(total >= magnitude) turn = false;
            } else {
                cam.transform.position = new Vector3(orgPosition.x - magnitude, orgPosition.y, orgPosition.z);
                cam.transform.Rotate(new Vector3(0, 0, -rotation));
                total -= magnitude;
                if(total <= -magnitude) turn = true;
            }

            elapsed += Time.deltaTime;

            yield return null;
        }

        cam.transform.rotation = Quaternion.identity;
    }
}
