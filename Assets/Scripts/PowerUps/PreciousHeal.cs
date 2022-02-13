using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreciousHeal : MonoBehaviour
{
    public float heal = 15f;

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.CompareTag("Player")) {
            GameObject precious = GameObject.FindGameObjectWithTag("Precious");
            if(precious == null) return;
            precious.GetComponent<Precious> ().addHealth(heal);
            GetComponent<ParticlesOnDestroy> ().enableParticleBurst();
            Destroy(this.gameObject);
        }
    }
}
