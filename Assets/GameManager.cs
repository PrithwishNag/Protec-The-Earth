using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    private int score = 0;
    private static GameManager instance;
    private GameObject[] spawns;
    public GameObject[] enemies;

    void Awake() {
        if(instance == null) {
            instance = this;
        } else {
            Destroy(this.gameObject);
        }
    }

    void Start() {
        spawns = GameObject.FindGameObjectsWithTag("Spawn");
        // enemies = GameObject.FindGameObjectsWithTag("Enemy");
    }

    void Update() {
        if(Input.GetButtonDown("Submit")) {
            // spawn();
            randomSpawn(enemies[0]);
        }
    }

    void randomSpawn(GameObject enemy) {
        int idx = Random.Range(0, spawns.Length);
        spawns[idx].GetComponent<Spawn> ().spawn(enemy);
    }

    public void addScore(int points) {
        score += points;
        setScore();
    }

    public void setScore() {
        scoreText.text = score.ToString();
    }
}
