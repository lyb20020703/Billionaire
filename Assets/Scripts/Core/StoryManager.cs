using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StoryManager : MonoBehaviour
{
    readonly struct StoryLine
    {
        public readonly string Speaker;
        public readonly string Text;

        public StoryLine(string speaker, string text)
        {
            Speaker = speaker;
            Text = text;
        }
    }

    readonly StoryLine[] storyLines =
    {
        new StoryLine("旁白", "在猫猫城最窄的小巷里，住着一只小白猫。"),
        new StoryLine("旁白", "它叫白泡泡，每天靠打零工、捡瓶子、喝最便宜的奶茶过日子。"),
        new StoryLine("旁白", "白泡泡最大的梦想，是有一天能变成真正的有钱猫。"),
        new StoryLine("旁白", "某天，一封金光闪闪的信从天上掉了下来。"),
        new StoryLine("旁白", "信上写着：恭喜你！你被选中成为第9999届幸运消费者！"),
        new StoryLine("旁白", "你将获得一亿元奖金。"),
        new StoryLine("白泡泡", "白泡泡高兴得原地转了三圈。"),
        new StoryLine("旁白", "可是，它很快发现信封底下还有一行小字。"),
        new StoryLine("旁白", "注意事项：你必须在七天内花光全部金额。"),
        new StoryLine("旁白", "否则，奖金将被收回，并附赠永久贫穷诅咒。"),
        new StoryLine("白泡泡", "白泡泡愣住了。"),
        new StoryLine("旁白", "它翻到信的背面，上面写着历届挑战者战绩。"),
        new StoryLine("旁白", "第9995届：买了三座岛，失败。"),
        new StoryLine("旁白", "第9996届：连续吃了七天金枪鱼，失败。"),
        new StoryLine("旁白", "第9997届：投资火箭公司，失败。"),
        new StoryLine("旁白", "第9998届：中了彩票后继续买彩票，失败。"),
        new StoryLine("广播", "天空忽然响起广播：欢迎参加《谁能成为亿万负喵》挑战赛！"),
        new StoryLine("广播", "在接下来的七天内，你必须奶茶自由、疯狂购物、买车买船、投资火箭。"),
        new StoryLine("广播", "记住，这里的目标不是赚钱。"),
        new StoryLine("广播", "而是花钱。"),
        new StoryLine("广播", "拼命花钱。"),
        new StoryLine("广播", "疯狂花钱。"),
        new StoryLine("广播", "优雅地花钱。"),
        new StoryLine("广播", "因为只有真正的消费大师，才能成为传说中的——"),
        new StoryLine("广播", "亿万负喵。"),
        new StoryLine("旁白", "白泡泡抱紧金卡，看向远处闪闪发光的猫猫商业街。"),
        new StoryLine("旁白", "七天倒计时，开始。")
    };

    const float SecondsPerLine = 3f;
    static bool registeredSceneHook;

    Canvas canvas;
    Image storyBackgroundA;
    Image storyBackgroundB;
    CanvasGroup storyBackgroundAGroup;
    CanvasGroup storyBackgroundBGroup;
    Text dialogueText;
    int lineIndex;
    bool isTransitioning;
    bool showingBackgroundA = true;
    int currentCgKey = -1;
    Coroutine autoAdvanceRoutine;
    Coroutine cgFadeRoutine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void RegisterSceneLoadedHook()
    {
        if (registeredSceneHook)
        {
            return;
        }

        registeredSceneHook = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void BootstrapInitialScene()
    {
        TryCreateStoryManager(SceneManager.GetActiveScene());
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryCreateStoryManager(scene);
    }

    static void TryCreateStoryManager(Scene scene)
    {
        if (scene.name != "Story")
        {
            return;
        }

        if (FindFirstObjectByType<StoryManager>() != null)
        {
            return;
        }

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        Debug.Log("StoryManager Bootstrap: creating manager for Story scene.");
        new GameObject("StoryManager").AddComponent<StoryManager>();
    }

    void Awake()
    {
        Debug.Log("StoryManager Awake");
        BuildUI();
    }

    void Start()
    {
        Debug.Log("StoryManager Start");
        Debug.Log("StoryManager StartStory");
        ShowLine(0);
        LogSceneCanvasesAndOverlays();
    }

    void BuildUI()
    {
        Debug.Log("StoryManager BuildUI");
        var canvasObject = new GameObject("Story Canvas");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObject.AddComponent<GraphicRaycaster>();
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;

        // TODO: 后续可将 StoryBackground 替换为 VideoPlayer，用剧情视频作为背景。
        var background = CreatePanel(canvas.transform, "StoryBackground", new Color(1f, 1f, 1f, 0f));
        var backgroundImage = background.GetComponent<Image>();
        backgroundImage.color = new Color(1f, 1f, 1f, 0f);
        backgroundImage.raycastTarget = true;
        Anchor(background.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);
        var backgroundButton = background.AddComponent<Button>();
        backgroundButton.onClick.AddListener(AdvanceLine);

        storyBackgroundA = CreateStoryBackgroundImage(background.transform, "StoryBackground_A", out storyBackgroundAGroup);
        storyBackgroundB = CreateStoryBackgroundImage(background.transform, "StoryBackground_B", out storyBackgroundBGroup);
        storyBackgroundAGroup.alpha = 1f;
        storyBackgroundBGroup.alpha = 0f;

        var dialogueBox = CreateStoryDialogueBox(canvas.transform);
        Anchor(dialogueBox.GetComponent<RectTransform>(), 0.06f, 0.035f, 0.94f, 0.245f);
        var dialogueButton = dialogueBox.AddComponent<Button>();
        dialogueButton.onClick.AddListener(AdvanceLine);

        dialogueText = CreateText(dialogueBox.transform, "DialogueText", "", 34, TextAnchor.MiddleLeft, new Color(0.25f, 0.16f, 0.32f));
        DesignAtlas.Type(dialogueText,30);
        dialogueButton.transition = Selectable.Transition.None;
        AnchorWithOffsets(dialogueText.rectTransform, 0f, 0f, 1f, 1f, 48f, 41f, -48f, -10f);

        var continueHint = new GameObject("ContinueHint");
        continueHint.transform.SetParent(dialogueBox.transform, false);
        var continueRect = continueHint.AddComponent<RectTransform>();
        continueRect.anchorMin = new Vector2(1f, 0f);
        continueRect.anchorMax = new Vector2(1f, 0f);
        continueRect.pivot = new Vector2(1f, 0.5f);
        continueRect.sizeDelta = new Vector2(190f, 42f);
        continueRect.anchoredPosition = new Vector2(-24f, 24f);

        var hint = CreateText(continueHint.transform, "ContinueText", "点击继续", 17, TextAnchor.MiddleRight, new Color(0.36f, 0.22f, 0.42f));
        DesignAtlas.Type(hint,18);
        Anchor(hint.rectTransform, 0f, 0f, 0.72f, 1f);

        var continueIcon = DesignAtlas.Print(continueHint.transform,StickerUI.Art("Decor",4),0,0,1,1).gameObject;
        var continueIconRect = continueIcon.GetComponent<RectTransform>();
        continueIconRect.anchorMin = new Vector2(1f, 0.5f);
        continueIconRect.anchorMax = new Vector2(1f, 0.5f);
        continueIconRect.pivot = new Vector2(1f, 0.5f);
        continueIconRect.sizeDelta = new Vector2(32f, 32f);
        continueIconRect.anchoredPosition = new Vector2(-8f, 0f);
        continueIcon.GetComponent<Image>().raycastTarget = false;

        var skipButton = CreateButton(canvas.transform, "跳过", new Color(0.88f, 0.78f, 0.50f), SkipStory);
        Anchor(skipButton.GetComponent<RectTransform>(), 0.88f, 0.90f, 0.97f, 0.97f);
        DesignAtlas.Command(skipButton,true,24);
        skipButton.transform.SetAsLastSibling();
        ButtonTextStyle.ApplyAllButtonsInScene();
    }

    void ShowLine(int index)
    {
        if (index < 0 || index >= storyLines.Length)
        {
            EnterMainScene();
            return;
        }

        lineIndex = index;
        SetStoryCg(CgKeyForLine(lineIndex));
        dialogueText.text = storyLines[lineIndex].Text;
        if (autoAdvanceRoutine != null)
        {
            StopCoroutine(autoAdvanceRoutine);
        }
        autoAdvanceRoutine = StartCoroutine(AutoAdvanceRoutine());
    }

    IEnumerator AutoAdvanceRoutine()
    {
        yield return new WaitForSeconds(SecondsPerLine);
        AdvanceLine();
    }

    void AdvanceLine()
    {
        if (isTransitioning)
        {
            return;
        }

        ShowLine(lineIndex + 1);
    }

    void SkipStory()
    {
        if (isTransitioning)
        {
            return;
        }

        Debug.Log("Story: skipped.");
        EnterMainScene();
    }

    void EnterMainScene()
    {
        if (isTransitioning)
        {
            return;
        }

        isTransitioning = true;
        if (autoAdvanceRoutine != null)
        {
            StopCoroutine(autoAdvanceRoutine);
        }

        Debug.Log("Story: finished. Loading MainScene.");
        SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
    }

    void LogSceneCanvasesAndOverlays()
    {
        foreach (var sceneCanvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            Debug.Log($"Canvas: {sceneCanvas.name}, active={sceneCanvas.gameObject.activeInHierarchy}, order={sceneCanvas.sortingOrder}");
        }

        foreach (var image in FindObjectsByType<Image>(FindObjectsSortMode.None))
        {
            if (!image.gameObject.activeInHierarchy || image.color.a < 0.99f)
            {
                continue;
            }

            var rt = image.GetComponent<RectTransform>();
            bool likelyFullScreen = rt != null && rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one && rt.offsetMin == Vector2.zero && rt.offsetMax == Vector2.zero;
            if (likelyFullScreen)
            {
                Debug.Log($"FullScreenImage alpha=1: {image.name}, canvas={image.GetComponentInParent<Canvas>()?.name}");
            }
        }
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

    GameObject CreateStoryDialogueBox(Transform parent)
    {
        var obj = new GameObject("DialogueBox");
        obj.transform.SetParent(parent, false);
        var image = obj.AddComponent<Image>();
        StickerUI.Paint(image,new Color(1,1,1,.95f),true);
        image.raycastTarget = true;
        return obj;
    }

    Image CreateStoryBackgroundImage(Transform parent, string name, out CanvasGroup group)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rt = obj.AddComponent<RectTransform>();
        Anchor(rt, 0f, 0f, 1f, 1f);

        var image = obj.AddComponent<Image>();
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;

        group = obj.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;

        return image;
    }

    static int CgKeyForLine(int index)
    {
        if (index < 2) return 0;
        if (index < 4) return index-1;
        if (index < 7) return 3;
        if (index < 11) return 4;
        if (index < 16) return 5;
        return index < 25 ? 6 : 7;
    }

    void SetStoryCg(int cgKey)
    {
        if (cgKey == currentCgKey) return;
        var sprite = StickerUI.Art(cgKey < 4 ? "Story0" : "Story1",cgKey % 4);
        if (!sprite)
        {
            Debug.LogWarning("Missing story illustration " + cgKey);
            return;
        }
        bool firstCg = currentCgKey < 0;
        currentCgKey = cgKey;
        if (firstCg)
        {
            ApplyStoryBackgroundSprite(storyBackgroundA, sprite);
            storyBackgroundAGroup.alpha = 1f;
            storyBackgroundBGroup.alpha = 0f;
            showingBackgroundA = true;
            return;
        }

        if (cgFadeRoutine != null)
        {
            StopCoroutine(cgFadeRoutine);
        }

        Image incoming = showingBackgroundA ? storyBackgroundB : storyBackgroundA;
        CanvasGroup incomingGroup = showingBackgroundA ? storyBackgroundBGroup : storyBackgroundAGroup;
        CanvasGroup outgoingGroup = showingBackgroundA ? storyBackgroundAGroup : storyBackgroundBGroup;

        incoming.transform.SetAsLastSibling();
        outgoingGroup.alpha = 1f;
        ApplyStoryBackgroundSprite(incoming, sprite);
        incomingGroup.alpha = 0f;
        cgFadeRoutine = StartCoroutine(FadeStoryCg(incomingGroup, outgoingGroup));
        showingBackgroundA = !showingBackgroundA;
    }

    IEnumerator FadeStoryCg(CanvasGroup incoming, CanvasGroup outgoing)
    {
        const float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            incoming.alpha = t;

            yield return null;
        }

        incoming.alpha = 1f;
        outgoing.alpha = 0f;
    }

    void ApplyStoryBackgroundSprite(Image image, Sprite sprite)
    {
        if (image == null || sprite == null)
        {
            return;
        }

        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.preserveAspect = true;
        image.color = Color.white;

        var fitter = image.GetComponent<AspectRatioFitter>();
        if (fitter == null)
        {
            fitter = image.gameObject.AddComponent<AspectRatioFitter>();
        }

        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
    }

    Text CreateText(Transform parent, string name, string value, int size, TextAnchor anchor, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var text = obj.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size;
        text.alignment = anchor;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }

    Button CreateButton(Transform parent, string label, Color color, UnityEngine.Events.UnityAction onClick)
    {
        var obj = CreatePanel(parent, label + "Button", color);
        var button = obj.AddComponent<Button>();
        StickerMotion.Attach(button.transform);
        button.onClick.AddListener(onClick);
        SpaceGUIUtility.ApplySprite(obj.GetComponent<Image>(), SpaceGUIUtility.ButtonKey(label), color);
        var text = CreateText(obj.transform, "Text", label, 18, TextAnchor.MiddleCenter, Color.white);
        text.fontStyle = FontStyle.Bold;
        Anchor(text.rectTransform, 0f, 0f, 1f, 1f);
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

    static void AnchorWithOffsets(RectTransform rt, float minX, float minY, float maxX, float maxY, float left, float bottom, float right, float top)
    {
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(right, top);
    }
}
