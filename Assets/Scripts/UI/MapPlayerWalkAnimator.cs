using UnityEngine;
using UnityEngine.UI;

public class MapPlayerWalkAnimator : MonoBehaviour
{
    public float framesPerSecond = 8f;

    Image image;
    Sprite[] frames;
    bool isPlaying;
    float timer;
    int frameIndex;

    public bool HasFrames => frames != null && frames.Length > 0;

    public void Setup(Image targetImage, string resourcePrefix, int frameCount)
    {
        image = targetImage;
        frames = new Sprite[frameCount];
        int loaded = 0;
        for (int i = 0; i < frameCount; i++)
        {
            string path = resourcePrefix + (i + 1);
            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null)
            {
                var texture = Resources.Load<Texture2D>(path);
                if (texture != null)
                {
                    sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
                }
            }

            frames[i] = sprite;
            if (sprite != null)
            {
                loaded++;
            }
        }

        if (loaded == 0)
        {
            frames = System.Array.Empty<Sprite>();
            Debug.LogWarning("Missing map player walk frames: " + resourcePrefix);
            return;
        }

        var compactFrames = new Sprite[loaded];
        int index = 0;
        foreach (var frame in frames)
        {
            if (frame != null)
            {
                compactFrames[index++] = frame;
            }
        }

        frames = compactFrames;
        StopAtFirstFrame();
    }

    public void PlayWalk()
    {
        if (!HasFrames || image == null)
        {
            return;
        }

        isPlaying = true;
        enabled = true;
    }

    public void StopAtFirstFrame()
    {
        isPlaying = false;
        timer = 0f;
        frameIndex = 0;
        if (HasFrames && image != null)
        {
            image.sprite = frames[0];
        }
    }

    void Update()
    {
        if (!isPlaying || !HasFrames || image == null)
        {
            return;
        }

        timer += Time.deltaTime;
        float frameDuration = 1f / Mathf.Max(1f, framesPerSecond);
        while (timer >= frameDuration)
        {
            timer -= frameDuration;
            frameIndex = (frameIndex + 1) % frames.Length;
            image.sprite = frames[frameIndex];
        }
    }
}
