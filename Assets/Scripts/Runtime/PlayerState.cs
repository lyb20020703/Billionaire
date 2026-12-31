using System.Collections.Generic;

public class PlayerState
{
    public const long StartingBalance = 100000000;
    public const int MaxSpendPower = 150;
    public int day;
    public int upgradeDay;
    public long balance;
    public long totalSpent;
    public long dailySpent;
    public long iou;
    public int currentSpendPower;
    public int defeatedBossCount;
    public int diceRemaining;
    public int mapPosition;
    public int lastDiceRoll;
    public int stopsSinceBattle;
    public int lastTriggeredPosition;
    public List<CardData> deck = new List<CardData>();
    public List<BuffData> buffs = new List<BuffData>();
    public string lastDaySettlement = "";

    public void Reset()
    {
        day = 1;
        upgradeDay = 0;
        balance = StartingBalance;
        totalSpent = 0;
        dailySpent = 0;
        iou = 0;
        currentSpendPower = 100;
        defeatedBossCount = 0;
        diceRemaining = 4;
        mapPosition = 0;
        lastDiceRoll = 0;
        stopsSinceBattle = 0;
        lastTriggeredPosition = -1;
        deck = GameDatabase.CreateStarterDeck();
        buffs.Clear();
        lastDaySettlement = "";
    }

    public bool HasBuff(BuffType type)
    {
        return buffs.Exists(buff => buff.buffType == type);
    }

    public void AddIOU(long amount)
    {
        iou += amount;
    }

    public bool SpendIOU(long amount)
    {
        if (amount > iou)
        {
            return false;
        }

        iou -= amount;
        return true;
    }

    public void AddCardToDeck(CardData card)
    {
        if (card != null)
        {
            deck.Add(card.Clone());
        }
    }

    public CardData RemoveBasicCard()
    {
        var card = deck.Find(item => !item.upgraded && item.cardId == "milk_tea")
            ?? deck.Find(item => !item.upgraded && item.cardId == "short_video");
        if (card != null)
        {
            deck.Remove(card);
        }

        return card;
    }

    public int DicePerDay()
    {
        return HasBuff(BuffType.TimeMaster) ? 5 : 4;
    }

    public void AddSpendPower(int amount)
    {
        currentSpendPower = System.Math.Min(MaxSpendPower, currentSpendPower + amount);
    }

    public void ReduceSpendPower(int amount)
    {
        currentSpendPower -= amount;
    }
}
