using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class EnemyStat {
    public GameObject enemy;
    public float factor;
    public int minCount;
    public float duration;
}

[System.Serializable]
public class SpaceshipStat {
    public GameObject enemy;
    public float duration;
}

public class Level : MonoBehaviour
{
    public GameObject spawn;
    public GameObject info1;
    public GameObject info2;
    public int overCount = 5;
    public int endlessStartLevel = 15;
    public float duration = 3f;
    public EnemyStat[] enemies;
    public SpaceshipStat[] spaceships;
    public int nextSpaceshipUnlockLevelInterval = 2;
    public int nextSpaceshipUnlockLevel = 6;
    public int[] increamentorSpaceshipsSpawnCount;
    public GameObject preciousHeal;
    public string[] killName;
    public int index = 0; // Level
    
    private int count = 0; // Count per level
    private int nextCount = 0;
    private float factors = 0;
    private bool endless = false;
    private int killCount = 0;
    private int spaceshipsSpawnCount = 0;
    private int spaceshipsUnlocked = 0;
    private Precious precious;

    // Start is called before the first frame update
    void Start()
    {
        precious = GameObject.FindGameObjectWithTag("Precious").GetComponent<Precious> ();
        resetAllLevels();
        StartCoroutine(SpawnEnemy());
        StartCoroutine(SpawnPowerUps());
    }

    public void addKill() {
        killCount++;
        StartCoroutine(checkKillSeries(killCount));
    }

    private IEnumerator checkKillSeries(int prevKillCount) {
        
        float elapsed = 0f;
        float duration = 3f;
        bool inc = false;

        while(elapsed < duration) {
            if(prevKillCount == killCount - 1) {
                inc = true;
                info2.GetComponent<TMP_Text> ().text = killCountName(killCount);
                info2.GetComponent<Animator> ().SetTrigger("Show");
                break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if(!inc) killCount = 0;
    }

    private string killCountName(int kills) {
        if(kills < killName.Length) {
            return killName[kills - 2];
        } else {
            return killName[killName.Length - 1];
        }
    }
    
    private IEnumerator SpawnEnemy() {

        float elapsed = 0f;

        while(true) {
            
            if(elapsed >= duration) {
                if(count == nextCount) nextLevel(); 
                if(spaceshipsSpawnCount > 0) {
                    randomSpawnSpaceships();
                    spaceshipsSpawnCount--;
                } else {
                    randomSpawnEnemy();
                }
                count++;
                elapsed = 0f;
            } 

            elapsed += Time.deltaTime; 
            yield return null;
        }
    }

    private IEnumerator SpawnPowerUps() {
        
        float elapsed = 0f;
        float minDuration = 20f;
        float maxDuration = 25f;

        float duration = Random.Range(minDuration, maxDuration);
        
        while(true) {
            if(precious != null && precious.health < precious.maxHealth) {
                if(elapsed >= duration) {
                    spawn.GetComponent<Spawn> ().spawn(preciousHeal);
                    elapsed = 0f;
                }
            } else {
                elapsed = 0f;
            }
            elapsed += Time.deltaTime; 
            yield return null;
        }
    }


    private void nextLevel() {
        if(index < endlessStartLevel) {
            if(index < enemies.Length) {
                nextCount += enemies[index].minCount; //+ (int)Random.Range(0, additionalCount);
                factors += enemies[index].factor;
                duration += enemies[index].duration;
            } else {
                nextCount += overCount;
                // duration += 0.08f;
            }
            bool active = false;
            for(int i = 0; i < increamentorSpaceshipsSpawnCount.Length; i++) {
                if(index < increamentorSpaceshipsSpawnCount[i]) { 
                    spaceshipsSpawnCount = i;
                    active = true;
                    break;
                }
            }
            if(!active) spaceshipsSpawnCount = increamentorSpaceshipsSpawnCount.Length;
            displayLevel("Level " + (index+1));
            index++;
        } else {
            nextCount += overCount; //+ (int)Random.Range(0, additionalCount);
            spaceshipsSpawnCount = Random.Range(0, 3);
            incAllLevels();
            if(!endless) {
                displayLevel("Endless");
                endless = true;
            }
        }
    }

    private void displayLevel(string str) {
        info1.GetComponent<TMP_Text> ().text = str;
        info1.GetComponent<Animator> ().SetTrigger("Show");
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

    private void randomSpawnEnemy() {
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

    private void randomSpawnSpaceships() {
        int r = 0;
        if(index >= nextSpaceshipUnlockLevel) {
            bool randomize = true;
            if(spaceshipsUnlocked < spaceships.Length) {
                Debug.Log("unlocked");
                randomize = false;
                spaceshipsUnlocked++;
                nextSpaceshipUnlockLevel = index + nextSpaceshipUnlockLevelInterval;
                duration += spaceships[spaceshipsUnlocked - 1].duration;
            }
            if(!randomize) {
                r = spaceshipsUnlocked - 1;
            } else {
                r = Random.Range(0, spaceshipsUnlocked);
            }
        }
        if(spaceshipsUnlocked == 0) return;
        spawn.GetComponent<Spawn> ().spawn(spaceships[r].enemy);
    }
}
