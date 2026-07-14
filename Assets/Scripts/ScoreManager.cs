using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [Header("Текст во время игры")]
    public Text gameScoreText;
    
    [Header("Текст на экране проигрыша")]
    public Text gameOverHighScoreText;

    private float score = 0f;
    private int highScore = 0;
    
    // Число целых монет, заработанных за текущую поездку
    private int coinsEarnedThisRun = 0;
    
    void Start()
    {
        // Загружаем рекорд из памяти
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Начисление очков в зависимости от педали газа
        if (PlayerController.isGasPressed)
        {
            score += 5f * Time.deltaTime;
        }
        else
        {
            score += 1f * Time.deltaTime;
        }
        
        int currentScoreInt = Mathf.FloorToInt(score);

        // Считаем монеты: каждые 10 очков дают 1 целую монетку
        coinsEarnedThisRun = currentScoreInt / 10;

        // Проверяем и сохраняем рекорд по очкам
        if (currentScoreInt > highScore)
        {
            highScore = currentScoreInt;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
        
        // Отображение очков и целых монет во время гонки
        gameScoreText.text = "Score: " + currentScoreInt + "\nCoins: " + coinsEarnedThisRun;
    }

    // Показываем рекорд на экране Game Over
    public void ShowHighScore()
    {
        int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
        gameOverHighScoreText.text = "Best record: " + savedHighScore;
    }

    // Передаем целые монеты за заезд в другие скрипты
    public int GetCurrentCoins()
    {
        return coinsEarnedThisRun;
    }
}