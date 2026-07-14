using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [Header("Звук столкновения")]
    public AudioClip crashSound; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.Contains("EnemyCar") || other.CompareTag("Enemy"))
        {
            if (crashSound != null)
            {
                AudioSource.PlayClipAtPoint(crashSound, transform.position, 1.0f);
            }

            ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
            if (scoreManager != null)
            {
                scoreManager.ShowHighScore();
                int finalCoins = scoreManager.GetCurrentCoins(); 
                
                CoinManager coinManager = FindObjectOfType<CoinManager>();
                if (coinManager != null)
                {
                    coinManager.SaveEarnedCoins(finalCoins);
                }
            }
            
            ShopManager shopManager = FindObjectOfType<ShopManager>();
            if (shopManager != null)
            {
                shopManager.OpenLosePanel();
            }

            Time.timeScale = 0f;
        }
    }
}