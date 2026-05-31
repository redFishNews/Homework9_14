using UnityEngine;
using UnityEngine.UI;

public class AmmoUI : MonoBehaviour
{
    public static AmmoUI Instance { get; private set; }

    [Header("UI Elements")]
    public Text ammoText;
    public Text maxAmmoText;

    [Header("Визуал")]
    public Color normalColor = Color.white;
    public Color lowAmmoColor = Color.red;
    [Range(0, 1)] public float lowAmmoThreshold = 0.3f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start() => UpdateAmmo(30, 30);

    public void UpdateAmmo(int current, int max)
    {
        if (ammoText != null) ammoText.text = current.ToString();
        if (maxAmmoText != null) maxAmmoText.text = "/" + max.ToString();

        Color c = (max > 0 && (float)current / max <= lowAmmoThreshold) ? lowAmmoColor : normalColor;
        if (ammoText != null) ammoText.color = c;
        if (maxAmmoText != null) maxAmmoText.color = c;
    }
}