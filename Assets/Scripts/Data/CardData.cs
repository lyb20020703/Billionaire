using UnityEngine;

public enum CardType
{
    SpendCard,
    EnergyCard,
    ToolCard,
    BuffCard,
    CurseCard
}

public enum CardRarity
{
    Common,
    Rare,
    Epic
}

public enum CardEffectType
{
    None,
    MilkTea,
    BlindBox,
    DesignerBag,
    ShortVideo,
    Planting,
    CreditCard,
    LuxuryWatch,
    SuperCar,
    LotteryAllIn,
    InfluencerRecommend,
    ShoppingGroup,
    TreatYourself,
    Huabei,
    Installment,
    LimitedRush,
    RichKidCall
    ,
    Hesitation,
    Impulse
}

[System.Serializable]
public class CardData
{
    public string cardId;
    public string cardName;
    public CardType cardType;
    public string description;
    public long baseAmount;
    public CardRarity rarity;
    public int starRating;
    public Color color;
    public string artKey;
    public bool isLotteryCard;
    public CardEffectType effectType;
    public bool upgraded;
    public bool isTemporary;
    public bool exhaustOnPlay;

    public CardData Clone()
    {
        return (CardData)MemberwiseClone();
    }
}
