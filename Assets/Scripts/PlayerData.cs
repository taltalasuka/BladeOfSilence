[System.Serializable]
public class PlayerData
{
    public int totalCoin;
    public int hpLevel;
    public int damageLevel;

    public PlayerData(int totalCoin, int hpLevel, int damageLevel)
    {
        this.totalCoin = totalCoin;
        this.hpLevel = hpLevel;
        this.damageLevel = damageLevel;
    }
}