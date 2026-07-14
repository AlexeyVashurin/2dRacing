using UnityEngine;

public class DataResetter : MonoBehaviour
{
    // Метод Awake срабатывает автоматически в самый первый миг запуска игры
    void Awake()
    {
        PlayerPrefs.DeleteAll(); // Автоматически стирает монеты, скины и рекорды
        PlayerPrefs.Save();       // Закрепляет пустую память
        
        Debug.Log("== АВТО-СБРОС == Игра запущена с абсолютно чистого листа!");
    }
}