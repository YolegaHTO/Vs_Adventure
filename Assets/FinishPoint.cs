using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishPoint : MonoBehaviour
{
    public string nextLevelName = "Level2"; // Имя следующей сцены (по умолчанию Level2)

    private void OnTriggerEnter(Collider other)
    {
        // Если в зону финиша влетел игрок
        if (other.CompareTag("Player"))
        {
            // Загружаем следующую сцену
            SceneManager.LoadScene(nextLevelName);
        }
    }
}