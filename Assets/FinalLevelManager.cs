using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // ОБЯЗАТЕЛЬНО для загрузки сцены меню!

public class FinalLevelManager : MonoBehaviour
{
    [Header("Панели")]
    public GameObject choicePanel;
    public GameObject ending1Panel;
    public GameObject ending2Panel;

    [Header("Тексты для перевода")]
    public TextMeshProUGUI choiceText;
    public TextMeshProUGUI btnCrewText;
    public TextMeshProUGUI btnFliesText;
    public TextMeshProUGUI ending1Text;
    public TextMeshProUGUI ending2Text;

    private bool isRussian = true;

    void Start()
    {
        // 1. Загружаем язык
        string savedLang = PlayerPrefs.GetString("GameLanguage", "ru");
        isRussian = (savedLang == "ru");
        
        // 2. Применяем язык
        UpdateTexts();

        // 3. Скрываем все панели на старте игры
        choicePanel.SetActive(false);
        ending1Panel.SetActive(false);
        ending2Panel.SetActive(false);
    }

    // ВОТ ЭТОТ МЕТОД МЫ ДОБАВИЛИ (Он ловит клик мышкой на концовках)
    void Update()
    {
        // Если открыта любая из концовок и игрок кликнул мышкой
        if (Input.GetMouseButtonDown(0) && (ending1Panel.activeSelf || ending2Panel.activeSelf))
        {
            Time.timeScale = 1f; // Обязательно возвращаем время в норму!
            SceneManager.LoadScene("MainMenu"); // Загружаем сцену меню (проверь название!)
        }
    }

    // Вызывается, когда дрон касается панели управления
    public void ShowChoice()
    {
        choicePanel.SetActive(true);
        Time.timeScale = 0f; // Останавливаем игру (пауза)
        
        // Отключаем управление дроном, чтобы он не летел дальше
        GameObject player = GameObject.FindWithTag("Player");
        if(player != null) player.GetComponent<DroneController>().enabled = false;
    }

    // Выбор 1: Спасти экипаж
    public void ChooseCrew()
    {
        choicePanel.SetActive(false);
        ending1Panel.SetActive(true);
    }

    // Выбор 2: Спасти мошек
    public void ChooseFlies()
    {
        choicePanel.SetActive(false);
        ending2Panel.SetActive(true);
    }

    // --- ЛОКАЛИЗАЦИЯ ---
    void UpdateTexts()
    {
        if (isRussian)
        {
            choiceText.text = "ЧТО ВЫБЕРИТЕ?";
            btnCrewText.text = "СПАСТИ ЭКИПАЖ";
            btnFliesText.text = "СПАСТИ МОШЕК";
            ending1Text.text = "Вы спасли людей(нажали на кнопку), но отключились из-за нехватки зарядки. Вас выбросили в космос как ненужный хлам.";
            ending2Text.text = "Вы спасли мошек(не нажали на кнопку), но отключились из-за нехватки заряда. Они сделали Вас героем (посмертно) в своих кругах.";
        }
        else
        {
            choiceText.text = "WHAT WILL YOU CHOOSE?";
            btnCrewText.text = "SAVE THE CREW";
            btnFliesText.text = "SAVE THE FLIES";
            ending1Text.text = "You saved the people(button was pressed), but shut down due to lack of charge. You were thrown into space like useless trash.";
            ending2Text.text = "You saved the flies(button was not pressed), but shut down due to lack of charge. They made you a hero (posthumously) in their circles.";
        }
    }
}