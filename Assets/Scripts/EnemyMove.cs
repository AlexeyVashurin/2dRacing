using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [Header("Настройки скорости врага")]
    public float minSpeed = 3f; 
    public float maxSpeed = 7f; 
    
    private float enemyForwardSpeed; 

    void Start()
    {
        // Выбираем случайную скорость для разнообразия трафика
        enemyForwardSpeed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        // Машина просто едет вперед по трассе в глобальных координатах и НИКОГДА не исчезает
        transform.Translate(Vector3.up * enemyForwardSpeed * Time.deltaTime, Space.World);
    }
}