using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static bool isGasPressed = false;
    public static float currentCarSpeed = 5f; 
    
    [Header("Настройка движения по полосам")]
    public float laneSpeed = 15f;
    public float targetX = 3.5f;
    
    [Header("Коэффициент ускорения")]
    public float acceleration = 12f;   
    public float braking = 15f;        

    private int selectedMode;
    private AudioSource motorAudio;

    void Start()
    {
        Time.timeScale = 1f; 
        isGasPressed = false;
        targetX = transform.position.x;
        
        selectedMode = PlayerPrefs.GetInt("GameMode", 0);
        currentCarSpeed = GameplayManager.globalNormalSpeed;
        
        motorAudio = GetComponent<AudioSource>();
        if (motorAudio != null)
        {
            motorAudio.volume = 0.3f;
            motorAudio.pitch = 0.8f;
        }

        if (CameraFollow.target == null) CameraFollow.target = this.transform;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) Left();
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) Right();

        if (Input.GetKey(KeyCode.Space)) isGasPressed = true;
        else if (Input.GetKeyUp(KeyCode.Space)) isGasPressed = false;

        float newX = Mathf.MoveTowards(transform.position.x, targetX, laneSpeed * Time.deltaTime);

        float targetNormal = GameplayManager.globalNormalSpeed;
        float targetMax = GameplayManager.globalMaxSpeed;

        if (isGasPressed)
        {
            float finalMax = (selectedMode == 2) ? targetMax + 15f : targetMax;
            currentCarSpeed = Mathf.MoveTowards(currentCarSpeed, finalMax, acceleration * Time.deltaTime);

            if (motorAudio != null)
            {
                motorAudio.volume = Mathf.MoveTowards(motorAudio.volume, 0.7f, Time.deltaTime * 2f);
                motorAudio.pitch = Mathf.MoveTowards(motorAudio.pitch, 1.5f, Time.deltaTime * 1.5f);
            }
        }
        else
        {
            currentCarSpeed = Mathf.MoveTowards(currentCarSpeed, targetNormal, braking * Time.deltaTime);

            if (motorAudio != null)
            {
                motorAudio.volume = Mathf.MoveTowards(motorAudio.volume, 0.3f, Time.deltaTime * 2f);
                motorAudio.pitch = Mathf.MoveTowards(motorAudio.pitch, 0.8f, Time.deltaTime * 1.5f);
            }
        }

        float newY = transform.position.y + (currentCarSpeed * Time.deltaTime);
        transform.position = new Vector3(newX, newY, transform.position.z);
    }

    public void Left()
    {
        PlayerController activePlayer = FindObjectOfType<PlayerController>();
        if (activePlayer != null)
        {
            activePlayer.targetX = -4f;
        }
    }

    public void Right()
    {
        PlayerController activePlayer = FindObjectOfType<PlayerController>();
        if (activePlayer != null)
        {
            activePlayer.targetX = 11f;
        }
    }

    public void PointerDownGas() { isGasPressed = true; }
    public void PointerUpGas() { isGasPressed = false; }
}
