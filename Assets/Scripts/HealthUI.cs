using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    public static HealthUI Instance { get; private set; }

    [Header("UI Elements")]
    public Text healthText;
    public Text maxHealthText;

    [Header("Цвета")]
    public Color fullColor = Color.green;
    public Color medColor = Color.yellow;
    public Color lowColor = Color.red;

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    private void Start() => UpdateHealth(100, 100);

    public void UpdateHealth(int current, int max)
    {
        if (healthText != null) healthText.text = current.ToString();
        if (maxHealthText != null) maxHealthText.text = "/" + max.ToString();

        float p = max > 0 ? (float)current / max : 1f;
        Color c = p <= 0.3f ? lowColor : (p <= 0.6f ? medColor : fullColor);
        if (healthText != null) healthText.color = c;
        if (maxHealthText != null) maxHealthText.color = c;
    }
}