using System.IO;
using UnityEngine;

/*
 * Handles saving and loading game data using JSON
 * Data is stored inside Application.persistentDataPath so it works on builds
 */

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    public SaveData Data { get; private set; }

    private string savePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "saveData.json");

        LoadGame();
    }

    public void SaveGame()
    {
        string json = JsonUtility.ToJson(Data, true);
        File.WriteAllText(savePath, json);
    }

    public void LoadGame()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            Data = JsonUtility.FromJson<SaveData>(json);
        }
        else
        {
            Data = new SaveData();
            SaveGame();
        }
    }

    public void AddSession()
    {
        Data.totalSessionsPlayed++;
        SaveGame();
    }

    public void RegisterScore(int score)
    {
        if (score > Data.highScore)
            Data.highScore = score;

        SaveGame();
    }

    public void RegisterWave(int wave)
    {
        if (wave > Data.bestWave)
            Data.bestWave = wave;

        SaveGame();
    }

    public void AddKill(int amount = 1)
    {
        Data.totalKills += amount;
        SaveGame();
    }

    public void AddPickup(int amount = 1)
    {
        Data.totalPickupsCollected += amount;
        SaveGame();
    }

    public void AddShotsFired(int amount = 1)
    {
        Data.totalShotsFired += amount;
        SaveGame();
    }

    public void AddShotsHit(int amount = 1)
    {
        Data.totalShotsHit += amount;
        SaveGame();
    }

    public float GetAccuracy()
    {
        if (Data.totalShotsFired <= 0)
            return 0f;

        return (float)Data.totalShotsHit / Data.totalShotsFired;
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);

        Data = new SaveData();
        SaveGame();
    }

    public string GetSavePath()
    {
        return savePath;
    }
}