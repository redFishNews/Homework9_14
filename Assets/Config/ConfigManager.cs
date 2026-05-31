using UnityEngine;
using System.Threading.Tasks;

public class ConfigManager : MonoBehaviour
{
    [Header("📁 Выбор конфига")]
    [Tooltip("Путь к файлу относительно Assets/ (например: Config/GameConfig)")]
    [SerializeField] public string configPath = "Config/GameConfig";

    [Header("📊 Информация")]
    [SerializeField] public bool isConfigLoaded = false;
    [SerializeField] public string loadedConfigName = "";

    private GameConfigData _configData;

    private async void Start()
    {
        await LoadConfig();
    }

    public async Task LoadConfig()
    {
        // 🔹 Добавляем .json если нет
        string pathWithExt = configPath.EndsWith(".json") ? configPath : configPath + ".json";

        Debug.Log($"🔄 Загрузка конфига: {pathWithExt}");

        ConfigLoader.SetConfigPath(pathWithExt);
        _configData = await ConfigLoader.LoadConfigAsync();

        isConfigLoaded = ConfigLoader.IsLoaded();
        loadedConfigName = configPath;

        Debug.Log($"✅ Конфиг загружен: {loadedConfigName}");
    }

    public GameConfigData GetConfig()
    {
        return _configData ?? ConfigLoader.GetConfig();
    }

    public void SetConfigPath(string path)
    {
        configPath = path;
        isConfigLoaded = false;
        Debug.Log($"📁 Путь изменён на: {path}");
    }

    [ContextMenu("🔄 Перезагрузить конфиг")]
    public void ReloadConfig()
    {
        StartCoroutine(ReloadCoroutine());
    }

    private System.Collections.IEnumerator ReloadCoroutine()
    {
        var task = LoadConfig();
        yield return new WaitUntil(() => task.IsCompleted);
        Debug.Log("✅ Конфиг перезапущен");
    }
}