using UnityEngine;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    public BattleRuntime Runtime { get; private set; } = new BattleRuntime();

    GameManager game;
    CardData selectedCard;
    int selectedHandIndex = -1;
    float currentRoundSpendMultiplier = 1f;
    bool bossDamageHalf;
    bool creditCardDoublesFirstSpend;
    bool firstSpendCardDoubled;
    bool planted, teaBoost;
    public bool Redrawn { get; private set; }

    public void Redraw()
    {
        if (inputLocked || Redrawn || Runtime.currentRound<1 || Runtime.hand.Count==0) return;
        Redrawn=true;
        // Draw first so a small deck only recycles the originals when necessary.
        var old=Runtime.hand.ToArray();
        Runtime.hand.Clear();
        int added=DrawCards(old.Length);
        foreach (var card in old) Runtime.deck.MovePlayedCard(card);
        if (added<old.Length) DrawCards(old.Length-added);
        RecoverDeadHand();
        selectedCard=null;
        selectedHandIndex=-1;
        CardTooltip.Hide();
        StickerMotion.Play(StickerMotion.Cue.Card);
        game.UI.RefreshBattle(Runtime,null);
    }
    bool installmentActive;
    bool inputLocked;

    public void Init(GameManager gameManager)
    {
        game = gameManager;
    }

    public void StartBattle(BossData boss, bool isElite = false)
    {
        Debug.Log($"StartBattle: {boss.bossName}");
        EnsurePlayerDeck();
        if (game.Player.HasBuff(BuffType.NightScroll))
        {
            game.Player.AddSpendPower(20);
        }

        inputLocked = false;
        Runtime.Reset(boss, game.Player.deck, isElite);
        Redrawn=false;
        selectedCard = null;
        selectedHandIndex = -1;
        game.UI.ShowBattle();
        game.UI.SetBattleInputInteractable(true);
        game.UI.BattleLog.Clear();
        game.UI.BattleLog.Add($"进入 {boss.bossName}。Boss HP：{GameManager.Money(boss.hpTarget)}。");
        game.UI.RefreshBattle(Runtime, selectedCard);
        DrawNewRound();
    }

    void EnsurePlayerDeck()
    {
        if (game.Player.deck != null && game.Player.deck.Count > 0)
        {
            Debug.Log($"StartBattle deck check: player deck has {game.Player.deck.Count} cards.");
            return;
        }

        Debug.LogWarning("StartBattle deck check: player deck is empty. Rebuilding starter deck.");
        game.Player.deck = GameDatabase.CreateStarterDeck();
    }

    public void DrawNewRound()
    {
        StartPlayerTurn();
    }

    void StartPlayerTurn()
    {
        Runtime.currentRound++;
        ClearSlots(false);

        int drawCount = game.Player.HasBuff(BuffType.OnlineShopper) ? 3 : 2;
        Debug.Log($"StartPlayerTurn: round={Runtime.currentRound}, hand={Runtime.hand.Count}, draw={Runtime.deck.DrawCount}, discard={Runtime.deck.DiscardCount}");
        int added = DrawCards(drawCount);
        RecoverDeadHand();

        Debug.Log($"After DrawCards: hand={Runtime.hand.Count}, draw={Runtime.deck.DrawCount}, discard={Runtime.deck.DiscardCount}");
        Debug.Log($"Next player turn started: round {Runtime.currentRound}, drew {added}, hand {Runtime.hand.Count}");
        if (Runtime.hand.Count == 0)
        {
            Debug.LogWarning($"StartPlayerTurn warning: hand is empty after draw. drawPile={Runtime.deck.DrawCount}, discard={Runtime.deck.DiscardCount}, playerDeck={game.Player.deck?.Count ?? 0}");
            game.UI.BattleLog.Add("没有抽到手牌，已尝试重建初始牌组。");
            game.Player.deck = GameDatabase.CreateStarterDeck();
            Runtime.deck.Setup(game.Player.deck);
            added = DrawCards(2);
            Debug.Log($"StartPlayerTurn emergency redraw: drew {added}, hand {Runtime.hand.Count}, drawPile {Runtime.deck.DrawCount}");
        }
        game.UI.BattleLog.Add($"第 {Runtime.currentRound} 回合，抽牌 {added} 张。Boss 下一步：{GetBossIntentText()}");
        game.UI.RefreshBattle(Runtime, selectedCard);
    }

    // Keep curses in hand unless the turn has no legal play at all.
    void RecoverDeadHand()
    {
        if (Runtime.hand.Exists(c=>c.cardType!=CardType.CurseCard) ||
            System.Array.Exists(Runtime.slots,c=>c!=null)) return;
        var skipped=new System.Collections.Generic.List<CardData>();
        int remaining=Runtime.deck.DrawCount+Runtime.deck.DiscardCount;
        while(remaining-->0)
        {
            var next=Runtime.deck.Draw();
            if(next.cardType==CardType.CurseCard){ skipped.Add(next); continue; }
            if(Runtime.hand.Count>=8){
                skipped.Add(Runtime.hand[0]);
                Runtime.hand.RemoveAt(0);
            }
            Runtime.hand.Add(next);
            break;
        }
        foreach(var card in skipped)Runtime.deck.Discard(card);
    }

    int DrawCards(int drawCount)
    {
        int added = 0;
        for (int i = 0; i < drawCount; i++)
        {
            if (Runtime.hand.Count >= 8)
            {
                break;
            }

            var card = Runtime.deck.Draw();
            if (card != null)
            {
                Runtime.hand.Add(card);
                added++;
            }
        }

        Debug.Log($"DrawCards: requested {drawCount}, actually drew {added}, drawPile {Runtime.deck.DrawCount}, hand {Runtime.hand.Count}, discard {Runtime.deck.DiscardCount}");
        return added;
    }

    public void SelectHandCard(int index)
    {
        if (inputLocked)
        {
            return;
        }
        if (index < 0 || index >= Runtime.hand.Count)
        {
            return;
        }

        selectedHandIndex = index;
        selectedCard = Runtime.hand[index];
        game.UI.BattleLog.Add($"选中：{selectedCard.cardName}。");
        game.UI.RefreshBattle(Runtime, selectedCard);
    }

    public void ClickSlot(int slotIndex)
    {
        if (inputLocked)
        {
            return;
        }
        if (Runtime.slots[slotIndex] != null)
        {
            Runtime.hand.Add(Runtime.slots[slotIndex]);
            game.UI.BattleLog.Add($"{Runtime.slots[slotIndex].cardName} 退回手牌。");
            Runtime.slots[slotIndex] = null;
            selectedCard = null;
            selectedHandIndex = -1;
            game.UI.RefreshBattle(Runtime, selectedCard);
            return;
        }

        if (selectedCard == null)
        {
            game.UI.BattleLog.Add("请先点击一张手牌。");
            return;
        }

        if (!CanPlace(selectedCard, slotIndex))
        {
            game.UI.BattleLog.Add(GetInvalidSlotMessage(selectedCard, slotIndex));
            return;
        }

        Runtime.slots[slotIndex] = selectedCard;
        Runtime.hand.RemoveAt(selectedHandIndex);
        game.UI.BattleLog.Add($"{selectedCard.cardName} 放入 {SlotName(slotIndex)}。");
        selectedCard = null;
        selectedHandIndex = -1;
        game.UI.RefreshBattle(Runtime, selectedCard);
    }

    public bool CanDropCardOnSlot(CardData card, int slotIndex)
    {
        return !inputLocked && slotIndex >= 0 && slotIndex < Runtime.slots.Length && Runtime.slots[slotIndex] == null && CanPlace(card, slotIndex);
    }

    public bool TryPlaceHandCard(int handIndex, int slotIndex)
    {
        if (inputLocked)
        {
            return false;
        }
        if (handIndex < 0 || handIndex >= Runtime.hand.Count || slotIndex < 0 || slotIndex >= Runtime.slots.Length)
        {
            return false;
        }

        var card = Runtime.hand[handIndex];
        if (Runtime.slots[slotIndex] != null)
        {
            game.UI.BattleLog.Add($"{SlotName(slotIndex)} 已有卡牌。");
            return false;
        }
        if (!CanPlace(card, slotIndex))
        {
            game.UI.BattleLog.Add(GetInvalidSlotMessage(card, slotIndex));
            return false;
        }

        Runtime.slots[slotIndex] = card;
        Runtime.hand.RemoveAt(handIndex);
        game.UI.BattleLog.Add($"{card.cardName} 放入 {SlotName(slotIndex)}。");
        selectedCard = null;
        selectedHandIndex = -1;
        game.UI.RefreshBattle(Runtime, selectedCard);
        return true;
    }

    public bool TryPlaceCardInSlot(CardData card, int slotIndex)
    {
        if (inputLocked)
        {
            Debug.Log("PlaceCard failed: resolving turn");
            game.UI.BattleLog.Add("正在结算，暂时不能放牌。");
            return false;
        }
        if (card == null || slotIndex < 0 || slotIndex >= Runtime.slots.Length)
        {
            Debug.Log("PlaceCard failed: invalid card or slot");
            return false;
        }
        if (Runtime.slots[slotIndex] != null)
        {
            Debug.Log($"PlaceCard failed: {SlotName(slotIndex)} occupied");
            game.UI.BattleLog.Add("槽位已被占用。");
            return false;
        }
        if (!CanPlace(card, slotIndex))
        {
            string message = GetInvalidSlotMessage(card, slotIndex);
            Debug.Log($"PlaceCard failed: {card.cardName} -> {SlotName(slotIndex)} reason={message}");
            game.UI.BattleLog.Add(message);
            return false;
        }

        if (!Runtime.hand.Remove(card))
        {
            Debug.Log($"PlaceCard failed: {card.cardName} not found in hand");
            game.UI.BattleLog.Add("这张牌已经不在手牌中。");
            return false;
        }

        Runtime.slots[slotIndex] = card;
        StickerMotion.Play(StickerMotion.Cue.Card);
        Debug.Log($"PlaceCard success: {card.cardName} -> {SlotName(slotIndex)}");
        game.UI.BattleLog.Add($"{card.cardName} 放入 {SlotName(slotIndex)}。");
        selectedCard = null;
        selectedHandIndex = -1;
        game.UI.RefreshBattle(Runtime, selectedCard);
        return true;
    }

    public void ResolveRound()
    {
        Debug.Log($"CanResolve: isPlayerTurn={Runtime.currentRound > 0}, isResolving={inputLocked}, buttonInteractable={game.UI.IsStartConsumeButtonInteractable()}");
        if (inputLocked)
        {
            Debug.Log("ResolveRound ignored: input locked");
            return;
        }
        if (!HasAnySlottedCard())
        {
            Debug.Log("ResolveRound ignored: no slotted cards");
            game.UI.BattleLog.Add("请先放入至少一张卡牌。");
            game.UI.RefreshBattle(Runtime, selectedCard);
            return;
        }
        StartCoroutine(ResolveRoundRoutine());
    }

    bool HasAnySlottedCard()
    {
        for (int i = 0; i < Runtime.slots.Length; i++)
        {
            if (Runtime.slots[i] != null)
            {
                return true;
            }
        }

        return false;
    }

    int FirstSpendSlotIndex()
    {
        for (int i = 0; i < 3; i++)
        {
            if (Runtime.slots[i] != null && Runtime.slots[i].cardType == CardType.SpendCard)
            {
                return i;
            }
        }

        return -1;
    }

    string ToolEffectBadge(CardData toolCard)
    {
        if (toolCard == null)
        {
            return "";
        }

        switch (toolCard.effectType)
        {
            case CardEffectType.CreditCard:
                return "×2";
            case CardEffectType.Installment:
                return "×1.5";
            case CardEffectType.Huabei:
                return "+150,000";
            case CardEffectType.RichKidCall:
                return "+20";
            default:
                return "";
        }
    }

    string SpendEffectBadge(CardData card)
    {
        if (card == null || card.cardType != CardType.SpendCard)
        {
            return "";
        }

        var parts = new System.Collections.Generic.List<string>();
        if (creditCardDoublesFirstSpend && !firstSpendCardDoubled)
        {
            parts.Add("×2");
        }
        if (installmentActive)
        {
            parts.Add("×1.5");
        }
        if (planted) parts.Add("×1.3");
        if (teaBoost) parts.Add("×1.5");
        if (BagBonus(card)) parts.Add("×2");
        if (currentRoundSpendMultiplier > 1.01f)
        {
            parts.Add("×" + currentRoundSpendMultiplier.ToString("0.#"));
        }
        if (currentRoundSpendMultiplier < 0.99f)
        {
            parts.Add("×" + currentRoundSpendMultiplier.ToString("0.#"));
        }

        return string.Join(" ", parts);
    }

    IEnumerator ResolveRoundRoutine()
    {
        if (Runtime.currentRound <= 0)
        {
            yield break;
        }

        Debug.Log($"ResolvePlayerCards started: round {Runtime.currentRound}");
        inputLocked = true;
        game.UI.SetBattleInputInteractable(false);
        currentRoundSpendMultiplier = Runtime.nextRoundSpendMultiplier;
        Runtime.nextRoundSpendMultiplier = 1f;
        bossDamageHalf = false;
        creditCardDoublesFirstSpend = false;
        firstSpendCardDoubled = false;
        teaBoost=false;
        planted = false;
        installmentActive = false;

        Debug.Log($"ResolvePlayerTurn: action1={CardName(Runtime.slots[0])} action2={CardName(Runtime.slots[1])} action3={CardName(Runtime.slots[2])} tool={CardName(Runtime.slots[3])}");

        long spendThisRound = 0;
        CardData toolCard = Runtime.slots[3];
        if (toolCard != null)
        {
            int targetSlot = FirstSpendSlotIndex();
            string effectBadge = ToolEffectBadge(toolCard);
            game.UI.ClearBattleSlotVisual(3);
            if (targetSlot >= 0 && !string.IsNullOrEmpty(effectBadge))
            {
                yield return game.UI.PlayToolEffectAnimation(toolCard, 3, targetSlot, effectBadge);
            }

            long beforeSpend = Runtime.battleSpent;
            int beforePower = game.Player.currentSpendPower;
            ResolveTool(toolCard);
            long toolSpend = Runtime.battleSpent - beforeSpend;
            int toolEnergy = Mathf.Max(0, game.Player.currentSpendPower - beforePower);
            spendThisRound += toolSpend;
            yield return game.UI.PlayCardResolveAnimation(toolCard, 3, toolSpend, toolEnergy);
            game.UI.UpdateBattleProgressVisual(Runtime.battleSpent, Runtime.boss.hpTarget);
        }

        for (int i = 0; i < 3; i++)
        {
            CardData actionCard = Runtime.slots[i];
            if (actionCard == null)
            {
                continue;
            }

            string effectBadge = SpendEffectBadge(actionCard);
            int beforePower = game.Player.currentSpendPower;
            long spendAmount = ResolveActionCard(actionCard);
            int energyAmount = Mathf.Max(0, game.Player.currentSpendPower - beforePower);
            Runtime.battleSpent += spendAmount;
            spendThisRound += spendAmount;
            game.UI.ClearBattleSlotVisual(i);
            yield return game.UI.PlayCardResolveAnimation(actionCard, i, spendAmount, energyAmount, effectBadge);
            game.UI.UpdateBattleProgressVisual(Runtime.battleSpent, Runtime.boss.hpTarget);
        }

        if (spendThisRound > 0)
        {
            game.UI.BattleLog.Add($"本回合总消费：{GameManager.Money(spendThisRound)}。");
        }

        MovePlayedSlots();
        Debug.Log($"ResolvePlayerCards finished: spent {spendThisRound}, total {Runtime.battleSpent}, drawPile {Runtime.deck.DrawCount}, hand {Runtime.hand.Count}, discard {Runtime.deck.DiscardCount}");
        selectedCard = null;
        selectedHandIndex = -1;

        if (Runtime.battleSpent >= Runtime.boss.hpTarget)
        {
            Debug.Log("WinBattle");
            game.UI.BattleLog.Add($"击败 {Runtime.boss.bossName}！");
            game.OnBattleVictory(Runtime.boss, Runtime.battleSpent);
            yield break;
        }

        yield return new WaitForSeconds(0.3f);
        Debug.Log("ResolveBossTurn start");
        yield return ResolveBossActionRoutine();
        Debug.Log("ResolveBossTurn end");
        if (game.Player.currentSpendPower <= 0)
        {
            Debug.Log("LoseBattle: spend power depleted");
            string summary = game.OnBattleFailedWithSpending(Runtime.boss, Runtime.battleSpent);
            game.UI.RefreshBattle(Runtime, selectedCard);
            game.UI.ShowBattleFailure("消费力耗尽！\n\n你已经没有继续消费的欲望了！\n\n" + summary);
            yield break;
        }

        yield return new WaitForSeconds(0.3f);
        inputLocked = false;
        game.UI.SetBattleInputInteractable(true);
        Debug.Log("Next player turn started");
        DrawNewRound();
    }

    void ResolveTool(CardData card)
    {
        if (card == null)
        {
            return;
        }

        switch (card.effectType)
        {
            case CardEffectType.CreditCard:
                creditCardDoublesFirstSpend = true;
                game.UI.BattleLog.Add("信用卡：本回合第一张消费卡 x2。");
                break;
            case CardEffectType.Huabei:
                Runtime.battleSpent += 150000;
                game.Player.AddIOU(150000);
                game.UI.BattleLog.Add("花呗：立即造成 150,000 消费值，并获得 150,000 欠条。");
                break;
            case CardEffectType.Installment:
                installmentActive = true;
                game.UI.BattleLog.Add("分期付款：本回合所有消费卡 x1.5。");
                break;
            case CardEffectType.LimitedRush:
                AddRandomSpendCardToHand("限量抢购");
                break;
            case CardEffectType.RichKidCall:
                game.Player.AddSpendPower(20);
                AddRandomSpendCardToHand("富二代电话");
                game.UI.BattleLog.Add("富二代电话：消费力 +20。");
                break;
        }
    }

    long ResolveActionCard(CardData card)
    {
        if (card == null)
        {
            return 0;
        }
        if (card.cardType == CardType.EnergyCard)
        {
            ResolveEnergy(card);
            return 0;
        }
        if (card.cardType == CardType.SpendCard)
        {
            return ResolveSpendCard(card);
        }
        return 0;
    }

    bool BagBonus(CardData card) => card.upgraded && card.effectType==CardEffectType.DesignerBag
        && game.Player.currentSpendPower>=100;

    long ResolveSpendCard(CardData card)
    {
        long amount = card.baseAmount;
        if (card.effectType == CardEffectType.BlindBox && Random.value < 0.5f)
        {
            amount += 30000;
            game.UI.BattleLog.Add("盲盒十连触发额外消费 +30,000。");
        }
        else if (card.effectType == CardEffectType.LotteryAllIn)
        {
            amount = Random.Range(0, 800001);
            game.UI.BattleLog.Add($"彩票梭哈随机消费：{GameManager.Money(amount)}。");
        }

        float multiplier = Runtime.boss.storeSpendMultiplier * GetSpendPowerMultiplier();
        if (game.Player.HasBuff(BuffType.BigSpender)) multiplier *= 1.2f;
        if (card.isLotteryCard && game.Player.HasBuff(BuffType.Gambler)) multiplier *= 2f;
        if (creditCardDoublesFirstSpend && !firstSpendCardDoubled)
        {
            multiplier *= 2f;
            firstSpendCardDoubled = true;
        }
        if (installmentActive) multiplier *= 1.5f;
        if (planted)
        {
            multiplier *= 1.3f;
            planted = false;
        }
        if (teaBoost) multiplier *= 1.5f;
        teaBoost = card.upgraded && card.effectType==CardEffectType.MilkTea;
        if (BagBonus(card)) multiplier *= 2;
        multiplier *= currentRoundSpendMultiplier;

        long finalAmount = (long)System.Math.Round(amount * multiplier);
        Runtime.purchasedItems.Add(card.cardName);
        game.UI.BattleLog.Add($"{card.cardName}：{GameManager.Money(finalAmount)}（倍率 x{multiplier:0.##}）。");
        return finalAmount;
    }

    void ResolveEnergy(CardData card)
    {
        switch (card.effectType)
        {
            case CardEffectType.ShortVideo:
                game.Player.AddSpendPower(15);
                if (card.upgraded) bossDamageHalf=true;
                game.UI.BattleLog.Add("刷短视频：消费力 +15。");
                break;
            case CardEffectType.Planting:
                game.Player.AddSpendPower(20);
                planted = true;
                game.UI.BattleLog.Add("狠狠种草：消费力 +20，下一张消费卡 +30%。");
                break;
            case CardEffectType.InfluencerRecommend:
                game.Player.AddSpendPower(10);
                currentRoundSpendMultiplier *= 1.2f;
                game.UI.BattleLog.Add("网红安利：消费力 +10，后续消费 +20%。");
                break;
            case CardEffectType.ShoppingGroup:
                bossDamageHalf = true;
                game.UI.BattleLog.Add("购物分享群：本回合 Boss 伤害减半。");
                break;
            case CardEffectType.TreatYourself:
                game.Player.AddSpendPower(30);
                Runtime.nextRoundSpendMultiplier *= 0.9f;
                game.UI.BattleLog.Add("奖励自己：消费力 +30，下回合消费 -10%。");
                break;
        }
    }

    IEnumerator ResolveBossActionRoutine()
    {
        bool bigMove = IsBigMoveTurn();
        int damage = bigMove ? Runtime.boss.bigMoveDamage : Runtime.boss.smallMoveDamage;
        if (bossDamageHalf)
        {
            damage = Mathf.FloorToInt(damage * 0.5f);
        }

        string moveName = bigMove ? Runtime.boss.bigMoveName : Runtime.boss.smallMoveName;
        string moveDescription = bigMove ? Runtime.boss.bigMoveDescription : Runtime.boss.smallMoveDescription;
        yield return game.UI.PlayBossActionAnimation(moveName, moveDescription, damage);

        game.Player.ReduceSpendPower(damage);
        game.UI.BattleLog.Add($"Boss 行动：{moveName}，消费力 -{damage}。");

        switch (Runtime.boss.bossId)
        {
            case "milk_tea_shop":
                if (bigMove) AddCurseToDiscard(1);
                break;
            case "jewelry_shop":
                if (bigMove) Runtime.nextRoundSpendMultiplier *= 0.8f;
                break;
            case "lottery_shop":
                if (bigMove) AddImpulseToHand();
                else DiscardRandomHandCards(1);
                break;
            case "car_shop":
                if (bigMove) Runtime.nextRoundSpendMultiplier *= 1.5f;
                break;
            case "yacht_shop":
                if (bigMove) DiscardRandomHandCards(2);
                break;
            case "rocket_company":
                if (bigMove) AddCurseToDiscard(2);
                break;
        }
        game.UI.RefreshBattle(Runtime, selectedCard);
    }

    public string GetBossIntentText()
    {
        if (Runtime.boss == null)
        {
            return "";
        }
        bool big=IsBigMoveTurn();
        var boss=Runtime.boss;
        string description=big?boss.bigMoveDescription:boss.smallMoveDescription;
        bool guard=System.Array.Exists(Runtime.slots,c=>c!=null && (c.effectType==CardEffectType.ShoppingGroup ||
            (c.upgraded && c.effectType==CardEffectType.ShortVideo)));
        if (guard){
            int damage=big?boss.bigMoveDamage:boss.smallMoveDamage;
            description=description.Replace("-"+damage,"-"+(damage/2)+"（减半）");
        }
        return (big?"大招 · "+boss.bigMoveName:"小招 · "+boss.smallMoveName)+"\n"+description;
    }

    bool IsBigMoveTurn()
    {
        return Runtime.boss.bigMoveCooldown > 0 && Runtime.currentRound % Runtime.boss.bigMoveCooldown == 0;
    }

    void AddCurseToDiscard(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Runtime.deck.Discard(GameDatabase.CreateCardById("hesitation"));
        }
        game.UI.BattleLog.Add($"加入 {count} 张“犹豫”到弃牌堆。");
    }

    void AddImpulseToHand()
    {
        if (Runtime.hand.Count >= 8)
        {
            Runtime.deck.Discard(GameDatabase.CreateCardById("impulse"));
            game.UI.BattleLog.Add("手牌已满，“上头”进入弃牌堆。");
            return;
        }
        Runtime.hand.Add(GameDatabase.CreateCardById("impulse"));
        game.UI.BattleLog.Add("获得 1 张“上头”临时牌加入手牌。");
    }

    void DiscardRandomHandCards(int count)
    {
        int actual = Mathf.Min(count, Runtime.hand.Count);
        for (int i = 0; i < actual; i++)
        {
            int index = Random.Range(0, Runtime.hand.Count);
            var card = Runtime.hand[index];
            Runtime.hand.RemoveAt(index);
            Runtime.deck.Discard(card);
            game.UI.BattleLog.Add($"随机弃牌：{card.cardName}。");
        }
    }

    void AddRandomSpendCardToHand(string source)
    {
        if (Runtime.hand.Count >= 8)
        {
            game.UI.BattleLog.Add($"{source} 生成卡牌失败：手牌已满。");
            return;
        }

        var card = game.GetRandomSpendRewardCard();
        Runtime.hand.Add(card);
        game.UI.BattleLog.Add($"{source}：{card.cardName} 加入手牌。");
    }

    void MovePlayedSlots()
    {
        for (int i = 0; i < Runtime.slots.Length; i++)
        {
            Runtime.deck.MovePlayedCard(Runtime.slots[i]);
            Runtime.slots[i] = null;
        }
    }

    void ClearSlots(bool moveToDiscard)
    {
        for (int i = 0; i < Runtime.slots.Length; i++)
        {
            if (moveToDiscard)
            {
                Runtime.deck.MovePlayedCard(Runtime.slots[i]);
            }
            Runtime.slots[i] = null;
        }
    }

    bool CanPlace(CardData card, int slotIndex)
    {
        return slotIndex >= 0 && slotIndex <= 2 && (card.cardType == CardType.SpendCard || card.cardType == CardType.EnergyCard)
            || slotIndex == 3 && card.cardType == CardType.ToolCard;
    }

    string GetInvalidSlotMessage(CardData card, int slotIndex)
    {
        if (card.cardType == CardType.CurseCard)
        {
            return "犹豫无法打出。";
        }
        if (slotIndex >= 0 && slotIndex <= 2 && card.cardType == CardType.ToolCard)
        {
            return "道具卡只能放入道具槽";
        }
        if (slotIndex == 3 && (card.cardType == CardType.SpendCard || card.cardType == CardType.EnergyCard))
        {
            return "这张卡不能放入道具槽";
        }
        return "这张卡不能放入该槽位。";
    }

    public float GetSpendPowerMultiplier()
    {
        int power = game.Player.currentSpendPower;
        if (power > 50) return 1f;
        if (power > 25) return 0.7f;
        if (power > 0) return 0.5f;
        return 0f;
    }

    string SlotName(int slotIndex)
    {
        return slotIndex switch
        {
            0 => "行动槽①",
            1 => "行动槽②",
            2 => "行动槽③",
            3 => "道具槽",
            _ => "未知槽位"
        };
    }

    string CardName(CardData card)
    {
        return card == null ? "-" : card.cardName;
    }
}
