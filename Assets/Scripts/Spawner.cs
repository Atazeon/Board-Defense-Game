using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject[] spawners;
    [SerializeField] GameObject[] enemies;
    [SerializeField] GameObject[] defenseSpawner;
    [SerializeField] GameObject[] defense;
    [SerializeField] int spawnCount;
    [SerializeField] int enemy1 = 0;
    [SerializeField] int enemy2 = 0;
    [SerializeField] int enemy3 = 0;
    [SerializeField] int defenser = 0;
    [SerializeField] int[] defenseCount;
    [SerializeField] int[] defensePossible;
    [SerializeField] public static int totalEnemy = 0;
    void Start()
    {
        totalEnemy = enemy1 + enemy2 + enemy3; 
    }

    // Update is called once per frame
    void Update()
    {
        if (totalEnemy == 0) { SceneLoader.LoadNextScene(); }
        if(enemy1 != 0) { spawnEnemy(0); }
        if(enemy2 != 0) {spawnEnemy(1); }
        if (enemy3 != 0) { spawnEnemy(2); }
    }
    public void SetDefense(int type) { 
        defenser = type;
    }
    private void spawnEnemy(int enemyType) {
        int lane = 0;
        float randomNumber = Random.Range(0f, 100f);
        float randomNumber2 = Random.Range(0f, 100f);
        if (randomNumber > 75f){lane = 0;}
        else if (randomNumber > 50f) { lane = 1; }
        else if (randomNumber > 25f) { lane = 2; }
        else {lane = 3; }
        Instantiate(enemies[enemyType], spawners[lane].transform.position, Quaternion.identity);
        if (enemyType == 0) { enemy1--; }
        else if(enemyType == 1) { enemy2--; }
        else if(enemyType == 2) { enemy3--; }
    }
    public void DefenseSpawn(int spawn) {
        if (defenseCount[defenser] > 0 && defensePossible[spawn]>0) {
            Instantiate(defense[defenser], defenseSpawner[spawn].transform.position, Quaternion.identity);
            defenseCount[defenser]--;
            defensePossible[spawn] = 0;
        }
    }
}
