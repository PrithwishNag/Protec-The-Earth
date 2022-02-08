using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    private int score = 0;
    private static GameManager instance;
    public GameObject spawn;
    public GameObject[] enemies;
    private bool isGameOver = false;
    public GameObject gameOverUI; 
    public bool inputEnabled = true;

    void Awake() {
        if(instance == null) {
            instance = this;
        } else {
            Destroy(this.gameObject);
        }
    }

    void Start() {

    }

    void Update() {
        if(Input.GetButtonDown("Submit")) {
            randomSpawn();
        }
    }

    void randomSpawn() {
        int idx = Random.Range(0, enemies.Length);
        // spawn.GetComponent<Spawn> ().spawn(enemies[idx]);
        spawn.GetComponent<Spawn> ().spawn(enemies[idx]);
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
