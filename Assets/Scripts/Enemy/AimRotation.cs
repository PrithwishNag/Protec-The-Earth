using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimRotation : MonoBehaviour
{
    public string folloawbleTag;
    public float rotationSpeed;
    public bool point = true;
    private GameObject folloawble;

    // Start is called before the first frame update
    void Start()
    {
        if(folloawbleTag != "")
            folloawble = GameObject.FindGameObjectWithTag(folloawbleTag);

        if(folloawble == null) return;

        if(folloawble.CompareTag("Precious")) {
            transform.up = transform.position - folloawble.transform.position;
        } else if(folloawble.CompareTag("Player")) {
            transform.up = transform.position - folloawble.transform.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(point && folloawble != null) {
            if(folloawble.CompareTag("Precious")) {
                transform.up = transform.position - folloawble.transform.position;
            } else if(folloawble.CompareTag("Player")) {
                transform.up = transform.position - folloawble.transform.position;
            }
        }
        rotateUniform();
    }

    void rotateUniform() {
        transform.Rotate(new Vector3(0, 0, rotationSpeed) * Time.deltaTime);
    }
}
