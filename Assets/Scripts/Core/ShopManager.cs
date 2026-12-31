using UnityEngine;

public enum IOUShopItem
{
    SpendCard,
    EnergyCard,
    ToolCard,
    RemoveBasicCard
}

public class ShopManager : MonoBehaviour
{
    const long SpendCardPrice = 200000;
    const long EnergyCardPrice = 150000;
    const long ToolCardPrice = 250000;
    const long RemoveBasicCardPrice = 300000;

    GameManager game;
    bool grantBuffAfterLeaving;

    public void Init(GameManager gameManager)
    {
        game = gameManager;
    }

    public void EnterShop(bool grantBuff, string settlementSummary)
    {
        grantBuffAfterLeaving = grantBuff;
        game.UI.ShowIOUShop();
        game.UI.ShopLog.Clear();
        game.UI.SetIOUShopSettlement(settlementSummary);
        game.UI.ShopLog.Add(grantBuff ? "离店后选择加成" : "未用欠条将在日结时抵扣账户");
        game.UI.RefreshIOUShop();
    }

    public void Buy(IOUShopItem item)
    {
        switch (item)
        {
            case IOUShopItem.SpendCard:
                BuyCard(SpendCardPrice, CardType.SpendCard, "购买消费卡", "luxury_watch", "super_car", "lottery_all_in");
                break;
            case IOUShopItem.EnergyCard:
                BuyCard(EnergyCardPrice, CardType.EnergyCard, "购买消费力卡", "influencer", "shopping_group", "treat_yourself");
                break;
            case IOUShopItem.ToolCard:
                BuyCard(ToolCardPrice, CardType.ToolCard, "购买道具卡", "huabei", "installment", "limited_rush", "rich_call");
                break;
            case IOUShopItem.RemoveBasicCard:
                RemoveBasicCard();
                break;
        }

        game.UI.RefreshIOUShop();
    }

    public long UpgradePrice => FinalPrice(100000);

    public CardData UpgradeCandidate(CardEffectType type)
    {
        return game.Player.deck.Find(c => c.effectType==type && !c.upgraded && !c.isTemporary);
    }

    public bool Upgrade(CardEffectType type)
    {
        var player=game.Player;
        var card=UpgradeCandidate(type);
        if (player.upgradeDay==player.day || card==null) return false;
        string description;
        switch(type)
        {
            case CardEffectType.MilkTea: description="消费 30,000，本回合下一张消费卡 ×1.5（不叠加）"; break;
            case CardEffectType.ShortVideo: description="恢复 15 消费力，本回合店员伤害减半（不叠加）"; break;
            case CardEffectType.DesignerBag: description="消费 120,000，出牌时消费力至少 100 则翻倍"; break;
            default: return false;
        }
        if (!player.SpendIOU(UpgradePrice)) return false;
        player.upgradeDay=player.day;
        card.upgraded=true;
        card.cardName+="+";
        card.description=description;
        StickerMotion.Play(StickerMotion.Cue.Reward);
        game.UI.ShopLog.Add(card.cardName+" 已加入本局牌组");
        game.UI.RefreshIOUShop();
        return true;
    }

    public void LeaveShop()
    {
        if (grantBuffAfterLeaving)
        {
            game.UI.ShopLog.Add("离开欠条商店，进入 Buff 三选一。");
            game.EnterBuffChoice();
        }
        else
        {
            game.UI.ShopLog.Add("离开欠条商店，返回地图。");
            game.ReturnToMap();
        }
    }

    void BuyCard(long price, CardType type, string itemName, params string[] cardIds)
    {
        long finalPrice = FinalPrice(price);
        if (!game.Player.SpendIOU(finalPrice))
        {
            game.UI.ShopLog.Add("欠条不足。");
            return;
        }

        var card = game.GetRandomRewardCard(type, cardIds);
        if (card == null)
        {
            game.UI.ShopLog.Add($"{itemName}失败：奖励池为空。");
            game.Player.AddIOU(finalPrice);
            return;
        }

        game.Player.AddCardToDeck(card);
        StickerMotion.Play(StickerMotion.Cue.Coin);
        game.UI.ShopLog.Add($"{itemName}成功：获得 {card.cardName}，已加入永久牌组。花费 {GameManager.Money(finalPrice)} 欠条。");
    }

    void RemoveBasicCard()
    {
        long finalPrice = FinalPrice(RemoveBasicCardPrice);
        if (!game.Player.SpendIOU(finalPrice))
        {
            game.UI.ShopLog.Add("欠条不足。");
            return;
        }

        var removed = game.Player.RemoveBasicCard();
        if (removed == null)
        {
            game.Player.AddIOU(finalPrice);
            game.UI.ShopLog.Add("没有可删除的基础牌。");
            return;
        }

        StickerMotion.Play(StickerMotion.Cue.Card);
        game.UI.ShopLog.Add($"删除基础牌成功：移除 {removed.cardName}。花费 {GameManager.Money(finalPrice)} 欠条。");
    }

    long FinalPrice(long basePrice)
    {
        return game.Player.HasBuff(BuffType.CreditSociety) ? (long)System.Math.Round(basePrice * 0.8f) : basePrice;
    }

    public long DisplayPrice(IOUShopItem item)
    {
        switch (item)
        {
            case IOUShopItem.SpendCard: return FinalPrice(SpendCardPrice);
            case IOUShopItem.EnergyCard: return FinalPrice(EnergyCardPrice);
            case IOUShopItem.ToolCard: return FinalPrice(ToolCardPrice);
            case IOUShopItem.RemoveBasicCard: return FinalPrice(RemoveBasicCardPrice);
            default: throw new System.ArgumentOutOfRangeException(nameof(item));
        }
    }
}
