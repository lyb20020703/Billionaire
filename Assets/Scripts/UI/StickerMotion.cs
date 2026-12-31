using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Only attach to presentation elements, never to drag roots or the dice pointer.
public sealed class StickerMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Cue { Bubble, Card, Coin, Reward }
    static readonly AudioClip[] clips = new AudioClip[4];
    static AudioSource source;
    Button button;
    Vector3 rest;
    float start, delay;
    bool pressed;

    public static void Play(Cue cue,float volume=.45f)
    {
        if (!source)
        {
            var host=new GameObject("StickerSounds");
            DontDestroyOnLoad(host);
            source=host.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.spatialBlend=0;
        }
        int i=(int)cue;
        if (!clips[i]) clips[i]=Resources.Load<AudioClip>("StickerSfx/"+cue);
        if (clips[i]) source.PlayOneShot(clips[i],volume);
    }

    public static void Attach(Transform target,float lag=0)
    {
        var motion=target.gameObject.AddComponent<StickerMotion>();
        motion.delay=lag;
    }

    void Awake()
    {
        rest=transform.localScale;
        button=GetComponent<Button>();
        if(button) button.onClick.AddListener(()=>Play(Cue.Bubble,.28f));
    }

    void OnEnable() { start=Time.unscaledTime; }
    void OnDisable() { pressed=false; transform.localScale=rest; }
    public void OnPointerDown(PointerEventData e)
    {
        pressed=button && button.IsInteractable();
    }
    public void OnPointerUp(PointerEventData e)
    {
        if(pressed) start=Time.unscaledTime;
        pressed=false;
    }

    void Update()
    {
        float t=Mathf.Clamp01((Time.unscaledTime-start-delay)/.29f);
        float lift=(1-t)*(1-t)*Mathf.Cos(6.28f*t);
        transform.localScale=rest*(pressed ? .94f : 1-(button ? .06f : .21f)*lift);
    }
}
