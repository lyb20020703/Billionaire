using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum CardViewSource
{
    None,
    Hand,
    Slot
}

[RequireComponent(typeof(CanvasGroup))]
public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public CardData Data { get; private set; }
    public CardViewSource Source { get; private set; }
    public int SourceIndex { get; private set; } = -1;

    System.Action<CardView> clickHandler;
    System.Func<CardView, Vector2, Vector2> dragPositionResolver;
    System.Func<CardView, PointerEventData, bool> dropHandler;
    System.Action relayoutHandler;
    RectTransform rectTransform;
    Canvas rootCanvas;
    CanvasGroup canvasGroup;
    LayoutElement layoutElement;
    Transform originalParent;
    int originalSiblingIndex;
    Vector3 originalPosition;
    Vector2 originalAnchoredPosition;
    Vector3 originalScale;
    Quaternion originalRotation;
    bool dragging;

    void Awake()
    {
        EnsureCanvasGroup();
    }

    public void Setup(CardData card, System.Action<CardView> onClick)
    {
        Data = card;
        clickHandler = onClick;
        EnsureComponents();

        var image = gameObject.GetComponent<Image>() ?? gameObject.AddComponent<Image>();
        image.color = string.IsNullOrEmpty(card.artKey) ? card.color : new Color(0.09f, 0.10f, 0.12f);
        image.raycastTarget = true;

        BuildFace(card);
    }

    public void ConfigureDrag(CardViewSource source, int sourceIndex, System.Func<CardView, Vector2, Vector2> positionResolver, System.Func<CardView, PointerEventData, bool> onDrop, System.Action onRelayout = null)
    {
        Source = source;
        SourceIndex = sourceIndex;
        dragPositionResolver = positionResolver;
        dropHandler = onDrop;
        relayoutHandler = onRelayout;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (dragging)
        {
            return;
        }

        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
        transform.localScale = originalScale * 1.08f;
        transform.localRotation = Quaternion.identity;
        CardTooltip.Show(Data, eventData.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!dragging)
        {
            transform.localScale = originalScale == Vector3.zero ? Vector3.one : originalScale;
            transform.localRotation = originalRotation;
        }
        CardTooltip.Hide();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (!dragging)
        {
            CardTooltip.MoveTo(eventData.position);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        EnsureComponents();
        EnsureCanvasGroup();
        if (dropHandler == null)
        {
            return;
        }

        dragging = true;
        CardTooltip.Hide();
        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();
        originalPosition = transform.position;
        originalAnchoredPosition = rectTransform == null ? Vector2.zero : rectTransform.anchoredPosition;
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
        layoutElement.ignoreLayout = true;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.85f;
        canvasGroup.interactable = true;
        if (rootCanvas != null)
        {
            transform.SetParent(rootCanvas.transform, true);
        }
        transform.SetAsLastSibling();
        transform.localScale = originalScale * 1.05f;
        transform.localRotation = Quaternion.identity;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging)
        {
            return;
        }

        Vector2 targetPosition = dragPositionResolver == null ? eventData.position : dragPositionResolver(this, eventData.position);
        transform.position = targetPosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging)
        {
            return;
        }

        bool accepted = false;
        try
        {
            accepted = dropHandler != null && dropHandler(this, eventData);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
            accepted = false;
        }

        if (accepted)
        {
            CleanupAcceptedDragDestroy();
            Destroy(gameObject);
            return;
        }

        CleanupDragState(false);
        transform.localScale = originalScale == Vector3.zero ? Vector3.one : originalScale;
        RestoreOriginalTransform();
        relayoutHandler?.Invoke();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!dragging)
        {
            clickHandler?.Invoke(this);
        }
    }

    void OnDestroy()
    {
        CardTooltip.Hide();
    }

    void OnDisable()
    {
        if (dragging)
        {
            CleanupDragState();
        }
    }

    void BuildFace(CardData card)
    {
        var artSprite = CardArtUtility.GetCardSprite(card);
        if (artSprite != null)
        {
            var artObject = new GameObject("CardArtImage");
            artObject.transform.SetParent(transform, false);
            var artImage = artObject.AddComponent<Image>();
            artImage.sprite = artSprite;
            artImage.preserveAspect = true;
            artImage.raycastTarget = false;
            var artRt = artObject.GetComponent<RectTransform>();
            artRt.anchorMin = Vector2.zero;
            artRt.anchorMax = Vector2.one;
            artRt.offsetMin = Vector2.zero;
            artRt.offsetMax = Vector2.zero;
            return;
        }

        var label = UIManager.CreateText(transform, "FallbackName", card.cardName, 16, TextAnchor.MiddleCenter, Color.black);
        label.fontStyle = FontStyle.Bold;
        var rt = label.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(8, 8);
        rt.offsetMax = new Vector2(-8, -8);
    }

    void RestoreOriginalTransform()
    {
        if (originalParent != null)
        {
            transform.SetParent(originalParent, true);
            transform.SetSiblingIndex(originalSiblingIndex);
        }
        transform.position = originalPosition;
        transform.localRotation = originalRotation;
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = originalAnchoredPosition;
        }
    }

    void EnsureComponents()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        rootCanvas = GetComponentInParent<Canvas>();
        EnsureCanvasGroup();

        if (layoutElement == null)
        {
            layoutElement = GetComponent<LayoutElement>();
            if (layoutElement == null)
            {
                layoutElement = gameObject.AddComponent<LayoutElement>();
            }
        }
    }

    void EnsureCanvasGroup()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    void CleanupDragState(bool hideTooltip = true)
    {
        EnsureComponents();
        dragging = false;
        EnsureCanvasGroup();
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
        }

        if (layoutElement != null)
        {
            layoutElement.ignoreLayout = false;
        }

        if (hideTooltip)
        {
            CardTooltip.Hide();
        }
    }

    void CleanupAcceptedDragDestroy()
    {
        dragging = false;
        EnsureCanvasGroup();
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
        }

        if (layoutElement != null)
        {
            layoutElement.ignoreLayout = true;
        }

        CardTooltip.Hide();
    }

}
