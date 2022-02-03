using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    [SerializeField] private GameObject fill;
    private int i;

    private void Start() {
        i = 0;    
    }    

    public void minus() {
        fill.transform.GetChild(i).gameObject.SetActive(false);
        i++;
    }

    public void plus() {
        i--;
        fill.transform.GetChild(i).gameObject.SetActive(true);
    }
}
