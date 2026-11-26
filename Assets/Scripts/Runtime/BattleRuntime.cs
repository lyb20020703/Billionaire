using System.Collections.Generic;

public class BattleRuntime
{
    public BossData boss;
    public int currentRound;
    public long battleSpent;
    public float nextRoundSpendMultiplier = 1f;
    public bool isElite;
    public readonly List<CardData> hand = new List<CardData>();
    public readonly List<string> purchasedItems = new List<string>();
    public readonly DeckRuntime deck = new DeckRuntime();
    public readonly CardData[] slots = new CardData[4];

    public void Reset(BossData data, List<CardData> playerDeck, bool elite)
    {
        boss = data;
        isElite = elite;
        currentRound = 0;
        battleSpent = 0;
        nextRoundSpendMultiplier = 1f;
        hand.Clear();
        purchasedItems.Clear();
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = null;
        }
        deck.Setup(playerDeck);
    }
}
