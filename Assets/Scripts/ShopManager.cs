using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [Header("НАСТРОЙКИ МАШИН (ПРЕФАБЫ)")]
    public GameObject[] carPrefabs;      // Все префабы машин по порядку (0 — дефолт, 1 — белая)
    public int[] skinPrices;             // Цены машин по порядку (0, 50)

    [Header("ДЛЯ СЦЕНЫ МАГАЗИНА (В МЕНЮ)")]
    public Text shopCoinText;            // Текст Balance: сверху экрана
    public GameObject shopPanel;         // Сама панель магазина
    public GameObject mainMenuPanel;     // Панель Главного меню с кнопками Play и Shop

    [Header("ДЛЯ СЦЕНЫ ГОНКИ (ТОЧКА СТАРТА)")]
    public Transform spawnPoint;         // Ссылка на объект SpawnPoint на сцене

    [Header("ИНТЕРФЕЙС ИГРЫ")]
    public GameObject gameLosePanel;     // Ссылка на выключенную панель проигрыша

    void Start()
    {
        // ЛОГИКА ДЛЯ ИГРЫ: Если мы на сцене игры и привязана точка спавна
        if (spawnPoint != null)
        {
            SpawnSelectedCar();
        }
        
        // ЛОГИКА ДЛЯ МЕНЮ: Если мы в главном меню
        if (shopCoinText != null)
        {
            UpdateShopUI();
        }
    }

    // МЕТОД ДЛЯ КНОПОК ПОКУПКИ В МАГАЗИНЕ
    public void SelectOrBuySkin(int skinIndex)
    {
        bool isSkinUnlocked = PlayerPrefs.GetInt("SkinUnlocked_" + skinIndex, 0) == 1 || skinIndex == 0;

        if (isSkinUnlocked)
        {
            PlayerPrefs.SetInt("SelectedSkin", skinIndex);
            PlayerPrefs.Save();
            Debug.Log("Машина выбрана! Индекс: " + skinIndex);
        }
        else
        {
            int price = skinPrices[skinIndex];
            int totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);

            if (totalCoins >= price)
            {
                totalCoins -= price;
                PlayerPrefs.SetInt("TotalCoins", totalCoins);
                
                PlayerPrefs.SetInt("SkinUnlocked_" + skinIndex, 1);
                PlayerPrefs.SetInt("SelectedSkin", skinIndex);
                PlayerPrefs.Save();

                UpdateShopUI();
                Debug.Log("Успешная покупка машины под индексом: " + skinIndex);
            }
            else
            {
                Debug.Log("Маловато монет для покупки!");
            }
        }
    }

    // МЕТОД ДЛЯ СЦЕНЫ ГОНКИ: Создаем выбранную машину из префаба
    void SpawnSelectedCar()
    {
        int selectedCarIndex = PlayerPrefs.GetInt("SelectedSkin", 0);

        if (selectedCarIndex >= 0 && selectedCarIndex < carPrefabs.Length)
        {
            if (carPrefabs[selectedCarIndex] != null)
            {
                // Машина полностью копирует позицию И ПОВОРОТ твоей точки SpawnPoint!
                Instantiate(carPrefabs[selectedCarIndex], spawnPoint.position, spawnPoint.rotation);
                Debug.Log("Префаб машины успешно создан с настройками вращения из SpawnPoint.");
            }
        }
    }

    // Метод, который вызывает скрипт PlayerCollision при аварии
    public void OpenLosePanel()
    {
        if (gameLosePanel != null)
        {
            gameLosePanel.SetActive(true);
        }
    }

    // Обновление текста баланса
    public void UpdateShopUI()
    {
        if (shopCoinText != null)
        {
            int totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
            shopCoinText.text = "Balance: " + totalCoins;
        }
    }

    // Методы для кнопок интерфейса в Главном меню
    public void OpenShop() 
    { 
        if (shopPanel != null) shopPanel.SetActive(true); 
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false); // Прячем главное меню
        UpdateShopUI(); 
    }

    public void CloseShop() 
    { 
        if (shopPanel != null) shopPanel.SetActive(false);        // Прячем магазин
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);  // Показываем главное меню обратно!
    }
}
