using System.Collections.Generic;
using UnityEngine;

public static class GameDatabase
{
    public static readonly ShopNodeData[] MapShopNodes =
    {
        new ShopNodeData("奶茶店", 3, 0),
        new ShopNodeData("奶茶店", 7, 0),
        new ShopNodeData("珠宝店", 11, 1),
        new ShopNodeData("奶茶店", 15, 0),
        new ShopNodeData("珠宝店", 19, 1),
        new ShopNodeData("彩票店", 24, 2),
        new ShopNodeData("珠宝店", 29, 1),
        new ShopNodeData("彩票店", 34, 2),
        new ShopNodeData("豪车店", 39, 3),
        new ShopNodeData("豪车店", 45, 3),
        new ShopNodeData("彩票店", 52, 2),
        new ShopNodeData("游艇店", 59, 4),
        new ShopNodeData("豪车店", 66, 3),
        new ShopNodeData("游艇店", 74, 4),
        new ShopNodeData("火箭公司", 84, 5),
        new ShopNodeData("火箭公司", 96, 5),
        new ShopNodeData("游艇店", 108, 4),
        new ShopNodeData("火箭公司", 120, 5),
        new ShopNodeData("游艇店", 132, 4),
        new ShopNodeData("火箭公司", 144, 5)
    };

    public static readonly ShopRange[] ShopRanges =
    {
        new ShopRange("奶茶店", 1, 10, new Color(1f, 0.68f, 0.78f)),
        new ShopRange("珠宝店", 11, 20, new Color(1f, 0.88f, 0.30f)),
        new ShopRange("彩票店", 21, 35, new Color(0.40f, 0.84f, 0.38f)),
        new ShopRange("豪车店", 36, 55, new Color(0.36f, 0.62f, 0.95f)),
        new ShopRange("游艇店", 56, 80, new Color(0.34f, 0.88f, 0.90f)),
        new ShopRange("火箭公司", 81, int.MaxValue, new Color(0.68f, 0.46f, 0.92f))
    };

    public static List<CardData> CreateAllCards()
    {
        return new List<CardData>
        {
            Card("milk_tea", "奶茶自由", CardType.SpendCard, "造成 30,000 消费值。", 30000, CardRarity.Common, new Color(0.98f, 0.72f, 0.33f), false, CardEffectType.MilkTea, "消费-奶茶自由", 1),
            Card("blind_box", "盲盒十连", CardType.SpendCard, "造成 60,000 消费值，50% 概率额外造成 30,000。", 60000, CardRarity.Common, new Color(0.95f, 0.51f, 0.71f), false, CardEffectType.BlindBox, "消费-盲盒十连", 2),
            Card("designer_bag", "名牌包", CardType.SpendCard, "造成 120,000 消费值。", 120000, CardRarity.Rare, new Color(0.63f, 0.49f, 0.95f), false, CardEffectType.DesignerBag, "消费-咪牌包", 3),
            Card("short_video", "刷短视频", CardType.EnergyCard, "+15 消费力", 15, CardRarity.Common, new Color(0.39f, 0.78f, 0.82f), false, CardEffectType.ShortVideo, "防御-刷短视频", 2),
            Card("planting", "狠狠种草", CardType.EnergyCard, "恢复20消费力，本回合下一张消费卡 +30%（不叠加）", 20, CardRarity.Common, new Color(0.35f, 0.77f, 0.43f), false, CardEffectType.Planting, "防御-狠狠种草", 3),
            Card("credit_card", "信用卡", CardType.ToolCard, "第一张行动槽消费卡效果 x2", 0, CardRarity.Rare, new Color(0.95f, 0.86f, 0.35f), false, CardEffectType.CreditCard, "道具-信用卡", 5),
            Card("luxury_watch", "豪华腕表", CardType.SpendCard, "造成 200,000 消费值。", 200000, CardRarity.Rare, new Color(0.78f, 0.68f, 0.45f), false, CardEffectType.LuxuryWatch, "消费-豪华腕表", 4),
            Card("super_car", "超跑订购", CardType.SpendCard, "造成 500,000 消费值。", 500000, CardRarity.Epic, new Color(0.93f, 0.26f, 0.23f), false, CardEffectType.SuperCar, "消费-超跑预定", 5),
            Card("lottery_all_in", "彩票梭哈", CardType.SpendCard, "随机造成 0 到 800,000 消费值。", 800000, CardRarity.Epic, new Color(0.48f, 0.88f, 0.39f), true, CardEffectType.LotteryAllIn, "消费-彩票梭哈", 5),
            Card("influencer", "网红安利", CardType.EnergyCard, "+10 消费力，本回合后续消费 +20%", 10, CardRarity.Rare, new Color(0.33f, 0.72f, 0.94f), false, CardEffectType.InfluencerRecommend, "防御-网红安利", 4),
            Card("shopping_group", "购物分享群", CardType.EnergyCard, "本回合 Boss 造成的消费力伤害减半", 0, CardRarity.Rare, new Color(0.42f, 0.78f, 0.61f), false, CardEffectType.ShoppingGroup, "", 5),
            Card("treat_yourself", "奖励自己", CardType.EnergyCard, "+30 消费力，下回合消费 -10%", 30, CardRarity.Rare, new Color(0.68f, 0.54f, 0.93f), false, CardEffectType.TreatYourself, "", 4),
            Card("huabei", "花呗", CardType.ToolCard, "立即造成 150,000 消费值，并获得 150,000 欠条", 150000, CardRarity.Rare, new Color(0.56f, 0.75f, 0.98f), false, CardEffectType.Huabei, "", 5),
            Card("installment", "分期付款", CardType.ToolCard, "所有行动槽消费卡效果 +50%", 0, CardRarity.Rare, new Color(0.98f, 0.78f, 0.42f), false, CardEffectType.Installment, "", 5),
            Card("limited_rush", "限量抢购", CardType.ToolCard, "随机生成一张消费卡，并立即加入手牌", 0, CardRarity.Epic, new Color(0.98f, 0.46f, 0.41f), false, CardEffectType.LimitedRush, "", 3),
            Card("rich_call", "富二代电话", CardType.ToolCard, "+20 消费力，并随机获得一张消费卡加入手牌", 20, CardRarity.Epic, new Color(0.72f, 0.91f, 0.42f), false, CardEffectType.RichKidCall, "", 4),
            Card("hesitation", "犹豫", CardType.CurseCard, "你开始犹豫了。这张牌无法打出。", 0, CardRarity.Common, new Color(0.45f, 0.45f, 0.48f), false, CardEffectType.Hesitation, "", 0),
            TempCard("impulse", "上头", CardType.SpendCard, "造成 200,000 消费值。本场战斗临时牌，打出后消耗。", 200000, CardRarity.Rare, new Color(1f, 0.42f, 0.42f), false, CardEffectType.Impulse, 4)
        };
    }

