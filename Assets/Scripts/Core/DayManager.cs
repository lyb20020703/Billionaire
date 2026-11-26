using UnityEngine;

public class DayManager : MonoBehaviour
{
    GameManager game;
    public bool IsEndingDay { get; private set; }

    public void Init(GameManager gameManager)
    {
        game = gameManager;
    }

    public void StartDay(int day)
    {
        game.Player.day = day;
        game.Player.dailySpent = 0;
        game.Player.diceRemaining = game.Player.DicePerDay();
        game.Player.lastDiceRoll = 0;
        game.Player.lastDaySettlement = "";
        Debug.Log($"Day {day} start. Dice: {game.Player.diceRemaining}");
    }

    public void EndDay()
    {
        BeginEndDaySequence();
    }

    public void BeginEndDaySequence()
    {
        if (IsEndingDay)
        {
            return;
        }

        StartCoroutine(EndDaySequence());
    }

    System.Collections.IEnumerator EndDaySequence()
    {
        IsEndingDay = true;
        game.UI.SetMapButtonsInteractable(false);
        string settlementLine;
        if (game.Player.iou > 0)
        {
            long usedIOU = game.Player.iou;
            game.Player.balance -= usedIOU;
            game.Player.iou = 0;
            game.Player.lastDaySettlement = $"今日未使用欠条已抵扣账户：-{GameManager.Money(usedIOU)}";
            settlementLine = $"未使用欠条自动抵扣账户：-{GameManager.Money(usedIOU)}";
            game.UI.MapLog.Add(game.Player.lastDaySettlement);
        }
        else
        {
            game.Player.lastDaySettlement = "今日没有未使用欠条。";
            settlementLine = "未使用欠条自动抵扣账户：-0 元";
        }

        game.UI.MapLog.Add($"Day {game.Player.day} 结束。今日消费：{GameManager.Money(game.Player.dailySpent)}。");

        string nextLine = game.Player.day >= 7 ? "正在结算最终结局" : $"进入 Day {game.Player.day + 1}";
        yield return game.UI.PlayDayEndOverlay($"Day {game.Player.day} 结束\n{settlementLine}\n{nextLine}");

        if (game.Player.day >= 7)
        {
            game.FinishGame();
            yield break;
        }

        StartDay(game.Player.day + 1);
        game.UI.MapLog.Add($"进入 Day {game.Player.day}。");
        game.UI.RefreshMap();
        IsEndingDay = false;
        game.UI.SetMapButtonsInteractable(true);
    }
}
