using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    
    [Header("Интервал спавна в метрах")]
    public float spawnDistanceInterval = 80f; 

    private Transform playerTransform;
    private float lastSpawnY; 
    private int selectedMode;

    private int lastLane = -1;
    private float lastLaneChangeY = 0f;

    void Start()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            playerTransform = player.transform;
            lastSpawnY = playerTransform.position.y;
            lastLaneChangeY = playerTransform.position.y;
        }

        selectedMode = PlayerPrefs.GetInt("GameMode", 0);
    }

    void Update()
    {
        if (playerTransform == null)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null) playerTransform = player.transform;
            return;
        }

        float currentInterval = spawnDistanceInterval;

        if (selectedMode == 2)
        {
            currentInterval = spawnDistanceInterval * 0.8f; 
        }

        if (playerTransform.position.y - lastSpawnY >= currentInterval)
        {
            SpawnEnemy();
            lastSpawnY = playerTransform.position.y; 
        }
    }

    void SpawnEnemy()
    {
        float x = 0f;
        int randomLane = Random.Range(0, 2); 

        if (randomLane != lastLane && lastLane != -1)
        {
            if (playerTransform.position.y - lastLaneChangeY < 50f)
            {
                randomLane = lastLane;
            }
            else
            {
                lastLaneChangeY = playerTransform.position.y;
            }
        }
        
        if (lastLane == -1)
        {
            lastLaneChangeY = playerTransform.position.y;
        }

        lastLane = randomLane; 

        if (randomLane == 0) x = -15.75f; 
        else x = -0.43f;  

        float spawnY = playerTransform.position.y + 25f;

        Instantiate(enemyPrefab, new Vector3(x, spawnY, -8.4f), Quaternion.identity);
    }
}
