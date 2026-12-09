using UnityEngine;
using TMPro;

public class LocalizationManager : MonoBehaviour
{
    [Header("Тексты кнопок главного меню")]
    public TextMeshProUGUI playText;
    public TextMeshProUGUI settingsText;
    public TextMeshProUGUI quitText;

    [Header("Текст кнопки смены языка")]
    public TextMeshProUGUI langButtonText; 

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
            playText.text = "ИГРАТЬ";
            settingsText.text = "НАСТРОЙКИ";
            quitText.text = "ВЫЙТИ";
            
            // Если играем на русском, предлагаем переключиться на английский
            if (langButtonText != null) langButtonText.text = "АНГЛИЙСКИЙ";
        }
        else
        {
            // Пробелы в начале текста для того, чтобы было всё красиво
            playText.text = "  PLAY";
            settingsText.text = "  SETTINGS";
            quitText.text = "  QUIT";
            
            // Если играем на английском, предлагаем переключиться на русский
            if (langButtonText != null) langButtonText.text = "RUSSIAN";
        }
    }
}