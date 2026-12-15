using System;
using System.IO;
using UnityEngine;

// Propósito: Gestiona la persistencia en formato JSON con manejo seguro de excepciones en disco. | Autor: Saskia
public static class SaveSystem
{
    private const string SaveFileName = "savegame.json";

    public static string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    public static bool SaveGame(GameManager manager, string sceneName)
    {
        if (manager == null)
            return false;

        try
        {
            SaveGameData data = new SaveGameData
            {
                Health = manager.Health,
                Score = manager.Score,
                Stats = manager.Stats,
                CurrentScene = string.IsNullOrWhiteSpace(sceneName) ? manager.CurrentSceneName : sceneName,
                SavedAtUtc = DateTime.UtcNow.ToString("O"),
                InventoryItems = manager.Inventory.ExportToList()
            };

            string directory = Path.GetDirectoryName(SaveFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SaveFilePath, json);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static bool TryLoadGame(out SaveGameData data)
    {
        data = null;

        try
        {
            if (!File.Exists(SaveFilePath))
                return false;

            string json = File.ReadAllText(SaveFilePath);
            if (string.IsNullOrWhiteSpace(json))
                return false;

            SaveGameData loaded = JsonUtility.FromJson<SaveGameData>(json);
            if (loaded == null || string.IsNullOrWhiteSpace(loaded.CurrentScene))
                return false;

            // Normaliza los valores cargados para proteger el estado si el archivo fue editado manualmente.
            loaded.Health = loaded.Health <= 0 ? GameManager.MaxHealth : loaded.Health;
            loaded.Score = loaded.Score;
            loaded.InventoryItems = loaded.InventoryItems;
            data = loaded;
            return true;
        }
        catch (Exception)
        {
            data = null;
            return false;
        }
    }

    public static bool HasSaveFile()
    {
        return TryLoadGame(out _);
    }

    public static bool DeleteSaveFile()
    {
        try
        {
            if (File.Exists(SaveFilePath))
                File.Delete(SaveFilePath);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
