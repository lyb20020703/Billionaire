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
        game.UI.ShopLog.Add(grantBuff ? "战斗胜利，进入欠条商店。离开后进入 Buff 三选一。" : "进入欠条商店。离开后直接返回地图。");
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

        game.UI.ShopLog.Add($"删除基础牌成功：移除 {removed.cardName}。花费 {GameManager.Money(finalPrice)} 欠条。");
    }

    long FinalPrice(long basePrice)
    {
        return game.Player.HasBuff(BuffType.CreditSociety) ? (long)System.Math.Round(basePrice * 0.8f) : basePrice;
    }
}
