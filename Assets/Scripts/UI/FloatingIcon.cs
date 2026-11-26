using UnityEngine;

public class FloatingIcon : MonoBehaviour
{
    public float amplitude = 8f;
    public float speed = 2.2f;
    public float phase;

    RectTransform rectTransform;
    Vector2 basePosition;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            basePosition = rectTransform.anchoredPosition;
        }
    }

    void Update()
    {
        if (rectTransform == null)
        {
            return;
        }

        rectTransform.anchoredPosition = basePosition + new Vector2(0f, Mathf.Sin(Time.time * speed + phase) * amplitude);
    }
}
