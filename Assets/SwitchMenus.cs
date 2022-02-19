using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchMenus : MonoBehaviour
{
    public GameObject m1;
    public GameObject m2;
    public float duration = 0.2f;

    public void Switch() {
        StartCoroutine(_Switch());
    }

    IEnumerator _Switch() {
        float elapsed = 0f;
        while(elapsed <= duration) {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        m1.SetActive(false);
        m2.SetActive(true);
    }
}
