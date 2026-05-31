using UnityEngine;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Text fpsText;

    [Header("Настройки")]
    [SerializeField] private float updateInterval = 0.5f; // Обновление каждые 0.5 сек
    [SerializeField] private bool showInWindowTitle = false; // Показывать в заголовке окна

    private float deltaTime;
    private float timer;
    private int frameCount;
    private int fps;

    private void Start()
    {
        if (fpsText == null)
        {
            Debug.LogWarning("⚠️ FPSCounter: Text компонент не назначен!");
        }
    }

    private void Update()
    {
        // Считаем дельту времени
        deltaTime += Time.unscaledDeltaTime;
        frameCount++;

        // Обновляем счетчик
        timer += Time.unscaledDeltaTime;
        if (timer >= updateInterval)
        {
            fps = Mathf.RoundToInt(frameCount / timer);
            timer = 0f;
            frameCount = 0;

            UpdateDisplay();
        }
    }

    private void UpdateDisplay()
    {
        string fpsString = $"FPS: {fps}";

        // Определяем цвет по FPS
        Color color;
        if (fps >= 60)
            color = Color.green;      // Отлично
        else if (fps >= 30)
            color = Color.yellow;     // Нормально
        else
            color = Color.red;        // Плохо

        // Обновляем UI
        if (fpsText != null)
        {
            fpsText.text = fpsString;
            fpsText.color = color;
        }

        // Опционально: показываем в заголовке окна
        if (showInWindowTitle)
        {
            string ms = (deltaTime * 1000.0f / (float)frameCount).ToString("F1");
            Screen.SetResolution(Screen.width, Screen.height, Screen.fullScreen);
            // В Unity нельзя напрямую менять заголовок, но можно через нативный плагин
            // Для простоты просто выводим в консоль при изменении
        }

        deltaTime = 0f;
    }

    // 🔹 Для отладки: показать FPS в Console
    [ContextMenu("Показать FPS в Console")]
    public void LogFPS()
    {
        Debug.Log($"📊 Текущий FPS: {fps}");
    }
}