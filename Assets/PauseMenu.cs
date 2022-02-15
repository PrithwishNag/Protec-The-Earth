using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public UnityEvent exit;

    public void Resume() {
        exit.Invoke();
        Time.timeScale = 1f;
        Invoke("disablePauseMenu", 1f);
    }

    private void disablePauseMenu () {
        Debug.Log("gg");
        gameObject.SetActive(false);
    }

    public void Pause() {
        Time.timeScale = 0f;
        gameObject.SetActive(true);
    }
}
