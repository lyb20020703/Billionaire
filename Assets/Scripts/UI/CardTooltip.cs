
using UnityEngine;
using UnityEngine.UI;

public class CardTooltip : MonoBehaviour
{
    static CardTooltip instance;

    RectTransform rectTransform;
    Text title, category, contentText, stars, destination;
    Image tag;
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

        instance.title.text=card.cardName;
        instance.category.text=instance.TypeLabel(card);
        instance.tag.color=card.cardType==CardType.EnergyCard ? StickerUI.Blue : StickerUI.Yellow;
        instance.stars.text=instance.Stars(card.starRating);
        instance.contentText.text=card.description;
        instance.destination.text=card.cardType==CardType.ToolCard ? "放入右侧道具槽" :
            card.cardType==CardType.CurseCard ? "不能打出" : "放入爪印槽";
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
        rectTransform.sizeDelta = new Vector2(326,152);
        var image = gameObject.AddComponent<Image>();
        StickerUI.Paint(image,StickerUI.Paper,true);
        image.raycastTarget = false;
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
        title=StickerUI.Label(transform,"",25,.64f,.97f);
        StickerUI.Place(title.rectTransform,.065f,.64f,.63f,.97f);
        title.alignment=TextAnchor.MiddleLeft;
        tag=StickerUI.Layer(transform,"Kind",StickerUI.Blue,.65f,.69f,.94f,.92f);
        category=StickerUI.Label(tag.transform,"",17,0,1);
        var body=StickerUI.Layer(transform,"Effect",Color.white,.045f,.26f,.955f,.635f);
        contentText=StickerUI.Label(body.transform,"",20,.02f,.98f);
        contentText.horizontalOverflow=HorizontalWrapMode.Wrap;
        stars=StickerUI.Label(transform,"",17,.025f,.24f);
        stars.color=new Color32(189,78,6,255);
        StickerUI.Place(stars.rectTransform,.045f,.025f,.43f,.24f);
        destination=StickerUI.Label(transform,"",16,.025f,.24f);
        StickerUI.Place(destination.rectTransform,.43f,.025f,.95f,.24f);
    }

    void Move(Vector2 screenPosition)
    {
        var parent=(RectTransform)rectTransform.parent;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,screenPosition,null,out var p);
        var bounds=parent.rect;
        var half=rectTransform.sizeDelta*.5f;
        float y=p.y+half.y+52;
        if(y+half.y>bounds.yMax-10) y=p.y-half.y-34;
        rectTransform.localPosition=new Vector3(Mathf.Clamp(p.x,bounds.xMin+half.x+10,bounds.xMax-half.x-10),
            Mathf.Clamp(y,bounds.yMin+half.y+12,bounds.yMax-half.y-12),0);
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
