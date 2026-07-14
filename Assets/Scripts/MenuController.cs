using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Start is called before the first frame update
    public void SelectEnduranceMode()
    {
        PlayerPrefs.SetInt("GameMode", 0);
        SceneManager.LoadScene("Game");
    }

    public void SelectTimeMode()
    {
        PlayerPrefs.SetInt("GameMode", 1);
        SceneManager.LoadScene("Game");
    }

    public void SelectSpeedMode()
    {
        PlayerPrefs.SetInt("GameMode", 2);
        SceneManager.LoadScene("Game");
    }
}
