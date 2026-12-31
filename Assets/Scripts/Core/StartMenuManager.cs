using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenuManager : MonoBehaviour
{
    Canvas canvas;
    Font font;
    GameObject homePanel;
    GameObject collectionPanel;
    Transform endingCardsRoot;
    Text pageText, collectionCount;
    int pageIndex;
    List<EndingData> endings;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void Bootstrap()
    {
        if (SceneManager.GetActiveScene().name != "StartScene")
        {
            return;
        }

        if (FindFirstObjectByType<StartMenuManager>() != null)
        {
            return;
        }

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        new GameObject("StartMenuManager").AddComponent<StartMenuManager>();
    }

    void Awake()
    {
        endings = EndingCollectionManager.CreateEndings();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
        BuildCanvas();
        BuildHome();
        BuildCollection();
        ButtonTextStyle.ApplyAllButtonsInScene();
        ShowHome();
    }

    void BuildCanvas()
    {
        var canvasObject = new GameObject("StartMenu Canvas");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<GraphicRaycaster>();
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
    }

    void BuildHome()
    {
        homePanel = CreateFullPanel("HomePanel", Color.black);
        var homeImage = homePanel.GetComponent<Image>();
        homeImage.color = StickerUI.Paper;
        homeImage.sprite = null;
        homeImage.raycastTarget = false;
        DesignAtlas.Print(homePanel.transform,DesignAtlas.Cut(1,650,538,1022,403),650f/1672,0,1,403f/941);
        var fit = homePanel.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fit.aspectRatio = 1672f / 941f;
        var play = CreateButton(homePanel.transform, "新游戏", Color.white, LoadStoryScene);
        var endings = CreateButton(homePanel.transform, "收集结局", Color.white, ShowCollection);
        // The logo and storefront are separate from the two interactive labels.
        DesignAtlas.Print(homePanel.transform,DesignAtlas.Cut(1,0,0,1672,538),0,403f/941,1,1).transform.SetAsFirstSibling();
        StickerUI.Place(play.GetComponent<RectTransform>(),95f/1672,217f/941,650f/1672,403f/941);
        StickerUI.Place(endings.GetComponent<RectTransform>(),95f/1672,49f/941,650f/1672,217f/941);
        RunGuide.MusicButton(homePanel.transform,.905f,.925f);
        DesignAtlas.ButtonArt(play,DesignAtlas.Cut(1,95,538,555,186));
        DesignAtlas.ButtonArt(endings,DesignAtlas.Cut(1,95,724,555,168));
    }

    void LoadStoryScene()
    {
        Debug.Log("StartMenu: New Game clicked. Loading Story.");
        CleanupStartSceneUI();
        SceneManager.LoadScene("Story", LoadSceneMode.Single);
    }

    void CleanupStartSceneUI()
    {
        if (canvas != null)
        {
            canvas.gameObject.SetActive(false);
            Destroy(canvas.gameObject);
        }
    }

    public void LoadMainScene()
    {
        Debug.Log("StartMenu: LoadMainScene was called; redirecting to Story.");
        if (Application.CanStreamedLevelBeLoaded("Story"))
        {
            LoadStoryScene();
            return;
        }
        Debug.LogError("StartMenu: Story scene is not in Build Settings or cannot be loaded.");
    }

    void BuildCollection()
    {
        collectionPanel = CreateFullPanel("CollectionPanel", new Color(0.10f, 0.11f, 0.14f));
        DesignAtlas.Sheet(collectionPanel,StickerUI.Paper);
        var title = StickerUI.Label(collectionPanel.transform,"收集结局",48,.815f,.975f);
        Anchor(title.rectTransform,.30f,.835f,.70f,.975f);
        var counter=StickerUI.Layer(collectionPanel.transform,"Collected",StickerUI.Yellow,.30f,.175f,.46f,.245f);
        collectionCount=StickerUI.Label(counter.transform,"",20,0,1);

        endingCardsRoot = CreatePanel(collectionPanel.transform, "EndingCards", new Color(0, 0, 0, 0)).transform;
        Anchor(endingCardsRoot.GetComponent<RectTransform>(), 0.08f, 0.28f, 0.92f, 0.82f);
        var grid = endingCardsRoot.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(246, 335);
        grid.spacing = new Vector2(22, 22);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 4;
        grid.childAlignment = TextAnchor.MiddleCenter;

        pageText = CreateText(collectionPanel.transform, "PageText", "", 18, TextAnchor.MiddleCenter, Color.white);
        DesignAtlas.Type(pageText,22);
        Anchor(pageText.rectTransform,.52f,.175f,.70f,.245f);

        var nav = CreatePanel(collectionPanel.transform, "Nav", new Color(0, 0, 0, 0));
        Anchor(nav.GetComponent<RectTransform>(), 0.22f, 0.08f, 0.78f, 0.17f);
        var layout = nav.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 16;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
        CreateButton(nav.transform, "上一页", new Color(0.72f, 0.72f, 0.78f), () => ChangePage(-1));
        CreateButton(nav.transform, "下一页", new Color(0.72f, 0.72f, 0.78f), () => ChangePage(1));
        CreateButton(nav.transform, "返回主页", new Color(0.86f, 0.70f, 0.44f), ShowHome);
    }

    void ShowHome()
    {
        homePanel.SetActive(true);
        collectionPanel.SetActive(false);
    }

    void ShowCollection()
    {
        pageIndex = 0;
        homePanel.SetActive(false);
        collectionPanel.SetActive(true);
        RefreshCollection();
    }

    void ChangePage(int delta)
    {
        int maxPage = Mathf.CeilToInt(endings.Count / 4f) - 1;
        pageIndex = Mathf.Clamp(pageIndex + delta, 0, maxPage);
        RefreshCollection();
    }

    void RefreshCollection()
    {
        ClearChildren(endingCardsRoot);
        int collected=endings.FindAll(item=>EndingCollectionManager.IsUnlocked(item.endingId)).Count;
        collectionCount.text=$"已收集 {collected} / {endings.Count}";
        int start = pageIndex * 4;
        int end = Mathf.Min(start + 4, endings.Count);
        for (int i = start; i < end; i++)
        {
            var data = endings[i];
            bool unlocked = EndingCollectionManager.IsUnlocked(data.endingId);
            var card = CreatePanel(endingCardsRoot, data.endingId, Color.white);
            StickerUI.Paint(card.GetComponent<Image>(),Color.white,true);
            var face=StickerUI.Layer(card.transform,"Cover",unlocked ? StickerUI.Yellow : new Color32(199,231,255,255),.03f,.43f,.97f,.978f);
            DesignAtlas.Print(face.transform,unlocked ? StickerUI.Ending(data.endingId) : StickerUI.Art("Decor",5),.10f,.025f,.90f,.95f);
            var serial=StickerUI.Layer(face.transform,"Number",Color.white,.035f,.735f,.265f,.965f);
            StickerUI.Label(serial.transform,(i+1).ToString("00"),17,0,1);
            StickerUI.Label(card.transform,unlocked ? data.endingName : "？？？",26,.31f,.43f);
            StickerMotion.Attach(card.transform,.055f*(i-start));
            var detail=StickerUI.Label(card.transform,unlocked ? data.endingDescription.Replace("，","，\n") : "继续游玩以解锁",18,.135f,.31f);
            detail.horizontalOverflow=HorizontalWrapMode.Wrap;
            StickerUI.Place(detail.rectTransform,.06f,.135f,.94f,.31f);
            var seal=StickerUI.Layer(card.transform,"Seal",unlocked ? StickerUI.Yellow : StickerUI.Blue,.26f,.018f,.74f,.135f);
            StickerUI.Label(seal.transform,unlocked ? "已收集" : "未解锁",17,0,1);
        }

        int totalPages = Mathf.CeilToInt(endings.Count / 4f);
        pageText.text = $"{pageIndex + 1} / {totalPages}";
    }

    GameObject CreateFullPanel(string name, Color color)
    {
        var panel = CreatePanel(canvas.transform, name, color);
        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return panel;
    }

    GameObject CreatePanel(Transform parent, string name, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var image = obj.AddComponent<Image>();
        image.color = color;
        if (color.a > 0.01f)
        {
            string panelKey = SpaceGUIUtility.PanelKey(name);
            if (!string.IsNullOrEmpty(panelKey))
            {
                SpaceGUIUtility.ApplySprite(image, panelKey, color);
            }
        }
        return obj;
    }

    Text CreateText(Transform parent, string name, string value, int size, TextAnchor anchor, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var text = obj.AddComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.alignment = anchor;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }

    Sprite LoadSprite(string resourcePath)
    {
        if (string.IsNullOrEmpty(resourcePath))
        {
            return null;
        }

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

        return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
    }

    Button CreateButton(Transform parent, string label, Color color, UnityEngine.Events.UnityAction onClick)
    {
        var obj = CreatePanel(parent, label + "Button", color);
        var button = obj.AddComponent<Button>();
        StickerMotion.Attach(button.transform);
        button.onClick.AddListener(onClick);
        var text = CreateText(obj.transform, "Text", label, 20, TextAnchor.MiddleCenter, Color.white);
        text.fontStyle = FontStyle.Bold;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(8, 4);
        text.rectTransform.offsetMax = new Vector2(-8, -4);
        ButtonTextStyle.Apply(button);
        if (parent.name == "Nav") DesignAtlas.Command(button,label == "返回主页");
        return button;
    }

    static void Anchor(RectTransform rt, float minX, float minY, float maxX, float maxY)
    {
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void ClearChildren(Transform root)
    {
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Destroy(root.GetChild(i).gameObject);
        }
    }
}
