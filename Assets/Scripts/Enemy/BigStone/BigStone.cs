using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigStone : MonoBehaviour
{
    public GameObject particles;
    public int minimumSpawned = 1;
    public int maximumSpawned = 3;

    public void spawnParticles() {
        int count = Random.Range(minimumSpawned, maximumSpawned);
        for(int i=0; i < count; i++) {
            float bound = 1f;
            float x = transform.position.x + Random.Range(-bound, bound);
            float y = transform.position.y + Random.Range(-bound, bound);
            GameObject spawned = Instantiate(particles, new Vector3(x, y, transform.position.z), Quaternion.identity);
            spawned.GetComponent<ParticleMovement> ().type = 0;
        }
    }
}
