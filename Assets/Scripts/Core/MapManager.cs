using UnityEngine;
using System.Collections;

public enum TileType
{
    Shop,
    Event,
    IOUShop,
    Rest,
    Reward,
    EliteShop
}

public class MapManager : MonoBehaviour
{
    GameManager game;
    bool isRolling;
    bool isResolvingTile;

    public void Init(GameManager gameManager)
    {
        game = gameManager;
    }

    public void RollDice()
    {
        RollDiceWithValue(Random.Range(1, 7));
    }

    public void RollDiceWithValue(int roll)
    {
        if (isRolling || isResolvingTile || game.Day.IsEndingDay)
        {
            return;
        }

        StartCoroutine(RollDiceRoutine(Mathf.Clamp(roll, 1, 6)));
    }

    public TileType GetCurrentTileType()
    {
        return GetTileType(game.Player.mapPosition);
    }

    public TileType GetTileType(int position)
    {
        if (position <= 0)
        {
            return TileType.Shop;
        }

        if (GameDatabase.TryGetShopNode(position, out _)) return TileType.Shop;

        if (position % 7 == 0) return TileType.IOUShop;
        if (position % 5 == 0) return TileType.Rest;
        if (position % 4 == 0) return TileType.Reward;
        if (position % 3 == 0) return TileType.Event;
        return TileType.Event;
    }

    public string GetCurrentTileDescription()
    {
        return GetTileDescription(GetCurrentTileType());
    }

    public void TriggerCurrentTile()
    {
        AutoTriggerCurrentTile();
    }

    public void AutoTriggerCurrentTile()
    {
        if (game.Player.mapPosition <= 0)
        {
            game.UI.MapLog.Add("起点没有可触发内容，先投骰子出发。");
            CompleteTileResolution();
            return;
        }
        if (game.Player.lastTriggeredPosition == game.Player.mapPosition)
        {
            game.UI.MapLog.Add("当前格子已经触发过了，请继续投骰子。");
            CompleteTileResolution();
            return;
        }

        game.Player.lastTriggeredPosition = game.Player.mapPosition;
        if (GetCurrentTileType()!=TileType.Shop && GetCurrentTileType()!=TileType.EliteShop)
            game.Player.stopsSinceBattle++;
        switch (GetCurrentTileType())
        {
            case TileType.Shop:
            case TileType.EliteShop:
                game.EnterCurrentShop();
                break;
            case TileType.IOUShop:
                game.Shop.EnterShop(false, "直接进入欠条商店。\n本次没有战斗结算。\n离开后返回地图。");
                break;
            case TileType.Rest:
                game.Player.AddSpendPower(30);
                game.UI.MapLog.Add("休息格：恢复 30 消费力。");
                game.UI.RefreshMap();
                CompleteTileResolution();
                break;
            case TileType.Reward:
                var card = game.GetRandomRewardCardAny();
                game.Player.AddCardToDeck(card);
                game.UI.MapLog.Add($"奖励格：获得 {card.cardName}，已加入永久牌组。");
                game.UI.RefreshMap();
                CompleteTileResolution();
                break;
            case TileType.Event:
                game.UI.ShowRandomEvent();
                break;
        }
    }

    public void CompleteTileResolution()
    {
        isResolvingTile = false;
        game.UI.SetMapButtonsInteractable(true);
        game.UI.RefreshMap();
        CheckAutoEndDay();
    }

    public void CheckAutoEndDay()
    {
        if (game.Player.diceRemaining <= 0 && !isRolling && !isResolvingTile && !game.Day.IsEndingDay)
        {
            game.Day.BeginEndDaySequence();
        }
    }

    IEnumerator RollDiceRoutine(int roll)
    {
        if (game.Player.diceRemaining <= 0)
        {
            game.UI.MapLog.Add("骰子已经用完，等待进入下一天。");
            CheckAutoEndDay();
            yield break;
        }

        isRolling = true;
        game.UI.SetMapButtonsInteractable(false);
        game.Player.diceRemaining--;
        int oldPosition = game.Player.mapPosition;
        game.Player.mapPosition += roll;
        game.Player.lastDiceRoll = roll;
        game.UI.MapLog.Add($"投出 {roll} 点：从位置 {oldPosition} 移动到位置 {game.Player.mapPosition}。");

        game.UI.RefreshMap();
        yield return game.UI.AnimatePlayerMove(oldPosition, game.Player.mapPosition);

        game.UI.MapLog.Add($"当前格子：{GetCurrentTileType()}。{GetCurrentTileDescription()}");

        isRolling = false;
        isResolvingTile = true;
        AutoTriggerCurrentTile();
    }

    string GetTileDescription(TileType tileType)
    {
        switch (tileType)
        {
            case TileType.Shop:
                return "普通店铺战斗。";
            case TileType.EliteShop:
                return "精英店铺战斗，奖励更高也更危险。";
            case TileType.IOUShop:
                return "直接进入欠条商店。";
            case TileType.Rest:
                return "恢复 30 消费力。";
            case TileType.Reward:
                return "随机获得 1 张奖励卡。";
            case TileType.Event:
                return "触发一个随机事件。";
            default:
                return "";
        }
    }
}
