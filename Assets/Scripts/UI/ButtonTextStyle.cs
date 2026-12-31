using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class ButtonTextStyle
{
    public static readonly Color32 TextColor = new Color32(64, 5, 1, 255);
    const int MinimumFontSize = 22;
    static Font legacyFont;
    static TMP_FontAsset tmpFontAsset;

    public static Font LegacyFont
    {
        get
        {
            if (legacyFont == null)
            {
                legacyFont = Resources.Load<Font>("Fonts/YeZiGongChangXiaoShiTou-2");
            }

            return legacyFont;
        }
    }

    public static TMP_FontAsset TmpFontAsset
    {
        get
        {
            if (tmpFontAsset == null && LegacyFont != null)
            {
                tmpFontAsset = TMP_FontAsset.CreateFontAsset(LegacyFont);
                tmpFontAsset.name = "YeZiGongChangXiaoShiTou-2 Runtime SDF";
            }

            return tmpFontAsset;
        }
    }

    public static void Apply(Button button)
    {
        if (button == null)
        {
            return;
        }

        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = Color.white;
        colors.pressedColor = Color.white;
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(1f, 1f, 1f, 0.58f);
        button.colors = colors;

        ApplyTexts(button.transform);
    }

    public static void ApplyTexts(Transform root)
    {
        if (root == null)
        {
            return;
        }

        var legacyTexts = root.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < legacyTexts.Length; i++)
        {
            Apply(legacyTexts[i]);
        }

        var tmpTexts = root.GetComponentsInChildren<TMP_Text>(true);
        for (int i = 0; i < tmpTexts.Length; i++)
        {
            Apply(tmpTexts[i]);
        }
    }

    public static void Apply(Text text)
    {
        if (text == null)
        {
            return;
        }

        if (text.font == DesignAtlas.Display) return;
        if (LegacyFont != null)
        {
            text.font = LegacyFont;
        }

        text.color = TextColor;
        text.fontSize = Mathf.Max(text.fontSize, MinimumFontSize); // Default button captions only.
    }

    public static void Apply(TMP_Text text)
    {
        if (text == null)
        {
            return;
        }

        if (TmpFontAsset != null)
        {
            text.font = TmpFontAsset;
        }

        text.color = TextColor;
        text.fontSize = Mathf.Max(text.fontSize, MinimumFontSize);
    }

    public static void ApplyAllButtonsInScene()
    {
        var buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < buttons.Length; i++)
        {
            Apply(buttons[i]);
        }
    }
}
