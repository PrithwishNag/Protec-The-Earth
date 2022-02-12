using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public TMP_Text scoreText;
    public GameObject gameOverUI; 
    public bool inputEnabled = true;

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
        GetComponent<Level> ().enabled = true;
    }

    void Update() {
        // if(Input.GetButtonDown("Submit")) {
        //     GetComponent<Level> ().enabled = true;
        // }
    }

    public void addScore(int points) {
        score += points;
        setScore();
    }

    public void setScore() {
        scoreText.text = score.ToString();
    }

    public void gameOver() {
        if(!isGameOver)  {
            isGameOver = true;
            inputEnabled = false;
            GetComponent<Level> ().enabled = false;
            Invoke("displayGameOverScreen", 1f);
        }
    }

    void displayGameOverScreen() {
        TMP_Text scoreTMP = gameOverUI.transform.GetChild(2).gameObject.GetComponent<TMP_Text> ();
        scoreTMP.text = score.ToString();
        gameOverUI.SetActive(true);
    }

    public void Retry() {
        Invoke("loadGame", 0.5f);
    }

    void loadGame() {
        SceneManager.LoadScene("Game");
    }

    public void MainMenu() {
        Invoke("loadMainMenu", 0.5f);
    }

    void loadMainMenu() {
        SceneManager.LoadScene("MainMenu");
    }
}
