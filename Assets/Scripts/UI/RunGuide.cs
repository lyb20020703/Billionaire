using UnityEngine;
using UnityEngine.UI;

public sealed class RunGuide
{
    const string BestKey="BestSevenDayNetSpend";
    static AudioSource music;
    readonly Text hint, perk, effect;
    readonly Image badge, icon;
    readonly PlayerState player;
    int index, count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Music()
    {
        if(music) return;
        var host=new GameObject("BubbleStreetMusic");
        Object.DontDestroyOnLoad(host);
        music=host.AddComponent<AudioSource>();
        music.clip=Resources.Load<AudioClip>("StickerSfx/BubbleStreet");
        music.loop=true;
        music.volume=.14f;
        music.mute=PlayerPrefs.GetInt("MusicMuted",0)!=0;
        if(music.clip)music.Play();
    }

    public static void MusicButton(Transform parent,float x,float y)
    {
        var chip=StickerUI.Layer(parent,"Music",StickerUI.Paper,x,y,x+.076f,y+.052f);
        var label=StickerUI.Label(chip.transform,"",16,0,1);
        chip.raycastTarget=true;
        var button=chip.gameObject.AddComponent<Button>();
        button.transition=Selectable.Transition.None;
        void Refresh()=>label.text=PlayerPrefs.GetInt("MusicMuted",0)==0?"音乐 开":"音乐 关";
        Refresh();
        button.onClick.AddListener(()=>{
            Music();
            music.mute=!music.mute;
            PlayerPrefs.SetInt("MusicMuted",music.mute?1:0);
            PlayerPrefs.Save();
            Refresh();
        });
    }

    public RunGuide(Transform parent,PlayerState state,bool battle)
    {
        player=state;
        var strip=battle ? StickerUI.Layer(parent,"PlayHint",StickerUI.Paper,.014f,.804f,.273f,.906f)
                         : StickerUI.Layer(parent,"StreetHint",StickerUI.Paper,.252f,.817f,.748f,.894f);
        hint=StickerUI.Label(strip.transform,"",battle?18:21,.03f,.97f);
        badge=battle ? StickerUI.Layer(parent,"ActivePerks",StickerUI.Paper,.775f,.069f,.986f,.21f)
                     : StickerUI.Layer(parent,"ActivePerks",StickerUI.Paper,.693f,.094f,.925f,.237f);
        icon=DesignAtlas.Print(badge.transform,StickerUI.Art("Perks",0),.03f,.15f,.29f,.85f);
        perk=StickerUI.Label(badge.transform,"",18,.51f,.95f);
        StickerUI.Place(perk.rectTransform,.29f,.51f,.95f,.95f);
        effect=StickerUI.Label(badge.transform,"",15,.05f,.53f);
        StickerUI.Place(effect.rectTransform,.28f,.05f,.96f,.53f);
        effect.horizontalOverflow=HorizontalWrapMode.Wrap;
        badge.raycastTarget=true;
        badge.gameObject.AddComponent<Button>().onClick.AddListener(()=>{
            if(count>0){index=(index+1)%count;RefreshPerks();}
        });
        badge.gameObject.SetActive(false);
    }

    static readonly int[] PerkIcons={3,4,0,1,2,5};
    void RefreshPerks()
    {
        if(count!=player.buffs.Count){count=player.buffs.Count;index=Mathf.Max(0,count-1);}
        badge.gameObject.SetActive(count>0);
        if(count==0)return;
        var buff=player.buffs[index];
        icon.sprite=StickerUI.Art("Perks",PerkIcons[(int)buff.buffType]);
        perk.text=buff.buffName+(count>1?$"  {index+1}/{count}  >":"");
        effect.text=buff.description;
    }

    public void Map()
    {
        RefreshPerks();
        int rolls=player.DicePerDay();
        // Late shops have much higher multipliers. This curve is guidance, not a loss condition.
        float elapsed=(player.day-1+Mathf.Clamp01(1f-player.diceRemaining/(float)rolls))/7f;
        float target=elapsed*elapsed*elapsed;
        float progress=1-player.balance/(float)PlayerState.StartingBalance;
        string pace=progress>=1?"已花光！负债越多，评级越高":
            progress>=target+.02f?"进度领先":progress<target-.012f?"进度落后，瞄准高消费店":"稳步推进";
        hint.text=player.stopsSinceBattle>=4 && player.currentSpendPower>0?"下一店双倍订单！消费、目标、欠条奖励 ×2":
            player.mapPosition==0?"七天花光一亿！点击转盘停针，走到店铺消费":
            player.currentSpendPower<=0?"消费力耗尽，先找爱心恢复":
            progress>=1?pace:$"已花 {progress*100:0.#}%   /   {pace}   ·   还差 {player.balance:N0} 元";
    }

    public void Battle(BattleRuntime battle)
    {
        RefreshPerks();
        var spend=System.Array.Find(battle.slots,c=>c!=null && c.cardType==CardType.SpendCard);
        bool credit=battle.slots[3]?.effectType==CardEffectType.CreditCard;
        int hp=player.currentSpendPower;
        string action=credit ? (spend==null?"信用卡需要搭配消费卡":spend.cardName+" ×2") :
            System.Array.Exists(battle.slots,c=>c!=null)?"点击开始消费，按从左到右结算":
            "拖牌到爪印槽，道具放右侧蓝卡槽";
        string headline=hp<=50 ? $"消费力偏低，当前倍率 {(hp<=25?50:70)}%" : "填满上方进度条即可获胜";
        bool tea=false, planting=false;
        int power=hp+(battle.slots[3]?.effectType==CardEffectType.RichKidCall ? 20 : 0);
        for(int i=0;i<3;i++)
        {
            var card=battle.slots[i];
            if(card==null)continue;
            if(card.cardType==CardType.EnergyCard)
            {
                power+=(int)card.baseAmount;
                planting|=card.effectType==CardEffectType.Planting;
                continue;
            }
            string bonus=(tea?" ×1.5":"")+(planting?" ×1.3":"")+(credit?" ×2":"");
            if(card.upgraded && card.effectType==CardEffectType.DesignerBag)
            {
                if(power>=100)bonus+=" ×2";
                else headline="先恢复到100消费力，名牌包翻倍";
            }
            if(bonus.Length>0)action=card.cardName+bonus;
            tea=card.upgraded && card.effectType==CardEffectType.MilkTea;
            planting=false;
            credit=false;
        }
        if(tea || planting)action="后接消费卡"+(tea?" ×1.5":"")+(planting?" ×1.3":"");
        hint.text=headline+"\n"+action;
    }

    public static string Record(long balance)
    {
        long score=PlayerState.StartingBalance-balance;
        bool known=long.TryParse(PlayerPrefs.GetString(BestKey,""),out long best);
        bool higher=!known || score>best;
        if(higher){
            best=score;
            PlayerPrefs.SetString(BestKey,score.ToString());
            PlayerPrefs.Save();
        }
        return (higher && known?"新纪录！":"历史最佳")+"  七天净支出 "+best.ToString("N0")+" 元";
    }
}
