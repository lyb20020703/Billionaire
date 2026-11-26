using System.Collections.Generic;
using UnityEngine;

public static class EndingCollectionManager
{
    public const string RationalConsumer = "Ending_RationalConsumer";
    public const string NormalSpender = "Ending_NormalSpender";
    public const string DebtRookie = "Ending_DebtRookie";
    public const string SpendingMaster = "Ending_SpendingMaster";
    public const string BillionaireDebtor = "Ending_BillionaireDebtor";

    public static List<EndingData> CreateEndings()
    {
        return new List<EndingData>
        {
            new EndingData(RationalConsumer, "理性消费者", "你居然还剩这么多钱，负喵之路失败了。"),
            new EndingData(NormalSpender, "普通败家人", "你花掉了很多钱，但还没真正踏入负债深渊。"),
            new EndingData(DebtRookie, "负债新秀", "你终于把资产花成了负数，这是负喵的第一步。"),
            new EndingData(SpendingMaster, "败家大师", "你的消费能力已经超越普通富豪。"),
            new EndingData(BillionaireDebtor, "亿万负喵", "你成功把财富变成了传说中的负债。")
        };
    }

    public static void UnlockEnding(string endingId)
    {
        PlayerPrefs.SetInt(endingId, 1);
        PlayerPrefs.Save();
        Debug.Log($"Ending unlocked: {endingId}");
    }

    public static bool IsUnlocked(string endingId)
    {
        return PlayerPrefs.GetInt(endingId, 0) == 1;
    }
}
