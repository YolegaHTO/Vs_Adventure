using UnityEngine;

public class Floater : MonoBehaviour
{
    [Header("Настройки воды")]
    public float waterLevel = -1f;    // Высота воды (должна совпадать с Y у объекта Water)
    public float floatStrength = 15f; // Сила выталкивания (чем больше, тем выше плавает)
    public float waterDrag = 5f;      // Сопротивление воды

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Если платформа ниже уровня воды
        if (transform.position.y < waterLevel)
        {
            // Прикладываем силу вверх (закон Архимеда)
            rb.AddForce(Vector3.up * floatStrength, ForceMode.Acceleration);
            
            // Добавляем сопротивление воды, чтобы она не прыгала как мячик
            rb.linearVelocity *= (1f - waterDrag * Time.fixedDeltaTime);
        }
    }
}