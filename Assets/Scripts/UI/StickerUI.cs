using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class StickerUI
{
    public static readonly Color Yellow = new Color32(255,199,32,255);
    public static readonly Color Blue = new Color32(100,184,248,255);
    public static readonly Color Red = new Color32(255,79,22,255);
    public static readonly Color Paper = new Color32(255,249,239,255);
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    // Index from the upper left, left to right.
    public static Sprite Art(string name, int index = 0)
    {
        string key = name + index;
        if (cache.TryGetValue(key, out var sprite) && sprite) return sprite;
        var texture = Resources.Load<Texture2D>("StickerV2/" + name);
        if (!texture) return null;
        int columns = 1, rows = 1;
        switch (name)
        {
            case "Items": case "Extras": columns = rows = 4; break;
            case "WalkCycle": columns = 4; break;
            case "Events": case "Story0": case "Story1": columns = rows = 2; break;
            case "Facades": columns = 3; break;
            case "StarterIcons": case "Decor": case "Street": case "Perks": case "Clerks": case "Reactions":
                columns = 3; rows = 2; break;
        }
        if (index < 0 || index >= columns * rows) return null;
        float w = texture.width / (float)columns, h = texture.height / (float)rows;
        float inset = columns > 1 ? 3 : 0;
        if (name == "StarterIcons") h = texture.height * (index < 3 ? .523f : .477f);
        float y = index / columns == rows-1 ? 0 : texture.height-(index/columns+1)*h;
        var rect = new Rect(index % columns*w+inset,y+inset,w-2*inset,h-2*inset);
        return cache[key] = Sprite.Create(texture,rect,Vector2.one*0.5f,100,0,SpriteMeshType.FullRect);
    }

    public static Sprite Ending(string id)
    {
        switch (id)
        {
            case EndingCollectionManager.RationalConsumer: return Art("Reactions",0);
            case EndingCollectionManager.NormalSpender: return Art("Reactions",1);
            case EndingCollectionManager.DebtRookie: return Art("Reactions",2);
            case EndingCollectionManager.SpendingMaster: return Art("Reactions",3);
            case EndingCollectionManager.BillionaireDebtor: return Art("Reactions",4);
            default: return Art("Hero");
        }
    }

    static Sprite round;
    public static void Paint(Image image, Color color, bool shadow = false)
    {
        if (!round)
        {
            var tex = new Texture2D(64,64,TextureFormat.RGBA32,false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y=0;y<64;y++)
            for (int x=0;x<64;x++)
            {
                float r = Vector2.Distance(new Vector2(x,y),Vector2.one*31.5f);
                tex.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(31.5f-r)));
            }
            tex.Apply(false,true);
            round = Sprite.Create(tex,new Rect(0,0,64,64),Vector2.one*0.5f,100,0,SpriteMeshType.FullRect,Vector4.one*31);
        }
        image.sprite = round;
        image.type = Image.Type.Sliced;
        image.preserveAspect = false;
        image.color = color;
        if (!shadow) return;
        var effect = image.GetComponent<Shadow>() ?? image.gameObject.AddComponent<Shadow>();
        effect.effectColor = Red;
        effect.effectDistance = new Vector2(0,-6);
    }

    public static void Place(RectTransform rt,float x,float y,float right,float top)
    {
        rt.anchorMin = new Vector2(x,y);
        rt.anchorMax = new Vector2(right,top);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    public static Image Layer(Transform parent,string name,Color color,float x,float y,float right,float top)
    {
        var image = new GameObject(name,typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent,false);
        image.raycastTarget = false;
        Paint(image,color);
        Place(image.rectTransform,x,y,right,top);
        return image;
    }

    // Draw HUD symbols on transparent pixels, independent of the concept sheet.
    static readonly System.Collections.Generic.Dictionary<string,Sprite> symbols = new System.Collections.Generic.Dictionary<string,Sprite>();

    public static Sprite Symbol(string id)
    {
        if (symbols.TryGetValue(id, out var cached) && cached) return cached;
        const int size = 96;
        var texture = new Texture2D(size,size,TextureFormat.RGBA32,true);
        texture.wrapMode = TextureWrapMode.Clamp;
        Color ink = new Color32(116,47,27,255);
        for (int j=0;j<size;j++)
        for (int i=0;i<size;i++)
        {
            float x=(i-47.5f)/48, y=(j-47.5f)/48, a=Mathf.Abs(x);
            Color c=Color.clear;
            if (id=="Power")
            {
                float h=y-.28f;
                if ((a-.43f)*(a-.43f)+h*h<.231f || (y<=.28f && y>1.27f*a-.89f && a<.905f))
                    c=Red;
            }
            else if (id=="Balance")
            {
                float d=x*x+y*y;
                if (d<.83f) c=d>.58f ? Red : Yellow;
                if (a<.12f && Mathf.Abs(y)<.42f) c=Color.white;
            }
            else if (id=="Day")
            {
                if (a<.86f && y>-.79f && y<.66f) c=Red;
                if (a<.71f && y>-.64f && y<.19f) c=Paper;
                if (Mathf.Abs(a-.38f)<.09f && y>.44f && y<.91f) c=ink;
                if (Mathf.Abs(a-.29f)<.13f && Mathf.Abs(y+.22f)<.14f) c=Red;
            }
            else
            {
                if (a<.87f && Mathf.Abs(y)<.67f && (a-.88f)*(a-.88f)+y*y>.034f) c=Red;
                if (a<.5f && Mathf.Abs(Mathf.Abs(y)-.19f)<.075f) c=Paper;
            }
            texture.SetPixel(i,j,c);
        }
        texture.Apply(true,true);
        return symbols[id]=Sprite.Create(texture,new Rect(0,0,size,size),Vector2.one*.5f);
    }

    public static Text Row(Transform parent,string caption,float bottom,float top)
    {
        var line=Layer(parent,"Metric",Paper,.055f,bottom,.945f,top);
        var key=Label(line.transform,caption,21,0,1);
        Place(key.rectTransform,.05f,0,.44f,1);
        key.alignment=TextAnchor.MiddleLeft;
        var value=Label(line.transform,"",24,0,1);
        Place(value.rectTransform,.44f,0,.95f,1);
        value.alignment=TextAnchor.MiddleRight;
        return value;
    }

    public static void Picture(Image image,Sprite sprite)
    {
        image.type = Image.Type.Simple;
        image.color = Color.white;
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    public static Text Label(Transform parent,string text,int size,float y,float top)
    {
        var label = UIManager.CreateText(parent,"Label",text,size,TextAnchor.MiddleCenter,Color.black);
        DesignAtlas.Type(label,size);
        Place(label.rectTransform,.04f,y,.96f,top);
        return label;
    }

    static readonly Dictionary<CardEffectType,int> icons = new Dictionary<CardEffectType,int>
    {
        {CardEffectType.MilkTea,0},{CardEffectType.BlindBox,1},{CardEffectType.DesignerBag,2},
        {CardEffectType.LuxuryWatch,3},{CardEffectType.SuperCar,4},{CardEffectType.LotteryAllIn,5},
        {CardEffectType.Impulse,6},{CardEffectType.ShortVideo,7},{CardEffectType.Planting,8},
        {CardEffectType.InfluencerRecommend,9},{CardEffectType.ShoppingGroup,10},{CardEffectType.TreatYourself,11},
        {CardEffectType.CreditCard,12},{CardEffectType.Huabei,13},{CardEffectType.Installment,14},
        {CardEffectType.LimitedRush,15}
    };

    public static bool Card(Image root,CardData card,bool placed=false)
    {
        Paint(root, Color.white);
        var face = root.transform.Find("Face");
        if (!face)
        {
            face = Layer(root.transform,"Face",Blue,.034f,.023f,.966f,.977f).transform;
            Layer(face,"Art",Color.white,.05f,.245f,.95f,.96f);
            var strip = Layer(face,"Strip",Color.white,.04f,.045f,.96f,.235f);
            Label(strip.transform,"",26,0,1);
        }
        var type = card.effectType;
        Color color = type == CardEffectType.MilkTea || type == CardEffectType.ShortVideo ? Yellow :
            card.cardType == CardType.CurseCard ? Color.gray : Blue;
        face.GetComponent<Image>().color = placed ? Color.white : color;
        int starter = type == CardEffectType.MilkTea ? 0 : type == CardEffectType.BlindBox ? 1 :
            type == CardEffectType.DesignerBag ? 2 : type == CardEffectType.ShortVideo ? 3 :
            type == CardEffectType.Planting ? 4 : type == CardEffectType.CreditCard ? 5 : -1;
        var art = starter >= 0 ? Art("StarterIcons",starter) :
            icons.TryGetValue(type,out int index) ? Art("Extras",index) :
            type == CardEffectType.RichKidCall ? Art("Extras",12) : Art("Reactions",5);
        Picture(face.Find("Art").GetComponent<Image>(),art);
        face.GetComponentInChildren<Text>(true).text = type == CardEffectType.CreditCard ? "×2" :
            card.cardType == CardType.EnergyCard && card.baseAmount > 0 ? "+" + card.baseAmount :
            card.baseAmount > 0 && card.cardType == CardType.SpendCard ? card.baseAmount.ToString("N0") : card.cardName;
        var label=face.GetComponentInChildren<Text>(true);
        if (card.upgraded) label.text+="  +";
        face.Find("Strip").GetComponent<Image>().color=card.upgraded ? Yellow : Color.white;
        return art != null;
    }

    public static Sprite Wheel(RectTransform parent,float limit)
    {
        const int radius = 360;
        var texture = new Texture2D(radius*2,radius,TextureFormat.RGBA32,false);
        texture.wrapMode = TextureWrapMode.Clamp;
        Color[] colors = { Yellow, new Color32(255,134,45,255),Blue, new Color32(65,155,255,255),Yellow,Red };
        for(int y=0;y<radius;y++)
        for(int x=-radius;x<radius;x++)
        {
            float distance = Mathf.Sqrt(x*x+y*y);
            float sector = (Mathf.Atan2(x,y)*Mathf.Rad2Deg+limit)*3/limit;
            int index = Mathf.Clamp(Mathf.FloorToInt(sector),0,5);
            bool line = sector>0 && sector<6 && Mathf.Abs(sector-Mathf.Round(sector))*distance < 4;
            Color color = distance > radius ? Color.clear :
                distance > radius-12 || line ? Color.white : colors[index];
            texture.SetPixel(x+radius,y,color);
        }
        for(int i=0;i<6;i++)
        {
            float rad = Mathf.Lerp(-limit,limit,(i+.5f)/6)*Mathf.Deg2Rad;
            float x = .5f+.38f*Mathf.Sin(rad), y = .76f*Mathf.Cos(rad);
            var number = Label(parent,(i+1).ToString(),39,0,1);
            number.fontStyle = FontStyle.Normal;
            Place(number.rectTransform,x-.06f,y-.12f,x+.06f,y+.12f);
        }
        texture.Apply(false,true);
        return Sprite.Create(texture,new Rect(0,0,radius*2,radius),Vector2.one*.5f);
    }
}

