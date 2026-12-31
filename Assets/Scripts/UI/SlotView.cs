using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    public const float DropRadius = 100f;
    public int SlotIndex { get; private set; }
    public CardData CurrentCard { get; private set; }

    Text placeholderText;
    Text cardNameFallbackText;
    Image background;
    Image slotCardImage;
    Image highlightImage;
    System.Action<int> clickHandler;
    string slotTitle;

    public void Setup(int slotIndex, string title, System.Action<int> onClick)
    {
        SlotIndex = slotIndex;
        slotTitle = title;
        clickHandler = onClick;
        background = gameObject.GetComponent<Image>() ?? gameObject.AddComponent<Image>();
        StickerUI.Paint(background,Color.white);
        background.raycastTarget = true;
        if (slotIndex == 3)
        {
            var symbol = StickerUI.Layer(transform,"Tool",Color.white,.17f,.27f,.83f,.73f);
            StickerUI.Picture(symbol,StickerUI.Art("StarterIcons",5));
        }
        else
        {
            Color paw = new Color32(249,207,138,255);
            StickerUI.Layer(transform,"Pad",paw,.34f,.38f,.66f,.53f);
            for (int i=0;i<4;i++)
            {
                float x = .22f + i*.15f;
                float y = i==0 || i==3 ? .51f : .56f;
                StickerUI.Layer(transform,"Toe",paw,x,y,x+.12f,y+.085f);
            }
        }

        var button = gameObject.GetComponent<Button>() ?? gameObject.AddComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => clickHandler?.Invoke(SlotIndex));

        CreateVisualChildren();
        ClearCard();
    }

    public void SetCard(CardData card, string title)
    {
        slotTitle = title;
        SetCard(card);
    }

    public void SetCard(CardData card)
    {
        CurrentCard = card;
        RefreshVisual();
    }

    public CardData RemoveCard()
    {
        var card = CurrentCard;
        CurrentCard = null;
        RefreshVisual();
        return card;
    }

    public void ClearCard()
    {
        CurrentCard = null;
        RefreshVisual();
    }

    public bool IsPointerInsideDropRadius(Vector2 screenPosition, out float distance)
    {
        distance = Vector2.Distance(transform.position, screenPosition);
        return distance <= DropRadius;
    }

    public void SetHighlight(bool active)
    {
        CreateVisualChildren();
        if (highlightImage != null)
        {
            highlightImage.gameObject.SetActive(active);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (CurrentCard != null)
        {
            CardTooltip.Show(CurrentCard, eventData.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CardTooltip.Hide();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (CurrentCard != null)
        {
            CardTooltip.MoveTo(eventData.position);
        }
    }

    void CreateVisualChildren()
    {
        if (slotCardImage == null)
        {
            var imageObject = new GameObject("SlotCardImage");
            imageObject.transform.SetParent(transform, false);
            slotCardImage = imageObject.AddComponent<Image>();
            slotCardImage.preserveAspect = true;
            slotCardImage.raycastTarget = false;
            var imageRt = imageObject.GetComponent<RectTransform>();
            imageRt.anchorMin = Vector2.zero;
            imageRt.anchorMax = Vector2.one;
            imageRt.offsetMin = Vector2.zero;
            imageRt.offsetMax = Vector2.zero;
        }

        if (cardNameFallbackText == null)
        {
            cardNameFallbackText = UIManager.CreateText(transform, "SlotCardFallbackText", "", 15, TextAnchor.MiddleCenter, Color.black);
            cardNameFallbackText.fontStyle = FontStyle.Bold;
            cardNameFallbackText.rectTransform.anchorMin = Vector2.zero;
            cardNameFallbackText.rectTransform.anchorMax = Vector2.one;
            cardNameFallbackText.rectTransform.offsetMin = new Vector2(10f, 10f);
            cardNameFallbackText.rectTransform.offsetMax = new Vector2(-10f, -10f);
        }

        if (placeholderText == null)
        {
            placeholderText = UIManager.CreateText(transform, "PlaceholderText", "", 16, TextAnchor.MiddleCenter, Color.white);
            placeholderText.rectTransform.anchorMin = Vector2.zero;
            placeholderText.rectTransform.anchorMax = Vector2.one;
            placeholderText.rectTransform.offsetMin = new Vector2(6f, 6f);
            placeholderText.rectTransform.offsetMax = new Vector2(-6f, -6f);
        }

        if (highlightImage == null)
        {
            var highlightObject = new GameObject("HoverHighlight");
            highlightObject.transform.SetParent(transform, false);
            highlightImage = highlightObject.AddComponent<Image>();
            highlightImage.color = new Color(1f, 0.92f, 0.35f, 0.30f);
            highlightImage.raycastTarget = false;
            var highlightRt = highlightObject.GetComponent<RectTransform>();
            highlightRt.anchorMin = Vector2.zero;
            highlightRt.anchorMax = Vector2.one;
            highlightRt.offsetMin = Vector2.zero;
            highlightRt.offsetMax = Vector2.zero;
            highlightImage.gameObject.SetActive(false);
        }
    }

    void RefreshVisual()
    {
        CreateVisualChildren();
        if (CurrentCard == null)
        {
            background.enabled = true;
            slotCardImage.gameObject.SetActive(false);
            cardNameFallbackText.gameObject.SetActive(false);
            placeholderText.gameObject.SetActive(false);
            placeholderText.text = "";
            return;
        }

        background.enabled = false;
        placeholderText.gameObject.SetActive(false);
        slotCardImage.gameObject.SetActive(true);
        bool spriteFound = StickerUI.Card(slotCardImage,CurrentCard,true);
        slotCardImage.raycastTarget = true;
        slotCardImage.color = spriteFound ? Color.white : CurrentCard.color;
        cardNameFallbackText.gameObject.SetActive(!spriteFound);
        cardNameFallbackText.text = spriteFound ? "" : CurrentCard.cardName;
        Debug.Log($"SlotView.SetCard: slot={slotTitle} card={CurrentCard.cardName} spriteFound={spriteFound}");
    }

}
