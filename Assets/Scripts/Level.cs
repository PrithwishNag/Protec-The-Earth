using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class EnemyStat {
    public GameObject enemy;
    public float factor;
    public int minCount;
}

public class Level : MonoBehaviour
{
    public GameObject spawn;
    public GameObject info;
    public int overCount = 5;
    public int additionalCount;
    public float duration = 5f;
    public float minDuration = 3f;
    public float durationIncrementor = 0.1f;
    public EnemyStat[] enemies;
    
    private int index = 0;
    private int count = 0;
    private int nextCount = 0;
    private float factors = 0;

    // Start is called before the first frame update
    void Start()
    {
        resetAllLevels();
        StartCoroutine(Spawn());
    }
    
    private IEnumerator Spawn() {

        float elapsed = 0f;

        while(true) {
            
            if(elapsed >= duration) {
                temp();
                elapsed = 0f;
            } 
            elapsed += Time.deltaTime; 

            yield return null;
        }
    }

    private void temp() {
        
        if(count == nextCount) {
            nextLevel(); 
        } 

        randomSpawn();

        count++;
    }

    private void nextLevel() {
        if(index < enemies.Length) {
            nextCount += enemies[index].minCount + (int)Random.Range(0, additionalCount);
            factors += enemies[index].factor;
            duration += durationIncrementor;
            displayLevel("Level " + (index+1));
            index++;
        } else {
            nextCount += overCount + (int)Random.Range(0, additionalCount);
            if(duration + durationIncrementor <= minDuration) {
                duration += durationIncrementor;
            }
            incAllLevels();
            displayLevel("Endless");
        }
    }

    private void displayLevel(string str) {
        info.GetComponent<TMP_Text> ().text = str;
        info.GetComponent<Animator> ().SetTrigger("Show");
    }

    private void resetAllLevels() {
        for(int i=0;i<enemies.Length; i++) {
            enemies[i].enemy.GetComponent<Enemy> ().ResetLevel();
        }
    }

    private void incAllLevels() {
        for(int i=0;i<enemies.Length; i++) {
            enemies[i].enemy.GetComponent<Enemy> ().IncLevel();
        }
    }

    private void randomSpawn() {
        float r = Random.Range(0, factors);
        float f = 0;
        for(int i=0;i<enemies.Length;i++) {
            f += enemies[i].factor;
            if(f > r) {
                spawn.GetComponent<Spawn> ().spawn(enemies[i].enemy);
                break;
            }
        }
    }
}
