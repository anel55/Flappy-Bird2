using UnityEngine;
using System.IO;

[System.Serializable]
public class SaveData
{
    public int coins = 0;
    public int highScore = 0;
    public int totalCoinsCollected = 0;
    public int totalGamesPlayed = 0;

    public bool christmasUnlocked = false;
    public int shieldsOwned = 0;

    public float musicVolume = 1f;
    public float sfxVolume = 1f;

    
    public int weaponDamageLevel = 0;     
    public int weaponFireRateLevel = 0;   
}

public static class SaveSystem
{
    private const string FILE_NAME = "savegame.json";
    private static SaveData _cached;

    private static string FilePath => Path.Combine(Application.persistentDataPath, FILE_NAME);

    public static SaveData Data
    {
        get
        {
            if (_cached == null) Load();
            return _cached;
        }
    }

    public static void Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                _cached = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
            }
            else
            {
                _cached = new SaveData();
                Save();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveSystem] Load error: {e.Message}");
            _cached = new SaveData();
        }
    }

    public static void Save()
    {
        try
        {
            if (_cached == null) _cached = new SaveData();
            File.WriteAllText(FilePath, JsonUtility.ToJson(_cached, true));
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveSystem] Save error: {e.Message}");
        }
    }

    public static void ResetAll()
    {
        _cached = new SaveData();
        Save();
        Debug.Log("[SaveSystem] All data reset");
    }
}