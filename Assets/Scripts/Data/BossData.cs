[System.Serializable]
public class BossData
{
    public string bossId;
    public string bossName;
    public long hpTarget;
    public long rewardIOU;
    public string smallMoveName;
    public string smallMoveDescription;
    public int smallMoveDamage;
    public string bigMoveName;
    public string bigMoveDescription;
    public int bigMoveDamage;
    public int bigMoveCooldown;
    public float storeSpendMultiplier;
    public string portraitArtKey;
    public string characterArtKey;
    public float characterScale = 1f;

    public BossData Clone()
    {
        return (BossData)MemberwiseClone();
    }
}
