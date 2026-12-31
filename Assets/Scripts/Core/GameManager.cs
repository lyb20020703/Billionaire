using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerState Player { get; private set; } = new PlayerState();
    public UIManager UI { get; private set; }
    public DayManager Day { get; private set; }
    public MapManager Map { get; private set; }
    public BattleManager Battle { get; private set; }
    public ShopManager Shop { get; private set; }

    public List<BossData> Bosses { get; private set; }
    public List<BuffData> Buffs { get; private set; }
    public List<CardData> RewardCards { get; private set; }

    void Awake()
    {
        Bosses = GameDatabase.CreateBosses();
        Buffs = GameDatabase.CreateBuffs();
        RewardCards = GameDatabase.CreateRewardCards();

        UI = gameObject.AddComponent<UIManager>();
        Day = gameObject.AddComponent<DayManager>();
        Map = gameObject.AddComponent<MapManager>();
        Battle = gameObject.AddComponent<BattleManager>();
        Shop = gameObject.AddComponent<ShopManager>();

        UI.Init(this);
        Day.Init(this);
        Map.Init(this);
        Battle.Init(this);
        Shop.Init(this);
        RestartGame();
    }

    public void RestartGame()
    {
        Player.Reset();
        Day.StartDay(1);
        UI.ShowMap();
        UI.MapLog.Clear();
        UI.MapLog.Add("《谁能成为亿万负喵》Demo 启动。7 天内尽可能击败 Boss、花光 100,000,000 元。");
        UI.RefreshMap();
    }

    public BossData GetBossByPosition(int position, bool isElite = false)
    {
        if (position <= 0)
        {
            return null;
        }

        int index = BossIndexByPosition(position);
        if (isElite)
        {
            index = Mathf.Min(index + 1, Bosses.Count - 1);
        }

        var boss = Bosses[index].Clone();
        if (isElite)
        {
            boss.bossName = "精英" + boss.bossName;
            boss.hpTarget = (long)System.Math.Round(boss.hpTarget * 1.2f);
            boss.rewardIOU = (long)System.Math.Round(boss.rewardIOU * 1.5f);
            boss.smallMoveDamage = Mathf.CeilToInt(boss.smallMoveDamage * 1.2f);
            boss.bigMoveDamage = Mathf.CeilToInt(boss.bigMoveDamage * 1.2f);
        }

        return boss;
    }

    public bool HasBossAtCurrentNode()
    {
        var tile = Map.GetCurrentTileType();
        return tile == TileType.Shop || tile == TileType.EliteShop;
    }

    public void EnterCurrentShop()
    {
        if (Player.currentSpendPower <= 0)
        {
            UI.ShowSpendPowerInsufficientPopup();
            return;
        }

        bool isElite = Map.GetCurrentTileType() == TileType.EliteShop;
        var boss = GetBossByPosition(Player.mapPosition, isElite);
        if (boss == null)
        {
            UI.MapLog.Add("当前位置没有可挑战店铺。");
            return;
        }

        // A longer shopping break builds a larger order without adding extra attacks.
        if (Player.stopsSinceBattle >= 4)
        {
            boss.hpTarget *= 2;
            boss.storeSpendMultiplier *= 2;
            boss.rewardIOU *= 2;
        }
        Player.stopsSinceBattle = 0;
        Battle.StartBattle(boss, isElite);
    }

    public void ReturnToMap()
    {
        UI.ShowMap();
        UI.RefreshMap();
        Map.CompleteTileResolution();
    }

    public void OnBattleVictory(BossData boss, long actualSpent)
    {
        Player.balance -= actualSpent;
        Player.totalSpent += actualSpent;
        Player.dailySpent += actualSpent;

        Player.defeatedBossCount++;
        long reward = boss.rewardIOU;
        Player.AddIOU(reward);
        Shop.EnterShop(true, BuildSettlementSummary("胜利", boss, actualSpent, Completion(actualSpent, boss), reward));
    }

    public string OnBattleFailedWithSpending(BossData boss, long actualSpent)
    {
        Player.balance -= actualSpent;
        Player.totalSpent += actualSpent;
        Player.dailySpent += actualSpent;
        return BuildSettlementSummary("失败", boss, actualSpent, Completion(actualSpent, boss), 0);
    }

    float Completion(long actualSpent, BossData boss)
    {
        return boss.hpTarget <= 0 ? 0f : (float)actualSpent / boss.hpTarget;
    }

    string BuildSettlementSummary(string result, BossData boss, long actualSpent, float completion, long iouGain)
    {
        return $"本场消费：{Money(actualSpent)}\nBoss目标：{Money(boss.hpTarget)}\n完成度：{completion * 100f:0.#}%\n结算结果：{result}\n获得欠条：{Money(iouGain)}\n当前欠条总额：{Money(Player.iou)}";
    }

    public void EnterBuffChoice()
    {
        UI.ShowBuffChoice(GetRandomBuffChoices());
    }

    public void AddBuff(BuffData buff, bool returnToMap = true)
    {
        if (!Player.HasBuff(buff.buffType))
        {
            Player.buffs.Add(buff);
            UI.MapLog.Add($"获得 Buff：{buff.buffName}。{buff.description}");
        }
        else
        {
            UI.MapLog.Add($"已拥有 Buff：{buff.buffName}，重复选择无额外效果。");
        }

        if (returnToMap) ReturnToMap();
    }

    public List<BuffData> GetRandomBuffChoices()
    {
        var pool = Buffs.FindAll(buff => !Player.HasBuff(buff.buffType));
        if (pool.Count < 3)
        {
            pool = new List<BuffData>(Buffs);
        }

        Shuffle(pool);
        return pool.GetRange(0, Mathf.Min(3, pool.Count));
    }

    public CardData GetRandomSpendRewardCard()
    {
        var spendCards = RewardCards.FindAll(card => card.cardType == CardType.SpendCard);
        return spendCards[Random.Range(0, spendCards.Count)].Clone();
    }

    public CardData GetRandomRewardCard(CardType type, params string[] allowedIds)
    {
        var allowed = new HashSet<string>(allowedIds);
        var cards = RewardCards.FindAll(card => card.cardType == type && allowed.Contains(card.cardId));
        if (cards.Count == 0)
        {
            return null;
        }

        return cards[Random.Range(0, cards.Count)].Clone();
    }

    public CardData GetRandomRewardCardAny()
    {
        return RewardCards[Random.Range(0, RewardCards.Count)].Clone();
    }

    public void FinishGame()
    {
        UI.ShowEnding();
    }

    int BossIndexByPosition(int position)
    {
        int nodeIndex = GameDatabase.GetBossIndexByShopPosition(position);
        if (nodeIndex >= 0)
        {
            return nodeIndex;
        }

        return 0;
    }

    static void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int swap = Random.Range(i, list.Count);
            (list[i], list[swap]) = (list[swap], list[i]);
        }
    }

    public static string Money(long value)
    {
        return value.ToString("N0") + " 元";
    }
}
