[System.Serializable]
public class GameData
{
    public long score;
    public float playTime;
    
    public GameData(long score, float playTime)
    {
        this.score = score;
        this.playTime = playTime;
    }
}