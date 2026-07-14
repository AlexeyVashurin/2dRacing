using UnityEngine;

public class Road : MonoBehaviour
{
    private Transform playerTransform;
    private float roadHeight; // Реальная высота дороги с учетом масштаба

    void Start()
    {
        // 1. Автоматически вычисляем точный размер картинки
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            roadHeight = spriteRenderer.bounds.size.y;
        }
        else
        {
            roadHeight = 159.4f; // Запасной вариант
        }

        // 2. Ищем машину игрока
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        // Если машина еще не заспавнилась, ищем её заново
        if (playerTransform == null)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null) playerTransform = player.transform;
            return;
        }

        // САМАЯ НАДЕЖНАЯ ПРОВЕРКА:
        // Если координата Y машины больше, чем координата Y центра этой дороги + половина её высоты,
        // это значит, что машина НАЙДЕНА и полностью проехала этот кусок асфальта!
        if (playerTransform.position.y - transform.position.y > roadHeight / 2f)
        {
            // Переносим кусок ровно на его высоту вперед по ходу движения
            transform.position += new Vector3(0, roadHeight, 0);
            Debug.Log(gameObject.name + " бесшовно перелетел вперед перед носом!");
        }
    }
}
