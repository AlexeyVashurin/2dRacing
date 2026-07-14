using UnityEngine;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour
{
    public AudioClip clickSound;

    void Start()
    {
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    public void PlayClick()
    {
        if (clickSound != null)
        {
            Vector3 spawnPosition = Vector3.zero;

            if (Camera.main != null)
            {
                spawnPosition = Camera.main.transform.position;
                spawnPosition.z += 1f; 
            }

            AudioSource.PlayClipAtPoint(clickSound, spawnPosition, 1.0f);
        }
    }
}