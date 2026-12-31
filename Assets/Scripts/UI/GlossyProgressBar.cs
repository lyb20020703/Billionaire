using UnityEngine;
using UnityEngine.UI;

public class GlossyProgressBar : MonoBehaviour
{
    public Text valueText;

    RectTransform fillMaskRect;
    GameObject fillMaskObject;
    Image backgroundImage;
    Image fillImage;
    Image highlightImage;
    Image borderImage;

    const int TextureWidth = 256;
    const int TextureHeight = 36;

    public void Configure(Color backgroundTop, Color backgroundBottom, Color fillStart, Color fillEnd, Color borderColor)
    {
        BuildIfNeeded();
        bool spend = fillStart.r > fillStart.b;
        StickerUI.Paint(backgroundImage,Color.white);
        StickerUI.Paint(fillImage,spend ? StickerUI.Red : new Color32(167,224,255,255));
        highlightImage.enabled = borderImage.enabled = false;
        if (spend)
        {
            var edge = backgroundImage.gameObject.AddComponent<Outline>();
            edge.effectColor = StickerUI.Red;
            edge.effectDistance = new Vector2(3,-3);
        }
        SetRaycastTargets(false);
    }

    public void SetValue(float current, float max)
    {
        BuildIfNeeded();
        float normalized = max <= 0f ? 0f : Mathf.Clamp01(current / max);
        fillMaskObject.SetActive(normalized > 0.001f);
        fillMaskRect.anchorMax = new Vector2(normalized, 1f);
    }

    public void SetText(string text)
    {
        if (valueText != null)
        {
            valueText.text = text;
        }
    }

    public void SetValue(float current, float max, string text)
    {
        SetValue(current, max);
        SetText(text);
    }

