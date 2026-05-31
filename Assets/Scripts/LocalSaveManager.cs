using UnityEngine;
using System.IO;

public class LocalSaveManager : MonoBehaviour
{
    public static LocalSaveManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveHealthData(int currentHealth, int maxHealth, string playerName = "Player")
    {
        SaveData data = new SaveData(currentHealth, maxHealth, playerName);
        string json = JsonUtility.ToJson(data, true);
        string savePath = Path.Combine(Application.persistentDataPath, "saveData.json");
        File.WriteAllText(savePath, json);

        Debug.Log($"💾 Сохранено: {savePath}");
        Debug.Log($"📄 {json}");
    }
}