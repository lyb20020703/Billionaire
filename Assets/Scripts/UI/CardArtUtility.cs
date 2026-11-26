using UnityEngine;

public static class CardArtUtility
{
    public static Sprite GetCardSprite(CardData card)
    {
        if (card == null)
        {
            return null;
        }

        string artKey = card.artKey;
        if (string.IsNullOrEmpty(artKey))
        {
            artKey = ArtKeyFromName(card.cardName);
        }

        if (string.IsNullOrEmpty(artKey))
        {
            return null;
        }

        string resourcePath = "CardArt/" + artKey;
        var sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite != null)
        {
            return sprite;
        }

        var texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            return null;
        }

        return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }

    static string ArtKeyFromName(string cardName)
    {
        switch (cardName)
        {
            case "奶茶自由":
                return "消费-奶茶自由";
            case "盲盒十连":
                return "消费-盲盒十连";
            case "名牌包":
                return "消费-咪牌包";
            case "豪华腕表":
                return "消费-豪华腕表";
            case "超跑订购":
            case "超跑预定":
                return "消费-超跑预定";
            case "彩票梭哈":
                return "消费-彩票梭哈";
            case "信用卡":
                return "道具-信用卡";
            case "网红安利":
                return "防御-网红安利";
            default:
                return "";
        }
    }
}
