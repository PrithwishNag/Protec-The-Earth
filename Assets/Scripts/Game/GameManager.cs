using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public TMP_Text scoreText;
    public GameObject gameOverUI; 
    public bool inputEnabled = true;
    public UnityEvent start;
    public UnityEvent onGameOver;

    private int score = 0;
    private bool isGameOver = false;

    void Awake() {
        if(instance == null) {
            instance = this;
        } else {
            Destroy(this.gameObject);
        }
    }

    void Start() {
        Invoke("startGame", 1.2f);
    }

    void Update() {
        // if(Input.GetButtonDown("Submit")) {
        //     GetComponent<Level> ().enabled = true;
        // }
    }

    void startGame() {
        start.Invoke();
    }

    public void setInputEnabled(bool x) {
        inputEnabled = x;
    }

    public void addScore(int points) {
        score += points;
        setScore();
    }

    public void setScore() {
        scoreText.text = score.ToString();
    }

    public void gameOver(float duration) {
        if(!isGameOver)  {
            isGameOver = true;
            inputEnabled = false;
            Invoke("_gameOver", duration);
        }
    }

    void _gameOver() {
        Time.timeScale = 0;
        GetComponent<Level> ().enabled = false;

        onGameOver.Invoke();

        TMP_Text scoreTMP = gameOverUI.transform.GetChild(2).gameObject.GetComponent<TMP_Text> ();
        if(getHighscore() < score) {
            gameOverUI.transform.GetChild(1).gameObject.GetComponent<TMP_Text> ().text = "Highscore";
            setHighscore(score);
            // GetComponent<GooglePlayGamesUtils> ().PostToLeaderboard(score);
            GooglePlayGamesUtils.PostToLeaderboard(score);
        }
        scoreTMP.text = score.ToString();
        gameOverUI.SetActive(true);
    }

    int getHighscore() {
        return PlayerPrefs.GetInt("Highscore");
    }

    void setHighscore(int score) {
        PlayerPrefs.SetInt("Highscore", score);
    }

    public void Retry() {
        StartCoroutine(InvokeRealTime("Game", 0.5f));
    }

    public void MainMenu() {
        StartCoroutine(InvokeRealTime("MainMenu", 0.5f));
    }

    IEnumerator InvokeRealTime(string screen, float duration) {
        float elapsed = 0f;
        while(elapsed <= duration) {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(screen);
    }
}
