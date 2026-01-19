using UnityEngine;

public class PlayerPrefsSaveSystem : ISaveSystem
{
    private const string SAVE_KEY = "GameSaveData";
    
    public void SaveGameData(GameData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
        Debug.Log("Game saved with PlayerPrefs");
    }
    
    public GameData LoadGameData()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string json = PlayerPrefs.GetString(SAVE_KEY);
            return JsonUtility.FromJson<GameData>(json);
        }
        return new GameData(0, 0);
    }
}