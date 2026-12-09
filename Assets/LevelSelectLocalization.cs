using UnityEngine;
using TMPro;

public class LevelSelectLocalization : MonoBehaviour
{
    [Header("Заголовок")]
    public TextMeshProUGUI headerText;

    [Header("Тексты кнопок уровней")]
    public TextMeshProUGUI lvl1Text;
    public TextMeshProUGUI lvl2Text;
    public TextMeshProUGUI lvl3Text;
    public TextMeshProUGUI lvl4Text;
    public TextMeshProUGUI lvl5Text;

    [Header("Кнопка Назад")]
    public TextMeshProUGUI backText; // Может быть пустым, если на кнопке нет текста

    private bool isRussian = true;

    void Start()
    {
        string savedLang = PlayerPrefs.GetString("GameLanguage", "ru");
        isRussian = (savedLang == "ru");
        UpdateUI();
    }

    public void SwitchLanguage()
    {
        isRussian = !isRussian;
        PlayerPrefs.SetString("GameLanguage", isRussian ? "ru" : "en");
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (isRussian)
        {
            headerText.text = "ВЫБОР УРОВНЯ";
            lvl1Text.text = "КОМНАТА 1";
            lvl2Text.text = "КОМНАТА 2";
            lvl3Text.text = "КОМНАТА 3";
            lvl4Text.text = "КОМНАТА 4";
            lvl5Text.text = "КОМНАТА 5";
            
            // Проверка: если текст прикреплен, меняем его
            if (backText != null) backText.text = "НАЗАД";
        }
        else
        {
            headerText.text = "LEVEL SELECT";
            lvl1Text.text = "ROOM 1";
            lvl2Text.text = "ROOM 2";
            lvl3Text.text = "ROOM 3";
            lvl4Text.text = "ROOM 4";
            lvl5Text.text = "ROOM 5";
            
            // Проверка: если текст прикреплен, меняем его
            if (backText != null) backText.text = "BACK";
        }
    }
}