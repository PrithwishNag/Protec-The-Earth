using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TMP_Text hscore;

    void Start () {
        int score = PlayerPrefs.GetInt("Highscore");
        hscore.text = score.ToString();
        GooglePlayGamesUtils.PostToLeaderboard(score);
    }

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
