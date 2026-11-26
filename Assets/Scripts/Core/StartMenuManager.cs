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
    Text pageText;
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
        homeImage.sprite = LoadSprite("UI/Start/homepage");
        homeImage.color = Color.white;
        homeImage.preserveAspect = true;
        homeImage.raycastTarget = false;
        var homeFitter = homePanel.AddComponent<AspectRatioFitter>();
        homeFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        if (homeImage.sprite != null)
        {
            homeFitter.aspectRatio = (float)homeImage.sprite.rect.width / homeImage.sprite.rect.height;
        }

        var titleImageObject = CreatePanel(homePanel.transform, "SubtitleTitleImage", Color.white);
        var titleImage = titleImageObject.GetComponent<Image>();
        titleImage.sprite = LoadSprite("UI/Start/subtitle");
        titleImage.preserveAspect = true;
        titleImage.raycastTarget = false;
        var titleRt = titleImageObject.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0f, 0.5f);
        titleRt.anchorMax = new Vector2(0f, 0.5f);
        titleRt.pivot = new Vector2(0f, 0.5f);
        titleRt.sizeDelta = new Vector2(500f, 500f);
        titleRt.anchoredPosition = new Vector2(82f, 84f);

        var buttons = CreatePanel(homePanel.transform, "Buttons", new Color(0, 0, 0, 0));
        var buttonsRt = buttons.GetComponent<RectTransform>();
        buttonsRt.anchorMin = new Vector2(0f, 0.5f);
        buttonsRt.anchorMax = new Vector2(0f, 0.5f);
        buttonsRt.pivot = new Vector2(0f, 0.5f);
        buttonsRt.sizeDelta = new Vector2(500f, 76f);
        buttonsRt.anchoredPosition = new Vector2(138f, -164f);
        var layout = buttons.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 90;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
        CreateButton(buttons.transform, "新游戏", new Color(0.42f, 0.72f, 0.48f), LoadStoryScene);
        CreateButton(buttons.transform, "收集结局", new Color(0.58f, 0.66f, 0.82f), ShowCollection);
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
        var title = CreateText(collectionPanel.transform, "Title", "收集结局", 36, TextAnchor.MiddleCenter, Color.white);
        Anchor(title.rectTransform, 0.08f, 0.86f, 0.92f, 0.96f);

        endingCardsRoot = CreatePanel(collectionPanel.transform, "EndingCards", new Color(0, 0, 0, 0)).transform;
        Anchor(endingCardsRoot.GetComponent<RectTransform>(), 0.08f, 0.28f, 0.92f, 0.82f);
        var grid = endingCardsRoot.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(260, 170);
        grid.spacing = new Vector2(22, 22);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 2;

        pageText = CreateText(collectionPanel.transform, "PageText", "", 18, TextAnchor.MiddleCenter, Color.white);
        Anchor(pageText.rectTransform, 0.42f, 0.18f, 0.58f, 0.24f);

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
        int start = pageIndex * 4;
        int end = Mathf.Min(start + 4, endings.Count);
        for (int i = start; i < end; i++)
        {
            var data = endings[i];
            bool unlocked = EndingCollectionManager.IsUnlocked(data.endingId);
            var card = CreatePanel(endingCardsRoot, data.endingId, unlocked ? new Color(0.22f, 0.30f, 0.24f) : new Color(0.22f, 0.22f, 0.25f));
            string text = unlocked
                ? $"{data.endingName}\n\n{data.endingDescription}\n\n已收集"
                : "？？？\n\n未解锁\n\n提示：继续游玩以解锁";
            var label = CreateText(card.transform, "Label", text, 17, TextAnchor.MiddleCenter, Color.white);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = new Vector2(10, 10);
            label.rectTransform.offsetMax = new Vector2(-10, -10);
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
        button.onClick.AddListener(onClick);
        SpaceGUIUtility.ApplySprite(obj.GetComponent<Image>(), SpaceGUIUtility.ButtonKey(label), color);
        var text = CreateText(obj.transform, "Text", label, 20, TextAnchor.MiddleCenter, Color.white);
        text.fontStyle = FontStyle.Bold;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(8, 4);
        text.rectTransform.offsetMax = new Vector2(-8, -4);
        ButtonTextStyle.Apply(button);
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