    public static List<CardData> CreateStarterDeck()
    {
        var all = CreateAllCards();
        var deck = new List<CardData>();
        AddCopies(deck, all, "milk_tea", 4);
        AddCopies(deck, all, "blind_box", 2);
        AddCopies(deck, all, "designer_bag", 2);
        AddCopies(deck, all, "short_video", 2);
        AddCopies(deck, all, "planting", 1);
        AddCopies(deck, all, "credit_card", 1);
        return deck;
    }

    public static List<CardData> CreateRewardCards()
    {
        var all = CreateAllCards();
        return all.FindAll(card => card.cardId != "milk_tea" && card.cardId != "blind_box" && card.cardId != "designer_bag" && card.cardId != "short_video" && card.cardId != "planting" && card.cardId != "credit_card" && card.cardType != CardType.CurseCard && !card.isTemporary);
    }

    public static List<BossData> CreateBosses()
    {
        return new List<BossData>
        {
            Boss("milk_tea_shop", "奶茶店", 150000, 100000, 1.0f, "甜度过高", "消费力 -8", 8, "第二杯半价", "消费力 -15，并加入 1 张“犹豫”到弃牌堆", 15, 3, "奶茶猫", 0.78f),
            Boss("jewelry_shop", "珠宝店", 500000, 300000, 1.3f, "价格劝退", "消费力 -12", 12, "柜姐冷脸", "消费力 -25，下回合消费金额 -20%", 25, 3, "珠宝猫", 0.75999999f),
            Boss("lottery_shop", "彩票店", 1200000, 800000, 1.8f, "谢谢惠顾", "消费力 -10，随机弃 1 张手牌", 10, "差点中奖", "消费力 -30，并获得 1 张“上头”临时牌", 30, 3, "彩票猫", 0.78f),
            Boss("car_shop", "豪车店", 3000000, 1800000, 2.5f, "销售话术", "消费力 -18", 18, "加配诱惑", "消费力 -25，下回合消费卡 +50%", 25, 3, "豪车猫", 0.78f),
            Boss("yacht_shop", "游艇店", 8000000, 4000000, 4.0f, "维护费用", "消费力 -22", 22, "海上派对", "消费力 -35，并随机丢弃 2 张手牌", 35, 3, "游艇猫", 0.78f),
            Boss("rocket_company", "火箭公司", 20000000, 10000000, 8.0f, "项目评审", "消费力 -30", 30, "发射延期", "消费力 -50，并加入 2 张“犹豫”到弃牌堆", 50, 3, "火箭猫", 0.78f)
        };
    }

