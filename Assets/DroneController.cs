using UnityEngine;
using UnityEngine.SceneManagement;

public class DroneController : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveSpeed = 5f;       
    public float jumpForce = 6f;       
    public float gravity = -15f; 
    public float rotationSpeed = 10f; // Скорость поворота дрона
    
    [Header("Проверка земли (для кликов)")]
    public LayerMask groundLayer;      

    [Header("Батарея")]
    public float maxBattery = 100f;
    public float currentBattery = 100f;
    public float drainRate = 2f;       

    [Header("Ограничитель полета")]
    public float maxFlyTime = 1.5f;    
    private float currentFlyTime;

    [Header("Опасности")]
    public float waterLevel = -2f; // Высота воды! Поставь такую же, как верхняя грань твоего куба воды.      

    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 targetPosition;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        targetPosition = transform.position;
        currentBattery = maxBattery;
        currentFlyTime = maxFlyTime;
    }

    void Update()
    {
        // 1. Батарея
        currentBattery -= drainRate * Time.deltaTime;
        if (currentBattery <= 0) 
        {
            currentBattery = 0;
            GameOverManager manager = FindObjectOfType<GameOverManager>();
            if (manager != null) manager.ShowGameOver();
        }

        // 2. Проверка земли
        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
            currentFlyTime = maxFlyTime; 
        }

        // 3. Движение и ПОВОРОТ
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
            {
                targetPosition = hit.point;
                targetPosition.y = transform.position.y; 
            }
        }

        if (currentBattery > 0)
        {
            Vector3 moveDirection = targetPosition - transform.position;
            moveDirection.y = 0; // Игнорируем высоту, чтобы дрон не задирал нос

            // Если мы куда-то летим (расстояние больше 0.1)
            if (moveDirection.magnitude > 0.1f)
            {
                // --- НОВАЯ ЧАСТЬ: ПОВОРОТ ДРОНА ---
                // Вычисляем, куда должен смотреть дрон
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                // Плавно поворачиваем его
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                // -----------------------------------

                // Двигаем дрон
                Vector3 move = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime) - transform.position;
                controller.Move(new Vector3(move.x, 0, move.z));
            }
                    // Если дрон упал ниже уровня воды
            if (transform.position.y < waterLevel)
            {
                GameOverManager manager = FindObjectOfType<GameOverManager>();
                if (manager != null) manager.ShowGameOver();
            }
        }

        // 4. Взлет (ПКМ)
        if (Input.GetMouseButton(1) && currentBattery > 0 && currentFlyTime > 0)
        {
            velocity.y = jumpForce;
            currentFlyTime -= Time.deltaTime; 
        }
        else
        {
            velocity.y += gravity * Time.deltaTime; 
        }
        
        controller.Move(velocity * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body != null && !body.isKinematic)
        {
            if (hit.moveDirection.y < -0.3f) return;
            Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
            body.AddForce(pushDir * moveSpeed, ForceMode.Impulse);
        }
    }
    // Метод для получения урона от врагов
    public void TakeDamage(float damageAmount)
    {
        currentBattery -= damageAmount;
        
        // Если батарея ушла в минус, скрипт в Update сам перезапустит уровень
    }
}