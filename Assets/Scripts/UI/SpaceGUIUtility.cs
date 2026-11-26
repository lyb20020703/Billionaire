using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class SpaceGUIUtility
{
    static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();

    public static Sprite LoadSprite(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }
        if (SpriteCache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        string path = "SpaceGUI/" + key;
        var sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
        {
            var texture = Resources.Load<Texture2D>(path);
            if (texture != null)
            {
                sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            }
        }

        SpriteCache[key] = sprite;
        return sprite;
    }

    public static void ApplySprite(Image image, string key, Color fallbackColor, bool preserveAspect = false)
    {
        if (image == null)
        {
            return;
        }

        var sprite = LoadSprite(key);
        if (sprite == null)
        {
            image.sprite = null;
            image.color = fallbackColor;
            return;
        }

        image.sprite = sprite;
        image.color = Color.white;
        image.type = Image.Type.Simple;
        image.preserveAspect = preserveAspect;
    }

    public static string ButtonKey(string label)
    {
        if (label.Contains("跳过"))
        {
            return "button-short-purple";
        }
        if (label.Contains("掷骰子") || label.Contains("开始消费") || label.Contains("新游戏") || label.Contains("再来一局"))
        {
            return "button-yellow";
        }
        if (label.Contains("购买") || label.Contains("Buff") || label.Contains("收集") || label.Contains("下一页"))
        {
            return "button-purple";
        }
        if (label.Contains("离开") || label.Contains("返回") || label.Contains("上一页"))
        {
            return "button-blue";
        }
        return "button-pink";
    }

    public static string PanelKey(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return "";
        }

        if (name.Contains("IOUShopPanel") || name.Contains("ShopPanel"))
        {
            return "panel-shop";
        }
        if (name.Contains("ItemRoot") || name.Contains("ShopItem"))
        {
            return "panel-shop-item";
        }
        if (name.Contains("Ending") || name.Contains("Failure") || name.Contains("Result"))
        {
            return "panel-result";
        }
        if (name.Contains("Buff") || name.Contains("Loot") || name.Contains("Reward"))
        {
            return "panel-loot";
        }
        if (name.Contains("PlayerPanel") || name.Contains("Battlefield") || name.Contains("HandRoot") || name.Contains("Slot_") || name.Contains("Collection") || name.Contains("EndingCards"))
        {
            return "panel-inventory";
        }
        if (name.Contains("Boss") || name.Contains("TileInfo") || name.Contains("LogPanel") || name.Contains("BattleTop") || name.Contains("DialogueBox") || name.Contains("Card") || name.Contains("Status"))
        {
            return "panel-info";
        }
        return "";
    }
}
