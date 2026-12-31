using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UnityEngine
{
    public class MonoBehaviour
    {
        protected MonoBehaviour gameObject => this;
        public T AddComponent<T>() where T : new() => new T();
        protected void StartCoroutine(IEnumerator e) { while (e.MoveNext()) if (e.Current is IEnumerator child) StartCoroutine(child); }
    }
    public class WaitForSeconds(float t) { }
    public struct Color(float r, float g, float b, float a = 1) { }
    public static class Mathf
    {
        public static int Clamp(int n, int a, int b) => System.Math.Clamp(n, a, b);
        public static int Min(int a, int b) => System.Math.Min(a, b);
        public static int Max(int a, int b) => System.Math.Max(a, b);
        public static int FloorToInt(float n) => (int)System.Math.Floor(n);
        public static int CeilToInt(float n) => (int)System.Math.Ceiling(n);
    }
    public static class Random
    {
        public static System.Random rng;
        public static int Range(int a, int b) => rng.Next(a, b);
        public static float value => (float)rng.NextDouble();
    }
    public static class Debug { public static void Log(string s) { } public static void LogWarning(string s) { } }
}
class CardTooltip { public static void Hide() { } }
class StickerMotion { public enum Cue { Card, Coin, Reward } public static void Play(Cue c) { } }
public class UIManager
{
    GameManager g;
    public bool finished, battle, shop;
    public List<BuffData> choices;
    public List<string> BattleLog = new(), MapLog = new(), ShopLog = new();
    public void Init(GameManager game) => g = game;
    public void ShowBattle() => battle = true;
    public void ShowMap() => battle = shop = false;
    public void ShowIOUShop() { battle = false; shop = true; }
    public void ShowEnding() => finished = true;
    public void ShowBuffChoice(List<BuffData> c) => choices = c;
    public void ShowSpendPowerInsufficientPopup() => g.ReturnToMap();
    public void ShowBattleFailure(string s) => g.ReturnToMap();
    public void ShowRandomEvent()
    {
        var p = g.Player;
        switch (Random.Range(0, 4))
        {
            case 0: p.AddCardToDeck(g.GetRandomSpendRewardCard()); break;
            case 1: if (p.SpendIOU(100000)) p.RemoveBasicCard(); else { p.AddCardToDeck(GameDatabase.CreateCardById("hesitation")); p.AddIOU(300000); } break;
            case 2: g.AddBuff(g.Buffs[Random.Range(0, g.Buffs.Count)], returnToMap: false); break;
            case 3: p.AddSpendPower(30); break;
        }
        g.ReturnToMap();
    }
    public void RefreshBattle(params object[] a) { }
    public void RefreshMap() { }
    public void RefreshIOUShop() { }
    public void SetMapButtonsInteractable(bool b) { }
    public void SetIOUShopSettlement(string s) { }
    public void SetBattleInputInteractable(bool b) { }
    public bool IsStartConsumeButtonInteractable() => true;
    public void ClearBattleSlotVisual(int i) { }
    public void UpdateBattleProgressVisual(long a, long b) { }
    public object PlayBossActionAnimation(params object[] a) => null;
    public object PlayToolEffectAnimation(params object[] a) => null;
    public object PlayCardResolveAnimation(params object[] a) => null;
    public object AnimatePlayerMove(params object[] a) => null;
    public object PlayDayEndOverlay(int day, long used) { if (g.Player.iou != 0) throw new System.Exception("settlement"); days++; return null; }
    public int days;
}
class Driver
{
    static void Main()
    {
        foreach (int accuracy in new[] { 0, 35, 65, 100 })
        {
            var scores = new List<long>(); int wins = 0, failures = 0;
            for (int seed = 0; seed < 500; seed++)
            {
                Random.rng = new System.Random(seed);
                var g = new GameManager();
                typeof(GameManager).GetMethod("Awake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, null);
                var p = g.Player; var ui = g.UI;
                for (int step = 0; !ui.finished; step++)
                {
                    if (step > 35) throw new System.Exception("day stalled");
                    int roll = Random.Range(1, 7);
                    if (Random.Range(0, 100) < accuracy)
                    {
                        var route = Enumerable.Range(1, 6).Reverse();
                        int Pick(TileType t) => route.FirstOrDefault(i => g.Map.GetTileType(p.mapPosition + i) == t);
                        int aim = p.currentSpendPower < 55 ? Pick(TileType.Rest) : 0;
                        if (aim == 0) aim = Pick(TileType.Shop);
                        roll = aim == 0 ? 6 : aim;
                    }
                    g.Map.RollDiceWithValue(roll);
                    bool entered = ui.battle;
                    for (int turn = 0; ui.battle; turn++)
                    {
                        if (turn >= 100) throw new System.Exception($"battle stalled seed={seed} round={g.Battle.Runtime.currentRound} cards={string.Join(',', g.Battle.Runtime.hand.Select(c => c.cardName))}");
                        var b = g.Battle; var rt = b.Runtime;
                        if (!b.Redrawn && !rt.hand.Any(c => c.cardType == CardType.SpendCard)) b.Redraw();
                        int i = 0;
                        foreach (var c in rt.hand.OrderByDescending(c => c.cardType == CardType.EnergyCard ? 2000000 : c.baseAmount).ToArray())
                        {
                            if (c.cardType == CardType.ToolCard) b.TryPlaceCardInSlot(c, 3);
                            else if (i < 3 && b.TryPlaceCardInSlot(c, i)) i++;
                        }
                        if (rt.slots.All(c => c == null)) throw new System.Exception("dead hand");
                        b.ResolveRound();
                    }
                    if (entered && !ui.shop) failures++;
                    if (ui.shop)
                    {
                        if (p.iou >= 200000) g.Shop.Buy(IOUShopItem.SpendCard);
                        if (p.iou >= 100000) g.Shop.Upgrade(CardEffectType.DesignerBag);
                        g.Shop.LeaveShop();
                        if (ui.choices != null) { g.AddBuff(ui.choices.FirstOrDefault(b => !p.HasBuff(b.buffType)) ?? ui.choices[0]); ui.choices = null; }
                    }
                }
                if (ui.days != 7 || p.day != 7 || p.iou != 0) throw new System.Exception("bad run");
                scores.Add(PlayerState.StartingBalance - p.balance); wins += p.defeatedBossCount;
            }
            scores.Sort();
            System.Console.WriteLine($"aim={accuracy} wins={wins / 500.0} losses={failures / 500.0} median={scores[250]} p90={scores[450]} goal={scores.Count(x => x >= 100000000)} top={scores.Count(x => x >= 150000000)}/500");
        }
    }
}
