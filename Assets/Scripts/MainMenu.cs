using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Play () {
        Invoke("loadGame", 1.2f);
    }

    void loadGame() {
        SceneManager.LoadScene("Game");
    }

    public void Quit () {
        Application.Quit();
    }
}
