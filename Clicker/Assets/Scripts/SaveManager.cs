public class SaveManager
{
    private ISaveSystem saveSystem;
    
    public SaveManager(ISaveSystem saveSystem)
    {
        this.saveSystem = saveSystem;
    }
    
    public void SaveGame(long score, float playTime)
    {
        GameData data = new GameData(score, playTime);
        saveSystem.SaveGameData(data);
    }
    
    public GameData LoadGame()
    {
        return saveSystem.LoadGameData();
    }
    
    public void ChangeSaveSystem(ISaveSystem newSaveSystem)
    {
        saveSystem = newSaveSystem;
    }
}