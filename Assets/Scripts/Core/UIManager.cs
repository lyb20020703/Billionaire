using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public LogView MapLog { get; private set; }
    public LogView BattleLog { get; private set; }
    public LogView ShopLog { get; private set; }

    GameManager game;
    Font font;
    Canvas canvas;
    GameObject mapPanel;
    GameObject battlePanel;
    GameObject battleUIRoot;
    GameObject jewelryBattleBackground;
    GameObject jewelryBattleForeground;
    GameObject bossCharacterLayer;
    Image bossCharacterImage;
    Text bossCharacterText;
    GameObject shopPanel;
    GameObject eventPanel;
    GameObject buffPanel;
    GameObject endingPanel;
    Text lastSettlementText;
    RectTransform mapViewport;
    RectTransform mapPlatformRoot;
    RectTransform scrollingWorld;
    Transform backgroundLayer;
    Transform streetDecorLayer;
    Transform shopLayer;
    Transform mapForegroundLayer;
    Transform stepLayer;
    Transform eventNodeLayer;
    Transform roadLayer;
    RectTransform playerLayer;
    Transform mapRangeRoot;
    RectTransform playerMarker;
    MapPlayerWalkAnimator playerWalkAnimator;
    Text dayText;
    Text assetText;
    Text spendPowerText;
    Text iouText;
    Text defeatedBossText;
    Text buffText;
    Text positionText;
    Text tileTypeText;
    Text tileDescriptionText;
    Text tileShopText;
    Text lastDiceText;
    Text diceRemainingText;
    Text bossStatsText;
    Text battleProgressValueText;
    RectTransform playerAvatarRoot;
    GlossyProgressBar battleProgressBar;
    GlossyProgressBar spendPowerBar;
    Text spendPowerBattleText;
    Text playerBattleIouText;
    Text playerBattleRoundText;
    TextMeshProUGUI spendPowerStateText;
    RectTransform bossActionBubbleRoot;
    GameObject dayEndOverlay;
    CanvasGroup dayEndCanvasGroup;
    Text dayEndText;
    Text shopIouText;
    Text shopSettlementText;
    Transform handRoot;
    Transform battleActionRow;
    RectTransform spendPowerAnimationTarget;
    RectTransform progressAnimationTarget;
    SlotView[] slotViews;
    Transform buffRoot;
    Text endingText;
    Button enterShopButton;
    Button rollButton;
    Button endDayButton;
    Button startConsumeButton;
    bool mapButtonsLocked;
    RectTransform dicePointerPivot;
    RectTransform dicePointerImage;
    bool dicePointerSwinging;
    float dicePointerAngle;

    readonly string[] slotTitles = { "行动槽①", "行动槽②", "行动槽③", "道具槽" };
    const float MapCellWidth = 180f;
    const float MapPlayerScreenX = 320f;
    const float MapPlayerScreenY = 218f;
    const float MapWorldHeight = 390f;
    const float MapWorldWidth = 32000f;
    const int MapVisualLeftPaddingTiles = 6;
    const float MapRoadY = 194f;
    const float MapGroundY = 216f;
    const float MapNodeY = 234f;
    const float MapStepY = 156.1f;
    const float MapForegroundHeight = 330f;
    const float MapForegroundY = -91f;
    const float BattleCardWidth = 124f;
    const float BattleCardHeight = 186f;
    const float DicePointerMinAngle = -75f;
    const float DicePointerMaxAngle = 75f;
    const float DicePointerSwingSpeed = 0.55f;

    public void Init(GameManager gameManager)
    {
        game = gameManager;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        BuildRoot();
        CardTooltip.Ensure(canvas.transform);
        BuildMapPanel();
        BuildBattlePanel();
        BuildShopPanel();
        BuildEventPanel();
        BuildBuffPanel();
        BuildEndingPanel();
        BuildDayEndOverlay();
        ButtonTextStyle.ApplyAllButtonsInScene();
    }

    public void ShowMap()
    {
        SetPanels(mapPanel);
    }

    public void ShowBattle()
    {
        SetPanels(battlePanel);
    }

    public void ShowIOUShop()
    {
        SetPanels(shopPanel);
    }

    public void ShowRandomEvent()
    {
        SetPanels(eventPanel);
        BuildRandomEventChoices();
    }

    public void RefreshIOUShop()
    {
        shopIouText.text = $"当前欠条：{GameManager.Money(game.Player.iou)}";
    }

    public void SetIOUShopSettlement(string settlementSummary)
    {
        shopSettlementText.text = settlementSummary;
    }

    public void SetMapButtonsInteractable(bool interactable)
    {
        mapButtonsLocked = !interactable;
        if (!interactable)
        {
            dicePointerSwinging = false;
            if (dicePointerImage != null)
            {
                dicePointerImage.localRotation = Quaternion.Euler(0f, 0f, dicePointerAngle);
            }
        }
        else
        {
            dicePointerSwinging = game != null && game.Player.diceRemaining > 0;
        }

        if (rollButton != null)
        {
            rollButton.interactable = interactable && game.Player.diceRemaining > 0;
        }
        enterShopButton.interactable = false;
        endDayButton.interactable = false;
    }

    public System.Collections.IEnumerator PlayDayEndOverlay(string message)
    {
        dayEndText.text = message;
        dayEndOverlay.SetActive(true);
        dayEndCanvasGroup.alpha = 1f;
        yield return new WaitForSeconds(2f);

        float duration = 0.45f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            dayEndCanvasGroup.alpha = Mathf.Lerp(1f, 0f, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        dayEndCanvasGroup.alpha = 0f;
        dayEndOverlay.SetActive(false);
    }

    public void SetBattleInputInteractable(bool interactable)
    {
        if (startConsumeButton != null)
        {
            startConsumeButton.interactable = interactable;
        }
    }

    public bool IsStartConsumeButtonInteractable()
    {
        return startConsumeButton != null && startConsumeButton.interactable;
    }

    void Update()
    {
        UpdateDicePointerSwing();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (battlePanel != null && battlePanel.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            DebugRaycastUnderMouse();
        }
#endif
    }

    void UpdateDicePointerSwing()
    {
        if (!dicePointerSwinging || dicePointerPivot == null)
        {
            return;
        }

        float wave = (Mathf.Sin(Time.time * DicePointerSwingSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
        dicePointerAngle = Mathf.Lerp(DicePointerMinAngle, DicePointerMaxAngle, wave);
        if (dicePointerImage != null)
        {
            dicePointerImage.localRotation = Quaternion.Euler(0f, 0f, dicePointerAngle);
        }
    }

    public System.Collections.IEnumerator PlayBossActionAnimation(string moveName, string description, int damage)
    {
        var parent = bossActionBubbleRoot == null ? battleUIRoot.transform : bossActionBubbleRoot;
        var bubble = CreatePanel(parent, "BossActionBubble", new Color(0.78f, 0.20f, 0.35f, 0.92f));
        var rt = bubble.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(250f, 96f);
        rt.anchoredPosition = Vector2.zero;
        var group = bubble.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        var label = CreateText(bubble.transform, "Text", $"{moveName}\n{description}\n-{damage} 消费力", 17, TextAnchor.MiddleCenter, Color.white);
        label.fontStyle = FontStyle.Bold;
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(8, 8);
        label.rectTransform.offsetMax = new Vector2(-8, -8);

        Vector2 start = new Vector2(24f, -10f);
        Vector2 end = new Vector2(0f, 18f);
        float popTime = 0.20f;
        float elapsed = 0f;
        while (elapsed < popTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / popTime));
            rt.anchoredPosition = Vector2.Lerp(start, end, t);
            group.alpha = t;
            yield return null;
        }
        rt.anchoredPosition = end;
        group.alpha = 1f;
        yield return new WaitForSeconds(0.8f);

        elapsed = 0f;
        float fadeTime = 0.25f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(1f, 0f, Mathf.Clamp01(elapsed / fadeTime));
            rt.anchoredPosition = Vector2.Lerp(end, end + new Vector2(0f, 18f), Mathf.Clamp01(elapsed / fadeTime));
            yield return null;
        }

        Destroy(bubble);
    }

    public System.Collections.IEnumerator PlayCardResolveAnimation(CardData card, int slotIndex, long spendAmount, int energyAmount, string effectText = "")
    {
        if (card == null || battleUIRoot == null)
        {
            yield break;
        }

        Vector3 start = GetSlotWorldPosition(slotIndex);
        Vector3 target = energyAmount > 0 ? GetSpendPowerWorldPosition() : GetProgressWorldPosition();
        var cardObject = CreateFloatingCardVisual(card, "ResolveCard_" + card.cardName);
        var rt = cardObject.GetComponent<RectTransform>();
        var group = EnsureCanvasGroup(cardObject, false, false);
        rt.position = start;
        rt.sizeDelta = new Vector2(BattleCardWidth, BattleCardHeight);
        rt.localScale = Vector3.one;

        float duration = 0.34f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            rt.position = Vector3.Lerp(start, target, t);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 12f, t));
            yield return null;
        }

        yield return StampCard(rt);

        if (!string.IsNullOrEmpty(effectText))
        {
            SpawnFloatingText(effectText, rt.position + new Vector3(0f, 34f, 0f), new Color(1f, 0.92f, 0.34f));
        }

        if (spendAmount > 0)
        {
            StartCoroutine(ShakeProgressBar());
            SpawnFloatingText("+" + GameManager.Money(spendAmount), target + new Vector3(0f, 34f, 0f), new Color(1f, 0.72f, 0.34f));
        }
        else if (energyAmount > 0)
        {
            StartCoroutine(PulseSpendPowerBar());
            SpawnFloatingText("+" + energyAmount, target + new Vector3(0f, 34f, 0f), new Color(0.45f, 0.88f, 1f));
        }

        elapsed = 0f;
        float fadeDuration = 0.18f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            rt.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.8f, t);
            group.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        Destroy(cardObject);
        yield return new WaitForSeconds(0.15f);
    }

    public System.Collections.IEnumerator PlayToolEffectAnimation(CardData toolCard, int toolSlotIndex, int targetSlotIndex, string effectText)
    {
        if (toolCard == null || string.IsNullOrEmpty(effectText))
        {
            yield break;
        }

        Vector3 start = GetSlotWorldPosition(toolSlotIndex);
        Vector3 target = GetSlotWorldPosition(targetSlotIndex);
        var cardObject = CreateFloatingCardVisual(toolCard, "ToolEffectCard_" + toolCard.cardName);
        var rt = cardObject.GetComponent<RectTransform>();
        var group = EnsureCanvasGroup(cardObject, false, false);
        rt.position = start;
        rt.sizeDelta = new Vector2(112f, 168f);

        float duration = 0.28f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            rt.position = Vector3.Lerp(start, target, t);
            rt.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.92f, t);
            yield return null;
        }

        SpawnFloatingText(effectText, target + new Vector3(0f, 48f, 0f), new Color(1f, 0.94f, 0.25f));
        yield return new WaitForSeconds(0.14f);
        group.alpha = 0f;
        Destroy(cardObject);
    }

    public void UpdateBattleProgressVisual(long spent, long target)
    {
        if (target <= 0)
        {
            return;
        }

        battleProgressBar?.SetValue(spent, target);
        battleProgressValueText.text = $"{GameManager.Money(spent)} / {GameManager.Money(target)}";
        RefreshBattleSpendPower();
    }

    public void ClearBattleSlotVisual(int slotIndex)
    {
        if (slotViews == null || slotIndex < 0 || slotIndex >= slotViews.Length)
        {
            return;
        }

        slotViews[slotIndex]?.ClearCard();
    }

    public void ClearBattleSlotVisuals()
    {
        if (slotViews == null)
        {
            return;
        }

        foreach (var slot in slotViews)
        {
            slot?.ClearCard();
        }
    }

    public System.Collections.IEnumerator AnimatePlayerMove(int oldPosition, int newPosition)
    {
        if (scrollingWorld == null || playerMarker == null)
        {
            yield break;
        }

        const float moveDurationPerTile = 0.45f;
        const float pauseBetweenTiles = 0.10f;
        Vector2 playerBase = new Vector2(MapPlayerScreenX, MapPlayerScreenY);
        scrollingWorld.anchoredPosition = WorldPositionFor(oldPosition);
        playerMarker.anchoredPosition = playerBase;
        playerMarker.localScale = Vector3.one;
        playerWalkAnimator?.PlayWalk();

        int direction = newPosition >= oldPosition ? 1 : -1;
        int current = oldPosition;
        while (current != newPosition)
        {
            int next = current + direction;
            Vector2 start = WorldPositionFor(current);
            Vector2 end = WorldPositionFor(next);
            float elapsed = 0f;
            while (elapsed < moveDurationPerTile)
            {
                elapsed += Time.deltaTime;
                float rawT = Mathf.Clamp01(elapsed / moveDurationPerTile);
                float t = Mathf.SmoothStep(0f, 1f, rawT);
                scrollingWorld.anchoredPosition = Vector2.Lerp(start, end, t);

                float step = Mathf.Sin(rawT * Mathf.PI);
                float bob = step * 10f;
                float sway = Mathf.Sin(rawT * Mathf.PI * 2f) * 3f;
                playerMarker.anchoredPosition = playerBase + new Vector2(sway, bob);
                playerMarker.localScale = Vector3.one * (1f + step * 0.05f);
                yield return null;
            }

            scrollingWorld.anchoredPosition = end;
            playerMarker.anchoredPosition = playerBase;
            playerMarker.localScale = Vector3.one;
            current = next;

            if (current != newPosition)
            {
                yield return new WaitForSeconds(pauseBetweenTiles);
            }
        }

        scrollingWorld.anchoredPosition = WorldPositionFor(newPosition);
        playerMarker.anchoredPosition = playerBase;
        playerMarker.localScale = Vector3.one;
        playerWalkAnimator?.StopAtFirstFrame();
    }

    public void ShowBuffChoice(List<BuffData> choices)
    {
        SetPanels(buffPanel);
        ClearChildren(buffRoot);
        foreach (var buff in choices)
        {
            var button = CreateButton(buffRoot, buff.buffName + "\n" + buff.description, new Color(0.92f, 0.93f, 0.96f), () => game.AddBuff(buff));
            var image = button.GetComponent<Image>();
            image.color = Color.Lerp(buff.color, Color.white, 0.35f);
            SetSize(button.GetComponent<RectTransform>(), 300, 140);
        }
    }

    public void ShowEnding()
    {
        SetPanels(endingPanel);
        string rating;
        string description;
        string endingId;
        if (game.Player.balance > 50000000)
        {
            rating = "理性消费者";
            description = "你居然还剩这么多钱，负喵之路失败了。";
            endingId = EndingCollectionManager.RationalConsumer;
        }
        else if (game.Player.balance > 0)
        {
            rating = "普通败家人";
            description = "你花掉了很多钱，但还没真正踏入负债深渊。";
            endingId = EndingCollectionManager.NormalSpender;
        }
        else if (game.Player.balance > -10000000)
        {
            rating = "负债新秀";
            description = "你终于把资产花成了负数，这是负喵的第一步。";
            endingId = EndingCollectionManager.DebtRookie;
        }
        else if (game.Player.balance > -50000000)
        {
            rating = "败家大师";
            description = "你的消费能力已经超越普通富豪。";
            endingId = EndingCollectionManager.SpendingMaster;
        }
        else
        {
            rating = "亿万负喵";
            description = "你成功把财富变成了传说中的负债。";
            endingId = EndingCollectionManager.BillionaireDebtor;
        }

        EndingCollectionManager.UnlockEnding(endingId);
        endingText.text = $"7 天结束\n\n剩余资产：{GameManager.Money(game.Player.balance)}\n击败 Boss 数：{game.Player.defeatedBossCount}\n当前欠条：{GameManager.Money(game.Player.iou)}\n拥有 Buff 数：{game.Player.buffs.Count}\n\n最终评级：{rating}\n{description}";
    }

    public void ShowBattleFailure(string message)
    {
        BattleLog.Add(message);
        var overlay = CreatePanel(battlePanel.transform, "FailurePanel", new Color(0.08f, 0.09f, 0.11f, 0.92f));
        var rt = overlay.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.25f, 0.25f);
        rt.anchorMax = new Vector2(0.75f, 0.75f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        CreateText(overlay.transform, "FailureText", message, 28, TextAnchor.MiddleCenter, Color.white);
        var button = CreateButton(overlay.transform, "喵不买了", new Color(0.86f, 0.69f, 0.34f), () =>
        {
            Destroy(overlay);
            game.ReturnToMap();
        });
        var brt = button.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0.35f, 0.15f);
        brt.anchorMax = new Vector2(0.65f, 0.3f);
        brt.offsetMin = Vector2.zero;
        brt.offsetMax = Vector2.zero;
    }

    public void ShowSpendPowerInsufficientPopup()
    {
        SetPanels(mapPanel);
        var overlay = CreatePanel(mapPanel.transform, "SpendPowerInsufficientPopup", new Color(0.08f, 0.09f, 0.12f, 0.94f));
        overlay.transform.SetAsLastSibling();
        var rt = overlay.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.30f, 0.30f);
        rt.anchorMax = new Vector2(0.70f, 0.70f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var title = CreateText(overlay.transform, "Title", "消费力不足", 30, TextAnchor.MiddleCenter, Color.white);
        title.fontStyle = FontStyle.Bold;
        Anchor(title.rectTransform, 0.08f, 0.70f, 0.92f, 0.90f);

        var body = CreateText(overlay.transform, "Body", "您的消费力太低，\n已经失去了购物欲望。\n\n无法进入店铺消费。", 22, TextAnchor.MiddleCenter, new Color(0.92f, 0.94f, 1f));
        Anchor(body.rectTransform, 0.08f, 0.30f, 0.92f, 0.68f);

        var button = CreateButton(overlay.transform, "知道了", new Color(0.86f, 0.69f, 0.34f), () =>
        {
            Destroy(overlay);
            MapLog.Add("消费力不足，无法进入店铺。请寻找休息格或事件恢复消费力。");
            game.Map.CompleteTileResolution();
        });
        var brt = button.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0.36f, 0.12f);
        brt.anchorMax = new Vector2(0.64f, 0.26f);
        brt.offsetMin = Vector2.zero;
        brt.offsetMax = Vector2.zero;
    }

    public void RefreshMap()
    {
        TileType tile = game.Map.GetCurrentTileType();
        dayText.text = $"DAY\n{game.Player.day} / 7";
        assetText.text = $"账户余额\n{GameManager.Money(game.Player.balance)}";
        spendPowerText.text = $"消费力\n{game.Player.currentSpendPower} / {PlayerState.MaxSpendPower}";
        iouText.text = $"欠条\n{GameManager.Money(game.Player.iou)}";
        defeatedBossText.text = $"击败 Boss\n{game.Player.defeatedBossCount}";
        buffText.text = $"Buff\n{game.Player.buffs.Count}";
        positionText.text = $"位置 {game.Player.mapPosition}";
        tileTypeText.text = tile.ToString();
        tileDescriptionText.text = game.Map.GetCurrentTileDescription();
        tileShopText.text = "";
        lastDiceText.text = game.Player.lastDiceRoll <= 0 ? "点数：-" : $"点数：{game.Player.lastDiceRoll}";
        diceRemainingText.text = $"剩余：{game.Player.diceRemaining}";

        lastSettlementText.text = string.IsNullOrEmpty(game.Player.lastDaySettlement) ? "" : game.Player.lastDaySettlement;
        BuildMapVisual(game.Player.mapPosition);
        if (!mapButtonsLocked)
        {
            dicePointerSwinging = game.Player.diceRemaining > 0;
            if (rollButton != null)
            {
                rollButton.interactable = game.Player.diceRemaining > 0;
            }
            enterShopButton.interactable = false;
            endDayButton.interactable = false;
        }
    }

    public void RefreshBattle(BattleRuntime runtime, CardData selectedCard)
    {
        SetJewelryBattleBackgroundVisible(true);
        battleUIRoot.transform.SetAsLastSibling();

        string statusHint = runtime.battleSpent >= runtime.boss.hpTarget
            ? "Boss 已被击败，即将结算胜利。"
            : "消费卡和消费力卡共用行动槽。你要选择继续花钱，还是先恢复消费力。";
        if (playerBattleIouText != null)
        {
            playerBattleIouText.text = $"欠条：{GameManager.Money(runtime.boss.rewardIOU)}";
        }
        if (playerBattleRoundText != null)
        {
            playerBattleRoundText.text = $"回合：{runtime.currentRound}";
        }
        battleProgressValueText.text = $"{GameManager.Money(runtime.battleSpent)} / {GameManager.Money(runtime.boss.hpTarget)}";
        RefreshBattleSpendPower();
        RefreshBossCharacter(runtime.boss, statusHint);
        battleProgressBar?.SetValue(runtime.battleSpent, runtime.boss.hpTarget);

        ClearChildren(handRoot);
        handRoot.SetAsLastSibling();
        battleActionRow?.SetAsLastSibling();
        Debug.Log($"RefreshBattle hand UI: handCount={runtime.hand.Count}, handRootActive={handRoot.gameObject.activeInHierarchy}");
        for (int i = 0; i < runtime.hand.Count; i++)
        {
            int index = i;
            var cardObject = CreateHandCardObject(handRoot, "Card_" + i, CardDisplayColor(runtime.hand[i]));
            var rt = cardObject.GetComponent<RectTransform>();
            SetSize(rt, BattleCardWidth, BattleCardHeight);
            EnsureCanvasGroup(cardObject, true, true);
            var view = cardObject.AddComponent<CardView>();
            view.Setup(runtime.hand[i], null);
            view.ConfigureDrag(CardViewSource.Hand, index, ResolveCardDragPosition, DropDraggedCard, RelayoutHandCards);
            Debug.Log($"RefreshBattle created hand card: index={i}, name={runtime.hand[i].cardName}, hasCanvasGroup={cardObject.TryGetComponent<CanvasGroup>(out _)}");
        }
        LayoutHandCardsCurved(runtime.hand.Count);

        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].SetCard(runtime.slots[i], slotTitles[i]);
        }

    }

    void RefreshBattleSpendPower()
    {
        spendPowerBar?.SetValue(game.Player.currentSpendPower, PlayerState.MaxSpendPower);

        if (spendPowerBattleText != null)
        {
            spendPowerBattleText.text = $"{game.Player.currentSpendPower} / {PlayerState.MaxSpendPower}";
        }

        if (spendPowerStateText != null)
        {
            spendPowerStateText.text = SpendPowerStateLabel(game.Player.currentSpendPower);
            spendPowerStateText.color = SpendPowerStateColor(game.Player.currentSpendPower);
        }
    }

    void LayoutHandCardsCurved(int count)
    {
        if (handRoot == null || count <= 0)
        {
            return;
        }

        float cardWidth = BattleCardWidth;
        float cardHeight = BattleCardHeight;
        float spacing = count > 1 ? Mathf.Min(140f, 900f / (count - 1)) : 0f;
        float center = (count - 1) * 0.5f;
        for (int i = 0; i < count; i++)
        {
            var child = handRoot.GetChild(i);
            var rt = child.GetComponent<RectTransform>();
            if (rt == null)
            {
                continue;
            }

            float offset = i - center;
            float normalized = count <= 1 ? 0f : offset / center;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(cardWidth, cardHeight);
            float x = offset * spacing;
            float y = 64f + (1f - Mathf.Abs(normalized)) * 44f;
            rt.anchoredPosition = new Vector2(x, y);
            rt.localRotation = Quaternion.Euler(0f, 0f, normalized * 13f);
            rt.localScale = Vector3.one;
        }
    }

    void RelayoutHandCards()
    {
        LayoutHandCardsCurved(handRoot == null ? 0 : handRoot.childCount);
    }

    Vector2 ResolveCardDragPosition(CardView view, Vector2 pointerPosition)
    {
        ClearSlotHighlights();
        var slot = FindNearestSlot(pointerPosition, view.Data, true);
        if (slot == null)
        {
            return pointerPosition;
        }

        slot.SetHighlight(true);
        return Vector2.Lerp(pointerPosition, slot.transform.position, 0.2f);
    }

    bool DropDraggedCard(CardView view, PointerEventData eventData)
    {
        ClearSlotHighlights();
        if (view.Source != CardViewSource.Hand)
        {
            return false;
        }

        var slot = FindNearestSlot(eventData.position, view.Data, false);
        if (slot == null)
        {
            Debug.Log("PlaceCard failed: no slot in drop radius");
            BattleLog.Add("卡牌没有放到槽位，已返回手牌。");
            return false;
        }

        return game.Battle.TryPlaceCardInSlot(view.Data, slot.SlotIndex);
    }

    SlotView FindNearestSlot(Vector2 pointerPosition, CardData card, bool legalOnly)
    {
        SlotView nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (var slot in slotViews)
        {
            if (slot == null)
            {
                continue;
            }
            if (legalOnly && !game.Battle.CanDropCardOnSlot(card, slot.SlotIndex))
            {
                continue;
            }
            if (!slot.IsPointerInsideDropRadius(pointerPosition, out float distance))
            {
                continue;
            }
            if (distance < nearestDistance)
            {
                nearest = slot;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    void ClearSlotHighlights()
    {
        if (slotViews == null)
        {
            return;
        }

        foreach (var slot in slotViews)
        {
            slot?.SetHighlight(false);
        }
    }

    void OnStartConsumeButtonClicked()
    {
        Debug.Log("StartConsumeButton clicked");
        Debug.Log($"CanResolve: buttonInteractable={IsStartConsumeButtonInteractable()}");
        game.Battle.ResolveRound();
    }

    void OnReturnMapButtonClicked()
    {
        Debug.Log("ReturnMapButton clicked");
        game.ReturnToMap();
    }

    void DebugRaycastUnderMouse()
    {
        if (canvas == null || EventSystem.current == null)
        {
            return;
        }

        var raycaster = canvas.GetComponent<GraphicRaycaster>();
        if (raycaster == null)
        {
            return;
        }

        var data = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };
        var results = new List<RaycastResult>();
        raycaster.Raycast(data, results);
        if (results.Count == 0)
        {
            Debug.Log("Raycast hit: none");
            return;
        }

        foreach (var result in results)
        {
            Debug.Log("Raycast hit: " + result.gameObject.name);
        }
    }

    string PowerStateShort(float spendPowerMultiplier)
    {
        if (spendPowerMultiplier >= 1f)
        {
            return "旺盛";
        }

        return spendPowerMultiplier >= 0.7f ? "低迷" : "崩溃";
    }

    string SpendPowerStateLabel(int spendPower)
    {
        if (spendPower > 100)
        {
            return "旺盛";
        }

        if (spendPower > 50)
        {
            return "正常";
        }

        if (spendPower > 25)
        {
            return "疲惫";
        }

        return "透支";
    }

    Color SpendPowerStateColor(int spendPower)
    {
        if (spendPower > 100)
        {
            return new Color32(0x5F, 0xD3, 0x7A, 0xFF);
        }

        if (spendPower > 50)
        {
            return new Color32(0x5A, 0xA9, 0xFF, 0xFF);
        }

        if (spendPower > 25)
        {
            return new Color32(0xFF, 0xB3, 0x47, 0xFF);
        }

        return new Color32(0xFF, 0x6B, 0x6B, 0xFF);
    }

    void BuildRoot()
    {
        var canvasObject = new GameObject("MVP Canvas");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<GraphicRaycaster>();
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
    }

    Color CardDisplayColor(CardData card)
    {
        if (card.isTemporary)
        {
            return new Color(0.64f, 0.42f, 0.92f);
        }
        switch (card.cardType)
        {
            case CardType.SpendCard:
                return new Color(0.86f, 0.30f, 0.28f);
            case CardType.EnergyCard:
                return new Color(0.30f, 0.58f, 0.90f);
            case CardType.ToolCard:
                return new Color(0.35f, 0.72f, 0.42f);
            case CardType.CurseCard:
                return new Color(0.43f, 0.43f, 0.46f);
            default:
                return card.color;
        }
    }

    void BuildMapPanel()
    {
        mapPanel = CreateFullPanel("MapPanel", new Color(1f, 1f, 1f, 0f));
        mapPanel.GetComponent<Image>().raycastTarget = false;
        CreateMapSkyBackground(mapPanel.transform);
        CreateTopStatusBar();
        CreateMapArea();
        CreateTileInfoCard();
        CreateBottomActionArea();
    }

    void CreateTopStatusBar()
    {
        var bar = CreatePanel(mapPanel.transform, "TopStatusBar", new Color(0, 0, 0, 0));
        Anchor(bar.GetComponent<RectTransform>(), 0.025f, 0.865f, 0.975f, 0.975f);
        var layout = bar.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 10;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        // Future art hook: TopStatusBar icons can be added inside these card panels.
        dayText = CreateStatusCard(bar.transform, "DayStatusCard");
        assetText = CreateStatusCard(bar.transform, "AssetStatusCard");
        spendPowerText = CreateStatusCard(bar.transform, "SpendPowerStatusCard");
        iouText = CreateStatusCard(bar.transform, "IOUStatusCard");
        defeatedBossText = CreateStatusCard(bar.transform, "DefeatedBossStatusCard");
        buffText = CreateStatusCard(bar.transform, "BuffStatusCard");
    }

    Text CreateStatusCard(Transform parent, string name)
    {
        var card = CreatePanel(parent, name, new Color(0.14f, 0.16f, 0.20f, 0.92f));
        var text = CreateText(card.transform, "Text", "", 16, TextAnchor.MiddleCenter, Color.white);
        text.fontStyle = FontStyle.Bold;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(6, 4);
        text.rectTransform.offsetMax = new Vector2(-6, -4);
        return text;
    }

    void CreateMapArea()
    {
        var mapArea = CreatePanel(mapPanel.transform, "MapViewport", new Color(1f, 1f, 1f, 0f));
        mapViewport = mapArea.GetComponent<RectTransform>();
        Anchor(mapViewport, 0f, 0f, 1f, 0.855f);
        mapArea.AddComponent<RectMask2D>();
        mapArea.GetComponent<Image>().raycastTarget = false;

        scrollingWorld = CreatePanel(mapArea.transform, "ScrollingWorld", new Color(0, 0, 0, 0)).GetComponent<RectTransform>();
        scrollingWorld.anchorMin = new Vector2(0f, 0f);
        scrollingWorld.anchorMax = new Vector2(0f, 0f);
        scrollingWorld.pivot = new Vector2(0f, 0f);
        scrollingWorld.sizeDelta = new Vector2(MapWorldWidth, MapWorldHeight);
        scrollingWorld.anchoredPosition = Vector2.zero;
        mapPlatformRoot = scrollingWorld;
        mapRangeRoot = scrollingWorld;

        backgroundLayer = CreateMapLayer(scrollingWorld, "BackgroundLayer");
        mapForegroundLayer = CreateMapLayer(scrollingWorld, "MapForegroundLayer");
        streetDecorLayer = CreateMapLayer(scrollingWorld, "StreetDecorLayer");
        shopLayer = CreateMapLayer(scrollingWorld, "ShopLayer");
        roadLayer = CreateMapLayer(scrollingWorld, "RoadLayer");
        stepLayer = CreateMapLayer(scrollingWorld, "StepLayer");
        eventNodeLayer = CreateMapLayer(scrollingWorld, "EventNodeLayer");

        playerLayer = CreatePanel(mapArea.transform, "PlayerLayer", new Color(0, 0, 0, 0)).GetComponent<RectTransform>();
        Anchor(playerLayer, 0f, 0f, 1f, 1f);
        playerLayer.GetComponent<Image>().raycastTarget = false;

        playerMarker = CreatePanel(playerLayer, "PlayerAvatar", new Color(1f, 0.96f, 0.90f)).GetComponent<RectTransform>();
        playerMarker.anchorMin = new Vector2(0f, 0f);
        playerMarker.anchorMax = new Vector2(0f, 0f);
        playerMarker.pivot = new Vector2(0.5f, 0.5f);
        playerMarker.sizeDelta = new Vector2(96f, 112f);
        playerMarker.anchoredPosition = new Vector2(MapPlayerScreenX, MapPlayerScreenY);
        var playerImage = playerMarker.GetComponent<Image>();
        playerImage.color = Color.white;
        playerImage.preserveAspect = true;
        playerImage.raycastTarget = false;
        var playerAnimator = playerMarker.gameObject.AddComponent<Animator>();
        playerAnimator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("MapPlayerWalk/WhiteBubbleMap");
        playerAnimator.enabled = false;
        var markerLabel = CreateText(playerMarker, "MarkerLabel", "白\n泡", 18, TextAnchor.MiddleCenter, new Color(0.38f, 0.18f, 0.24f));
        markerLabel.fontStyle = FontStyle.Bold;
        markerLabel.rectTransform.anchorMin = Vector2.zero;
        markerLabel.rectTransform.anchorMax = Vector2.one;
        markerLabel.rectTransform.offsetMin = Vector2.zero;
        markerLabel.rectTransform.offsetMax = Vector2.zero;
        playerWalkAnimator = playerMarker.gameObject.AddComponent<MapPlayerWalkAnimator>();
        playerWalkAnimator.Setup(playerImage, "MapPlayerWalk/walk", 5);
        markerLabel.gameObject.SetActive(!playerWalkAnimator.HasFrames);

        positionText = CreateText(mapArea.transform, "PositionText", "", 16, TextAnchor.UpperLeft, new Color(0.93f, 0.90f, 0.78f));
        Anchor(positionText.rectTransform, 0.025f, 0.86f, 0.32f, 0.96f);
    }

    void CreateMapSkyBackground(Transform parent)
    {
        var skyObject = new GameObject("SkyBackground");
        skyObject.transform.SetParent(parent, false);
        var rt = skyObject.AddComponent<RectTransform>();
        Anchor(rt, 0f, 0f, 1f, 1f);

        var image = skyObject.AddComponent<Image>();
        image.raycastTarget = false;
        image.color = Color.white;
        image.preserveAspect = true;

        var sprite = LoadMapBackgroundSprite("sky");
        if (sprite != null)
        {
            image.sprite = sprite;
            image.type = Image.Type.Simple;

            var fitter = skyObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
        }
        else
        {
            image.color = new Color(0.58f, 0.78f, 0.96f);
            Debug.LogWarning("Missing map sky background: sky");
        }

        skyObject.transform.SetAsFirstSibling();
    }

    Transform CreateMapLayer(RectTransform parent, string name)
    {
        var layer = CreatePanel(parent, name, new Color(0, 0, 0, 0)).GetComponent<RectTransform>();
        layer.anchorMin = Vector2.zero;
        layer.anchorMax = Vector2.one;
        layer.offsetMin = Vector2.zero;
        layer.offsetMax = Vector2.zero;
        layer.GetComponent<Image>().raycastTarget = false;
        return layer;
    }

    void CreateTileInfoCard()
    {
        // Future art hook: TileInfoCard background can become a formal event/shop card frame.
        var card = CreatePanel(mapPanel.transform, "TileInfoCard", new Color(0.15f, 0.17f, 0.22f, 0.96f));
        card.SetActive(false);
        Anchor(card.GetComponent<RectTransform>(), 0.745f, 0.35f, 0.975f, 0.82f);
        tileTypeText = CreateText(card.transform, "TileTypeText", "", 32, TextAnchor.MiddleCenter, Color.white);
        tileTypeText.fontStyle = FontStyle.Bold;
        Anchor(tileTypeText.rectTransform, 0.08f, 0.66f, 0.92f, 0.90f);
        tileDescriptionText = CreateText(card.transform, "TileDescriptionText", "", 18, TextAnchor.UpperCenter, new Color(0.82f, 0.86f, 0.92f));
        Anchor(tileDescriptionText.rectTransform, 0.08f, 0.28f, 0.92f, 0.62f);
        tileShopText = CreateText(card.transform, "TileShopText", "", 18, TextAnchor.MiddleCenter, new Color(1f, 0.86f, 0.45f));
        Anchor(tileShopText.rectTransform, 0.08f, 0.10f, 0.92f, 0.24f);
        tileShopText.gameObject.SetActive(false);
    }

    void CreateBottomActionArea()
    {
        var bottom = CreatePanel(mapPanel.transform, "BottomActionArea", new Color(0, 0, 0, 0));
        Anchor(bottom.GetComponent<RectTransform>(), 0f, 0f, 1f, 0.38f);

        CreateHiddenMapLog(bottom.transform);
        CreateDicePanel(bottom.transform);

        lastSettlementText = CreateText(mapPanel.transform, "SettlementText", "", 16, TextAnchor.MiddleCenter, new Color(1f, 0.84f, 0.40f));
        Anchor(lastSettlementText.rectTransform, 0.28f, 0.305f, 0.72f, 0.345f);
    }

    void CreateHiddenMapLog(Transform parent)
    {
        var logText = CreateText(parent, "HiddenMapLog", "", 1, TextAnchor.UpperLeft, new Color(1f, 1f, 1f, 0f));
        logText.raycastTarget = false;
        Anchor(logText.rectTransform, 0f, 0f, 0f, 0f);
        logText.gameObject.SetActive(false);
        MapLog = new LogView(logText, 3);
    }

    void CreateDicePanel(Transform parent)
    {
        var dicePanel = CreatePanel(parent, "DiceWheelPanel", new Color(1f, 1f, 1f, 0f));
        var diceRt = dicePanel.GetComponent<RectTransform>();
        diceRt.anchorMin = new Vector2(0.5f, 0f);
        diceRt.anchorMax = new Vector2(0.5f, 0f);
        diceRt.pivot = new Vector2(0.5f, 0f);
        diceRt.sizeDelta = new Vector2(620f, 236f);
        diceRt.anchoredPosition = Vector2.zero;
        dicePanel.GetComponent<Image>().raycastTarget = false;

        var wheel = CreatePanel(dicePanel.transform, "DiceImage", new Color(1f, 1f, 1f, 0f));
        var wheelImage = wheel.GetComponent<Image>();
        wheelImage.sprite = LoadMapBackgroundSprite("dice");
        wheelImage.color = wheelImage.sprite == null ? new Color(0.94f, 0.76f, 0.32f, 0.92f) : Color.white;
        wheelImage.preserveAspect = true;
        wheelImage.raycastTarget = true;
        rollButton = wheel.AddComponent<Button>();
        rollButton.transition = Selectable.Transition.None;
        rollButton.onClick.AddListener(OnDiceWheelClicked);
        var wheelRt = wheel.GetComponent<RectTransform>();
        wheelRt.anchorMin = new Vector2(0.5f, 0f);
        wheelRt.anchorMax = new Vector2(0.5f, 0f);
        wheelRt.pivot = new Vector2(0.5f, 0f);
        float diceWidth = 391.3735f;
        float diceHeight = diceWidth;
        if (wheelImage.sprite != null)
        {
            diceHeight = diceWidth * wheelImage.sprite.rect.height / Mathf.Max(1f, wheelImage.sprite.rect.width);
        }
        wheelRt.sizeDelta = new Vector2(diceWidth, diceHeight);
        wheelRt.anchoredPosition = new Vector2(0f, -32f);

        dicePointerPivot = CreatePanel(dicePanel.transform, "DicePointer", new Color(1f, 1f, 1f, 0f)).GetComponent<RectTransform>();
        dicePointerPivot.anchorMin = new Vector2(0.5f, 0f);
        dicePointerPivot.anchorMax = new Vector2(0.5f, 0f);
        dicePointerPivot.pivot = new Vector2(0.5f, 0.5f);
        dicePointerPivot.sizeDelta = Vector2.zero;
        dicePointerPivot.anchoredPosition = new Vector2(0f, diceHeight * 0.5f - 32f);
        dicePointerPivot.GetComponent<Image>().raycastTarget = false;

        var pointerImageObject = new GameObject("DicePointerImage");
        pointerImageObject.transform.SetParent(dicePointerPivot, false);
        var pointerImage = pointerImageObject.AddComponent<Image>();
        pointerImage.sprite = CreateDicePointerSprite();
        pointerImage.color = new Color(0.40f, 0.05f, 0.01f, 1f);
        pointerImage.raycastTarget = false;
        dicePointerImage = pointerImageObject.GetComponent<RectTransform>();
        dicePointerImage.anchorMin = new Vector2(0.5f, 0.5f);
        dicePointerImage.anchorMax = new Vector2(0.5f, 0.5f);
        dicePointerImage.pivot = new Vector2(0.5f, 0f);
        dicePointerImage.sizeDelta = new Vector2(24f, 228f);
        dicePointerImage.anchoredPosition = new Vector2(0f, -100f);
        dicePointerImage.localRotation = Quaternion.identity;
        dicePointerImage.localScale = new Vector3(1f, 0.7749f, 1f);
        dicePointerAngle = 0f;
        dicePointerPivot.localRotation = Quaternion.identity;

        lastDiceText = CreateText(dicePanel.transform, "LastDiceText", "", 17, TextAnchor.MiddleCenter, Color.white);
        Anchor(lastDiceText.rectTransform, 0.00f, 0.08f, 0.20f, 0.22f);
        diceRemainingText = CreateText(dicePanel.transform, "DiceRemainingText", "", 17, TextAnchor.MiddleCenter, Color.white);
        Anchor(diceRemainingText.rectTransform, 0.80f, 0.08f, 1.00f, 0.22f);

        enterShopButton = CreateButton(dicePanel.transform, "触发当前格子", new Color(0.92f, 0.62f, 0.36f), () => game.Map.TriggerCurrentTile());
        endDayButton = CreateButton(dicePanel.transform, "结束当天", new Color(0.58f, 0.72f, 0.42f), () => game.Day.EndDay());
        enterShopButton.gameObject.SetActive(false);
        endDayButton.gameObject.SetActive(false);
    }

    void OnDiceWheelClicked()
    {
        if (game == null || mapButtonsLocked || game.Player.diceRemaining <= 0 || !dicePointerSwinging)
        {
            return;
        }

        dicePointerSwinging = false;
        int roll = DiceRollFromPointerAngle(dicePointerAngle);
        game.Player.lastDiceRoll = roll;
        if (lastDiceText != null)
        {
            lastDiceText.text = $"点数：{roll}";
        }
        game.Map.RollDiceWithValue(roll);
    }

    int DiceRollFromPointerAngle(float angle)
    {
        float normalized = Mathf.InverseLerp(DicePointerMaxAngle, DicePointerMinAngle, angle);
        return Mathf.Clamp(Mathf.FloorToInt(normalized * 6f) + 1, 1, 6);
    }

    void SetButtonText(Button button, string label)
    {
        if (button == null)
        {
            return;
        }

        var text = button.GetComponentInChildren<Text>(true);
        if (text != null)
        {
            text.text = label;
        }

        var tmp = button.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            tmp.text = label;
        }
    }

    Sprite CreateDicePointerSprite()
    {
        const int width = 32;
        const int height = 96;
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.name = "GeneratedDicePointer";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        var clear = new Color(0f, 0f, 0f, 0f);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                texture.SetPixel(x, y, clear);
            }
        }

        for (int y = 0; y < height; y++)
        {
            float t = y / (float)(height - 1);
            float halfWidth = Mathf.Lerp(width * 0.30f, 1.5f, t);
            float center = (width - 1) * 0.5f;
            for (int x = 0; x < width; x++)
            {
                if (Mathf.Abs(x - center) <= halfWidth)
                {
                    texture.SetPixel(x, y, Color.white);
                }
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0f), 100f);
    }

    void CreateLogPanel(Transform parent)
    {
        var logPanel = CreatePanel(parent, "LogPanel", new Color(0.12f, 0.13f, 0.16f, 0.92f));
        Anchor(logPanel.GetComponent<RectTransform>(), 0.00f, 0.05f, 0.34f, 0.95f);
        var title = CreateText(logPanel.transform, "Title", "最近记录", 18, TextAnchor.MiddleLeft, Color.white);
        title.fontStyle = FontStyle.Bold;
        Anchor(title.rectTransform, 0.06f, 0.75f, 0.94f, 0.96f);
        var logText = CreateText(logPanel.transform, "MapLog", "", 14, TextAnchor.UpperLeft, new Color(0.82f, 0.86f, 0.90f));
        Anchor(logText.rectTransform, 0.06f, 0.08f, 0.94f, 0.75f);
        MapLog = new LogView(logText, 3);
    }

    void BuildBattlePanel()
    {
        battlePanel = CreateFullPanel("BattlePanel", new Color(0.11f, 0.11f, 0.13f));
        CreateJewelryBattleBackgroundLayers();

        battleUIRoot = CreatePanel(battlePanel.transform, "BattleUIRoot", new Color(0, 0, 0, 0));
        Anchor(battleUIRoot.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);
        var battleRoot = battleUIRoot.transform;

        CreateBattlePlayerAvatar(battleRoot);

        var progressBack = CreateGlossyProgressBar(
            battleRoot,
            "SpendProgressBar",
            new Color(0.44f, 0.17f, 0.04f),
            new Color(0.18f, 0.07f, 0.015f),
            new Color(1.00f, 0.49f, 0.02f),
            new Color(1.00f, 0.78f, 0.12f),
            new Color(1.00f, 0.73f, 0.25f));
        progressAnimationTarget = progressBack.GetComponent<RectTransform>();
        Anchor(progressBack.GetComponent<RectTransform>(), 0.035f, 0.846f, 0.965f, 0.884f);
        progressAnimationTarget.offsetMin += new Vector2(0f, 20f);
        progressAnimationTarget.offsetMax += new Vector2(0f, 20f);
        battleProgressBar = progressBack.GetComponent<GlossyProgressBar>();
        battleProgressValueText = CreateText(battleRoot, "SpendProgressValueText", "", 16, TextAnchor.MiddleCenter, Color.white);
        battleProgressValueText.fontStyle = FontStyle.Bold;
        battleProgressBar.valueText = battleProgressValueText;
        Anchor(battleProgressValueText.rectTransform, 0.035f, 0.818f, 0.965f, 0.842f);

        var battlefield = CreatePanel(battleRoot, "Battlefield", new Color(0, 0, 0, 0));
        var battlefieldRect = battlefield.GetComponent<RectTransform>();
        Anchor(battlefieldRect, 0.24f, 0.24f, 0.78f, 0.70f);
        battlefieldRect.offsetMin = new Vector2(0f, -18f);
        battlefieldRect.offsetMax = new Vector2(0f, -18f);
        battlefieldRect.pivot = new Vector2(0.5f, 0.5f);
        battlefieldRect.localRotation = Quaternion.identity;
        battlefieldRect.localScale = Vector3.one;

        handRoot = CreatePanel(battleRoot, "HandRoot", new Color(0.18f, 0.19f, 0.22f, 0.88f)).transform;
        handRoot.GetComponent<Image>().color = new Color(0, 0, 0, 0);
        handRoot.GetComponent<Image>().raycastTarget = false;
        Anchor(handRoot.GetComponent<RectTransform>(), 0.12f, -0.02f, 0.88f, 0.27f);

        var slotRoot = CreatePanel(battlefield.transform, "SlotRoot", new Color(0, 0, 0, 0)).transform;
        Anchor(slotRoot.GetComponent<RectTransform>(), 0.02f, 0.16f, 0.98f, 0.74f);
        var slotLayout = slotRoot.gameObject.AddComponent<HorizontalLayoutGroup>();
        slotLayout.spacing = 10;
        slotLayout.childForceExpandWidth = false;
        slotLayout.childForceExpandHeight = false;
        slotLayout.childControlWidth = true;
        slotLayout.childControlHeight = true;
        slotLayout.childAlignment = TextAnchor.MiddleCenter;
        slotViews = new SlotView[4];
        for (int i = 0; i < slotViews.Length; i++)
        {
            int slotIndex = i;
            var slotColor = i == 3 ? new Color(0.20f, 0.72f, 0.34f, 0.42f) : new Color(1f, 0.42f, 0.68f, 0.42f);
            var slotObject = CreatePanel(slotRoot, "Slot_" + i, slotColor);
            var slotLayoutElement = slotObject.AddComponent<LayoutElement>();
            slotLayoutElement.preferredWidth = BattleCardWidth;
            slotLayoutElement.preferredHeight = BattleCardHeight;
            slotViews[i] = slotObject.AddComponent<SlotView>();
            slotViews[i].Setup(slotIndex, slotTitles[i], index => game.Battle.ClickSlot(index));
        }

        var actionRow = CreatePanel(battleRoot, "ActionRow", new Color(0, 0, 0, 0));
        battleActionRow = actionRow.transform;
        Anchor(actionRow.GetComponent<RectTransform>(), 0.82f, 0.34f, 0.965f, 0.56f);
        var actionLayout = actionRow.AddComponent<VerticalLayoutGroup>();
        actionLayout.spacing = 28;
        actionLayout.childForceExpandWidth = true;
        actionLayout.childForceExpandHeight = true;
        startConsumeButton = CreateButton(actionRow.transform, "开始消费", new Color(0.92f, 0.55f, 0.32f), OnStartConsumeButtonClicked);
        CreateButton(actionRow.transform, "喵不买了", new Color(0.45f, 0.55f, 0.66f), OnReturnMapButtonClicked);

        var logText = CreateText(battleRoot, "BattleLog", "", 15, TextAnchor.UpperLeft, Color.white);
        Anchor(logText.rectTransform, 0.24f, 0.255f, 0.76f, 0.285f);
        logText.gameObject.SetActive(false);
        BattleLog = new LogView(logText, 10);
    }

    void CreateBattlePlayerAvatar(Transform battleRoot)
    {
        var root = CreatePanel(battleRoot, "PlayerBattleStatusPanel", Color.white);
        playerAvatarRoot = root.GetComponent<RectTransform>();
        Anchor(playerAvatarRoot, 0.026f, 0.045f, 0.335f, 0.245f);
        var panelImage = root.GetComponent<Image>();
        panelImage.sprite = LoadSprite("UI/Player/avatar-frame");
        panelImage.preserveAspect = true;
        panelImage.raycastTarget = false;

        var avatarObject = CreatePanel(root.transform, "PlayerAvatarImage", new Color(1f, 1f, 1f, 0.90f));
        var avatarImage = avatarObject.GetComponent<Image>();
        avatarImage.raycastTarget = false;
        var avatarRt = avatarObject.GetComponent<RectTransform>();
        avatarRt.anchorMin = new Vector2(0.17f, 0.50f);
        avatarRt.anchorMax = new Vector2(0.17f, 0.50f);
        avatarRt.pivot = new Vector2(0.5f, 0.5f);
        avatarRt.sizeDelta = new Vector2(72f, 72f);
        avatarRt.anchoredPosition = Vector2.zero;

        var avatarLabel = CreateText(avatarObject.transform, "PlayerAvatarPlaceholderText", "喵", 30, TextAnchor.MiddleCenter, new Color(0.88f, 0.58f, 0.75f));
        avatarLabel.fontStyle = FontStyle.Bold;
        avatarLabel.raycastTarget = false;
        Anchor(avatarLabel.rectTransform, 0f, 0f, 1f, 1f);

        var barBack = CreateGlossyProgressBar(
            root.transform,
            "SpendPowerBar",
            new Color(0.04f, 0.17f, 0.34f),
            new Color(0.015f, 0.045f, 0.16f),
            new Color(0.08f, 0.68f, 1.00f),
            new Color(0.38f, 1.00f, 0.86f),
            new Color(0.55f, 0.92f, 1.00f));
        spendPowerBar = barBack.GetComponent<GlossyProgressBar>();
        var barBackRt = barBack.GetComponent<RectTransform>();
        Anchor(barBackRt, 0.38f, 0.60f, 0.91f, 0.75f);
        spendPowerAnimationTarget = barBackRt;

        spendPowerBattleText = CreateText(root.transform, "SpendPowerText", "", 15, TextAnchor.MiddleCenter, Color.white);
        spendPowerBattleText.fontStyle = FontStyle.Bold;
        spendPowerBattleText.raycastTarget = false;
        spendPowerBar.valueText = spendPowerBattleText;
        Anchor(spendPowerBattleText.rectTransform, 0.39f, 0.60f, 0.90f, 0.75f);

        spendPowerStateText = CreateTMPText(root.transform, "SpendPowerStateText", "", 13, TextAlignmentOptions.Center, new Color32(95, 211, 122, 255));
        spendPowerStateText.fontStyle = FontStyles.Bold;
        spendPowerStateText.raycastTarget = false;
        var stateRt = spendPowerStateText.rectTransform;
        stateRt.anchorMin = new Vector2(0.38f, 0.49f);
        stateRt.anchorMax = new Vector2(0.91f, 0.59f);
        stateRt.offsetMin = Vector2.zero;
        stateRt.offsetMax = Vector2.zero;

        playerBattleIouText = CreateText(root.transform, "PlayerBattleIOUText", "", 15, TextAnchor.MiddleLeft, Color.white);
        playerBattleIouText.fontStyle = FontStyle.Bold;
        playerBattleIouText.raycastTarget = false;
        Anchor(playerBattleIouText.rectTransform, 0.39f, 0.30f, 0.92f, 0.45f);

        playerBattleRoundText = CreateText(root.transform, "PlayerBattleRoundText", "", 15, TextAnchor.MiddleLeft, Color.white);
        playerBattleRoundText.fontStyle = FontStyle.Bold;
        playerBattleRoundText.raycastTarget = false;
        Anchor(playerBattleRoundText.rectTransform, 0.39f, 0.14f, 0.92f, 0.29f);
    }

    void CreateJewelryBattleBackgroundLayers()
    {
        jewelryBattleBackground = CreateBattleSceneImageLayer("JewelryShop_Background", "UI/Battle/jewelry-background", false);
        CreateBossCharacterLayer();
        jewelryBattleForeground = CreateBattleSceneImageLayer("JewelryShop_Foreground", "UI/Battle/jewelry-foreground", true);
        SetJewelryBattleBackgroundVisible(false);
    }

    GameObject CreateFloatingCardVisual(CardData card, string objectName)
    {
        var obj = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        obj.transform.SetParent(battleUIRoot.transform, false);
        obj.transform.SetAsLastSibling();
        var image = obj.GetComponent<Image>();
        image.raycastTarget = false;
        var sprite = CardArtUtility.GetCardSprite(card);
        if (sprite != null)
        {
            image.sprite = sprite;
            image.color = Color.white;
            image.preserveAspect = true;
        }
        else
        {
            image.color = card.color;
            var label = CreateText(obj.transform, "FallbackName", card.cardName, 16, TextAnchor.MiddleCenter, Color.black);
            label.fontStyle = FontStyle.Bold;
            Anchor(label.rectTransform, 0.08f, 0.08f, 0.92f, 0.92f);
        }

        EnsureCanvasGroup(obj, false, false);
        return obj;
    }

    System.Collections.IEnumerator StampCard(RectTransform rt)
    {
        float[] angles = { -15f, 15f, 0f };
        for (int i = 0; i < angles.Length; i++)
        {
            Quaternion startRot = rt.localRotation;
            Quaternion endRot = Quaternion.Euler(0f, 0f, angles[i]);
            float elapsed = 0f;
            float duration = 0.055f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                rt.localRotation = Quaternion.Lerp(startRot, endRot, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }
        }
    }

    System.Collections.IEnumerator ShakeProgressBar()
    {
        if (progressAnimationTarget == null)
        {
            yield break;
        }

        Vector2 original = progressAnimationTarget.anchoredPosition;
        float elapsed = 0f;
        float duration = 0.15f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float offset = Mathf.Sin(elapsed * 90f) * 5f;
            progressAnimationTarget.anchoredPosition = original + new Vector2(0f, offset);
            yield return null;
        }

        progressAnimationTarget.anchoredPosition = original;
    }

    System.Collections.IEnumerator PulseSpendPowerBar()
    {
        if (spendPowerAnimationTarget == null)
        {
            yield break;
        }

        Vector3 original = spendPowerAnimationTarget.localScale;
        float elapsed = 0f;
        float duration = 0.18f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float pulse = Mathf.Sin(Mathf.Clamp01(elapsed / duration) * Mathf.PI) * 0.08f;
            spendPowerAnimationTarget.localScale = original * (1f + pulse);
            yield return null;
        }

        spendPowerAnimationTarget.localScale = original;
    }

    void SpawnFloatingText(string text, Vector3 worldPosition, Color color)
    {
        var label = CreateText(battleUIRoot.transform, "FloatingText", text, 22, TextAnchor.MiddleCenter, color);
        label.fontStyle = FontStyle.Bold;
        label.raycastTarget = false;
        label.transform.SetAsLastSibling();
        label.rectTransform.sizeDelta = new Vector2(220f, 42f);
        label.rectTransform.position = worldPosition;
        StartCoroutine(FloatAndFade(label));
    }

    System.Collections.IEnumerator FloatAndFade(Text label)
    {
        var group = label.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        Vector3 start = label.rectTransform.position;
        Vector3 end = start + new Vector3(0f, 48f, 0f);
        float elapsed = 0f;
        float duration = 0.65f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            label.rectTransform.position = Vector3.Lerp(start, end, t);
            group.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }
        Destroy(label.gameObject);
    }

    Vector3 GetSlotWorldPosition(int slotIndex)
    {
        if (slotViews != null && slotIndex >= 0 && slotIndex < slotViews.Length && slotViews[slotIndex] != null)
        {
            return slotViews[slotIndex].transform.position;
        }

        return battleUIRoot.transform.position;
    }

    Vector3 GetProgressWorldPosition()
    {
        return progressAnimationTarget == null ? battleUIRoot.transform.position : progressAnimationTarget.position;
    }

    Vector3 GetSpendPowerWorldPosition()
    {
        if (spendPowerAnimationTarget != null)
        {
            return spendPowerAnimationTarget.position;
        }

        return playerAvatarRoot == null ? battleUIRoot.transform.position : playerAvatarRoot.position;
    }

    void CreateBossCharacterLayer()
    {
        bossCharacterLayer = CreatePanel(battlePanel.transform, "BossCharacterLayer", new Color(0, 0, 0, 0));
        Anchor(bossCharacterLayer.GetComponent<RectTransform>(), 0f, 0f, 1f, 1f);

        // Future art hook: replace BossCharacterImage by setting BossData.characterArtKey / portraitArtKey
        // and placing the sprite under Assets/Resources/UI/BossCharacters/.
        var character = CreatePanel(bossCharacterLayer.transform, "BossCharacterImage", new Color(0.42f, 0.18f, 0.32f, 0.78f));
        bossCharacterImage = character.GetComponent<Image>();
        bossCharacterImage.raycastTarget = false;
        var characterRt = character.GetComponent<RectTransform>();
        characterRt.anchorMin = new Vector2(0.74f, 0.58f);
        characterRt.anchorMax = new Vector2(0.74f, 0.58f);
        characterRt.pivot = new Vector2(0.5f, 0.5f);
        characterRt.sizeDelta = new Vector2(240f, 330f);
        characterRt.anchoredPosition = Vector2.zero;
        var characterFitter = character.AddComponent<AspectRatioFitter>();
        characterFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        characterFitter.aspectRatio = 240f / 330f;

        bossCharacterText = CreateText(character.transform, "BossCharacterText", "Boss", 20, TextAnchor.MiddleCenter, Color.white);
        bossCharacterText.fontStyle = FontStyle.Bold;
        Anchor(bossCharacterText.rectTransform, 0.08f, 0.08f, 0.92f, 0.92f);

        bossActionBubbleRoot = CreatePanel(bossCharacterLayer.transform, "BossActionBubbleRoot", new Color(0, 0, 0, 0)).GetComponent<RectTransform>();
        bossActionBubbleRoot.anchorMin = new Vector2(0.58f, 0.58f);
        bossActionBubbleRoot.anchorMax = new Vector2(0.76f, 0.72f);
        bossActionBubbleRoot.offsetMin = Vector2.zero;
        bossActionBubbleRoot.offsetMax = Vector2.zero;
    }

    GameObject CreateBattleSceneImageLayer(string name, string resourcePath, bool alignBottom)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(battlePanel.transform, false);
        var image = obj.AddComponent<Image>();
        image.color = Color.white;
        image.raycastTarget = false;
        var rt = obj.GetComponent<RectTransform>();
        if (alignBottom)
        {
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
        }
        else
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        var sprite = LoadSprite(resourcePath);
        if (sprite == null)
        {
            obj.SetActive(false);
            Debug.LogWarning($"Battle background sprite missing: Resources/{resourcePath}. Falling back to default battle background.");
            return obj;
        }

        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.preserveAspect = true;
        var fitter = obj.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = alignBottom ? AspectRatioFitter.AspectMode.WidthControlsHeight : AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = (float)sprite.rect.width / sprite.rect.height;
        return obj;
    }

    void SetJewelryBattleBackgroundVisible(bool visible)
    {
        if (jewelryBattleBackground != null && jewelryBattleBackground.GetComponent<Image>().sprite != null)
        {
            jewelryBattleBackground.SetActive(visible);
        }

        if (jewelryBattleForeground != null && jewelryBattleForeground.GetComponent<Image>().sprite != null)
        {
            jewelryBattleForeground.SetActive(visible);
        }
    }

    void RefreshBossCharacter(BossData boss, string fallbackHint)
    {
        if (bossCharacterLayer == null || bossCharacterImage == null || boss == null)
        {
            return;
        }

        bossCharacterLayer.SetActive(true);
        ApplyBossCharacterLayout(boss);
        string key = string.IsNullOrEmpty(boss.characterArtKey) ? boss.portraitArtKey : boss.characterArtKey;
        var sprite = string.IsNullOrEmpty(key) ? null : LoadSprite("UI/BossCharacters/" + key);
        if (sprite != null)
        {
            bossCharacterImage.sprite = sprite;
            bossCharacterImage.color = Color.white;
            bossCharacterImage.preserveAspect = true;
            var fitter = bossCharacterImage.GetComponent<AspectRatioFitter>();
            if (fitter != null)
            {
                fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fitter.aspectRatio = (float)sprite.rect.width / sprite.rect.height;
            }
            bossCharacterText.gameObject.SetActive(false);
        }
        else
        {
            bossCharacterImage.sprite = null;
            bossCharacterImage.color = new Color(0.42f, 0.18f, 0.32f, 0.78f);
            var fitter = bossCharacterImage.GetComponent<AspectRatioFitter>();
            if (fitter != null)
            {
                fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fitter.aspectRatio = 240f / 330f;
            }
            bossCharacterText.gameObject.SetActive(true);
            bossCharacterText.text = $"{boss.bossName}\nBoss";
        }

        ApplyBossCharacterLayout(boss);
        Canvas.ForceUpdateCanvases();
    }

    void ApplyBossCharacterLayout(BossData boss)
    {
        var rt = bossCharacterImage.GetComponent<RectTransform>();
        if (boss.bossId == "milk_tea_shop")
        {
            var fitter = bossCharacterImage.GetComponent<AspectRatioFitter>();
            if (fitter != null)
            {
                fitter.enabled = false;
            }
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(46f, 164f);
            rt.offsetMax = new Vector2(-46f, -2f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.localRotation = Quaternion.identity;
            float scale = boss.characterScale <= 0f ? 0.78f : boss.characterScale;
            rt.localScale = new Vector3(scale, scale, scale);
            bossCharacterImage.preserveAspect = true;
            return;
        }

        var defaultFitter = bossCharacterImage.GetComponent<AspectRatioFitter>();
        if (defaultFitter != null)
        {
            defaultFitter.enabled = true;
        }
        rt.anchorMin = new Vector2(0.74f, 0.58f);
        rt.anchorMax = new Vector2(0.74f, 0.58f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(240f, 330f);
        rt.anchoredPosition = BossCharacterOffset(boss.bossId);
        rt.localRotation = Quaternion.identity;
        float defaultScale = boss.characterScale <= 0f ? 1f : boss.characterScale;
        rt.localScale = new Vector3(defaultScale, defaultScale, defaultScale);
    }

    Vector2 BossCharacterOffset(string bossId)
    {
        switch (bossId)
        {
            case "lottery_shop":
                return new Vector2(0f, 47f);
            case "yacht_shop":
                return new Vector2(0f, 64f);
            default:
                return Vector2.zero;
        }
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

    Text CreateBattleTopCard(Transform parent, string name)
    {
        var card = CreatePanel(parent, name, new Color(0.16f, 0.18f, 0.22f, 0.96f));
        var text = CreateText(card.transform, "Text", "", 15, TextAnchor.MiddleCenter, Color.white);
        text.fontStyle = FontStyle.Bold;
        Anchor(text.rectTransform, 0.04f, 0.08f, 0.96f, 0.92f);
        return text;
    }

    void BuildBuffPanel()
    {
        buffPanel = CreateFullPanel("BuffPanel", new Color(0.10f, 0.12f, 0.15f));
        var title = CreateText(buffPanel.transform, "Title", "选择一个负喵 Buff", 32, TextAnchor.MiddleCenter, Color.white);
        Anchor(title.rectTransform, 0.05f, 0.82f, 0.95f, 0.96f);

        buffRoot = CreatePanel(buffPanel.transform, "BuffRoot", new Color(0, 0, 0, 0)).transform;
        Anchor(buffRoot.GetComponent<RectTransform>(), 0.12f, 0.36f, 0.88f, 0.70f);
        var layout = buffRoot.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 24;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
    }

    void BuildShopPanel()
    {
        shopPanel = CreateFullPanel("IOUShopPanel", new Color(1f, 1f, 1f, 0f));
        shopPanel.GetComponent<Image>().raycastTarget = false;
        CreateShopBackground(shopPanel.transform);

        var title = CreateText(shopPanel.transform, "Title", "欠条商店", 34, TextAnchor.MiddleCenter, Color.white);
        Anchor(title.rectTransform, 0.05f, 0.86f, 0.95f, 0.96f);
        title.gameObject.SetActive(false);

        shopIouText = CreateText(shopPanel.transform, "IOUText", "", 22, TextAnchor.MiddleCenter, new Color(1f, 0.86f, 0.45f));
        Anchor(shopIouText.rectTransform, 0.05f, 0.78f, 0.95f, 0.86f);

        shopSettlementText = CreateText(shopPanel.transform, "SettlementText", "", 17, TextAnchor.UpperLeft, Color.white);
        Anchor(shopSettlementText.rectTransform, 0.08f, 0.62f, 0.34f, 0.78f);
        shopSettlementText.gameObject.SetActive(false);

        var itemRoot = CreatePanel(shopPanel.transform, "ItemRoot", new Color(0, 0, 0, 0)).transform;
        var itemRootRt = itemRoot.GetComponent<RectTransform>();
        itemRootRt.anchorMin = new Vector2(0f, 0.45f);
        itemRootRt.anchorMax = new Vector2(1f, 0.74f);
        itemRootRt.offsetMin = new Vector2(155f, 0f);
        itemRootRt.offsetMax = new Vector2(-155f, 0f);
        var layout = itemRoot.gameObject.AddComponent<GridLayoutGroup>();
        layout.cellSize = new Vector2(290, 110);
        layout.spacing = new Vector2(20, 18);
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = 2;

        CreateButton(itemRoot, "购买消费卡\n200,000 欠条\n随机获得：豪华腕表 / 超跑订购 / 彩票梭哈", new Color(0.92f, 0.58f, 0.38f), () => game.Shop.Buy(IOUShopItem.SpendCard));
        CreateButton(itemRoot, "购买消费力卡\n150,000 欠条\n随机获得：网红安利 / 购物分享群 / 奖励自己", new Color(0.44f, 0.76f, 0.88f), () => game.Shop.Buy(IOUShopItem.EnergyCard));
        CreateButton(itemRoot, "购买道具卡\n250,000 欠条\n随机获得：花呗 / 分期付款 / 限量抢购 / 富二代电话", new Color(0.93f, 0.78f, 0.42f), () => game.Shop.Buy(IOUShopItem.ToolCard));
        CreateButton(itemRoot, "删除基础牌\n300,000 欠条\n优先删除奶茶自由，其次刷短视频", new Color(0.62f, 0.72f, 0.50f), () => game.Shop.Buy(IOUShopItem.RemoveBasicCard));

        var leaveButton = CreateButton(shopPanel.transform, "离开商店", new Color(0.78f, 0.80f, 0.86f), () => game.Shop.LeaveShop());
        var leaveRt = leaveButton.GetComponent<RectTransform>();
        leaveRt.anchorMin = new Vector2(0f, 0.34f);
        leaveRt.anchorMax = new Vector2(1f, 0.42f);
        leaveRt.offsetMin = new Vector2(293f, 0f);
        leaveRt.offsetMax = new Vector2(-293f, 0f);

        var logText = CreateText(shopPanel.transform, "ShopLog", "", 17, TextAnchor.UpperLeft, Color.white);
        Anchor(logText.rectTransform, 0.08f, 0.08f, 0.92f, 0.30f);
        ShopLog = new LogView(logText, 8);
    }

    void CreateShopBackground(Transform parent)
    {
        var background = new GameObject("DebtShopBackground");
        background.transform.SetParent(parent, false);
        var rt = background.AddComponent<RectTransform>();
        Anchor(rt, 0f, 0f, 1f, 1f);

        var image = background.AddComponent<Image>();
        image.sprite = LoadSprite("UI/Shop/debt-shop");
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;

        if (image.sprite != null)
        {
            var fitter = background.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = image.sprite.rect.width / Mathf.Max(1f, image.sprite.rect.height);
        }
        else
        {
            image.color = new Color(0.17f, 0.12f, 0.18f);
            Debug.LogWarning("Missing IOU shop background: UI/Shop/debt-shop");
        }

        background.transform.SetAsFirstSibling();
    }

    void BuildEventPanel()
    {
        eventPanel = CreateFullPanel("EventPanel", new Color(0.10f, 0.12f, 0.15f));
    }

    void BuildRandomEventChoices()
    {
        ClearChildren(eventPanel.transform);
        int eventIndex = Random.Range(0, 4);
        string title = "";
        string optionA = "";
        string optionB = "";
        System.Action actionA = null;
        System.Action actionB = null;

        switch (eventIndex)
        {
            case 0:
                title = "直播带货";
                optionA = "获得 1 张随机消费卡";
                optionB = "消费力 -10，获得 200,000 欠条";
                actionA = () =>
                {
                    var card = game.GetRandomRewardCard(CardType.SpendCard, "luxury_watch", "super_car", "lottery_all_in");
                    game.Player.AddCardToDeck(card);
                    game.UI.MapLog.Add($"事件：获得 {card.cardName}。");
                };
                actionB = () =>
                {
                    game.Player.ReduceSpendPower(10);
                    game.Player.AddIOU(200000);
                    game.UI.MapLog.Add("事件：消费力 -10，获得 200,000 欠条。");
                };
                break;
            case 1:
                title = "黑心中介";
                optionA = "花费 100,000 欠条，删除 1 张基础牌";
                optionB = "加入 1 张“犹豫”到永久牌组，获得 300,000 欠条";
                actionA = () =>
                {
                    if (game.Player.SpendIOU(100000))
                    {
                        var removed = game.Player.RemoveBasicCard();
                        game.UI.MapLog.Add(removed == null ? "事件：没有可删除的基础牌。" : $"事件：删除 {removed.cardName}。");
                    }
                    else
                    {
                        game.UI.MapLog.Add("事件：欠条不足。");
                    }
                };
                actionB = () =>
                {
                    game.Player.AddCardToDeck(GameDatabase.CreateCardById("hesitation"));
                    game.Player.AddIOU(300000);
                    game.UI.MapLog.Add("事件：获得 300,000 欠条，犹豫加入永久牌组。");
                };
                break;
            case 2:
                title = "富豪聚会";
                optionA = "获得随机 Buff";
                optionB = "消费力 -20，获得 1 张高级消费卡";
                actionA = () =>
                {
                    var buff = game.Buffs[Random.Range(0, game.Buffs.Count)];
                    game.AddBuff(buff);
                    return;
                };
                actionB = () =>
                {
                    game.Player.ReduceSpendPower(20);
                    var card = game.GetRandomRewardCard(CardType.SpendCard, "luxury_watch", "super_car", "lottery_all_in");
                    game.Player.AddCardToDeck(card);
                    game.UI.MapLog.Add($"事件：消费力 -20，获得 {card.cardName}。");
                };
                break;
            default:
                title = "清醒时刻";
                optionA = "恢复 30 消费力";
                optionB = "获得 1 张随机消费力卡";
                actionA = () =>
                {
                    game.Player.AddSpendPower(30);
                    game.UI.MapLog.Add("事件：恢复 30 消费力。");
                };
                actionB = () =>
                {
                    var card = game.GetRandomRewardCard(CardType.EnergyCard, "influencer", "shopping_group", "treat_yourself");
                    game.Player.AddCardToDeck(card);
                    game.UI.MapLog.Add($"事件：获得 {card.cardName}。");
                };
                break;
        }

        var titleText = CreateText(eventPanel.transform, "Title", title, 34, TextAnchor.MiddleCenter, Color.white);
        Anchor(titleText.rectTransform, 0.08f, 0.72f, 0.92f, 0.90f);
        var row = CreatePanel(eventPanel.transform, "Options", new Color(0, 0, 0, 0));
        Anchor(row.GetComponent<RectTransform>(), 0.18f, 0.38f, 0.82f, 0.62f);
        var layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 24;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
        CreateButton(row.transform, optionA, new Color(0.62f, 0.80f, 0.58f), () => { actionA?.Invoke(); game.ReturnToMap(); });
        CreateButton(row.transform, optionB, new Color(0.88f, 0.68f, 0.42f), () => { actionB?.Invoke(); game.ReturnToMap(); });
    }

    void BuildEndingPanel()
    {
        endingPanel = CreateFullPanel("EndingPanel", new Color(0.09f, 0.10f, 0.12f));
        endingText = CreateText(endingPanel.transform, "EndingText", "", 30, TextAnchor.MiddleCenter, Color.white);
        Anchor(endingText.rectTransform, 0.08f, 0.32f, 0.92f, 0.86f);
        var row = CreatePanel(endingPanel.transform, "EndingButtonRow", new Color(0, 0, 0, 0));
        Anchor(row.GetComponent<RectTransform>(), 0.28f, 0.14f, 0.72f, 0.26f);
        var layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 20;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
        CreateButton(row.transform, "再来一局", new Color(0.42f, 0.72f, 0.48f), () => SceneManager.LoadScene("MainScene"));
        CreateButton(row.transform, "返回主页", new Color(0.58f, 0.66f, 0.82f), () => SceneManager.LoadScene("StartScene"));
    }

    void BuildDayEndOverlay()
    {
        dayEndOverlay = CreatePanel(canvas.transform, "DayEndOverlay", new Color(0f, 0f, 0f, 0.78f));
        var rt = dayEndOverlay.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        dayEndCanvasGroup = dayEndOverlay.AddComponent<CanvasGroup>();
        dayEndText = CreateText(dayEndOverlay.transform, "DayEndText", "", 32, TextAnchor.MiddleCenter, Color.white);
        dayEndText.fontStyle = FontStyle.Bold;
        Anchor(dayEndText.rectTransform, 0.14f, 0.34f, 0.86f, 0.66f);
        dayEndOverlay.SetActive(false);
    }

    void BuildMapVisual(int centerPosition)
    {
        ClearChildren(backgroundLayer);
        ClearChildren(shopLayer);
        ClearChildren(streetDecorLayer);
        ClearChildren(mapForegroundLayer);
        ClearChildren(roadLayer);
        ClearChildren(stepLayer);
        ClearChildren(eventNodeLayer);

        BuildMapBackground();
        BuildShopNodes(centerPosition);
        BuildStreetDecor(centerPosition);
        BuildRoadNodes(centerPosition);
        BuildEventNodes(centerPosition);
        SetScrollingWorldPosition(centerPosition);
        playerMarker.anchoredPosition = new Vector2(MapPlayerScreenX, MapPlayerScreenY);
    }

    void BuildMapBackground()
    {
        var background = CreatePanel(backgroundLayer, "CommercialStreetPlaceholderBackground", new Color(1f, 1f, 1f, 0f));
        var rt = background.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0f, 0f);
        rt.sizeDelta = new Vector2(MapWorldWidth, MapWorldHeight);
        rt.anchoredPosition = Vector2.zero;
        background.GetComponent<Image>().raycastTarget = false;

        var skyline = CreatePanel(backgroundLayer, "BackgroundLayer_ShopSkylinePlaceholder", new Color(1f, 1f, 1f, 0f));
        var skylineRt = skyline.GetComponent<RectTransform>();
        skylineRt.anchorMin = new Vector2(0f, 0f);
        skylineRt.anchorMax = new Vector2(0f, 0f);
        skylineRt.pivot = new Vector2(0f, 0f);
        skylineRt.sizeDelta = new Vector2(MapWorldWidth, 170f);
        skylineRt.anchoredPosition = new Vector2(0f, 175f);
        skyline.GetComponent<Image>().raycastTarget = false;

        BuildDistantMapBackground();
    }

    void BuildDistantMapBackground()
    {
        var sprite = LoadMapBackgroundSprite("后景");
        if (sprite == null)
        {
            Debug.LogWarning("Missing map distant background: 后景");
            return;
        }

        float aspect = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
        const float distantHeight = 320f;
        float tileWidth = distantHeight * aspect;
        float startX = -MapVisualLeftPaddingTiles * MapCellWidth;
        int count = Mathf.CeilToInt((MapWorldWidth - startX) / tileWidth) + 1;

        for (int i = 0; i < count; i++)
        {
            var obj = new GameObject("MapDistantBackground_" + i);
            obj.transform.SetParent(backgroundLayer, false);
            var image = obj.AddComponent<Image>();
            image.sprite = sprite;
            image.color = Color.white;
            image.preserveAspect = true;
            image.raycastTarget = false;

            var rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(tileWidth, distantHeight);
            rt.anchoredPosition = new Vector2(startX + i * tileWidth + tileWidth * 0.5f, MapGroundY);
        }
    }

    void BuildStreetDecor(int centerPosition)
    {
        int visibleStart = centerPosition <= MapVisualLeftPaddingTiles ? -MapVisualLeftPaddingTiles : centerPosition - 8;
        int visibleEnd = centerPosition + 36;
        string[] decorKeys = { "bush1", "street1", "bush2", "bush3", "street2", "bush4", "street3", "bush5", "street4", "bush6", "street5" };
        float[] xOffsets = { -1.65f, -0.55f, 0.65f, 1.55f };
        float[] groundOffsets = { -3f, 6f, 1f, 10f };

        for (int gap = 0; gap < GameDatabase.MapShopNodes.Length - 1; gap++)
        {
            int left = GameDatabase.MapShopNodes[gap].position;
            int right = GameDatabase.MapShopNodes[gap + 1].position;
            float center = (left + right) * 0.5f;

            for (int i = 0; i < xOffsets.Length; i++)
            {
                float logicalPosition = center + xOffsets[i];
                if (logicalPosition < visibleStart - 2 || logicalPosition > visibleEnd + 2)
                {
                    continue;
                }

                string key = decorKeys[(gap * 3 + i) % decorKeys.Length];
                bool isBush = key.StartsWith("bush");
                float height = isBush ? 105f + ((gap + i) % 3) * 22f : 150f + ((gap + i) % 3) * 30f;
                float y = MapGroundY + groundOffsets[(gap + i) % groundOffsets.Length];
                CreateStreetDecor(key, logicalPosition * MapCellWidth, y, height);
            }
        }
    }

    void CreateStreetDecor(string key, float x, float baselineY, float height)
    {
        var sprite = LoadMapDecorSprite(key);
        if (sprite == null)
        {
            Debug.LogWarning("Missing map decor: " + key);
            return;
        }

        var obj = new GameObject("StreetDecor_" + key);
        obj.transform.SetParent(streetDecorLayer, false);
        var image = obj.AddComponent<Image>();
        image.sprite = sprite;
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;

        var rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        float aspect = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
        rt.sizeDelta = new Vector2(height * aspect, height);
        rt.anchoredPosition = new Vector2(x, baselineY);
    }

    void BuildRoadNodes(int centerPosition)
    {
        float leftRoadPadding = MapVisualLeftPaddingTiles * MapCellWidth;
        BuildMapForeground(leftRoadPadding);

        int start = -MapVisualLeftPaddingTiles;
        int end = Mathf.CeilToInt(MapWorldWidth / MapCellWidth);
        for (int pos = start; pos <= end; pos++)
        {
            CreateStepNode(pos);
        }
    }

    void CreateStepNode(int position)
    {
        var step = new GameObject("Step_" + position);
        step.transform.SetParent(stepLayer, false);
        var image = step.AddComponent<Image>();
        image.sprite = LoadMapBackgroundSprite("step");
        image.color = image.sprite == null ? new Color(1f, 0.92f, 0.74f, 0.92f) : Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;

        var rt = step.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(82f, 82f);
        rt.anchoredPosition = new Vector2(PositionToX(position), MapStepY);
    }

    void BuildMapForeground(float leftRoadPadding)
    {
        var sprite = LoadMapBackgroundSprite("地图-前景");
        if (sprite == null)
        {
            Debug.LogWarning("Missing map foreground: 地图-前景");
            return;
        }

        float aspect = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
        float tileWidth = MapForegroundHeight * aspect;
        float startX = -leftRoadPadding;
        float endX = MapWorldWidth;
        int count = Mathf.CeilToInt((endX - startX) / tileWidth) + 1;

        for (int i = 0; i < count; i++)
        {
            var obj = new GameObject("MapForeground_" + i);
            obj.transform.SetParent(mapForegroundLayer, false);
            var image = obj.AddComponent<Image>();
            image.sprite = sprite;
            image.color = Color.white;
            image.preserveAspect = true;
            image.raycastTarget = false;

            var rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(tileWidth, MapForegroundHeight);
            rt.anchoredPosition = new Vector2(startX + i * tileWidth + tileWidth * 0.5f, MapForegroundY);
        }
    }

    void BuildShopNodes(int centerPosition)
    {
        const float shopHeight = 370f;
        foreach (var node in GameDatabase.MapShopNodes)
        {
            int pos = node.position;
            if (pos < centerPosition - 8 || pos > centerPosition + 36)
            {
                continue;
            }

            Color shopColor = ShopColor(node.shopName);
            var shopSprite = LoadMapShopSprite(node.shopName);
            var shop = CreatePanel(shopLayer, "ShopNode_" + node.shopName + "_" + node.position, shopSprite == null ? shopColor : new Color(1f, 1f, 1f, 0f));
            var shopRt = shop.GetComponent<RectTransform>();
            shopRt.anchorMin = new Vector2(0f, 0f);
            shopRt.anchorMax = new Vector2(0f, 0f);
            shopRt.pivot = new Vector2(0.5f, 0f);
            shopRt.sizeDelta = new Vector2(520f, shopHeight);
            shopRt.anchoredPosition = new Vector2(PositionToX(pos), MapGroundY);
            shop.GetComponent<Image>().raycastTarget = false;

            var shopImageObject = new GameObject("ShopImage");
            shopImageObject.transform.SetParent(shop.transform, false);
            var shopImage = shopImageObject.AddComponent<Image>();
            shopImage.raycastTarget = false;
            shopImage.preserveAspect = true;
            var shopImageRt = shopImageObject.GetComponent<RectTransform>();
            shopImageRt.anchorMin = new Vector2(0.5f, 0f);
            shopImageRt.anchorMax = new Vector2(0.5f, 0f);
            shopImageRt.pivot = new Vector2(0.5f, 0f);
            shopImageRt.anchoredPosition = Vector2.zero;

            if (shopSprite != null)
            {
                shopImage.sprite = shopSprite;
                shopImage.color = Color.white;
                float aspect = shopSprite.rect.width / Mathf.Max(1f, shopSprite.rect.height);
                shopImageRt.sizeDelta = new Vector2(shopHeight * aspect, shopHeight);
            }
            else
            {
                shopImage.color = shopColor;
                shopImageRt.sizeDelta = new Vector2(260f, 220f);
                var placeholder = CreateText(shop.transform, "ShopImagePlaceholder", ShortShopName(node.shopName), 20, TextAnchor.MiddleCenter, Color.white);
                placeholder.fontStyle = FontStyle.Bold;
                Anchor(placeholder.rectTransform, 0f, 0.32f, 1f, 0.92f);
                Debug.LogWarning("Missing shop art: " + node.shopName);
            }

            var label = CreateText(shop.transform, "ShopNameText", node.shopName, 15, TextAnchor.MiddleCenter, new Color(0.24f, 0.12f, 0.16f));
            label.fontStyle = FontStyle.Bold;
            Anchor(label.rectTransform, 0f, 0.02f, 1f, 0.16f);

            var trigger = CreatePanel(shop.transform, "TriggerArea", new Color(1f, 1f, 1f, 0f));
            var triggerRt = trigger.GetComponent<RectTransform>();
            triggerRt.anchorMin = Vector2.zero;
            triggerRt.anchorMax = Vector2.one;
            triggerRt.offsetMin = Vector2.zero;
            triggerRt.offsetMax = Vector2.zero;
            trigger.GetComponent<Image>().raycastTarget = false;
        }
    }

    void BuildEventNodes(int centerPosition)
    {
        int start = Mathf.Max(1, centerPosition - 8);
        int end = centerPosition + 36;
        for (int pos = start; pos <= end; pos++)
        {
            var tileType = game.Map.GetTileType(pos);
            if (tileType == TileType.Shop)
            {
                continue;
            }

            string icon = TileIcon(tileType);
            var node = CreatePanel(eventNodeLayer, "EventNode_" + tileType + "_" + pos, new Color(1f, 1f, 1f, 0f));
            var nodeImage = node.GetComponent<Image>();
            if (nodeImage != null)
            {
                nodeImage.raycastTarget = false;
            }

            var rt = node.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(62f, 62f);
            rt.anchoredPosition = new Vector2(PositionToX(pos), MapNodeY);
            var floating = node.AddComponent<FloatingIcon>();
            floating.phase = pos * 0.37f;

            var label = CreateText(node.transform, "IconText", icon, 27, TextAnchor.MiddleCenter, TileColor(tileType));
            label.fontStyle = FontStyle.Bold;
            Anchor(label.rectTransform, 0f, 0f, 1f, 1f);
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.98f, 0.86f, 0.95f);
            outline.effectDistance = new Vector2(2f, -2f);
        }
    }

    string ShortShopName(string shopName)
    {
        if (shopName.Contains("奶茶")) return "奶茶";
        if (shopName.Contains("珠宝")) return "珠宝";
        if (shopName.Contains("彩票")) return "彩票";
        if (shopName.Contains("豪车")) return "豪车";
        if (shopName.Contains("游艇")) return "游艇";
        if (shopName.Contains("火箭")) return "火箭";
        return shopName;
    }

    Color ShopColor(string shopName)
    {
        foreach (var range in GameDatabase.ShopRanges)
        {
            if (range.shopName == shopName)
            {
                return range.color;
            }
        }

        return new Color(0.75f, 0.72f, 0.82f);
    }

    string MapShopArtKey(string shopName)
    {
        if (shopName.Contains("奶茶")) return "1奶茶店";
        if (shopName.Contains("珠宝")) return "2珠宝店";
        if (shopName.Contains("彩票")) return "3彩票店";
        if (shopName.Contains("豪车")) return "4豪车店";
        if (shopName.Contains("游艇")) return "5游艇店";
        if (shopName.Contains("火箭")) return "6火箭公司";
        return "";
    }

    Sprite LoadMapShopSprite(string shopName)
    {
        string key = MapShopArtKey(shopName);
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }

        string resourcePath = "MapShops/" + key;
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

    Sprite LoadMapBackgroundSprite(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }

        string resourcePath = "MapBackgrounds/" + key;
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

    Sprite LoadMapDecorSprite(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }

        string resourcePath = "MapDecor/" + key;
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

    float PositionToX(int position)
    {
        return position * MapCellWidth;
    }

    Vector2 WorldPositionFor(int logicalPosition)
    {
        return new Vector2(MapPlayerScreenX - logicalPosition * MapCellWidth, 0f);
    }

    void SetScrollingWorldPosition(int logicalPosition)
    {
        if (scrollingWorld != null)
        {
            scrollingWorld.anchoredPosition = WorldPositionFor(logicalPosition);
        }
    }

    int ShopNodePosition(string shopName)
    {
        if (shopName.Contains("奶茶")) return 3;
        if (shopName.Contains("珠宝")) return 8;
        if (shopName.Contains("彩票")) return 13;
        if (shopName.Contains("豪车")) return 18;
        if (shopName.Contains("游艇")) return 23;
        if (shopName.Contains("火箭")) return 28;
        return 3;
    }

    Color TileColor(TileType tileType)
    {
        switch (tileType)
        {
            case TileType.EliteShop:
                return new Color(0.90f, 0.20f, 0.40f);
            case TileType.Event:
                return new Color(0.62f, 0.45f, 0.95f);
            case TileType.IOUShop:
                return new Color(0.94f, 0.72f, 0.24f);
            case TileType.Rest:
                return new Color(0.34f, 0.78f, 0.62f);
            case TileType.Reward:
                return new Color(0.98f, 0.55f, 0.25f);
            case TileType.Shop:
                return new Color(0.45f, 0.70f, 0.96f);
            default:
                return new Color(0.70f, 0.76f, 0.84f);
        }
    }

    string TileIcon(TileType tileType)
    {
        switch (tileType)
        {
            case TileType.EliteShop:
                return "!";
            case TileType.Event:
                return "?";
            case TileType.IOUShop:
                return "店";
            case TileType.Rest:
                return "休";
            case TileType.Reward:
                return "礼";
            case TileType.Shop:
                return "";
            default:
                return "";
        }
    }

    void SetPanels(GameObject active)
    {
        mapPanel.SetActive(active == mapPanel);
        battlePanel.SetActive(active == battlePanel);
        shopPanel.SetActive(active == shopPanel);
        eventPanel.SetActive(active == eventPanel);
        buffPanel.SetActive(active == buffPanel);
        endingPanel.SetActive(active == endingPanel);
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

    public static Text CreateText(Transform parent, string name, string value, int size, TextAnchor anchor, Color color)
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

    TextMeshProUGUI CreateTMPText(Transform parent, string name, string value, int size, TextAlignmentOptions alignment, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var text = obj.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.alignment = alignment;
        text.color = color;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Truncate;
        return text;
    }

    Button CreateButton(Transform parent, string label, Color color, UnityEngine.Events.UnityAction onClick)
    {
        var obj = CreatePanel(parent, label + "Button", color);
        var button = obj.AddComponent<Button>();
        button.onClick.AddListener(onClick);
        SpaceGUIUtility.ApplySprite(obj.GetComponent<Image>(), SpaceGUIUtility.ButtonKey(label), color);
        var text = CreateText(obj.transform, "Text", label, 18, TextAnchor.MiddleCenter, Color.white);
        text.fontStyle = FontStyle.Bold;
        var rt = text.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(6, 4);
        rt.offsetMax = new Vector2(-6, -4);
        ButtonTextStyle.Apply(button);
        return button;
    }

    GameObject CreatePanel(Transform parent, string name, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var image = obj.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = color.a > 0.01f;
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

    GameObject CreateGlossyProgressBar(Transform parent, string name, Color backgroundTop, Color backgroundBottom, Color fillStart, Color fillEnd, Color borderColor)
    {
        var root = CreatePanel(parent, name, new Color(0, 0, 0, 0));
        root.GetComponent<Image>().raycastTarget = false;
        var bar = root.AddComponent<GlossyProgressBar>();
        bar.Configure(backgroundTop, backgroundBottom, fillStart, fillEnd, borderColor);
        return root;
    }

    GameObject CreateHandCardObject(Transform parent, string name, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        obj.transform.SetParent(parent, false);
        var image = obj.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        EnsureCanvasGroup(obj, true, true);
        return obj;
    }

    CanvasGroup EnsureCanvasGroup(GameObject obj, bool interactable, bool blocksRaycasts)
    {
        CanvasGroup group;
        if (!obj.TryGetComponent(out group))
        {
            group = obj.AddComponent<CanvasGroup>();
        }

        group.alpha = 1f;
        group.blocksRaycasts = blocksRaycasts;
        group.interactable = interactable;
        return group;
    }

    static void Anchor(RectTransform rt, float minX, float minY, float maxX, float maxY)
    {
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void SetSize(RectTransform rt, float width, float height)
    {
        rt.sizeDelta = new Vector2(width, height);
    }

    static void ClearChildren(Transform root)
    {
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Destroy(root.GetChild(i).gameObject);
        }
    }
}
