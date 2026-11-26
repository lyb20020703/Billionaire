using UnityEngine;
using UnityEngine.UI;

public class StylizedProgressBar : MonoBehaviour
{
    public Image fillImage;
    public Text valueText;

    public void SetValue(float current, float max)
    {
        float normalized = max <= 0f ? 0f : Mathf.Clamp01(current / max);
        if (fillImage != null)
        {
            fillImage.fillAmount = normalized;
        }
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
}
