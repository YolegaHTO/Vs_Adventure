using UnityEngine;
using TMPro;
using System.Collections;

public class Level1Intro : MonoBehaviour
{
    public GameObject introPanel;
    public TextMeshProUGUI introText;
    public DroneController playerDrone; // Перетащи сюда дрона из Hierarchy

    private bool isRussian = true;

    void Start()
    {
        // Загружаем язык
        string savedLang = PlayerPrefs.GetString("GameLanguage", "ru");
        isRussian = (savedLang == "ru");

        // Устанавливаем текст
        if (isRussian)
            introText.text = "Шёл 2077 год, ИИ широко используется во всех специальностях, но люди обычно обращаются с ним жестоко.";
        else
            introText.text = "It was the year 2077. AI is widely used in all professions, but people usually treat it cruelly.";

        // Показываем панель, выключаем дрона
        introPanel.SetActive(true);
        if (playerDrone != null) playerDrone.enabled = false;

        // Запускаем таймер
        StartCoroutine(HideIntroRoutine());
    }

    void Update()
    {
        // Клик мышкой пропускает интро
        if (Input.GetMouseButtonDown(0) && introPanel.activeSelf)
        {
            StopAllCoroutines();
            HideIntro();
        }
    }

    IEnumerator HideIntroRoutine()
    {
        yield return new WaitForSeconds(6f); // 6 секунд на чтение
        HideIntro();
    }

    void HideIntro()
    {
        introPanel.SetActive(false);
        if (playerDrone != null) playerDrone.enabled = true;
    }
}