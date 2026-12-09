using UnityEngine;

public class EnemyFly : MonoBehaviour
{
    [Header("Настройки патрулирования")]
    public float moveSpeed = 2f;
    public float distance = 3f; 
    public Vector3 patrolDirection = new Vector3(1, 0, 0); 
    public LayerMask wallLayer; 

    [Header("Поворот модели")]
    [Tooltip("Если муха летит боком, крути это значение (например, 90, -90 или 180)")]
    public Vector3 rotationOffset = new Vector3(0, 90, 0); // <-- ВОТ ЭТА СТРОКА

    [Header("Урон")]
    public float damage = 15f; 

    private Vector3 startPos;
    private bool movingForward = true;
    private Vector3 currentDirection;

    void Start()
    {
        startPos = transform.position;
        currentDirection = patrolDirection.normalized;
        UpdateRotation();
    }

    void Update()
    {
        // 1. Проверяем стену
        bool hitWall = Physics.Raycast(transform.position, currentDirection, 0.8f, wallLayer);

        // 2. Проверяем дистанцию
        float distanceTraveled = Vector3.Dot(transform.position - startPos, currentDirection);
        bool reachedLimit = (movingForward && distanceTraveled >= distance) || 
                            (!movingForward && distanceTraveled <= -distance);

        // 3. Разворот
        if (hitWall || reachedLimit)
        {
            movingForward = !movingForward;
            currentDirection = movingForward ? patrolDirection.normalized : -patrolDirection.normalized;
            UpdateRotation();
        }

        // 4. Движение
        transform.position += currentDirection * moveSpeed * Time.deltaTime;
    }

    void UpdateRotation()
    {
        if (currentDirection != Vector3.zero)
        {
            // Сначала смотрим в направлении полета, а затем применяем смещение (Offset)
            transform.rotation = Quaternion.LookRotation(currentDirection) * Quaternion.Euler(rotationOffset);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DroneController drone = other.GetComponent<DroneController>();
            if (drone != null)
            {
                drone.TakeDamage(damage);
                transform.position = startPos;
                movingForward = true;
                currentDirection = patrolDirection.normalized;
                UpdateRotation();
            }
        }
    }
}