    void BuildIfNeeded()
    {
        if (backgroundImage != null)
        {
            return;
        }

        var rootImage = GetComponent<Image>();
        if (rootImage != null)
        {
            rootImage.raycastTarget = false;
            rootImage.color = new Color(0f, 0f, 0f, 0f);
        }

        backgroundImage = CreateImage("Background", transform);
        Stretch(backgroundImage.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        fillMaskObject = new GameObject("FillMask", typeof(RectTransform), typeof(Image), typeof(Mask));
        fillMaskObject.transform.SetParent(transform, false);
        fillMaskRect = fillMaskObject.GetComponent<RectTransform>();
        Stretch(fillMaskRect, new Vector2(0.012f, 0.13f), new Vector2(1f, 0.87f), Vector2.zero, Vector2.zero);
        var maskImage = fillMaskObject.GetComponent<Image>();
        maskImage.sprite = CreateMaskSprite();
        maskImage.color = Color.white;
        maskImage.raycastTarget = false;
        maskImage.preserveAspect = false;
        var mask = fillMaskObject.GetComponent<Mask>();
        mask.showMaskGraphic = false;

        fillImage = CreateImage("Fill", fillMaskObject.transform);
        Stretch(fillImage.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        highlightImage = CreateImage("Highlight", fillMaskObject.transform);
        Stretch(highlightImage.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        borderImage = CreateImage("Border", transform);
        Stretch(borderImage.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    Image CreateImage(string name, Transform parent)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        var image = obj.GetComponent<Image>();
        image.raycastTarget = false;
        image.preserveAspect = false;
        return image;
    }

    void SetRaycastTargets(bool value)
    {
        var graphics = GetComponentsInChildren<Graphic>(true);
        for (int i = 0; i < graphics.Length; i++)
        {
            graphics[i].raycastTarget = value;
        }
    }

    static void Stretch(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
    }

    Sprite CreateMaskSprite()
    {
        return CreateSprite((x, y) => IsInsideCapsule(x, y, TextureWidth, TextureHeight) ? Color.white : Color.clear);
    }

    Sprite CreateBackgroundSprite(Color top, Color bottom)
    {
        return CreateSprite((x, y) =>
        {
            if (!IsInsideCapsule(x, y, TextureWidth, TextureHeight))
            {
                return Color.clear;
            }

            float vertical = y / (float)(TextureHeight - 1);
            Color color = Color.Lerp(bottom, top, vertical);
            float centerShade = 1f - Mathf.Abs(vertical - 0.5f) * 0.28f;
            color.r *= centerShade;
            color.g *= centerShade;
            color.b *= centerShade;
            color.a = 1f;
            return color;
        });
    }

    Sprite CreateFillSprite(Color left, Color right)
    {
        return CreateSprite((x, y) =>
        {
            if (!IsInsideCapsule(x, y, TextureWidth, TextureHeight))
            {
                return Color.clear;
            }

            float horizontal = x / (float)(TextureWidth - 1);
            float vertical = y / (float)(TextureHeight - 1);
            Color color = Color.Lerp(left, right, horizontal);

            float topGloss = Mathf.SmoothStep(0.38f, 0.96f, vertical) * 0.36f;
            color = Color.Lerp(color, Color.white, topGloss);

            float lowerWarmth = Mathf.SmoothStep(0.42f, 0.04f, vertical) * 0.16f;
            color = Color.Lerp(color, left * 0.82f, lowerWarmth);

            float rightGlass = Mathf.SmoothStep(0.72f, 1f, horizontal) * 0.62f;
            color = Color.Lerp(color, Color.white, rightGlass);
            color.a = 1f;
            return color;
        });
    }

    Sprite CreateHighlightSprite()
    {
        return CreateSprite((x, y) =>
        {
            if (!IsInsideCapsule(x, y, TextureWidth, TextureHeight))
            {
                return Color.clear;
            }

            float vertical = y / (float)(TextureHeight - 1);
            float horizontal = x / (float)(TextureWidth - 1);
            float band = Mathf.SmoothStep(0.58f, 0.92f, vertical) * (1f - Mathf.SmoothStep(0.92f, 1f, vertical));
            float rightBloom = Mathf.SmoothStep(0.70f, 1f, horizontal);
            return new Color(1f, 1f, 1f, Mathf.Clamp01(band * 0.30f + rightBloom * 0.24f));
        });
    }

    Sprite CreateBorderSprite(Color borderColor)
    {
        return CreateSprite((x, y) =>
        {
            bool outer = IsInsideCapsule(x, y, TextureWidth, TextureHeight);
            bool inner = IsInsideCapsule(x - 3, y - 3, TextureWidth - 6, TextureHeight - 6);
            if (!outer || inner)
            {
                return Color.clear;
            }

            float vertical = y / (float)(TextureHeight - 1);
            Color color = Color.Lerp(borderColor * 0.82f, Color.white, Mathf.SmoothStep(0.62f, 1f, vertical) * 0.55f);
            color.a = 1f;
            return color;
        });
    }

    delegate Color PixelColor(int x, int y);

    Sprite CreateSprite(PixelColor pixelColor)
    {
        var texture = new Texture2D(TextureWidth, TextureHeight, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < TextureHeight; y++)
        {
            for (int x = 0; x < TextureWidth; x++)
            {
                texture.SetPixel(x, y, pixelColor(x, y));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, TextureWidth, TextureHeight), new Vector2(0.5f, 0.5f), 100f);
    }

    static bool IsInsideCapsule(int x, int y, int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            return false;
        }

        float radius = height * 0.5f;
        float centerY = radius - 0.5f;
        float leftCenterX = radius - 0.5f;
        float rightCenterX = width - radius - 0.5f;
        float px = x + 0.5f;
        float py = y + 0.5f;

        if (px >= leftCenterX && px <= rightCenterX)
        {
            return py >= 0f && py <= height;
        }

        float circleX = px < leftCenterX ? leftCenterX : rightCenterX;
        float dx = px - circleX;
        float dy = py - centerY;
        return dx * dx + dy * dy <= radius * radius;
    }
}
