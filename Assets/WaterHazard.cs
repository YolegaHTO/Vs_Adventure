using UnityEngine;

public class WaterHazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Если воды коснулся дрон
        if (other.CompareTag("Player"))
        {
            // Ищем менеджер и вызываем экран смерти
            GameOverManager manager = FindObjectOfType<GameOverManager>();
            if (manager != null)
            {
                manager.ShowGameOver();
            }
        }
    }
}