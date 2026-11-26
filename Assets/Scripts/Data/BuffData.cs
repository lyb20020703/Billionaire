using UnityEngine;

public enum BuffType
{
    BigSpender,
    NightScroll,
    OnlineShopper,
    TimeMaster,
    CreditSociety,
    Gambler
}

[System.Serializable]
public class BuffData
{
    public string buffId;
    public string buffName;
    public BuffType buffType;
    public string description;
    public Color color;
}
