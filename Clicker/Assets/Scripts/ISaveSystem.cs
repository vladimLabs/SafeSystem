public interface ISaveSystem
{
    void SaveGameData(GameData data);
    GameData LoadGameData();
}