    public static List<BuffData> CreateBuffs()
    {
        return new List<BuffData>
        {
            Buff("big_spender", "剁手党", BuffType.BigSpender, "所有消费卡消费金额 +20%", new Color(0.97f, 0.43f, 0.34f)),
            Buff("night_scroll", "熬夜刷手机", BuffType.NightScroll, "每场战斗开始 +20 消费力", new Color(0.45f, 0.55f, 0.95f)),
            Buff("online_shopper", "网购达人", BuffType.OnlineShopper, "每回合额外抽 1 张牌", new Color(0.35f, 0.76f, 0.86f)),
            Buff("time_master", "时间管理大师", BuffType.TimeMaster, "每日骰子 +1", new Color(0.48f, 0.82f, 0.45f)),
            Buff("credit_society", "信用社会", BuffType.CreditSociety, "欠条商店全部商品打八折", new Color(0.92f, 0.77f, 0.32f)),
            Buff("gambler", "赌狗", BuffType.Gambler, "彩票类消费卡消费金额 +100%", new Color(0.75f, 0.48f, 0.88f))
        };
    }

    public static long GetDailyTarget(int day, long balance)
    {
        long[] targets = { 500000, 1000000, 3000000, 8000000, 20000000, 30000000 };
        return day >= 7 ? balance : targets[Mathf.Clamp(day - 1, 0, targets.Length - 1)];
    }

    public static string GetAreaName(int position)
    {
        if (TryGetShopNode(position, out var node))
        {
            return node.shopName;
        }

        if (position <= 0)
        {
            return "起点";
        }

        foreach (var range in ShopRanges)
        {
            if (range.Contains(position))
            {
                return range.shopName;
            }
        }

        return "火箭公司";
    }

    public static bool TryGetShopNode(int position, out ShopNodeData node)
    {
        foreach (var shopNode in MapShopNodes)
        {
            if (shopNode.position == position)
            {
                node = shopNode;
                return true;
            }
        }

        node = default;
        return false;
    }

    public static int GetShopNodePosition(string shopName)
    {
        foreach (var node in MapShopNodes)
        {
            if (node.shopName == shopName)
            {
                return node.position;
            }
        }

        return -1;
    }

    public static int GetBossIndexByShopPosition(int position)
    {
        return TryGetShopNode(position, out var node) ? node.bossIndex : -1;
    }

    static CardData Card(string id, string name, CardType type, string desc, long amount, CardRarity rarity, Color color, bool lottery, CardEffectType effect, string artKey = "", int starRating = 1)
    {
        return new CardData { cardId = id, cardName = name, cardType = type, description = desc, baseAmount = amount, rarity = rarity, starRating = starRating, color = color, artKey = artKey, isLotteryCard = lottery, effectType = effect };
    }

    static CardData TempCard(string id, string name, CardType type, string desc, long amount, CardRarity rarity, Color color, bool lottery, CardEffectType effect, int starRating = 1)
    {
        var card = Card(id, name, type, desc, amount, rarity, color, lottery, effect, "", starRating);
        card.isTemporary = true;
        card.exhaustOnPlay = true;
        return card;
    }

    public static CardData CreateCardById(string id)
    {
        return CreateAllCards().Find(card => card.cardId == id)?.Clone();
    }

    static BossData Boss(string id, string name, long hp, long rewardIOU, float storeMultiplier, string smallName, string smallDesc, int smallDamage, string bigName, string bigDesc, int bigDamage, int cooldown, string characterArtKey = "", float characterScale = 1f)
    {
        return new BossData
        {
            bossId = id,
            bossName = name,
            hpTarget = hp,
            rewardIOU = rewardIOU,
            storeSpendMultiplier = storeMultiplier,
            smallMoveName = smallName,
            smallMoveDescription = smallDesc,
            smallMoveDamage = smallDamage,
            bigMoveName = bigName,
            bigMoveDescription = bigDesc,
            bigMoveDamage = bigDamage,
            bigMoveCooldown = cooldown,
            portraitArtKey = "",
            characterArtKey = characterArtKey,
            characterScale = characterScale
        };
    }

    static BuffData Buff(string id, string name, BuffType type, string desc, Color color)
    {
        return new BuffData { buffId = id, buffName = name, buffType = type, description = desc, color = color };
    }

    static void AddCopies(List<CardData> deck, List<CardData> all, string id, int count)
    {
        var card = all.Find(item => item.cardId == id);
        for (int i = 0; i < count; i++)
        {
            deck.Add(card.Clone());
        }
    }
}

public struct ShopNodeData
{
    public string shopName;
    public int position;
    public int bossIndex;

    public ShopNodeData(string shopName, int position, int bossIndex)
    {
        this.shopName = shopName;
        this.position = position;
        this.bossIndex = bossIndex;
    }
}

[System.Serializable]
public class ShopRange
{
    public string shopName;
    public int startPosition;
    public int endPosition;
    public Color color;

    public ShopRange(string shopName, int startPosition, int endPosition, Color color)
    {
        this.shopName = shopName;
        this.startPosition = startPosition;
        this.endPosition = endPosition;
        this.color = color;
    }

    public bool Contains(int position)
    {
        return position >= startPosition && position <= endPosition;
    }

    public string Label()
    {
        return endPosition == int.MaxValue ? $"{shopName} {startPosition}+" : $"{shopName} {startPosition}-{endPosition}";
    }
}
