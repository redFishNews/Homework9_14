using System;

[Serializable]
public class SaveData
{
    public int currentHealth;
    public int maxHealth;
    public string playerName;
    public string lastSaveTime;

    public SaveData(int current, int max, string name)
    {
        currentHealth = current;
        maxHealth = max;
        playerName = name;
        lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }
}