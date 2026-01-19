using UnityEngine;

public class JsonFileSaveSystem : ISaveSystem
{
    private const string FILE_NAME = "saveData.json";
    private string filePath;
    
    public JsonFileSaveSystem()
    {
        filePath = System.IO.Path.Combine(Application.persistentDataPath, FILE_NAME);
    }
    
    public void SaveGameData(GameData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            System.IO.File.WriteAllText(filePath, json);
            Debug.Log($"Game saved to: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Save failed: {e.Message}");
        }
    }
    
    public GameData LoadGameData()
    {
        try
        {
            if (System.IO.File.Exists(filePath))
            {
                string json = System.IO.File.ReadAllText(filePath);
                return JsonUtility.FromJson<GameData>(json);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Load failed: {e.Message}");
        }
        return new GameData(0, 0);
    }
}