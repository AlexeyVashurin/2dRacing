using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    [Header("Текст монет")]
    public Text totalCoinsText;

    private bool isGameOver = false;

    void Start()
    {
        isGameOver = false;
        UpdateCoinUI();
    }

    void Update()
    {
        if (isGameOver) return;

        ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
        if (scoreManager != null)
        {
            int currentCoins = scoreManager.GetCurrentCoins(); 

            if (totalCoinsText != null)
            {
                totalCoinsText.text = "Coins: " + currentCoins;
            }
        }
    }

    public void SaveEarnedCoins(int amount)
    {
        isGameOver = true;

        int totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        totalCoins += amount;
        
        PlayerPrefs.SetInt("TotalCoins", totalCoins);
        PlayerPrefs.Save();

        if (totalCoinsText != null)
        {
            totalCoinsText.text = "Total Coins: " + totalCoins;
        }
    }

    public void UpdateCoinUI()
    {
        if (totalCoinsText != null && !isGameOver)
        {
            totalCoinsText.text = "Coins: 0";
        }
    }
}