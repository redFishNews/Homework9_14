using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

[CustomEditor(typeof(ConfigManager))]
public class ConfigEditor : Editor
{
    private string[] _configPaths;
    private string[] _configNames;
    private int _selectedIndex = 0;
    private ConfigManager _configManager;

    private void OnEnable()
    {
        _configManager = (ConfigManager)target;
        RefreshConfigList();
    }

    /// <summary>
    /// 🔹 Ищем JSON файлы в Assets/Config/ (НЕ в Resources!)
    /// </summary>
    private void RefreshConfigList()
    {
        List<string> paths = new List<string>();
        List<string> names = new List<string>();

        // 🔹 Путь к папке Config в проекте (прямо в Assets)
        string configFolder = Path.Combine(Application.dataPath, "Config");

        Debug.Log($"🔍 Ищем конфиги в: {configFolder}");
        Debug.Log($"🔍 Папка существует: {Directory.Exists(configFolder)}");

        if (Directory.Exists(configFolder))
        {
            string[] jsonFiles = Directory.GetFiles(configFolder, "*.json");
            Debug.Log($"🔍 Найдено файлов: {jsonFiles.Length}");

            for (int i = 0; i < jsonFiles.Length; i++)
            {
                string fileName = Path.GetFileNameWithoutExtension(jsonFiles[i]);
                // Путь для ConfigLoader: Config/FileName.json
                string relativePath = $"Config/{fileName}";

                paths.Add(relativePath);
                names.Add(fileName);

                Debug.Log($"  ✅ {fileName} → {relativePath}");
            }
        }
        else
        {
            Debug.LogError($"❌ Папка не найдена: {configFolder}");
        }

        _configPaths = paths.ToArray();
        _configNames = names.ToArray();

        // Найти индекс текущего конфига
        if (_configManager != null)
        {
            for (int i = 0; i < _configPaths.Length; i++)
            {
                if (_configPaths[i] == _configManager.configPath)
                {
                    _selectedIndex = i;
                    break;
                }
            }
        }
    }

    public override void OnInspectorGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("⚙️ CONFIG MANAGER", EditorStyles.boldLabel);
        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField("📁 Выбрать конфиг:");

        if (_configNames.Length == 0)
        {
            // 🔹 Исправлено сообщение об ошибке
            EditorGUILayout.HelpBox("❌ Не найдено *.json файлов в Assets/Config/", MessageType.Warning);

            if (GUILayout.Button("📂 Открыть папку Config"))
            {
                // 🔹 Открываем Assets/Config/ (не Resources!)
                string configPath = Path.Combine(Application.dataPath, "Config");
                if (Directory.Exists(configPath))
                {
                    EditorUtility.RevealInFinder(configPath);
                }
                else
                {
                    Debug.LogWarning($"⚠️ Папка не найдена: {configPath}");
                }
            }
        }
        else
        {
            int newIndex = EditorGUILayout.Popup(_selectedIndex, _configNames);

            if (newIndex != _selectedIndex)
            {
                _selectedIndex = newIndex;
                _configManager.SetConfigPath(_configPaths[_selectedIndex]);
                EditorUtility.SetDirty(_configManager);
            }
        }

        EditorGUILayout.Space(10);

        EditorGUILayout.LabelField("📊 Информация:", EditorStyles.boldLabel);

        EditorGUI.BeginDisabledGroup(true);
        EditorGUILayout.TextField("Текущий путь:", _configManager.configPath);
        EditorGUILayout.Toggle("Загружен:", _configManager.isConfigLoaded);
        EditorGUILayout.TextField("Имя конфига:", _configManager.loadedConfigName);
        EditorGUI.EndDisabledGroup();

        EditorGUILayout.Space(10);

        if (GUILayout.Button("🔄 Перезагрузить конфиг", GUILayout.Height(30)))
        {
            _configManager.ReloadConfig();
        }

        if (GUILayout.Button("📂 Открыть папку Config"))
        {
            string configPath = Path.Combine(Application.dataPath, "Config");
            if (Directory.Exists(configPath))
            {
                EditorUtility.RevealInFinder(configPath);
            }
        }

        if (GUILayout.Button("🔍 Обновить список"))
        {
            RefreshConfigList();
        }

        EditorGUILayout.Space(10);
        DrawDefaultInspector();
    }
}