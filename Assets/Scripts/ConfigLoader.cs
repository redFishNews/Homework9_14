using UnityEngine;
using System.Threading.Tasks;
using System.IO;

public static class ConfigLoader
{
    private static GameConfigData _configData;
    private static bool _isLoading = false;
    private static bool _isLoaded = false;

    // 🔹 Путь теперь относительно папки Assets/
    private static string _selectedConfigPath = "Config/GameConfig.json";

    public static void SetConfigPath(string path)
    {
        // Если путь без .json — добавляем
        if (!path.EndsWith(".json"))
            path += ".json";

        _selectedConfigPath = path;
        _isLoaded = false;
        Debug.Log($"📁 Путь к конфигу: {_selectedConfigPath}");
    }

    public static async Task<GameConfigData> LoadConfigAsync()
    {
        if (_isLoaded && _configData != null)
        {
            Debug.Log("✅ Конфиг уже загружен (кэш)");
            return _configData;
        }

        if (_isLoading)
        {
            Debug.LogWarning("⏳ Конфиг уже загружается...");
            while (_isLoading)
            {
                await Task.Delay(100);
            }
            return _configData;
        }

        _isLoading = true;
        Debug.Log($"🔄 Загрузка конфигурации: {_selectedConfigPath}");

        try
        {
            // 🔹 Формируем полный путь к файлу
            string fullPath = Path.Combine(Application.dataPath, _selectedConfigPath);

            // 🔹 Читаем файл асинхронно (не блокирует поток)
            string json = await Task.Run(() => File.ReadAllText(fullPath));

            // 🔹 Парсим JSON в главном потоке
            await Task.Yield();
            _configData = JsonUtility.FromJson<GameConfigData>(json);

            Debug.Log($"✅ Конфиг загружен: HP={_configData.PlayerMaxHealth}, Ammo={_configData.PlayerMaxAmmo}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Ошибка загрузки конфига: {e.Message}");
            _configData = CreateDefaultConfig();
        }

        _isLoading = false;
        _isLoaded = true;
        return _configData;
    }

    private static GameConfigData CreateDefaultConfig()
    {
        Debug.LogWarning("⚠️ Используем конфиг по умолчанию");
        return new GameConfigData
        {
            PlayerMaxHealth = 100,
            PlayerMaxAmmo = 30,
            PlayerStartAmmo = 30,
            PlayerMoveSpeed = 5f,
            PlayerDashSpeed = 15f,
            EnemyMaxHealth = 50,
            EnemyDamage = 10f,
            HealthRestoreAmount = 25,
            AmmoRestoreAmount = 10
        };
    }

    public static GameConfigData GetConfig() => _isLoaded ? _configData : CreateDefaultConfig();
    public static bool IsLoaded() => _isLoaded;
    public static bool IsLoading() => _isLoading;
}