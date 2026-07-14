using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameplayManager : MonoBehaviour
{
    public Text scoreText;
    public ScoreManager oldScoreManager;
    public GameObject gameOverPanel;
    public GameObject gameplayUI; 

    // Глобальные переменные скорости, которые будут читать другие скрипты
    public static float globalNormalSpeed = 5f;
    public static float globalMaxSpeed = 20f;

    private int selectedMode;
    private float timeLeft = 30f;
    private float scoreAmount = 0f;
    private float speedScore = 0f;
    private bool isGameActive = true;

    void Start()
    {
        selectedMode = PlayerPrefs.GetInt("GameMode", 0);
        Time.timeScale = 1f;
        
        // Задаем стартовые настройки скоростей в зависимости от режима
        if (selectedMode == 2) 
        {
            globalNormalSpeed = 15f; // В режиме Speed стартуем быстрее обычного
            globalMaxSpeed = 35f;
        }
        else 
        {
            globalNormalSpeed = 5f;  // В обычных режимах скорость стандартная
            globalMaxSpeed = 20f;
        }

        if (oldScoreManager != null)
        {
            oldScoreManager.enabled = (selectedMode == 0);
        }
    }

    void Update()
    {
        if (!isGameActive) return;

        // ЕСЛИ ВКЛЮЧЕН РЕЖИМ СКОРОСТИ (2)
        if (selectedMode == 2)
        {
            // Каждую секунду базовая скорость игры растет сама по себе на 0.4 единицы
            globalNormalSpeed += 0.4f * Time.deltaTime;
            
            // Лимит разгона газа тоже отодвигаем вперед, чтобы нитро всегда давало пинок
            globalMaxSpeed += 0.4f * Time.deltaTime;

            speedScore += Time.deltaTime * globalNormalSpeed;
            if (scoreText != null) scoreText.text = "Speed Points: " + Mathf.Floor(speedScore).ToString();
        }

        if (selectedMode == 0)
        {
            scoreAmount += Time.deltaTime * 5f;
            if (scoreText != null) scoreText.text = "Score: " + Mathf.Floor(scoreAmount).ToString();
        }

        if (selectedMode == 1)
        {
            timeLeft -= Time.deltaTime;
            if (scoreText != null) scoreText.text = "Time: " + Mathf.Ceil(timeLeft).ToString();

            if (timeLeft <= 0)
            {
                if (scoreText != null) scoreText.text = "Time: 0";
                isGameActive = false;
                ShowGameOver();
            }
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameplayUI != null) gameplayUI.SetActive(false);
        
        Time.timeScale = 0f; 
        PlayerController.currentCarSpeed = 0f;
    }
}
