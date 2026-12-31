using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Coordinates measured from the top left of each design sheet, before Unity import scaling.
public static class DesignAtlas
{
    static readonly string[] sheets = { "", "01-home", "02-map", "03-shop", "04-buff", "05-battle" };
    static readonly Dictionary<string,Sprite> sprites = new Dictionary<string,Sprite>();
    static Font display;
    public static Font Display
    {
        get
        {
            if (!display) display = Resources.Load<Font>("StickerV2/Display");
            return display;
        }
    }

    public static Sprite Cut(int sheet,int x,int y,int w,int h)
    {
        string key = $"{sheet}:{x}:{y}:{w}:{h}";
        if (sprites.TryGetValue(key,out var cached) && cached) return cached;
        var texture = Resources.Load<Texture2D>("StickerV2/"+sheets[sheet]);
        bool tall = sheet == 1 || sheet == 4;
        float sx = texture.width / (tall ? 1672f : 1675f);
        float sy = texture.height / (tall ? 941f : 939f);
        var rect = new Rect(x*sx,Mathf.Max(0,texture.height-(y+h)*sy),w*sx,h*sy);
        return sprites[key] = Sprite.Create(texture,rect,Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
    }

    public static Image Print(Transform parent,Sprite sprite,float x,float y,float right,float top)
    {
        var img = StickerUI.Layer(parent,"Illustration",Color.white,x,y,right,top);
        StickerUI.Picture(img,sprite);
        return img;
    }

    public static void ButtonArt(Button button,Sprite sprite)
    {
        var img = button.GetComponent<Image>();
        StickerUI.Picture(img,sprite);
        img.raycastTarget = true;
        button.targetGraphic = img;
        button.GetComponentInChildren<Text>(true).gameObject.SetActive(false);
        var shadow = button.GetComponent<Shadow>();
        if (shadow) shadow.enabled = false;
    }

    public static void Type(Text label,int size)
    {
        label.font = Display;
        label.fontStyle = FontStyle.Normal;
        label.fontSize = size;
        label.color = Color.black;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 10;
        label.resizeTextMaxSize = size;
        label.raycastTarget = false;
    }

    public static void Rays(Transform parent,float x,float y,bool left,Color color,float size)
    {
        for(int i=-1;i<=1;i++)
        {
            float angle = i * 34f;
            var dash = StickerUI.Layer(parent,"Accent",color,x,y,x,y);
            var rt = dash.rectTransform;
            rt.sizeDelta = new Vector2(size,size*.36f);
            rt.anchoredPosition = new Vector2(Mathf.Cos(angle*Mathf.Deg2Rad),Mathf.Sin(angle*Mathf.Deg2Rad))
                * (left ? -size : size);
            rt.localRotation = Quaternion.Euler(0,0,angle);
            if (color == Color.white) continue;
            var edge = dash.gameObject.AddComponent<Outline>();
            edge.effectColor = Color.white;
            edge.effectDistance = new Vector2(3,-3);
        }
    }

    public static void Perk(Button button,int index,Color color,string name,string detail)
    {
        button.GetComponentInChildren<Text>().gameObject.SetActive(false);
        StickerUI.Paint(button.GetComponent<Image>(),Color.white);
        var face = StickerUI.Layer(button.transform,"Perk",color,.02f,.016f,.98f,.984f);
        face.pixelsPerUnitMultiplier = .72f;
        if (index >= 0 && index <= 2)
        {
            var original = Cut(4,162+464*index,250,425,363);
            var clip = StickerUI.Layer(face.transform,"ArtMask",Color.white,.03f,.409f,.97f,.952f);
            clip.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            Print(clip.transform,original,0,0,1,1);
        }
        else Print(face.transform,StickerUI.Art("Perks",Mathf.Max(0,index)),.035f,.41f,.965f,.96f);
        var strip = StickerUI.Layer(face.transform,"Name",Color.white,.035f,.285f,.965f,.415f);
        StickerUI.Label(strip.transform,name,38,0,1);
        var desc = StickerUI.Label(face.transform,detail,18,.193f,.285f);
        desc.color = new Color32(28,17,6,255);
        var pick = StickerUI.Layer(face.transform,"Choose",StickerUI.Yellow,.145f,.045f,.855f,.18f);
        StickerUI.Paint(pick,StickerUI.Yellow,true);
        var outline = pick.gameObject.AddComponent<Outline>();
        outline.effectColor = Color.white;
        outline.effectDistance = new Vector2(3,-3);
        StickerUI.Label(pick.transform,"选择",38,0,1);
    }

    public static Text Product(Button button,Sprite icon,Color color,string title,string detail)
    {
        button.GetComponentInChildren<Text>().gameObject.SetActive(false);
        var root = button.GetComponent<Image>();
        root.sprite = null;
        root.color = Color.clear;
        var edge = StickerUI.Layer(button.transform,"Card",Color.white,0,.19f,1,1);
        var front = StickerUI.Layer(edge.transform,"Face",color,.035f,.028f,.965f,.972f);
        Print(front.transform,icon,.025f,.295f,.975f,1f);
        Rays(front.transform,.22f,.83f,true,color == StickerUI.Yellow ? Color.white : StickerUI.Yellow,15);
        var label = StickerUI.Layer(front.transform,"Name",Color.white,.04f,.17f,.96f,.335f);
        StickerUI.Label(label.transform,title,28,0,1);
        StickerUI.Label(front.transform,detail,14,.015f,.17f);
        var price = StickerUI.Layer(button.transform,"Ticket",Color.white,0,0,1,.18f);
        StickerUI.Layer(price.transform,"Yellow",new Color32(255,226,42,255),.025f,.08f,.975f,.92f);
        Print(price.transform,Cut(3,246,698,66,61),.09f,.12f,.30f,.88f);
        var amount = StickerUI.Label(price.transform,"",28,0,1);
        StickerUI.Place(amount.rectTransform,.30f,.07f,.95f,.93f);
        return amount;
    }

    public static void Command(Button button,bool primary,int size = 26)
    {
        var image = button.GetComponent<Image>();
        StickerUI.Paint(image,primary ? StickerUI.Yellow : StickerUI.Blue,true);
        image.raycastTarget = true;
        button.targetGraphic = image;
        Type(button.GetComponentInChildren<Text>(true),size);
    }

    public static void Sheet(GameObject panel,Color color)
    {
        var image = panel.GetComponent<Image>();
        image.sprite = null;
        image.color = color;
        image.raycastTarget = false;
        Print(panel.transform,StickerUI.Art("Decor",1),-.055f,-.115f,.17f,.285f);
        Print(panel.transform,StickerUI.Art("Decor",2),.865f,-.065f,1.045f,.29f);
        Rays(panel.transform,.315f,.895f,true,StickerUI.Yellow,26);
        Rays(panel.transform,.685f,.895f,false,StickerUI.Yellow,26);
    }
}

