using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Сделали переменную статической и публичной, чтобы машина могла легко записать себя сюда
    public static Transform target;      
    public float smoothSpeed = 5f; 
    
    private float offset;         

    void Start()
    {
        // Очищаем цель при старте сцены гонки
        target = null;
        
        // Камера берет текущую разницу по Y между собой и нулевой точкой
        offset = transform.position.y - 0f;
    }

    void LateUpdate()
    {
        // Если машина еще не заспавнилась — камера просто ждет на месте
        if (target == null) return;

        // Как только машина появилась, летим за ней шаг в шаг!
        float targetY = target.position.y + offset;
        float smoothedY = Mathf.Lerp(transform.position.y, targetY, smoothSpeed * Time.deltaTime);

        transform.position = new Vector3(transform.position.x, smoothedY, transform.position.z);
    }
}