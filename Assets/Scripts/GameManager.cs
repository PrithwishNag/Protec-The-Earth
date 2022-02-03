using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    private int score = 0;
    private static GameManager instance;
    public GameObject spawn;
    public GameObject[] enemies;

    void Awake() {
        if(instance == null) {
            instance = this;
        } else {
            Destroy(this.gameObject);
        }
    }

    void Start() {
        // enemies = GameObject.FindGameObjectsWithTag("Enemy");
    }

    void Update() {
        if(Input.GetButtonDown("Submit")) {
            // spawn();
            randomSpawn(enemies[0]);
        }
    }

    void randomSpawn(GameObject enemy) {
        spawn.GetComponent<Spawn> ().spawn(enemy);
    }

    public void addScore(int points) {
        score += points;
        setScore();
    }

    public void setScore() {
        scoreText.text = score.ToString();
    }
}
