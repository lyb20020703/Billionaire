using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class CardTooltip : MonoBehaviour
{
    static CardTooltip instance;

    RectTransform rectTransform;
    Text contentText;
    CanvasGroup canvasGroup;

    public static void Ensure(Transform canvasRoot)
    {
        if (instance != null)
        {
            return;
        }

        var tooltipObject = new GameObject("CardTooltip");
        tooltipObject.transform.SetParent(canvasRoot, false);
        instance = tooltipObject.AddComponent<CardTooltip>();
        instance.Build();
        Hide();
    }

    public static void Show(CardData card, Vector2 screenPosition)
    {
        if (instance == null || card == null)
        {
            return;
        }

        instance.contentText.text = instance.Format(card);
        instance.canvasGroup.alpha = 1f;
        instance.canvasGroup.blocksRaycasts = false;
        instance.transform.SetAsLastSibling();
        instance.Move(screenPosition);
    }

    public static void MoveTo(Vector2 screenPosition)
    {
        if (instance == null || instance.canvasGroup.alpha <= 0f)
        {
            return;
        }

        instance.Move(screenPosition);
    }

    public static void Hide()
    {
        if (instance == null)
        {
            return;
        }

        instance.canvasGroup.alpha = 0f;
        instance.canvasGroup.blocksRaycasts = false;
    }

    void Build()
    {
        rectTransform = gameObject.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(280f, 170f);
        var image = gameObject.AddComponent<Image>();
        image.color = new Color(0.04f, 0.05f, 0.07f, 0.92f);
        image.raycastTarget = false;
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
        contentText = UIManager.CreateText(transform, "Content", "", 15, TextAnchor.UpperLeft, Color.white);
        contentText.fontStyle = FontStyle.Bold;
        contentText.horizontalOverflow = HorizontalWrapMode.Wrap;
        contentText.verticalOverflow = VerticalWrapMode.Overflow;
        contentText.rectTransform.anchorMin = Vector2.zero;
        contentText.rectTransform.anchorMax = Vector2.one;
        contentText.rectTransform.offsetMin = new Vector2(14f, 12f);
        contentText.rectTransform.offsetMax = new Vector2(-14f, -12f);
    }

    void Move(Vector2 screenPosition)
    {
        rectTransform.position = screenPosition + new Vector2(28f, 88f);
    }

    string Format(CardData card)
    {
        var builder = new StringBuilder();
        builder.AppendLine(card.cardName);
        builder.AppendLine($"类型：{TypeLabel(card)}");
        builder.AppendLine($"星级：{Stars(card.starRating)}");
        if (card.baseAmount > 0)
        {
            string amountLabel = card.cardType == CardType.EnergyCard ? "数值" : "消费值";
            builder.AppendLine($"{amountLabel}：{GameManager.Money(card.baseAmount)}");
        }
        builder.Append("效果：");
        builder.Append(card.description);
        return builder.ToString();
    }

    string Stars(int rating)
    {
        rating = Mathf.Clamp(rating, 0, 5);
        return new string('★', rating) + new string('☆', 5 - rating);
    }

    string TypeLabel(CardData card)
    {
        if (card.isTemporary)
        {
            return "临时卡";
        }

        switch (card.cardType)
        {
            case CardType.SpendCard:
                return "消费卡";
            case CardType.EnergyCard:
                return "消费力卡";
            case CardType.ToolCard:
                return "道具卡";
            case CardType.CurseCard:
                return "负面卡";
            case CardType.BuffCard:
                return "Buff";
            default:
                return "未知";
        }
    }
}
