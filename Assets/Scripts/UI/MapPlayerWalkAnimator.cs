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

    public void Setup(Image targetImage)
    {
        image = targetImage;
        frames = new Sprite[4];
        for (int i = 0; i < frames.Length; i++)
            frames[i] = StickerUI.Art("WalkCycle",i) ?? StickerUI.Art("Hero");
        StopAtFirstFrame();
    }

    public void PlayWalk()
    {
        if (!HasFrames || image == null)
        {
            return;
        }

        frameIndex = 0;
        image.sprite = frames[0];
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
            image.sprite = StickerUI.Art("Hero") ?? frames[0];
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
