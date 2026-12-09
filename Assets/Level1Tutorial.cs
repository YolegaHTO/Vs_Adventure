using UnityEngine;
using TMPro;

public class Level1Tutorial : MonoBehaviour
{
    // Если текст висит прямо на стене (3D) - используй TextMeshPro
    // Если текст висит на Canvas (UI) - используй TextMeshProUGUI (замени в коде ниже)
    public TextMeshPro tutorialText; 

    void Start()
    {
        string savedLang = PlayerPrefs.GetString("GameLanguage", "ru");
        bool isRussian = (savedLang == "ru");

        if (isRussian)
        {
            // \n — это перенос строки
            tutorialText.text = "ЛКМ - движение\n\nПКМ (зажать) - прыжок";
        }
        else
        {
            tutorialText.text = "LMB - movement\n\nRMB (hold) - jump";
        }
    }
}